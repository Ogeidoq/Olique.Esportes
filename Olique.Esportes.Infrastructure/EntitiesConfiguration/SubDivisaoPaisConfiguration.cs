using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Olique.Esportes.Domain;

namespace Olique.Esportes.Infrastructure
{
    public class SubDivisaoPaisConfiguration : IEntityTypeConfiguration<SubDivisaoPais>
    {
        public void Configure(EntityTypeBuilder<SubDivisaoPais> builder)
        {
            builder.ToTable("tb_subdivisao_pais");

            builder.HasKey(s => s.CdSubDivisaoPais)
                .HasName("PK_SUBDIVISAO_PAIS");

            builder.Property(s => s.CdSubDivisaoPais)
                .HasColumnName("cd_subdivisao_pais")
                .ValueGeneratedOnAdd();

            builder.Property(s => s.CdPais)
                .HasColumnName("cd_pais")
                .IsRequired();

            builder.Property(s => s.NmSubDivisao)
                .HasColumnName("nm_subdivisao")
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(s => s.SgSubDivisao)
                .HasColumnName("sg_subdivisao")
                .HasMaxLength(10);

            builder.Property(s => s.CdTipoSubDivisao)
                .HasColumnName("cd_tipo_subdivisao")
                .IsRequired();

            builder.Property(s => s.FlAtivo)
                .HasColumnName("fl_ativo")
                .HasDefaultValue(true)
                .IsRequired();

            // Relacionamento com Pais
            builder.HasOne(s => s.Pais)
                .WithMany(p => p.SubDivisoes)
                .HasForeignKey(s => s.CdPais)
                .HasConstraintName("FK_SUBDIVISAO_PAIS_PAIS");

            // Relacionamento com TipoSubdivisao
            builder.HasOne(s => s.TipoSubDivisao)
                .WithMany(t => t.SubdivisoesPais)
                .HasForeignKey(s => s.CdTipoSubDivisao)
                .HasConstraintName("FK_SUBDIVISAO_PAIS_TIPO_SUBDIVISAO");
        }
    }
}
