using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using OnEstoque.Models;
using System.Net;
using System.Text.Json;

public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IHostEnvironment _env;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, IHostEnvironment env, ILogger<ErrorHandlingMiddleware> logger)
    {
        _next = next;
        _env = env;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (DbUpdateException ex)
        {
            await HandleExceptionAsync(context, ex, HttpStatusCode.BadRequest, "Erro ao salvar dados.");
        }
        catch (UnauthorizedAccessException ex)
        {
            await HandleExceptionAsync(context, ex, HttpStatusCode.Unauthorized, "Acesso não autorizado.");
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex, HttpStatusCode.InternalServerError, "Erro interno no servidor.");
        }
    }

    private Task HandleExceptionAsync(HttpContext context, Exception ex, HttpStatusCode statusCode, string message)
    {
        ApiResponse response;

        _logger.LogError(ex, "Erro capturado pelo middleware");

        if (_env.IsDevelopment())
        {
            response = new ApiResponse
            {
                Success = false,
                Error = DescricaoErros(ex.HResult, $@"{message}: {ex.Message}"),
                Data = new { detail = ex.Message, stackTrace = ex.StackTrace }
            };
        }
        else
        {
            response = ApiResponse.Fail(DescricaoErros(ex.HResult, message));
        }

        var result = JsonSerializer.Serialize(response);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;
        return context.Response.WriteAsync(result);
    }

    private string DescricaoErros(int hresult, string message)
    {
        switch (hresult)
        {
            case -2146233088: // exemplo: DbUpdateException (duplicate key)
                return "Já existe um registro cadastrado com esta descrição.";

            case -2147467261: // NullReferenceException
                return "Ocorreu um erro interno: referência nula.";

            case -2146233079: // FormatException
                return "Formato inválido nos dados informados.";

            case -2146233087: // SqlException / DB constraint
                return "Erro ao salvar dados no banco.";

            default:
                return message ?? "Ocorreu um erro inesperado.";
        }
    }

}
