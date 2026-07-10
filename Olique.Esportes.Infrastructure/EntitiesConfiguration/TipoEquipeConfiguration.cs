using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Olique.Esportes.Domain;

namespace Olique.Esportes.Infrastructure
{
    public class TipoEquipeConfiguration : IEntityTypeConfiguration<TipoEquipe>
    {
        public void Configure(EntityTypeBuilder<TipoEquipe> builder)
        {
            builder.ToTable("tb_tipo_equipe");

            builder.HasKey(t => t.CdTipoEquipe)
                .HasName("PK_TIPO_EQUIPE");

            builder.Property(t => t.CdTipoEquipe)
                .HasColumnName("cd_tipo_equipe")
                .ValueGeneratedOnAdd();

            builder.Property(t => t.NmTipoEquipe)
                .HasColumnName("nm_tipo_equipe")
                .HasMaxLength(50)
                .IsRequired();
        }
    }
}
