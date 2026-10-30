using Microsoft.EntityFrameworkCore;
using OnEstoque.Models;

namespace OnEstoque.Data;

internal static class OrdensCompraMapping
{
    public static void Configure(ModelBuilder builder)
    {
        builder.Entity<OrdensCompra>(b =>
        {
            b.HasKey(x => x.Id);
            b.HasAlternateKey(x => new { x.TenantId, x.Id });
            b.Property(x => x.Codigo).ValueGeneratedOnAdd();
            b.Property(x => x.Versao).IsConcurrencyToken();
            b.Property(x => x.Observacao).HasMaxLength(2000);
            b.HasIndex(x => new { x.TenantId, x.Codigo }).IsUnique();
            b.HasIndex(x => new { x.TenantId, x.FilialId, x.OrdemCompraStatusId, x.CreatedAt });
            b.HasOne<Filiais>().WithMany().HasForeignKey(x => x.FilialId).OnDelete(DeleteBehavior.Restrict);
            b.HasOne<Fornecedores>().WithMany().HasForeignKey(x => x.FornecedorId).OnDelete(DeleteBehavior.Restrict);
            b.HasOne<OrdensCompraStatus>().WithMany().HasForeignKey(x => x.OrdemCompraStatusId).OnDelete(DeleteBehavior.Restrict);
            b.HasMany(x => x.Itens).WithOne().HasForeignKey(x => new { x.TenantId, x.OrdemCompraId })
                .HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<OrdensCompraItem>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Codigo).ValueGeneratedOnAdd();
            b.HasIndex(x => new { x.TenantId, x.Codigo }).IsUnique();
            b.HasIndex(x => new { x.TenantId, x.OrdemCompraId, x.InsumoId }).IsUnique();
            b.HasOne<Insumos>().WithMany().HasForeignKey(x => x.InsumoId).OnDelete(DeleteBehavior.Restrict);
            b.Property(x => x.QuantidadeSolicitada).HasPrecision(18, 2);
            b.Property(x => x.QuantidadeRecebida).HasPrecision(18, 2);
            b.Property(x => x.PrecoUnitario).HasPrecision(18, 2);
            b.Property(x => x.Observacao).HasMaxLength(2000);
            b.ToTable(t =>
            {
                t.HasCheckConstraint("ck_ocitem_quantidades", "quantidadesolicitada > 0 AND quantidaderecebida >= 0 AND precounitario >= 0");
                t.HasCheckConstraint("ck_ocitem_cancelado", "NOT cancelado OR (conferido AND quantidaderecebida = 0)");
            });
        });
        builder.Entity<OrdensCompraHistorico>(b =>
        {
            b.HasKey(x => x.Id);
            b.HasIndex(x => new { x.TenantId, x.OrdemCompraId, x.CreatedAt });
            b.HasIndex(x => x.MovimentosEstoqueId).IsUnique();
            b.Property(x => x.Acao).HasMaxLength(30);
            b.Property(x => x.RequestHash).HasMaxLength(64);
            b.Property(x => x.Snapshot).HasColumnType("jsonb");
            b.HasOne<OrdensCompra>().WithMany().HasForeignKey(x => new { x.TenantId, x.OrdemCompraId })
                .HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
            b.HasOne<MovimentosEstoque>().WithMany().HasForeignKey(x => x.MovimentosEstoqueId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<MovimentosEstoqueItens>().HasOne<OrdensCompraItem>().WithMany()
            .HasForeignKey(x => x.OrdemCompraItemId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<MovimentosEstoqueItens>().HasIndex(x => x.OrdemCompraItemId).IsUnique();
        foreach (var type in new[] { typeof(OrdensCompra), typeof(OrdensCompraItem), typeof(OrdensCompraHistorico) })
            foreach (var property in builder.Entity(type).Metadata.GetProperties().Where(x => (Nullable.GetUnderlyingType(x.ClrType) ?? x.ClrType) == typeof(DateTime)))
                property.SetColumnType("timestamp without time zone");
    }
}
