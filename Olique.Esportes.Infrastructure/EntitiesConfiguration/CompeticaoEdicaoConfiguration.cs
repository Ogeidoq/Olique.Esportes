using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Olique.Esportes.Domain;

namespace Olique.Esportes.Infrastructure.EntitiesConfiguration
{
    public class CompeticaoEdicaoConfiguration : IEntityTypeConfiguration<CompeticaoEdicao>
    {
        public void Configure(EntityTypeBuilder<CompeticaoEdicao> builder)
        {
            // Nome da Tabela
            builder.ToTable("tb_competicao_edicao");

            // Chave Primária
            builder.HasKey(e => e.CdCompeticaoEdicao)
                .HasName("PK_COMPETICAO_EDICAO");

            builder.Property(e => e.CdCompeticaoEdicao)
                .HasColumnName("cd_competicao_edicao")
                .ValueGeneratedOnAdd();

            // Propriedades / Colunas
            builder.Property(e => e.CdCompeticao)
                .HasColumnName("cd_competicao")
                .IsRequired();

            builder.Property(e => e.NmEdicao)
                .HasColumnName("nm_edicao")
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(e => e.DtInicio)
                .HasColumnName("dt_inicio")
                .IsRequired(false);

            builder.Property(e => e.DtFim)
                .HasColumnName("dt_fim")
                .IsRequired(false);

            builder.Property(e => e.FlEncerrado)
                .HasColumnName("fl_encerrado")
                .HasDefaultValue(false)
                .IsRequired();

            // Relacionamentos / Chaves Estrangeiras

            builder.HasOne(e => e.Competicao)
                .WithMany(c => c.Edicoes)
                .HasForeignKey(e => e.CdCompeticao)
                .HasConstraintName("FK_EDICAO_COMPETICAO");
        }
    }
}
