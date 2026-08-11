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
            });

            // Telas
            var telas = new List<Telas>
            {
                new Telas { Id = 1, CodTela = "HOME", NomeTela = "Home" },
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
                new Telas { Id = 15, CodTela = "CAD_ESTOQUE", NomeTela = "Cadastro de Estoque" }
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
            });

            // OrdensExpedienteStatus
            modelBuilder.Entity<OrdensExpedienteStatus>(b =>
            {
                b.HasKey(x => x.Id);
                b.Property(x => x.CreatedAt).HasColumnType("timestamp without time zone");
                b.Property(x => x.UpdatedAt).HasColumnType("timestamp without time zone");
                b.Property(x => x.DeletedAt).HasColumnType("timestamp without time zone");

                b.HasIndex(x => new { x.TenantId, x.Status }).IsUnique();
            });

            // OrdensCompraStatus
            modelBuilder.Entity<OrdensCompraStatus>(b =>
            {
                b.HasKey(x => x.Id);
                b.Property(x => x.CreatedAt).HasColumnType("timestamp without time zone");
                b.Property(x => x.UpdatedAt).HasColumnType("timestamp without time zone");
                b.Property(x => x.DeletedAt).HasColumnType("timestamp without time zone");

                b.HasIndex(x => new { x.TenantId, x.Status }).IsUnique();
            });

            // MovimentosTipos
            modelBuilder.Entity<MovimentosTipos>(b =>
            {
                b.HasKey(x => x.Id);
                b.Property(x => x.CreatedAt).HasColumnType("timestamp without time zone");
                b.Property(x => x.UpdatedAt).HasColumnType("timestamp without time zone");
                b.Property(x => x.DeletedAt).HasColumnType("timestamp without time zone");

                b.HasIndex(x => new { x.TenantId, x.Movimento }).IsUnique();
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
                b.HasIndex(x => new { x.TenantId, x.Codigo });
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

            ApplySoftDeleteQueryFilters(modelBuilder);
            ApplyTenantStatusCompositeIndexes(modelBuilder);
            ApplyLowerCaseConvention(modelBuilder);
            ApplyUniqueIndexesWithSoftDelete(modelBuilder);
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
