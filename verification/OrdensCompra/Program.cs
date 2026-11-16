using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using OnEstoque.Data;
using OnEstoque.Dto;
using OnEstoque.Interfaces;
using OnEstoque.Models;
using OnEstoque.Repositories;
using OnEstoque.Services;
using Npgsql;
using Dapper;
using System.Text.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Routing;

if (!args.Contains("--executar"))
{
    Console.WriteLine("Verificações de integração de Ordens de Compra. Execute com --executar em uma base de desenvolvimento já migrada.");
    return;
}
var config = new ConfigurationBuilder().AddUserSecrets(typeof(AppDbContext).Assembly).AddEnvironmentVariables().Build();
var cs = config.GetConnectionString("DefaultConnection")!;
var options = new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(cs).Options;
await using var sql = new NpgsqlConnection(cs); await sql.OpenAsync();
var tenant = Random.Shared.Next(1_700_000_000, 1_800_000_000); var passed = 0;
// Não utilizar um tenant que já contenha qualquer dado, mesmo em uma base compartilhada.
var fixtureTables = new[] { "registers", "filiais", "fornecedores", "perfis", "usuarios", "unidadesmedidas", "insumos", "insumosfornecedores", "estoquesfiliais", "ordenscompra", "ordenscompraitem", "ordenscomprahistorico", "movimentosestoque" };
foreach (var table in fixtureTables)
    if (await sql.ExecuteScalarAsync<bool>($"select exists(select 1 from {table} where tenantid=@tenant)", new { tenant }))
        throw new Exception("Tenant de verificação já ocupado. Execute novamente.");
void Check(bool condition, string label) { if (!condition) throw new Exception("FALHOU: " + label); Console.WriteLine("OK " + label); passed++; }
async Task With(Func<OrdensCompraRepository, Task> action, bool fail = false)
{
    await using var db = new AppDbContext(options); var d = new DapperContext(config);
    IMovimentosEstoqueRepository m = new MovimentosEstoqueRepository(db, d, new EstoquesFiliaisRepository(db, d));
    await action(new OrdensCompraRepository(db, fail ? new FailingEntry(m) : m));
}
async Task WithMovement(Func<MovimentosEstoqueRepository, Task> action)
{
    await using var db = new AppDbContext(options); var d = new DapperContext(config);
    await action(new MovimentosEstoqueRepository(db, d, new EstoquesFiliaisRepository(db, d)));
}
async Task Denied(Func<Task> action, string label, int? status = null)
{ try { await action(); throw new Exception("Deveria falhar: " + label); } catch (OrdemCompraException e) { Check(status == null || e.StatusCode == status, label); } }
async Task<OrdensCompra> Order(int id) => await sql.QuerySingleAsync<OrdensCompra>("select * from ordenscompra where tenantid=@tenant and id=@id", new { tenant, id });
async Task<List<OrdensCompraItem>> Items(int id) => (await sql.QueryAsync<OrdensCompraItem>("select * from ordenscompraitem where tenantid=@tenant and ordemcompraid=@id and not deleted order by id", new { tenant, id })).ToList();
async Task<int> Movs(int id) => await sql.ExecuteScalarAsync<int>("select count(*) from movimentosestoque where tenantid=@tenant and idoc=@id", new { tenant, id });
async Task<decimal> Stock(int branch, int insumo) => await sql.ExecuteScalarAsync<decimal>("select coalesce(sum(quantidadeatual),0) from estoquesfiliais where tenantid=@tenant and filialid=@branch and insumoid=@insumo", new { tenant, branch, insumo });
try
{
    int branch, otherBranch, supplier, actor; var insumos = new List<int>();
    await using (var db = new AppDbContext(options))
    {
        var b = new Filiais { TenantId = tenant, NomeFantasia = "OC verification", Cnpj = "test-1" };
        var b2 = new Filiais { TenantId = tenant, NomeFantasia = "OC other branch", Cnpj = "test-2", Matriz = true };
        var perfil = new Perfis { TenantId = tenant, NomePerfil = "OC verification" };
        var unit = new UnidadesMedidas { TenantId = tenant, UnMedida = "UN", Descricao = "Verification" };
        var forn = new Fornecedores { TenantId = tenant, NomeFantasia = "OC verification", RazaoSocial = "OC verification", Cnpj = "test", Rua = "test", Numero = "0", Bairro = "test", Cidade = "test", Estado = "SP", Complemento = "", CreatedAt = DateTime.Now };
        db.AddRange(b, b2, perfil, unit, forn); await db.SaveChangesAsync(); branch = b.Id; otherBranch = b2.Id; supplier = forn.Id;
        var u = new Usuarios { TenantId = tenant, FilialId = b.Id, PerfilId = perfil.Id, Login = "verification", Nome = "OC verification", Senha = "unusable", AprovaOC = true };
        db.Usuarios.Add(u); await db.SaveChangesAsync(); actor = u.Id;
        foreach (var nome in new[] { "A", "B", "C" })
        {
            var ins = new Insumos { TenantId = tenant, Nome = "OC verification " + nome, UnidadeMedidaId = unit.Id, EstoqueMinimo = 5, EstoqueIdeal = 10 };
            db.Insumos.Add(ins); await db.SaveChangesAsync(); insumos.Add(ins.Id);
            db.InsumosFornecedores.Add(new InsumosFornecedores { TenantId = tenant, FornecedorId = supplier, InsumoId = ins.Id, Custo = 2 });
        }
        await db.SaveChangesAsync();
    }
    var a = new OrdemCompraAcesso(tenant, actor, branch, false);
    async Task<bool> Authorize(bool approve, string verb, int routeTenant, int? routeBranch = null, bool read = false)
    {
        await using var db = new AppDbContext(options);
        var http = new DefaultHttpContext(); http.Request.Method = verb;
        http.User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim("UserId", actor.ToString()), new Claim("TenantId", tenant.ToString()), new Claim("FilialId", branch.ToString()), new Claim("VerFiliais", "False"), new Claim("AprovaOC", approve.ToString()), new Claim("CAD_OC_Ler", read.ToString()), new Claim("CAD_OC_Salvar", "True"), new Claim("CAD_OC_Editar", "True") }, "verification"));
        var route = new RouteData(); route.Values["controller"] = "OrdensCompra"; route.Values["tenantId"] = routeTenant;
        var descriptor = new ControllerActionDescriptor { EndpointMetadata = new List<object>(), RouteValues = new Dictionary<string, string?> { ["controller"] = "OrdensCompra", ["action"] = "Criar" } };
        var context = new ActionContext(http, route, descriptor, new ModelStateDictionary());
        var arguments = new Dictionary<string, object?>(); if (routeBranch.HasValue) arguments["filialId"] = routeBranch.Value;
        var filters = new List<IFilterMetadata>(); var controller = new object();
        var executing = new ActionExecutingContext(context, filters, arguments, controller); var called = false;
        await new ApiAuthorizationFilter(db).OnActionExecutionAsync(executing, () => { called = true; return Task.FromResult(new ActionExecutedContext(context, filters, controller)); });
        return called;
    }
    Check(!await Authorize(false, "POST", tenant), "sem AprovaOC não opera, mesmo com Salvar/Editar");
    Check(await Authorize(true, "POST", tenant), "AprovaOC habilita o fluxo no filtro da API");
    Check(await Authorize(false, "GET", tenant, read: true), "permissão de leitura permite consulta");
    Check(!await Authorize(true, "POST", tenant + 1), "tenant forjado na rota é bloqueado pelo filtro");
    Check(!await Authorize(true, "POST", tenant, otherBranch), "filial sem autorização é bloqueada pelo filtro");
    OrdemCompraSalvarRequest Draft(params int[] ids) => new() { FilialId = branch, FornecedorId = supplier, Itens = ids.Select(i => new OrdemCompraItemRequest { InsumoId = i, QuantidadeSolicitada = 10, PrecoUnitario = 2 }).ToList() };
    async Task<int> Create(params int[] ids) { var id = 0; await With(async r => id = await r.SalvarAsync(a, null, Draft(ids))); return id; }
    async Task Approve(int id) => await With(r => r.AprovarAsync(a, id, new() { Versao = 1 }));
    async Task Receive(int id, int item, decimal qty) => await With(async r => await r.ReceberAsync(a, id, new() { SessaoId = Guid.NewGuid(), Versao = (await Order(id)).Versao, Itens = new() { new() { Id = item, QuantidadeRecebida = qty } } }));
    async Task Close(int id) => await With(async r => await r.EncerrarAsync(a, id, new() { Versao = (await Order(id)).Versao }, false));
    var id = await Create(insumos.ToArray());
    Check((await Order(id)).OrdemCompraStatusId == 1 && (await Order(id)).Codigo > 0, "criação pendente com código por tenant");
    await With(async r => { await r.GetOpcoesAsync(a); await r.GetInsumosAsync(a, branch, supplier); await r.GetListaAsync(a, branch, 1, 20, null); await r.GetAsync(a, id); }); Check(true, "consultas e catálogos executam no PostgreSQL");
    await Denied(() => With(r => r.GetAsync(a with { TenantId = tenant + 1 }, id)), "detalhes isolados por tenant", 404);
    await Denied(() => With(r => r.GetAsync(a with { FilialId = otherBranch }, id)), "detalhes isolados por filial", 404);
    await Denied(() => With(r => r.GetListaAsync(a with { FilialId = otherBranch }, branch, 1, 20, null)), "lista isolada por filial", 403);
    await Denied(() => With(r => r.SalvarAsync(a with { TenantId = tenant + 1 }, null, Draft(insumos[0]))), "referências de outro tenant rejeitadas");
    var edit = Draft(insumos.ToArray()); edit.Versao = 1; edit.Observacao = "updated"; await With(r => r.SalvarAsync(a, id, edit));
    Check((await Order(id)).Versao == 2, "edição pendente controla versão");
    await With(r => r.AprovarAsync(a, id, new() { Versao = 2 }));
    Check((await Order(id)).OrdemCompraStatusId == 2 && (await Order(id)).AprovadoBy == actor, "aprovação registra usuário e status");
    var items = await Items(id);
    await Denied(() => With(r => r.ReceberAsync(a, id, new() { SessaoId = Guid.NewGuid(), Versao = 3, Itens = new() { new() { Id = items[0].Id } } })), "quantidade recebida obrigatória");
    await Denied(() => With(r => r.ReceberAsync(a, id, new() { SessaoId = Guid.NewGuid(), Versao = 3, Itens = new() { new() { Id = items[0].Id, Cancelado = true, QuantidadeRecebida = 1 } } })), "cancelamento não aceita quantidade parcial");
    var session = new OrdemCompraReceberRequest { SessaoId = Guid.NewGuid(), Versao = 3, Itens = new() { new() { Id = items[0].Id, QuantidadeRecebida = 7 }, new() { Id = items[1].Id, QuantidadeRecebida = 12 } } };
    await Denied(() => With(r => r.ReceberAsync(a, id, session), true), "falha de entrada desfaz a sessão");
    Check(await Movs(id) == 0 && (await Items(id)).All(x => !x.Conferido) && await Stock(branch, insumos[0]) == 0 && (await Order(id)).Versao == 3, "rollback inclui estoque, itens, movimento e versão");
    await With(r => r.ReceberAsync(a, id, session));
    Check(await Movs(id) == 1 && await Stock(branch, insumos[0]) == 7 && await Stock(branch, insumos[1]) == 12, "recebimentos menores e maiores geram uma entrada por sessão");
    Check((await Order(id)).OrdemCompraStatusId == 2, "recebimento mantém A Receber");
    Check(await sql.ExecuteScalarAsync<int>("select count(*) from movimentosestoqueitens i join movimentosestoque m on m.id=i.movimentosestoqueid where m.tenantid=@tenant and m.idoc=@id and i.ordemcompraitemid is not null", new { tenant, id }) == 2, "movimento vinculado aos itens de origem");
    var states = (await sql.QueryAsync<int>("select estoquestatusid from estoquesfiliais where tenantid=@tenant order by insumoid", new { tenant })).ToArray();
    Check(states.SequenceEqual(new[] { 2, 1 }), "entrada reutiliza indicadores Atenção e Ideal");
    await With(r => r.ReceberAsync(a, id, session)); Check(await Movs(id) == 1 && await Stock(branch, insumos[0]) == 7, "repetição da sessão não duplica entrada");
    await Denied(() => With(r => r.ReceberAsync(a, id, new() { SessaoId = session.SessaoId, Versao = 3, Itens = new() { new() { Id = items[0].Id, QuantidadeRecebida = 8 } } })), "mesma sessão com conteúdo diferente rejeitada", 409);
    await Denied(() => With(r => r.ReceberAsync(a, id, new() { SessaoId = Guid.NewGuid(), Versao = 4, Itens = new() { new() { Id = items[0].Id, Cancelado = true } } })), "item parcialmente recebido não pode ser cancelado", 409);
    await Denied(() => With(r => r.EncerrarAsync(a, id, new() { Versao = 4 }, true)), "ordem com recebimento não pode ser cancelada totalmente", 409);
    var snap = await sql.ExecuteScalarAsync<string>("select snapshot::text from ordenscomprahistorico where id=@sid", new { sid = session.SessaoId });
    Check(JsonDocument.Parse(snap).RootElement.GetProperty("itens").EnumerateArray().Any(x => !x.GetProperty("conferido").GetBoolean()), "snapshot inclui itens não conferidos");
    await With(r => r.ReceberAsync(a, id, new() { SessaoId = Guid.NewGuid(), Versao = 4, Itens = new() { new() { Id = items[2].Id, Cancelado = true } } }));
    Check(await Movs(id) == 1 && (await Order(id)).OrdemCompraStatusId == 2, "cancelamento de item não gera movimento nem altera status");
    await Close(id); Check((await Order(id)).OrdemCompraStatusId == 3 && (await Order(id)).FechadoAt != null && await Movs(id) == 1, "fechamento parcial sem entrada adicional");
    await Denied(() => With(r => r.SalvarAsync(a, id, edit)), "ordem fechada bloqueia edição", 409);
    await Denied(() => With(r => r.ExcluirAsync(a, id, new() { Versao = 6 })), "ordem fechada bloqueia exclusão", 409);
    await With(r => r.GetAsync(a, id)); Check(true, "consulta de ordem encerrada preservada");
    var total = await Create(insumos[0]); await Approve(total); await Receive(total, (await Items(total))[0].Id, 11); await Close(total);
    Check((await Order(total)).OrdemCompraStatusId == 4, "quantidade superior encerra como Recebido Total");
    var empty = await Create(insumos[0]); await Approve(empty); await Close(empty); Check((await Order(empty)).OrdemCompraStatusId == 5 && await Movs(empty) == 0, "sem recebimento encerra Cancelado Total");
    var cancelled = await Create(insumos[0]); await With(r => r.EncerrarAsync(a, cancelled, new() { Versao = 1 }, true)); Check((await Order(cancelled)).OrdemCompraStatusId == 5 && (await Order(cancelled)).FechadoAt != null, "cancelamento total encerra imediatamente");
    var partial = await Create(insumos[0], insumos[1]); await Approve(partial); await Receive(partial, (await Items(partial))[0].Id, 10); await Close(partial); Check((await Order(partial)).OrdemCompraStatusId == 3, "item não conferido resulta em Recebido Parcial");
    var deleted = await Create(insumos[0]); await With(r => r.ExcluirAsync(a, deleted, new() { Versao = 1 }));
    Check((await Order(deleted)).Deleted && await sql.ExecuteScalarAsync<int>("select count(*) from ordenscomprahistorico where tenantid=@tenant and ordemcompraid=@deleted", new { tenant, deleted }) == 2, "exclusão lógica preserva snapshots");
    JsonElement Document(object value) => JsonSerializer.SerializeToElement(value, new JsonSerializerOptions(JsonSerializerDefaults.Web));
    await With(async r =>
    {
        var hidden = Document(await r.GetListaAsync(a, branch, 1, 100, null));
        Check(hidden.GetProperty("items").EnumerateArray().All(x => !x.GetProperty("deleted").GetBoolean()), "listagem padrão oculta ordens excluídas mesmo com joins sem query filter");
        Check(hidden.GetProperty("totalItems").GetInt32() == hidden.GetProperty("items").GetArrayLength(), "contagem padrão corresponde aos registros exibidos");
        var visible = Document(await r.GetListaAsync(a, branch, 1, 100, null, true));
        Check(visible.GetProperty("items").EnumerateArray().Any(x => x.GetProperty("id").GetInt32() == deleted && x.GetProperty("deleted").GetBoolean()), "filtro permite incluir ordens excluídas identificadas");
        var history = Document(await r.GetAsync(a, deleted, true));
        Check(history.GetProperty("itens").GetArrayLength() == 1 && history.GetProperty("historico").GetArrayLength() == 2, "consulta de excluída preserva itens e histórico");
    });
    await Denied(() => With(r => r.GetAsync(a, deleted)), "consulta de excluída exige opção explícita", 404);
    await Denied(() => With(r => r.GetAsync(a with { TenantId = tenant + 1 }, deleted, true)), "incluir excluídas mantém isolamento por tenant", 404);
    await Denied(() => With(r => r.GetAsync(a with { FilialId = otherBranch }, deleted, true)), "incluir excluídas mantém isolamento por filial", 404);
    await Denied(() => With(r => r.AprovarAsync(a, deleted, new() { Versao = 2 })), "ordem excluída não pode ser aprovada", 404);
    var editedDeleted = await Create(insumos[0], insumos[1]); var removedItem = Draft(insumos[0]); removedItem.Versao = 1;
    await With(r => r.SalvarAsync(a, editedDeleted, removedItem));
    await With(async r => Check(Document(await r.GetAsync(a, editedDeleted)).GetProperty("itens").GetArrayLength() == 1, "consulta ativa não ressuscita itens removidos por edição"));
    await With(r => r.ExcluirAsync(a, editedDeleted, new() { Versao = 2 }));
    await With(async r => Check(Document(await r.GetAsync(a, editedDeleted, true)).GetProperty("itens").GetArrayLength() == 1, "consulta excluída não ressuscita itens removidos antes da exclusão"));
    var concurrent = await Create(insumos[2]); await Approve(concurrent);
    var req = new OrdemCompraReceberRequest { SessaoId = Guid.NewGuid(), Versao = 2, Itens = new() { new() { Id = (await Items(concurrent))[0].Id, QuantidadeRecebida = 10 } } };
    await Task.WhenAll(With(r => r.ReceberAsync(a, concurrent, req)), With(r => r.ReceberAsync(a, concurrent, req)));
    Check(await Movs(concurrent) == 1 && await Stock(branch, insumos[2]) == 10, "sessões concorrentes idênticas geram uma entrada");
    var multiple = await Create(insumos[0], insumos[1]); await Approve(multiple); var multiItems = await Items(multiple);
    await Receive(multiple, multiItems[0].Id, 10); await Receive(multiple, multiItems[1].Id, 10);
    Check(await Movs(multiple) == 2 && (await Order(multiple)).OrdemCompraStatusId == 2, "sessões posteriores geram entradas distintas sem encerrar a ordem");
    await Close(multiple); Check((await Order(multiple)).OrdemCompraStatusId == 4 && await Movs(multiple) == 2, "fechamento total considera todas as sessões sem nova entrada");
    var less = await Create(insumos[0]); await Approve(less); await Receive(less, (await Items(less))[0].Id, 7); await Close(less);
    Check((await Order(less)).OrdemCompraStatusId == 3 && !(await Items(less))[0].Cancelado && (await Items(less))[0].QuantidadeRecebida == 7, "saldo não recebido permanece divergência sem cancelamento automático");
    var zero = await Create(insumos[0]); await Approve(zero); await Receive(zero, (await Items(zero))[0].Id, 0); await Close(zero);
    Check((await Order(zero)).OrdemCompraStatusId == 5 && await Movs(zero) == 0, "quantidade zero conferida não gera estoque e encerra cancelada");
    Check(await sql.ExecuteScalarAsync<int>("select count(*) from ordenscompra where tenantid=@tenant and ordemcomprastatusid=6", new { tenant }) == 0, "status geral 6 nunca utilizado");
    var unidadeId = await sql.ExecuteScalarAsync<int>("select unidademedidaid from insumos where tenantid=@tenant and id=@insumo", new { tenant, insumo = insumos[0] });
    var initialStock = await Stock(branch, insumos[0]); var manualId = 0;
    await WithMovement(async r => manualId = (await r.AddAsync(new MovimentosEstoqueDTO { TenantId = tenant, FilialId = branch, MovimentoTipoId = 1, CreatedBy = actor, Itens = new() { new() { InsumoId = insumos[0], FornecedorId = supplier, UnidadeId = unidadeId, Quantidade = 1, ValorUnitario = 2 } } })).data);
    await WithMovement(async r => Check((await r.AprovarMovimentoAsync(tenant, actor, manualId, 2, null)).IsOk, "aprovação manual de entrada preservada"));
    Check(await Stock(branch, insumos[0]) == initialStock + 1, "entrada manual continua atualizando saldo");
    await WithMovement(async r => Check(!(await r.AprovarMovimentoAsync(tenant, actor, manualId, 2, null)).IsOk, "entrada manual não é aprovada duas vezes"));
    var saidaId = 0;
    await WithMovement(async r => saidaId = (await r.AddAsync(new MovimentosEstoqueDTO { TenantId = tenant, FilialId = branch, MovimentoTipoId = 2, CreatedBy = actor, Itens = new() { new() { InsumoId = insumos[0], UnidadeId = unidadeId, Quantidade = 1, ValorUnitario = 2 } } })).data);
    await WithMovement(async r => Check((await r.AprovarMovimentoAsync(tenant, actor, saidaId, 2, null)).IsOk, "aprovação manual de saída preservada"));
    Check(await Stock(branch, insumos[0]) == initialStock, "saída manual continua atualizando saldo");
    Console.WriteLine($"PASSOU: {passed} verificações de integração.");
}
finally
{
    await using var cleanup = await sql.BeginTransactionAsync();
    await sql.ExecuteAsync("delete from ordenscomprahistorico where tenantid=@tenant; delete from movimentosestoqueitens where movimentosestoqueid in (select id from movimentosestoque where tenantid=@tenant); delete from movimentosestoque where tenantid=@tenant; delete from ordenscompraitem where tenantid=@tenant; delete from ordenscompra where tenantid=@tenant; delete from estoquesfiliais where tenantid=@tenant; delete from insumosfornecedores where tenantid=@tenant; delete from insumos where tenantid=@tenant; delete from usuarios where tenantid=@tenant; delete from perfis where tenantid=@tenant; delete from fornecedores where tenantid=@tenant; delete from filiais where tenantid=@tenant; delete from unidadesmedidas where tenantid=@tenant;", new { tenant }, cleanup);
    await cleanup.CommitAsync(); Console.WriteLine("Fixture isolada removida.");
}

sealed class FailingEntry(IMovimentosEstoqueRepository inner) : IMovimentosEstoqueRepository
{
    public Task<ResponseDto> Saida(MovimentosEstoque m) => inner.Saida(m);
    public async Task<ResponseDto> Entrada(MovimentosEstoque m) { await inner.Entrada(m); return new() { IsOk = false, Error = "Falha simulada após atualizar estoque em memória." }; }
    public Task<MovimentosEstoque?> GetByIdAsync(int t, int id) => inner.GetByIdAsync(t, id);
    public Task<PagedResult<MovimentosEstoqueDesc>> GetMovimentosAsync(int t, int f, int p, int s, int? statusId = null, int? codigo = null) => inner.GetMovimentosAsync(t, f, p, s, statusId, codigo);
    public Task<IEnumerable<InsumoLookupDTO>> GetInsumosLookupAsync(int t, int f) => inner.GetInsumosLookupAsync(t, f);
    public Task<IEnumerable<MovimentosTipos>> GetMovimentosTiposAsync() => inner.GetMovimentosTiposAsync();
    public Task<IEnumerable<MovimentosEstoqueItensDesc>> GetItensMovimentosAsync(int t, int id) => inner.GetItensMovimentosAsync(t, id);
    public Task<ResponseDto> AprovarMovimentoAsync(int t, int u, int id, int ap, string? m) => inner.AprovarMovimentoAsync(t, u, id, ap, m);
    public Task<ResponseDto<int>> AddAsync(MovimentosEstoqueDTO dto) => inner.AddAsync(dto);
    public Task UpdateAsync(MovimentosEstoqueDTO dto) => inner.UpdateAsync(dto);
    public Task RemoveAsync(MovimentosEstoque m) => inner.RemoveAsync(m);
}
