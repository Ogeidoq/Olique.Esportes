using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Olique.Esportes.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Olique.Esportes.Infrastructure.EntitiesConfiguration
{
    public class EsporteConfiguration : IEntityTypeConfiguration<Esporte>
    {
        public void Configure(EntityTypeBuilder<Esporte> builder)
        {
            builder.ToTable("tb_esporte");

            builder.HasKey(e => e.CdEsporte)
                  .HasName("PK_ESPORTE");

            builder.Property(e => e.CdEsporte)
                  .HasColumnName("cd_esporte")
                  .ValueGeneratedOnAdd();

            builder.Property(e => e.NmEsporte)
                  .HasColumnName("nm_esporte")
                  .HasMaxLength(100)
                  .IsRequired();

            builder.Property(e => e.FlAtivo)
                  .HasColumnName("fl_ativo")
                  .HasDefaultValue(true)
                  .IsRequired();
        }
    }
}
