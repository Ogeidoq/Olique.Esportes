using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Olique.Esportes.Domain
{
    [Table("TB_COMPETICAO")]
    public class Competicao
    {
        [Key]
        [Column("CD_COMPETICAO")]
        public int CdCompeticao { get; set; }

        [Required]
        [Column("CD_ESPORTE")]
        public int CdEsporte { get; set; }

        [Required]
        [Column("CD_TIPO_EQUIPE")]
        public int CdTipoEquipe { get; set; }

        [Column("CD_PAIS")]
        public int? CdPais { get; set; }

        [Column("CD_SUBDIVISAO_PAIS")]
        public int? CdSubDivisaoPais { get; set; }

        [Required]
        [Column("NM_COMPETICAO")]
        [MaxLength(150)]
        public string NmCompeticao { get; set; } = string.Empty;

        [Required]
        [Column("FL_ATIVO")]
        public bool FlAtivo { get; set; } = true;

        // Propriedades de Navegação (Foreign Keys)

        [ForeignKey(nameof(CdEsporte))]
        public virtual Esporte Esporte { get; set; } = null!;

        [ForeignKey(nameof(CdTipoEquipe))]
        public virtual TipoEquipe TipoEquipe { get; set; } = null!;

        [ForeignKey(nameof(CdPais))]
        public virtual Pais? Pais { get; set; }

        [ForeignKey(nameof(CdSubDivisaoPais))]
        public virtual SubDivisaoPais? SubDivisaoPais { get; set; }

        // Relacionamento 1:N (Uma Competição possui várias Edições)
        public virtual ICollection<CompeticaoEdicao> Edicoes { get; set; } = new List<CompeticaoEdicao>();
    }
}
