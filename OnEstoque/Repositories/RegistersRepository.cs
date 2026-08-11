using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OnEstoque.Data;
using OnEstoque.Interfaces;
using OnEstoque.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OnEstoque.Repositories
{
    public class RegistersRepository : IRegistersRepository
    {
        private readonly AppDbContext _ctx;
        private readonly IUsuariosRepository _userRepo;
        private readonly IPerfisRepository _perfilRepo;
        private readonly ILogger<RegistersRepository> _logger;

        public RegistersRepository(
            AppDbContext ctx,
            IUsuariosRepository userRepo,
            IPerfisRepository perfilRepo,
            ILogger<RegistersRepository> logger)
            {
                _ctx = ctx;
                _userRepo = userRepo;
                _perfilRepo = perfilRepo;
                _logger = logger;
            }

        public async Task AddAsync(Registers register)
        {
            if (register == null)
                throw new ArgumentNullException(nameof(register));

            await using var transaction = await _ctx.Database.BeginTransactionAsync();
            try
            {
                register.TenantId = 0;
                register.CreatedAt = DateTime.Now;
                register.AcceptedAt = DateTime.Now;

                await _ctx.Registers.AddAsync(register);
                await _ctx.SaveChangesAsync();

                await SeedTenantData(register);

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync(); // rollback sempre aqui
                throw; // deixa o middleware cuidar da resposta
            }
        }


        private async Task SeedTenantData(Registers tenant)
        {
            
            try
            {
                var filial = await SeedFilial(tenant);
                var perfis = await SeedPerfis(tenant);
                var usuarioMaster = await SeedUsuarioMaster(tenant, filial, perfis);
                await SeedPermissoes(tenant, perfis);
                await SeedStatus(tenant);
                await SeedUnidadesMedidas(tenant);
                await SeedMovimentosTipos(tenant);

                await _ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao gerar dados iniciais (seed) para o tenant {TenantId}.", tenant.TenantId);
                throw;
            }
        }


        private async Task<Filiais> SeedFilial(Registers tenant)
        {
            var filial = new Filiais
            {
                TenantId = tenant.TenantId,
                NomeFantasia = tenant.NomeFantasia,
                RazaoSocial = tenant.RazaoSocial,
                Cnpj = tenant.Cnpj,
                Cep = tenant.Cep,
                Rua = tenant.Rua,
                Numero = tenant.Numero,
                Bairro = tenant.Bairro,
                Cidade = tenant.Cidade,
                Estado = tenant.Estado,
                Complemento = tenant.Complemento,
                Matriz = true,
                IsActive = true,
                CreatedAt = tenant.CreatedAt,
                CreatedBy = tenant.TenantId
            };
            _ctx.Filiais.Add(filial);
            await _ctx.SaveChangesAsync();
            return filial;
        }

        private async Task<List<Perfis>> SeedPerfis(Registers tenant)
        {
            var perfis = new List<Perfis>
            {
                new Perfis { TenantId = tenant.TenantId, NomePerfil = "Master", IsActive = true, CreatedAt = tenant.CreatedAt, CreatedBy = tenant.TenantId },
                new Perfis { TenantId = tenant.TenantId, NomePerfil = "Administrador", IsActive = true, CreatedAt = tenant.CreatedAt, CreatedBy = tenant.TenantId },
                new Perfis { TenantId = tenant.TenantId, NomePerfil = "Gerente", IsActive = true, CreatedAt = tenant.CreatedAt, CreatedBy = tenant.TenantId },
                new Perfis { TenantId = tenant.TenantId, NomePerfil = "Coordenador", IsActive = true, CreatedAt = tenant.CreatedAt, CreatedBy = tenant.TenantId },
                new Perfis { TenantId = tenant.TenantId, NomePerfil = "Usuário", IsActive = true, CreatedAt = tenant.CreatedAt, CreatedBy = tenant.TenantId }
            };
            _ctx.Perfis.AddRange(perfis);
            await _ctx.SaveChangesAsync();
            return perfis;
        }

        private async Task<Usuarios> SeedUsuarioMaster(Registers tenant, Filiais filial, List<Perfis> perfis)
        {
            var usuarioMaster = new Usuarios
            {
                TenantId = tenant.TenantId,
                Login = tenant.Login,
                Nome = tenant.NomeFantasia,
                Senha = tenant.Senha,
                PerfilId = perfis.First(p => p.NomePerfil == "Master").Id,
                FilialId = filial.Id,
                IsActive = true,
                CreatedAt = tenant.CreatedAt,
                CreatedBy = tenant.TenantId
            };
            _ctx.Usuarios.Add(usuarioMaster);
            await _ctx.SaveChangesAsync();
            return usuarioMaster;
        }

        private async Task SeedPermissoes(Registers tenant, List<Perfis> perfis)
        {
            var telas = await _ctx.Telas.AsNoTracking().ToListAsync();
            var permissoes = new List<Permissoes>();

            foreach (var perfil in perfis)
            {
                foreach (var tela in telas)
                {
                    permissoes.Add(new Permissoes
                    {
                        TenantId = tenant.TenantId,
                        IdPerfil = perfil.Id,
                        TelaId = tela.Id,
                        CodTela = tela.CodTela,
                        Ler = true,
                        Salvar = perfil.NomePerfil == "Master" || perfil.NomePerfil == "Administrador",
                        Editar = perfil.NomePerfil == "Master" || perfil.NomePerfil == "Administrador",
                        Excluir = perfil.NomePerfil == "Master" || perfil.NomePerfil == "Administrador",
                        IsActive = true,
                        CreatedAt = tenant.CreatedAt,
                        CreatedBy = tenant.TenantId
                    });
                }
            }

            _ctx.Permissoes.AddRange(permissoes);
        }

        private async Task SeedStatus(Registers tenant)
        {
            _ctx.OrdensExpedienteStatus.AddRange(new[]
            {
                new OrdensExpedienteStatus { TenantId = tenant.TenantId, Status = "EmAbertura", IsActive = true, CreatedAt = tenant.CreatedAt, CreatedBy = tenant.TenantId },
                new OrdensExpedienteStatus { TenantId = tenant.TenantId, Status = "Aberto", IsActive = true, CreatedAt = tenant.CreatedAt, CreatedBy = tenant.TenantId },
                new OrdensExpedienteStatus { TenantId = tenant.TenantId, Status = "Fechado", IsActive = true, CreatedAt = tenant.CreatedAt, CreatedBy = tenant.TenantId }
            });

            _ctx.OrdensCompraStatus.AddRange(new[]
            {
                new OrdensCompraStatus { TenantId = tenant.TenantId, Status = "AReceber", IsActive = true, CreatedAt = tenant.CreatedAt, CreatedBy = tenant.TenantId },
                new OrdensCompraStatus { TenantId = tenant.TenantId, Status = "RecebidoParcial", IsActive = true, CreatedAt = tenant.CreatedAt, CreatedBy = tenant.TenantId },
                new OrdensCompraStatus { TenantId = tenant.TenantId, Status = "RecebidoTotal", IsActive = true, CreatedAt = tenant.CreatedAt, CreatedBy = tenant.TenantId },
                new OrdensCompraStatus { TenantId = tenant.TenantId, Status = "CanceladoTotal", IsActive = true, CreatedAt = tenant.CreatedAt, CreatedBy = tenant.TenantId },
                new OrdensCompraStatus { TenantId = tenant.TenantId, Status = "CanceladoParcial", IsActive = true, CreatedAt = tenant.CreatedAt, CreatedBy = tenant.TenantId }
            });
            await _ctx.SaveChangesAsync();
        }

        private async Task SeedUnidadesMedidas(Registers tenant)
        {
            _ctx.UnidadesMedidas.AddRange(new[]
            {
                new UnidadesMedidas { TenantId = tenant.TenantId, UnMedida = "KG", Descricao = "Quilograma", FatorBase = 1, IsActive = true, CreatedAt = tenant.CreatedAt, CreatedBy = tenant.TenantId },
                new UnidadesMedidas { TenantId = tenant.TenantId, UnMedida = "G", Descricao = "Grama", FatorBase = 1000, IsActive = true, CreatedAt = tenant.CreatedAt, CreatedBy = tenant.TenantId },
                new UnidadesMedidas { TenantId = tenant.TenantId, UnMedida = "L", Descricao = "Litro", FatorBase = 1, IsActive = true, CreatedAt = tenant.CreatedAt, CreatedBy = tenant.TenantId },
                new UnidadesMedidas { TenantId = tenant.TenantId, UnMedida = "ML", Descricao = "Mililitro", FatorBase = 1000, IsActive = true, CreatedAt = tenant.CreatedAt, CreatedBy = tenant.TenantId },
                new UnidadesMedidas { TenantId = tenant.TenantId, UnMedida = "UN", Descricao = "Unidade", FatorBase = 1, IsActive = true, CreatedAt = tenant.CreatedAt, CreatedBy = tenant.TenantId }
            });
            await _ctx.SaveChangesAsync();
        }

        private async Task SeedMovimentosTipos(Registers tenant)
        {
            _ctx.MovimentosTipos.AddRange(new[]
            {
                new MovimentosTipos { TenantId = tenant.TenantId, Movimento = "Entrada", IsActive = true, CreatedAt = tenant.CreatedAt, CreatedBy = tenant.TenantId },
                new MovimentosTipos { TenantId = tenant.TenantId, Movimento = "Saida", IsActive = true, CreatedAt = tenant.CreatedAt, CreatedBy = tenant.TenantId },
                new MovimentosTipos { TenantId = tenant.TenantId, Movimento = "Ajuste", IsActive = true, CreatedAt = tenant.CreatedAt, CreatedBy = tenant.TenantId },
                new MovimentosTipos { TenantId = tenant.TenantId, Movimento = "Devolucao", IsActive = true, CreatedAt = tenant.CreatedAt, CreatedBy = tenant.TenantId }
            });
            await _ctx.SaveChangesAsync();
        }



        public async Task<IEnumerable<Registers>> GetAllAsync()
        {

            return await _ctx.Registers
                .AsNoTracking()
                .ToListAsync();
            
        }

        public async Task<Registers?> GetByIdAsync(int id)
        {
             return await _ctx.Registers.FindAsync(id);
        }

        public async Task<Filiais?> GetByCnpjAsync(string cnpj)
        {
            return await _ctx.Filiais.AsNoTracking().FirstOrDefaultAsync(f => f.Cnpj == cnpj);
        }

        public async Task UpdateAsync(Registers register)
        {
            if (register == null)
                throw new ArgumentNullException(nameof(register));

            try
            {
                var existing = await _ctx.Registers.FindAsync(register.TenantId);
                if (existing == null)
                {
                    _logger.LogWarning("Tentativa de atualizar registro inexistente {TenantId}.", register.TenantId);
                    return;
                }
                if (!string.IsNullOrWhiteSpace(register.Senha))
                {
                    register.Senha = BCrypt.Net.BCrypt.HashPassword(register.Senha.Trim());
                }
                // Regra: update somente do campo IsAccepted
                existing.IsAccepted = register.IsAccepted;

                _ctx.Registers.Update(existing);
                await _ctx.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                _logger.LogError(ex, "Erro ao atualizar registro {TenantId}: {Message}",
                    register.TenantId, ex.InnerException?.Message ?? ex.Message);
                throw new InvalidOperationException("Não foi possível atualizar o registro.", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro inesperado ao atualizar registro {TenantId}.", register.TenantId);
                throw;
            }
        }

        public async Task RemoveAsync(Registers registers)
        {
            _ctx.Registers.Update(registers);
            await _ctx.SaveChangesAsync();
        }
    }
}