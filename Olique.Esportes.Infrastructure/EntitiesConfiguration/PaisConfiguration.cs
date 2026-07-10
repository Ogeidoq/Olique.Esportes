using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Olique.Esportes.Domain;

namespace Olique.Esportes.Infrastructure
{
    public class PaisConfiguration : IEntityTypeConfiguration<Pais>
    {
        public void Configure(EntityTypeBuilder<Pais> builder)
        {
            builder.ToTable("tb_pais");

            builder.HasKey(p => p.CdPais)
                .HasName("PK_PAIS");

            builder.Property(p => p.CdPais)
                .HasColumnName("cd_pais")
                .ValueGeneratedOnAdd();

            builder.Property(p => p.NmPais)
                .HasColumnName("nm_pais")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(p => p.SgPais)
                .HasColumnName("sg_pais")
                .HasMaxLength(3)
                .IsFixedLength()
                .IsRequired();

            builder.Property(p => p.FlAtivo)
                .HasColumnName("fl_ativo")
                .HasDefaultValue(true)
                .IsRequired();
        }
    }
}
