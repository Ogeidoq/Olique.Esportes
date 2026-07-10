using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Olique.Esportes.Domain;

namespace Olique.Esportes.Infrastructure
{
    public class PartidaConfiguration : IEntityTypeConfiguration<Partida>
    {
        public void Configure(EntityTypeBuilder<Partida> builder)
        {
            builder.ToTable("tb_partida");

            builder.HasKey(p => p.CdPartida)
                .HasName("PK_PARTIDA");

            builder.Property(p => p.CdPartida)
                .HasColumnName("cd_partida")
                .ValueGeneratedOnAdd();

            builder.Property(p => p.CdCompeticaoEdicao)
                .HasColumnName("cd_competicao_edicao")
                .IsRequired();

            builder.Property(p => p.CdFase)
                .HasColumnName("cd_fase")
                .IsRequired();

            builder.Property(p => p.CdEquipeMandante)
                .HasColumnName("cd_equipe_mandante")
                .IsRequired();

            builder.Property(p => p.CdEquipeVisitante)
                .HasColumnName("cd_equipe_visitante")
                .IsRequired();

            builder.Property(p => p.NmGrupo)
                .HasColumnName("nm_grupo")
                .HasMaxLength(10)
                .IsRequired(false);

            builder.Property(p => p.NrRodada)
                .HasColumnName("nr_rodada")
                .IsRequired(false);

            builder.Property(p => p.DtPartida)
                .HasColumnName("dt_partida")
                .IsRequired(false);

            builder.Property(p => p.NrGolsMandante)
                .HasColumnName("nr_gols_mandante")
                .IsRequired(false);

            builder.Property(p => p.NrGolsVisitante)
                .HasColumnName("nr_gols_visitante")
                .IsRequired(false);

            builder.Property(p => p.NrGolsProrrogacaoMandante)
                .HasColumnName("nr_gols_prorrogacao_mandante")
                .IsRequired(false);

            builder.Property(p => p.NrGolsProrrogacaoVisitante)
                .HasColumnName("nr_gols_prorrogacao_visitante")
                .IsRequired(false);

            builder.Property(p => p.NrPenaltisMandante)
                .HasColumnName("nr_penaltis_mandante")
                .IsRequired(false);

            builder.Property(p => p.NrPenaltisVisitante)
                .HasColumnName("nr_penaltis_visitante")
                .IsRequired(false);

            builder.Property(p => p.FlHouveProrrogacao)
                .HasColumnName("fl_houve_prorrogacao")
                .HasDefaultValue(false)
                .IsRequired();

            builder.Property(p => p.FlHouvePenaltis)
                .HasColumnName("fl_houve_penaltis")
                .HasDefaultValue(false)
                .IsRequired();

            builder.Property(p => p.FlEncerrada)
                .HasColumnName("fl_encerrada")
                .HasDefaultValue(false)
                .IsRequired();

            builder.HasOne(p => p.CompeticaoEdicao)
                .WithMany()
                .HasForeignKey(p => p.CdCompeticaoEdicao)
                .HasConstraintName("FK_PARTIDA_COMPETICAO_EDICAO");

            builder.HasOne(p => p.Fase)
                .WithMany()
                .HasForeignKey(p => p.CdFase)
                .HasConstraintName("FK_PARTIDA_FASE");

            builder.HasOne(p => p.EquipeMandante)
                .WithMany()
                .HasForeignKey(p => p.CdEquipeMandante)
                .HasConstraintName("FK_PARTIDA_EQUIPE_MANDANTE")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.EquipeVisitante)
                .WithMany()
                .HasForeignKey(p => p.CdEquipeVisitante)
                .HasConstraintName("FK_PARTIDA_EQUIPE_VISITANTE")
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(p => p.Detalhes)
                .WithOne(d => d.Partida)
                .HasForeignKey(d => d.CdPartida)
                .HasConstraintName("FK_PARTIDA_DETALHE_PARTIDA");
        }
    }
}
