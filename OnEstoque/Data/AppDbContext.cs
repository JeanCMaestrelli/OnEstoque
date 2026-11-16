using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using OnEstoque.Models;

namespace OnEstoque.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // DbSets
        public DbSet<Registers> Registers { get; set; } = null!;
        public DbSet<Filiais> Filiais { get; set; } = null!;
        public DbSet<Usuarios> Usuarios { get; set; } = null!;
        public DbSet<Perfis> Perfis { get; set; } = null!;
        public DbSet<Telas> Telas { get; set; } = null!;
        public DbSet<Permissoes> Permissoes { get; set; } = null!;
        public DbSet<UnidadesMedidas> UnidadesMedidas { get; set; } = null!;
        public DbSet<OrdensExpedienteStatus> OrdensExpedienteStatus { get; set; } = null!;
        public DbSet<OrdensCompraStatus> OrdensCompraStatus { get; set; } = null!;
        public DbSet<MovimentosTipos> MovimentosTipos { get; set; } = null!;
        public DbSet<Insumos> Insumos { get; set; } = null!;
        public DbSet<Fornecedores> Fornecedores { get; set; } = null!;
        public DbSet<InsumosFornecedores> InsumosFornecedores { get; set; } = null!;
        public DbSet<EstoquesFiliais> EstoquesFiliais { get; set; } = null!;
        public DbSet<EstoqueStatus> EstoqueStatus { get; set; } = null!;
        public DbSet<MovimentosEstoque> MovimentosEstoque { get; set; } = null!;
        public DbSet<MovimentosEstoqueItens> MovimentosEstoqueItens { get; set; } = null!;

        public DbSet<OrdensCompra> OrdensCompra { get; set; } = null!;
        public DbSet<OrdensCompraItem> OrdensCompraItem { get; set; } = null!;
        public DbSet<OrdensCompraHistorico> OrdensCompraHistorico { get; set; } = null!;

        public DbSet<OrdensExpediente> OrdensExpediente { get; set; } = null!;
        public DbSet<OrdensExpedienteItem> OrdensExpedienteItem { get; set; } = null!;
        public DbSet<OrdensExpedienteSecao> OrdensExpedienteSecao { get; set; } = null!;
        public DbSet<OrdensExpedienteEvento> OrdensExpedienteEvento { get; set; } = null!;
        public DbSet<Secoes> Secoes { get; set; } = null!;
        public DbSet<SecoesSaldos> SecoesSaldos { get; set; } = null!;
        public DbSet<SecoesHistorico> SecoesHistorico { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Registers
            modelBuilder.Entity<Registers>(b =>
            {
                b.HasKey(x => x.TenantId);
                b.Property(x => x.Email).HasMaxLength(255);
                b.Property(x => x.Login).HasMaxLength(100);
                b.Property(x => x.Cnpj).HasMaxLength(20);
                b.Property(x => x.Celular).HasMaxLength(20);
                b.Property(x => x.AcceptedAt).HasColumnType("timestamp without time zone");
                b.Property(x => x.CreatedAt).HasColumnType("timestamp without time zone");
                b.Property(x => x.UpdatedAt).HasColumnType("timestamp without time zone");
                b.Property(x => x.DeletedAt).HasColumnType("timestamp without time zone");

                b.HasIndex(x => new { x.TenantId, x.Cnpj }).IsUnique();
                b.HasIndex(x => new { x.TenantId, x.Email }).IsUnique();
                b.HasIndex(x => new { x.TenantId, x.Login }).IsUnique();
                b.HasIndex(x => new { x.TenantId, x.IsAccepted }); // útil para filtrar aceitos
            });

            // Filiais
            modelBuilder.Entity<Filiais>(b =>
            {
                b.HasKey(x => x.Id);
                b.Property(x => x.CreatedAt).HasColumnType("timestamp without time zone");
                b.Property(x => x.UpdatedAt).HasColumnType("timestamp without time zone");
                b.Property(x => x.DeletedAt).HasColumnType("timestamp without time zone");

                b.HasIndex(x => new { x.TenantId, x.Matriz })
                    .IsUnique()
                    .HasFilter("matriz = true");

                b.HasIndex(x => new { x.TenantId, x.Cnpj }).IsUnique();
            });

            // Perfis
            modelBuilder.Entity<Perfis>(b =>
            {
                b.HasKey(x => x.Id);
                b.Property(x => x.CreatedAt).HasColumnType("timestamp without time zone");
                b.Property(x => x.UpdatedAt).HasColumnType("timestamp without time zone");
                b.Property(x => x.DeletedAt).HasColumnType("timestamp without time zone");

                b.HasIndex(x => new { x.TenantId, x.NomePerfil }).IsUnique();
                b.HasIndex(x => new { x.TenantId, x.Id });
            });

            // Telas
            var telas = new List<Telas>
            {
                new Telas { Id = 1, CodTela = "HOME", NomeTela = "Home" },
                new Telas { Id = 17, CodTela = "CAD_SECOES", NomeTela = "Cadastro de Seções" },
                new Telas { Id = 2, CodTela = "CAD_EMPRESA", NomeTela = "Cadastro de Empresa" },
                new Telas { Id = 3, CodTela = "CAD_FILIAL", NomeTela = "Cadastro de Filial" },
                new Telas { Id = 4, CodTela = "CAD_FORNECEDOR", NomeTela = "Cadastro de Fornecedor" },
                new Telas { Id = 5, CodTela = "CAD_INSUMOS", NomeTela = "Cadastro de Insumos" },
                new Telas { Id = 6, CodTela = "CAD_OC", NomeTela = "Cadastro de O.C" },
                new Telas { Id = 7, CodTela = "CAD_OE", NomeTela = "Cadastro de O.E" },
                new Telas { Id = 8, CodTela = "CAD_PERMISSOES", NomeTela = "Cadastro de Permissões" },
                new Telas { Id = 9, CodTela = "CAD_USUARIOS", NomeTela = "Cadastro de Usuários" },
                new Telas { Id = 10, CodTela = "CAD_UNIDADE_MEDIDA", NomeTela = "Cadastro de Unidade de Medida" },
                new Telas { Id = 11, CodTela = "CAD_STATUS_OC", NomeTela = "Cadastro de Status O.C" },
                new Telas { Id = 12, CodTela = "CAD_STATUS_OE", NomeTela = "Cadastro de Status O.E" },
                new Telas { Id = 13, CodTela = "CAD_TIPO_MOVIMENTO", NomeTela = "Cadastro de Tipo de Movimento" },
                new Telas { Id = 14, CodTela = "CAD_INSUMOS_FORNECEDOR", NomeTela = "Cadastro de Insumos do Fornecedor" },
                new Telas { Id = 15, CodTela = "CAD_ESTOQUE", NomeTela = "Cadastro de Estoque" },
                new Telas { Id = 16, CodTela = "CAD_MOVIMENTOS_ESTOQUE", NomeTela = "Cadastro de Movimentos de Estoque" }
            };
            modelBuilder.Entity<Telas>(b =>
            {
                b.HasKey(x => x.Id);
                b.HasIndex(x => x.CodTela).IsUnique();
                b.HasData(telas);
            });

            // Permissoes com FK para Perfis e Telas
            modelBuilder.Entity<Permissoes>(b =>
            {
                b.HasKey(x => x.Id);
                b.HasOne<Perfis>()
                    .WithMany()
                    .HasForeignKey(x => x.IdPerfil)
                    .OnDelete(DeleteBehavior.Restrict);

                b.HasOne<Telas>()
                    .WithMany()
                    .HasForeignKey(p => p.TelaId)
                    .OnDelete(DeleteBehavior.Restrict);

                b.Property(x => x.CreatedAt).HasColumnType("timestamp without time zone");
                b.Property(x => x.UpdatedAt).HasColumnType("timestamp without time zone");
                b.Property(x => x.DeletedAt).HasColumnType("timestamp without time zone");

                b.HasIndex(x => new { x.TenantId, x.IdPerfil, x.TelaId, x.CodTela }).IsUnique();
            });

            // Usuarios com FK para Filiais e Perfis
            modelBuilder.Entity<Usuarios>(b =>
            {
                b.HasKey(x => x.Id);
                b.HasOne<Filiais>()
                    .WithMany()
                    .HasForeignKey(x => x.FilialId)
                    .OnDelete(DeleteBehavior.Restrict);

                b.HasOne<Perfis>()
                    .WithMany()
                    .HasForeignKey(p => p.PerfilId)
                    .OnDelete(DeleteBehavior.Restrict);

                b.Property(x => x.CreatedAt).HasColumnType("timestamp without time zone");
                b.Property(x => x.UpdatedAt).HasColumnType("timestamp without time zone");
                b.Property(x => x.DeletedAt).HasColumnType("timestamp without time zone");

                b.HasIndex(x => new { x.TenantId, x.Login }).IsUnique();
                b.HasIndex(x => new { x.TenantId, x.PerfilId, x.FilialId, x.Login }).IsUnique();
            });

            // UnidadesMedidas
            modelBuilder.Entity<UnidadesMedidas>(b =>
            {
                b.HasKey(x => x.Id);
                b.Property(x => x.CreatedAt).HasColumnType("timestamp without time zone");
                b.Property(x => x.UpdatedAt).HasColumnType("timestamp without time zone");
                b.Property(x => x.DeletedAt).HasColumnType("timestamp without time zone");

                b.HasIndex(x => new { x.TenantId, x.UnMedida, x.Descricao }).IsUnique();
                b.HasIndex(x => new { x.TenantId, x.UnMedida }).IsUnique();
            });

            // Insumos com FK para UnidadesMedidas
            modelBuilder.Entity<Insumos>(b =>
            {
                b.HasKey(x => x.Id);
                b.HasOne<UnidadesMedidas>()
                    .WithMany()
                    .HasForeignKey(p => p.UnidadeMedidaId)
                    .OnDelete(DeleteBehavior.Restrict);

                b.Property(x => x.CreatedAt).HasColumnType("timestamp without time zone");
                b.Property(x => x.UpdatedAt).HasColumnType("timestamp without time zone");
                b.Property(x => x.DeletedAt).HasColumnType("timestamp without time zone");

                b.HasIndex(x => new { x.TenantId, x.Nome }).IsUnique();
                b.HasIndex(x => new { x.TenantId, x.Id, x.UnidadeMedidaId });
            });

            // Fornecedores
            modelBuilder.Entity<Fornecedores>(b =>
            {
                b.HasKey(x => x.Id);

                b.Property(x => x.CreatedAt).HasColumnType("timestamp without time zone");
                b.Property(x => x.UpdatedAt).HasColumnType("timestamp without time zone");
                b.Property(x => x.DeletedAt).HasColumnType("timestamp without time zone");

                b.HasIndex(x => new { x.TenantId, x.Cnpj }).IsUnique();
                b.HasIndex(x => new { x.TenantId, x.Codigo }).IsUnique();
                b.HasIndex(x => new { x.TenantId, x.RazaoSocial });
                b.HasIndex(x => new { x.TenantId, x.NomeFantasia });
            });

            // InsumosFornecedores com FK para Insumos e Fornecedores
            modelBuilder.Entity<InsumosFornecedores>(b =>
            {
                b.HasKey(x => x.Id);

                b.HasOne<Insumos>()
                    .WithMany()
                    .HasForeignKey(x => x.InsumoId)
                    .OnDelete(DeleteBehavior.Restrict);

                b.HasOne<Fornecedores>()
                    .WithMany()
                    .HasForeignKey(x => x.FornecedorId)
                    .OnDelete(DeleteBehavior.Restrict);

                b.Property(x => x.Custo).HasColumnType("numeric(18,2)");
                b.Property(x => x.CreatedAt).HasColumnType("timestamp without time zone");
                b.Property(x => x.UpdatedAt).HasColumnType("timestamp without time zone");
                b.Property(x => x.DeletedAt).HasColumnType("timestamp without time zone");

                b.HasIndex(x => new { x.TenantId, x.Codigo }).IsUnique();
                b.HasIndex(x => new { x.TenantId, x.InsumoId, x.FornecedorId }).IsUnique();
            });

            modelBuilder.Entity<EstoquesFiliais>(b =>
            {
                b.HasKey(x => x.Id);

                b.HasOne<Filiais>()
                    .WithMany()
                    .HasForeignKey(x => x.FilialId)
                    .OnDelete(DeleteBehavior.Restrict);

                b.HasOne<Insumos>()
                    .WithMany()
                    .HasForeignKey(x => x.InsumoId)
                    .OnDelete(DeleteBehavior.Restrict);

                b.HasOne<EstoqueStatus>()
                    .WithMany()
                    .HasForeignKey(x => x.EstoqueStatusId)
                    .OnDelete(DeleteBehavior.Restrict);

                b.Property(x => x.QuantidadeAtual).HasColumnType("numeric(18,2)");
                b.Property(x => x.CustoMedio).HasColumnType("numeric(18,2)");
                b.Property(x => x.CustoTotal).HasColumnType("numeric(18,2)");
                b.Property(x => x.EstoqueMinimo).HasColumnType("numeric(18,2)");
                b.Property(x => x.EstoqueIdeal).HasColumnType("numeric(18,2)");

                b.Property(x => x.CreatedAt).HasColumnType("timestamp without time zone");
                b.Property(x => x.UpdatedAt).HasColumnType("timestamp without time zone");
                b.Property(x => x.DeletedAt).HasColumnType("timestamp without time zone");

                b.HasIndex(x => new { x.TenantId, x.Codigo }).IsUnique();
                b.HasIndex(x => new { x.TenantId, x.FilialId, x.InsumoId }).IsUnique();
            });

            modelBuilder.Entity<MovimentosEstoque>(b =>
            {
                b.HasKey(x => x.Id);

                b.HasOne<Filiais>()
                    .WithMany()
                    .HasForeignKey(x => x.FilialId)
                    .OnDelete(DeleteBehavior.Restrict);

                b.HasOne<Filiais>()
                    .WithMany()
                    .HasForeignKey(x => x.FilialTransfId)
                    .OnDelete(DeleteBehavior.Restrict);

                b.HasOne<MovimentosTipos>()
                    .WithMany()
                    .HasForeignKey(x => x.MovimentoTipoId)
                    .OnDelete(DeleteBehavior.Restrict);

                b.HasOne<AprovacaoStatus>()
                    .WithMany()
                    .HasForeignKey(x => x.AprovStatusId)
                    .OnDelete(DeleteBehavior.Restrict);

                b.HasOne<Usuarios>()
                    .WithMany()
                    .HasForeignKey(x => x.UsuarioAprovadorId)
                    .OnDelete(DeleteBehavior.Restrict);


                b.Property(x => x.CreatedAt).HasColumnType("timestamp without time zone");
                b.Property(x => x.UpdatedAt).HasColumnType("timestamp without time zone");
                b.Property(x => x.DeletedAt).HasColumnType("timestamp without time zone");
                b.Property(x => x.Deleted).HasDefaultValue(false);

                b.HasIndex(x => new { x.TenantId, x.Codigo }).IsUnique();
                b.HasIndex(x => new { x.TenantId, x.FilialId });
                b.HasIndex(x => new { x.TenantId, x.FilialId, x.UsuarioAprovadorId });
                b.HasIndex(x => new { x.TenantId, x.FilialId, x.AprovStatusId });
                b.HasIndex(x => new { x.TenantId, x.FilialId, x.MovimentoTipoId });
                b.HasIndex(x => new { x.TenantId, x.FilialId, x.CreatedAt });
                b.HasIndex(x => new { x.TenantId, x.FilialId, x.AprovStatusId });
                b.HasIndex(x => new { x.TenantId, x.FilialId, x.MovimentoTipoId });
                b.HasIndex(x => new { x.TenantId, x.FilialId, x.CreatedAt });
                b.HasIndex(x => new { x.TenantId, x.FilialId, x.FilialTransfId });

            });

            modelBuilder.Entity<MovimentosEstoqueItens>(b =>
            {
                b.HasKey(x => x.Id);

                b.HasOne<MovimentosEstoque>()
                    .WithMany()
                    .HasForeignKey(x => x.MovimentosEstoqueId)
                    .OnDelete(DeleteBehavior.Restrict);

                b.HasOne<Insumos>()
                    .WithMany()
                    .HasForeignKey(x => x.InsumoId)
                    .OnDelete(DeleteBehavior.Restrict);

                b.Property(x => x.CreatedAt).HasColumnType("timestamp without time zone");
                b.Property(x => x.UpdatedAt).HasColumnType("timestamp without time zone");
                b.Property(x => x.DeletedAt).HasColumnType("timestamp without time zone");

                b.HasIndex(x => new { x.MovimentosEstoqueId });


            });



            //############# STATUS TABLES #############

            // MovimentosTipos 
            var movtip = new List<MovimentosTipos>
            {
                new MovimentosTipos { Id = 1, Movimento = "Entrada"},
                new MovimentosTipos { Id = 2, Movimento = "Saida" },
                new MovimentosTipos { Id = 3, Movimento = "Retorno OE" },
                new MovimentosTipos { Id = 4, Movimento = "Ajuste" },
                new MovimentosTipos { Id = 5, Movimento = "Transferência" },
                new MovimentosTipos { Id = 6, Movimento = "Entrada OC" },
                new MovimentosTipos { Id = 7, Movimento = "Ent. Parcial OC" },
                new MovimentosTipos { Id = 8, Movimento = "Saída OE" },
                new MovimentosTipos { Id = 9, Movimento = "Entrada Transf." },
                new MovimentosTipos { Id = 10, Movimento = "Retorno Transf." }
            };
            modelBuilder.Entity<MovimentosTipos>(b =>
            {
                b.HasKey(x => x.Id);
                b.HasIndex(x => new { x.Id, x.Movimento }).IsUnique();
                b.HasData(movtip);
            });

            // OrdensExpedienteStatus
            var oes = new List<OrdensExpedienteStatus>
            {
                new OrdensExpedienteStatus { Id = 1, Status = "Pendente" },
                new OrdensExpedienteStatus { Id = 2, Status = "Aberto" },
                new OrdensExpedienteStatus { Id = 3, Status = "Fechado" },
                new OrdensExpedienteStatus { Id = 4, Status = "Cancelado" }
            };
            modelBuilder.Entity<OrdensExpedienteStatus>(b =>
            {
                b.HasKey(x => x.Id);
                b.HasIndex(x => new { x.Id, x.Status }).IsUnique();
                b.HasData(oes);
            });

            // OrdensCompraStatus
            var ocs = new List<OrdensCompraStatus>
            {
                new OrdensCompraStatus { Id = 1, Status = "Pendente"},
                new OrdensCompraStatus { Id = 2, Status = "AReceber"},
                new OrdensCompraStatus { Id = 3, Status = "RecebidoParcial"},
                new OrdensCompraStatus { Id = 4, Status = "RecebidoTotal"},
                new OrdensCompraStatus { Id = 5, Status = "CanceladoTotal"},
                new OrdensCompraStatus { Id = 6, Status = "CanceladoParcial"}
            };
            modelBuilder.Entity<OrdensCompraStatus>(b =>
            {
                b.HasKey(x => x.Id);
                b.HasIndex(x => new { x.Id, x.Status }).IsUnique();
                b.HasData(ocs);
            });

            // EstoqueStatus
            var stt = new List<EstoqueStatus>
            {
                new EstoqueStatus { Id = 1, Status = "Ideal" },
                new EstoqueStatus { Id = 2, Status = "Atenção"},
                new EstoqueStatus { Id = 3, Status = "Crítico"}
            };
            modelBuilder.Entity<EstoqueStatus>(b =>
            {
                b.HasKey(x => x.Id);
                b.HasIndex(x => new { x.Id, x.Status }).IsUnique();
                b.HasData(stt);
            });

            // AprovacaoStatus
            var aprov = new List<AprovacaoStatus>
            {
                new AprovacaoStatus { Id = 1, Status = "Pendente" },
                new AprovacaoStatus { Id = 2, Status = "Aprovado"},
                new AprovacaoStatus { Id = 3, Status = "Rejeitado"},
                new AprovacaoStatus { Id = 4, Status = "Aguardando"},
                new AprovacaoStatus { Id = 5, Status = "Cancelado"}
                // 1 = Pendente, 2 = Aprovado, 3 = Rejeitado, 4 = Aguardando, 5 = Cancelado 
            };
            modelBuilder.Entity<AprovacaoStatus>(b =>
            {
                b.HasKey(x => x.Id);
                b.HasIndex(x => new { x.Id, x.Status }).IsUnique();
                b.HasData(aprov);
            });

            //###############################



            OrdensCompraMapping.Configure(modelBuilder);
            OrdensExpedienteMapping.Configure(modelBuilder);
            ApplySoftDeleteQueryFilters(modelBuilder);
            ApplyTenantStatusCompositeIndexes(modelBuilder);
            ApplyLowerCaseConvention(modelBuilder);
            ApplyUniqueIndexesWithSoftDelete(modelBuilder);
            // A convenção geral não pode substituir a unicidade da OE aberta.
            modelBuilder.Entity<OrdensExpediente>().HasIndex(x => new { x.TenantId, x.FilialId })
                .HasFilter("deleted = false AND ordemexpedientestatusid IN (1, 2)");
        }

        private static void ApplySoftDeleteQueryFilters(ModelBuilder modelBuilder)
        {
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                var deletedProperty = entityType.FindProperty("Deleted");
                if (deletedProperty is null || deletedProperty.ClrType != typeof(bool))
                {
                    continue;
                }

                var parameter = Expression.Parameter(entityType.ClrType, "e");
                var deletedExpression = Expression.Call(
                    typeof(EF),
                    nameof(EF.Property),
                    new[] { typeof(bool) },
                    parameter,
                    Expression.Constant("Deleted"));

                var compareExpression = Expression.Equal(deletedExpression, Expression.Constant(false));
                var lambda = Expression.Lambda(compareExpression, parameter);

                modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
            }
        }

        private static void ApplyTenantStatusCompositeIndexes(ModelBuilder modelBuilder)
        {
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                var hasTenantId = entityType.FindProperty("TenantId") is not null;
                var hasIsActive = entityType.FindProperty("IsActive") is not null;
                var hasDeleted = entityType.FindProperty("Deleted") is not null;

                if (hasTenantId && hasIsActive && hasDeleted)
                {
                    modelBuilder.Entity(entityType.ClrType).HasIndex("TenantId", "IsActive", "Deleted");
                }
            }
        }

        private static void ApplyLowerCaseConvention(ModelBuilder modelBuilder)
        {
            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                entity.SetTableName((entity.GetTableName() ?? string.Empty).ToLower());

                foreach (var property in entity.GetProperties())
                {
                    var columnName = property.GetColumnName(
                        StoreObjectIdentifier.Table(entity.GetTableName() ?? string.Empty, null));

                    property.SetColumnName((columnName ?? string.Empty).ToLower());
                }

                foreach (var key in entity.GetKeys())
                {
                    key.SetName((key.GetName() ?? string.Empty).ToLower());
                }

                foreach (var index in entity.GetIndexes())
                {
                    index.SetDatabaseName((index.GetDatabaseName() ?? string.Empty).ToLower());
                }
            }
        }

        private static void ApplyUniqueIndexesWithSoftDelete(ModelBuilder modelBuilder)
        {
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                var deletedProperty = entityType.FindProperty("Deleted");
                if (deletedProperty is null || deletedProperty.ClrType != typeof(bool))
                    continue;

                foreach (var index in entityType.GetIndexes())
                {
                    if (index.IsUnique)
                    {
                        index.SetFilter("deleted = false");
                    }
                }
            }
        }
    }
}
