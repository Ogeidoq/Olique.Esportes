using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Olique.Esportes.Domain;

namespace Olique.Esportes.Infrastructure
{
    public class FaseConfiguration : IEntityTypeConfiguration<Fase>
    {
        public void Configure(EntityTypeBuilder<Fase> builder)
        {
            builder.ToTable("tb_fase");

            builder.HasKey(f => f.CdFase)
                .HasName("PK_FASE");

            builder.Property(f => f.CdFase)
                .HasColumnName("cd_fase")
                .ValueGeneratedOnAdd();

            builder.Property(f => f.NmFase)
                .HasColumnName("nm_fase")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(f => f.FlAtivo)
                .HasColumnName("fl_ativo")
                .HasDefaultValue(true)
                .IsRequired();

            builder.HasIndex(f => f.NmFase)
                .IsUnique()
                .HasDatabaseName("UK_FASE");
        }
    }
}