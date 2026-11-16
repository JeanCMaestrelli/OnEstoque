using Microsoft.EntityFrameworkCore;
using OnEstoque.Models;
namespace OnEstoque.Data;

internal static class OrdensExpedienteMapping
{
    public static void Configure(ModelBuilder m)
    {
        m.Entity<Secoes>(b => {
            b.HasKey(x => x.Id); b.HasAlternateKey(x => new { x.TenantId, x.Id });
            b.Property(x => x.Codigo).ValueGeneratedOnAdd();
            b.Property(x => x.Descricao).HasMaxLength(120);
            b.HasIndex(x => new { x.TenantId, x.Codigo }).IsUnique();
            b.HasIndex(x => new { x.TenantId, x.FilialId, x.Descricao }).IsUnique();
            b.HasOne<Filiais>().WithMany().HasForeignKey(x => x.FilialId).OnDelete(DeleteBehavior.Restrict);
        });
        m.Entity<SecoesSaldos>(b => {
            b.HasKey(x => x.Id);
            b.HasIndex(x => new { x.TenantId, x.FilialId, x.SecaoId, x.InsumoId }).IsUnique();
            b.HasOne<Secoes>().WithMany().HasForeignKey(x => new { x.TenantId, x.SecaoId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
            b.HasOne<Insumos>().WithMany().HasForeignKey(x => x.InsumoId).OnDelete(DeleteBehavior.Restrict);
            b.ToTable(t => t.HasCheckConstraint("ck_secao_saldo", "quantidade >= 0 AND customedio >= 0"));
        });
        m.Entity<OrdensExpediente>(b => {
            b.HasKey(x => x.Id); b.HasAlternateKey(x => new { x.TenantId, x.Id });
            b.Property(x => x.Codigo).ValueGeneratedOnAdd(); b.Property(x => x.Versao).IsConcurrencyToken();
            b.Property(x => x.Observacao).HasMaxLength(2000);
            b.HasIndex(x => new { x.TenantId, x.Codigo }).IsUnique();
            b.HasIndex(x => new { x.TenantId, x.FilialId }).IsUnique().HasDatabaseName("ux_oe_aberta");
            b.HasOne<Filiais>().WithMany().HasForeignKey(x => x.FilialId).OnDelete(DeleteBehavior.Restrict);
            b.HasOne<OrdensExpedienteStatus>().WithMany().HasForeignKey(x => x.OrdemExpedienteStatusId).OnDelete(DeleteBehavior.Restrict);
            b.HasMany(x => x.Itens).WithOne().HasForeignKey(x => new { x.TenantId, x.OrdemExpedienteId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        });
        m.Entity<OrdensExpedienteItem>(b => {
            b.HasKey(x => x.Id);
            b.HasIndex(x => new { x.TenantId, x.OrdemExpedienteId, x.SecaoId, x.InsumoId }).IsUnique();
            b.HasOne<Secoes>().WithMany().HasForeignKey(x => new { x.TenantId, x.SecaoId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
            b.HasOne<Insumos>().WithMany().HasForeignKey(x => x.InsumoId).OnDelete(DeleteBehavior.Restrict);
            b.Property(x => x.MotivoPerdaFinal).HasMaxLength(1000);
            b.ToTable(t => t.HasCheckConstraint("ck_oe_item", "saldoinicial >= 0 AND solicitado >= 0 AND atendido >= 0 AND falta >= 0 AND (consumo IS NULL OR consumo >= 0) AND (permanencia IS NULL OR permanencia >= 0)"));
        });
        m.Entity<OrdensExpedienteSecao>(b => {
            b.HasKey(x => x.Id); b.HasIndex(x => new { x.TenantId, x.OrdemExpedienteId, x.SecaoId }).IsUnique();
            b.HasOne<OrdensExpediente>().WithMany().HasForeignKey(x => new { x.TenantId, x.OrdemExpedienteId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
            b.HasOne<Secoes>().WithMany().HasForeignKey(x => new { x.TenantId, x.SecaoId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        });
        m.Entity<OrdensExpedienteEvento>(b => {
            b.HasKey(x => x.Id); b.HasIndex(x => new { x.TenantId, x.OrdemExpedienteId, x.CreatedAt });
            b.HasIndex(x => x.EstornoDeId).IsUnique();
            b.HasOne<OrdensExpedienteEvento>().WithMany().HasForeignKey(x => x.EstornoDeId).OnDelete(DeleteBehavior.Restrict);
            b.HasOne<OrdensExpediente>().WithMany().HasForeignKey(x => new { x.TenantId, x.OrdemExpedienteId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
            b.HasOne<MovimentosEstoque>().WithMany().HasForeignKey(x => x.MovimentosEstoqueId).OnDelete(DeleteBehavior.Restrict);
            b.Property(x => x.Tipo).HasMaxLength(40); b.Property(x => x.Hash).HasMaxLength(64); b.Property(x => x.Motivo).HasMaxLength(1000);
            b.Property(x => x.Dados).HasColumnType("jsonb"); b.Property(x => x.Snapshot).HasColumnType("jsonb");
        });
        m.Entity<SecoesHistorico>(b => {
            b.HasKey(x => x.Id); b.Property(x => x.Snapshot).HasColumnType("jsonb");
            b.HasOne<Secoes>().WithMany().HasForeignKey(x => new { x.TenantId, x.SecaoId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        });
        foreach (var type in new[] { typeof(Secoes), typeof(SecoesSaldos), typeof(OrdensExpediente), typeof(OrdensExpedienteItem), typeof(OrdensExpedienteSecao), typeof(OrdensExpedienteEvento), typeof(SecoesHistorico) })
            foreach (var p in m.Entity(type).Metadata.GetProperties())
            {
                if ((Nullable.GetUnderlyingType(p.ClrType) ?? p.ClrType) == typeof(DateTime)) p.SetColumnType("timestamp without time zone");
                if ((Nullable.GetUnderlyingType(p.ClrType) ?? p.ClrType) == typeof(decimal)) { p.SetPrecision(18); p.SetScale(2); }
            }
    }
}
