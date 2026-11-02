using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NerdStore.Catalogo.Domain;

namespace NerdStore.Catalogo.Data.Mappings;

public class ProdutoMapping : IEntityTypeConfiguration<Produto>
{
    public void Configure(EntityTypeBuilder<Produto> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Nome)
            .IsRequired()
            .HasColumnType("varchar(250)");

        builder.Property(p => p.Descricao)
            .IsRequired()
            .HasColumnType("varchar(500)");

        builder.Property(p => p.Imagem)
            .IsRequired()
            .HasColumnType("varchar(250)");

        builder.Property(p => p.Valor)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        // Configuração do Value Object Dimensoes
        builder.OwnsOne(p => p.Dimensoes, c =>
        {
            c.Property(c => c.Altura)
                .HasColumnName("Altura")
                .HasColumnType("int");

            c.Property(c => c.Largura)
                .HasColumnName("Largura")
                .HasColumnType("int");

            c.Property(c => c.Profundidade)
                .HasColumnName("Profundidade")
                .HasColumnType("int");

        });

        builder.ToTable("Produtos");
    }
}
