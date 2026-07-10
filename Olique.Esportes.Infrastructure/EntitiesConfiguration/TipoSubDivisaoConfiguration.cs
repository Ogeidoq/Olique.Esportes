using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Olique.Esportes.Domain;

namespace Olique.Esportes.Infrastructure
{
    public class TipoSubDivisaoConfiguration : IEntityTypeConfiguration<TipoSubDivisao>
    {
        public void Configure(EntityTypeBuilder<TipoSubDivisao> builder)
        {
            builder.ToTable("tb_tipo_subdivisao");

            builder.HasKey(t => t.CdTipoSubDivisao)
                .HasName("PK_TIPO_SUBDIVISAO");

            builder.Property(t => t.CdTipoSubDivisao)
                .HasColumnName("cd_tipo_subdivisao")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.NmTipoSubDivisao)
                .HasColumnName("nm_tipo_subdivisao")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(t => t.FlAtivo)
                .HasColumnName("fl_ativo")
                .HasDefaultValue(true)
                .IsRequired();
        }
    }
}
