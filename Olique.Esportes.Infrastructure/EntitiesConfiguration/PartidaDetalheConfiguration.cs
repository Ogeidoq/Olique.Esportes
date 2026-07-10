using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Olique.Esportes.Domain;

namespace Olique.Esportes.Infrastructure
{
    public class PartidaDetalheConfiguration : IEntityTypeConfiguration<PartidaDetalhe>
    {
        public void Configure(EntityTypeBuilder<PartidaDetalhe> builder)
        {
            builder.ToTable("tb_partida_detalhe");

            builder.HasKey(d => d.CdPartidaDetalhe)
                .HasName("PK_PARTIDA_DETALHE");

            builder.Property(d => d.CdPartidaDetalhe)
                .HasColumnName("cd_partida_detalhe")
                .ValueGeneratedOnAdd();

            builder.Property(d => d.CdPartida)
                .HasColumnName("cd_partida")
                .IsRequired();

            builder.Property(d => d.CdEquipe)
                .HasColumnName("cd_equipe")
                .IsRequired();

            builder.Property(d => d.NrFaltas)
                .HasColumnName("nr_faltas")
                .HasDefaultValue((short)0)
                .IsRequired();

            builder.Property(d => d.NrCartaoAmarelo)
                .HasColumnName("nr_cartao_amarelo")
                .HasDefaultValue((short)0)
                .IsRequired();

            builder.Property(d => d.NrCartaoVermelho)
                .HasColumnName("nr_cartao_vermelho")
                .HasDefaultValue((short)0)
                .IsRequired();

            builder.Property(d => d.NrImpedimentos)
                .HasColumnName("nr_impedimentos")
                .HasDefaultValue((short)0)
                .IsRequired();

            builder.Property(d => d.NrEscanteios)
                .HasColumnName("nr_escanteios")
                .HasDefaultValue((short)0)
                .IsRequired();

            builder.Property(d => d.PcPosse)
                .HasColumnName("pc_posse")
                .HasPrecision(5, 2)
                .HasDefaultValue(0m)
                .IsRequired();

            builder.Property(d => d.NrChutesGol)
                .HasColumnName("nr_chutes_gol")
                .HasDefaultValue((short)0)
                .IsRequired();

            builder.Property(d => d.NrChutes)
                .HasColumnName("nr_chutes")
                .HasDefaultValue((short)0)
                .IsRequired();

            builder.HasOne(d => d.Partida)
                .WithMany(p => p.Detalhes)
                .HasForeignKey(d => d.CdPartida)
                .HasConstraintName("FK_PARTIDA_DETALHE_PARTIDA");

            builder.HasOne(d => d.Equipe)
                .WithMany()
                .HasForeignKey(d => d.CdEquipe)
                .HasConstraintName("FK_PARTIDA_DETALHE_EQUIPE");

            builder.HasIndex(d => new { d.CdPartida, d.CdEquipe })
                .IsUnique()
                .HasDatabaseName("UK_PARTIDA_DETALHE");
        }
    }
}
