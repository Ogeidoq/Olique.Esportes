using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Olique.Esportes.Domain;

namespace Olique.Esportes.Infrastructure.EntitiesConfiguration
{
    public class EquipeConfiguration : IEntityTypeConfiguration<Equipe>
    {
        public void Configure(EntityTypeBuilder<Equipe> builder)
        {
            // Nome da Tabela
            builder.ToTable("tb_equipe");

            // Chave Primária
            builder.HasKey(e => e.CdEquipe)
                .HasName("PK_EQUIPE");

            builder.Property(e => e.CdEquipe)
                .HasColumnName("cd_equipe")
                .ValueGeneratedOnAdd();

            // Propriedades / Colunas
            builder.Property(e => e.CdTipoEquipe)
                .HasColumnName("cd_tipo_equipe")
                .IsRequired();

            builder.Property(e => e.CdPais)
                .HasColumnName("cd_pais")
                .IsRequired();

            builder.Property(e => e.CdSubDivisaoPais)
                .HasColumnName("cd_subdivisao_pais")
                .IsRequired(false); // Permite nulo conforme o SQL

            builder.Property(e => e.NmEquipe)
                .HasColumnName("nm_equipe")
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(e => e.SgEquipe)
                .HasColumnName("sg_equipe")
                .HasMaxLength(20)
                .IsRequired(false);

            builder.Property(e => e.DtFundacao)
                .HasColumnName("dt_fundacao")
                .IsRequired(false);

            builder.Property(e => e.FlAtivo)
                .HasColumnName("fl_ativo")
                .HasDefaultValue(true)
                .IsRequired();

            builder.HasOne(e => e.TipoEquipe)
                .WithMany(t => t.Equipes)
                .HasForeignKey(e => e.CdTipoEquipe)
                .HasConstraintName("FK_EQUIPE_TIPO");

            builder.HasOne(e => e.Pais)
                .WithMany(p => p.Equipes)
                .HasForeignKey(e => e.CdPais)
                .HasConstraintName("FK_EQUIPE_PAIS");

            builder.HasOne(e => e.SubDivisaoPais)
                .WithMany(s => s.Equipes)
                .HasForeignKey(e => e.CdSubDivisaoPais)
                .HasConstraintName("FK_EQUIPE_SUBDIVISAO")
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
