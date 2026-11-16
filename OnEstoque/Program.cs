using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using OnEstoque.Data;
using OnEstoque.Interfaces;
using OnEstoque.Repositories;
using OnEstoque.Service;
using OnEstoque.Services;
using Serilog;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

// Configura Serilog para console, arquivo e Seq
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/app.log", rollingInterval: RollingInterval.Day)
    .WriteTo.Seq("http://localhost:5341") // URL do Seq
    .CreateLogger();

builder.Host.UseSerilog();

// Conexão com Postgres
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

//##################### CONFIG JWT #####################
string? Secret = builder.Configuration["ConfigToken:Secret"];
string? Issuer = builder.Configuration["ConfigToken:Issuer"];
string? Audience = builder.Configuration["ConfigToken:Audience"];

if (string.IsNullOrWhiteSpace(Secret))
{
    throw new InvalidOperationException(
        "ConfigToken:Secret não configurado. Defina via User Secrets (dev) ou variável de ambiente ConfigToken__Secret (produção).");
}

var key = Convert.FromBase64String(Secret);

builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(x =>
{
    x.RequireHttpsMetadata = true; // em produção, mantenha true
    x.SaveToken = true;
    x.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidIssuer = Issuer,
        ValidAudience = Audience,
        ValidateLifetime = true // garante expiração
    };

    // Lê o token do cookie
    x.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            if (context.Request.Cookies.ContainsKey("access_token"))
            {
                context.Token = context.Request.Cookies["access_token"];
            }
            return Task.CompletedTask;
        }
    };
});

//X-CSRF-TOKEN
builder.Services.AddAntiforgery(options =>
{
    options.Cookie.Name = "csrf_token";// nome do cookie que guarda o token
    options.Cookie.HttpOnly = false; // precisa ser acessível pelo JS do front
    options.HeaderName = "BatataMofada"; // cabeçalho que o front vai enviar
    options.Cookie.SameSite = SameSiteMode.None;      // necessário para requisições cross-site
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // obrigatório quando SameSite = None
});
//######################################################

// Repositories
builder.Services.AddSingleton<ConfigToken>();
builder.Services.AddScoped<DapperContext>();
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<IRegistersRepository, RegistersRepository>();
builder.Services.AddScoped<IFiliaisRepository, FiliaisRepository>();
builder.Services.AddScoped<IPermissoesRepository, PermissoesRepository>();
builder.Services.AddScoped<IPerfisRepository, PerfisRepository>();
builder.Services.AddScoped<IUsuariosRepository, UsuarioRepository>();
builder.Services.AddScoped<IRegistersRepository, RegistersRepository>();
builder.Services.AddScoped<IUnidadesMedidasRepository, UnidadesMedidasRepository>();
builder.Services.AddScoped<IInsumosRepository, InsumosRepository>();
builder.Services.AddScoped<IFornecedoresRepository, FornecedoresRepository>();
builder.Services.AddScoped<IInsumosFornecedoresRepository, InsumosFornecedoresRepository>();
builder.Services.AddScoped<IEstoquesFiliaisRepository, EstoquesFiliaisRepository>();
builder.Services.AddScoped<IMovimentosEstoqueRepository, MovimentosEstoqueRepository>();
builder.Services.AddScoped<IOrdensCompraRepository, OrdensCompraRepository>();
builder.Services.AddScoped<SecoesRepository>();
builder.Services.AddScoped<IOrdensExpedienteRepository, OrdensExpedienteRepository>();

// CORS configurável por ambiente (appsettings / variáveis de ambiente)
var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();

if (allowedOrigins.Length == 0)
{
    throw new InvalidOperationException(
        "Nenhuma origem CORS configurada. Defina 'AllowedOrigins' no appsettings.");
}

var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
    policy =>
    {
        policy.WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials(); // importante para cookies
    });
});

builder.Services.AddScoped<ApiAuthorizationFilter>();
builder.Services.AddControllers(options => options.Filters.AddService<ApiAuthorizationFilter>());

// Necessário para o filtro [ValidateAntiForgeryToken] funcionar em Controllers de API
builder.Services.AddMvc();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "WebApiOnEstoque", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme()
    {
        Description = "JWT Authorization Header - utilizado com Bearer Authentication.\r\n\r\n" +
                      "Digite seu token no campo abaixo.\r\n\r\n" +
                      "Exemplo (informar sem as aspas):  \" Bearer eyJhbGciOiJIUzUxMiIsInR5cCI6IkpXVCJ9...\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
    });

    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement()
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme()
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference()
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[]{}
        }

    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    // Em produção, evita vazar stack traces; retorna problem+json genérico
    app.UseExceptionHandler(errorApp =>
    {
        errorApp.Run(async context =>
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/problem+json";
            await context.Response.WriteAsJsonAsync(new
            {
                type = "https://tools.ietf.org/html/rfc7231#section-6.6.1",
                title = "Ocorreu um erro interno no servidor.",
                status = 500
            });
        });
    });
    app.UseHsts();
}

app.UseCors(MyAllowSpecificOrigins);

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();
app.UseMiddleware<ErrorHandlingMiddleware>();
app.MapControllers();

app.Run();

