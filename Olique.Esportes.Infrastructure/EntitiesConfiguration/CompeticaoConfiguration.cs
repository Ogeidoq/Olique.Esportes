using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Olique.Esportes.Domain;

namespace Olique.Esportes.Infrastructure.EntitiesConfiguration
{
    public class CompeticaoConfiguration : IEntityTypeConfiguration<Competicao>
    {
        public void Configure(EntityTypeBuilder<Competicao> builder)
        {
            // Nome da Tabela
            builder.ToTable("tb_competicao");

            // Chave Primária
            builder.HasKey(c => c.CdCompeticao)
                .HasName("PK_COMPETICAO");

            builder.Property(c => c.CdCompeticao)
                .HasColumnName("cd_competicao")
                .ValueGeneratedOnAdd();

            // Propriedades / Colunas
            builder.Property(c => c.CdEsporte)
                .HasColumnName("cd_esporte")
                .IsRequired();

            builder.Property(e => e.CdTipoEquipe)
                .HasColumnName("cd_tipo_equipe")
                .IsRequired();

            builder.Property(c => c.CdPais)
                .HasColumnName("cd_pais")
                .IsRequired(false);

            builder.Property(c => c.CdSubDivisaoPais)
                .HasColumnName("cd_subdivisao_pais")
                .IsRequired(false);

            builder.Property(c => c.NmCompeticao)
                .HasColumnName("nm_competicao")
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(c => c.FlAtivo)
                .HasColumnName("fl_ativo")
                .HasDefaultValue(true)
                .IsRequired();

            // Relacionamentos / Chaves Estrangeiras

            builder.HasOne(c => c.Esporte)
                .WithMany() // Ajuste com a propriedade de coleção na classe Esporte se existir (ex: e => e.Competicoes)
                .HasForeignKey(c => c.CdEsporte)
                .HasConstraintName("FK_COMPETICAO_ESPORTE");

            builder.HasOne(c => c.TipoEquipe)
                .WithMany() // Ajuste com a propriedade de coleção na classe TipoEquipe se existir
                .HasForeignKey(c => c.CdTipoEquipe)
                .HasConstraintName("FK_COMPETICAO_TIPO");

            builder.HasOne(c => c.Pais)
                .WithMany() // Ajuste com a propriedade de coleção na classe Pais se existir
                .HasForeignKey(c => c.CdPais)
                .HasConstraintName("FK_COMPETICAO_PAIS");

            builder.HasOne(c => c.SubDivisaoPais)
                .WithMany() // Ajuste com a propriedade de coleção na classe SubDivisaoPais se existir
                .HasForeignKey(c => c.CdSubDivisaoPais)
                .HasConstraintName("FK_COMPETICAO_SUBDIVISAO")
                .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento 1:N com CompeticaoEdicao
            builder.HasMany(c => c.Edicoes)
                .WithOne(e => e.Competicao)
                .HasForeignKey(e => e.CdCompeticao)
                .HasConstraintName("FK_EDICAO_COMPETICAO");
        }
    }
}
