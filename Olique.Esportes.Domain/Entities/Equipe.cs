using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Olique.Esportes.Domain
{
    [Table("TB_EQUIPE")]
    public class Equipe
    {
        [Key]
        [Column("CD_EQUIPE")]
        public int CdEquipe { get; set; }

        [Required]
        [Column("CD_TIPO_EQUIPE")]
        public int CdTipoEquipe { get; set; }

        [Required]
        [Column("CD_PAIS")]
        public int CdPais { get; set; }

        [Column("CD_SUBDIVISAO_PAIS")]
        public int? CdSubDivisaoPais { get; set; }

        [Required]
        [Column("NM_EQUIPE")]
        [MaxLength(200)]
        public string NmEquipe { get; set; } = string.Empty;

        [Column("SG_EQUIPE")]
        [MaxLength(20)]
        public string? SgEquipe { get; set; }

        [Column("DT_FUNDACAO")]
        public DateTime? DtFundacao { get; set; }

        [Required]
        [Column("FL_ATIVO")]
        public bool FlAtivo { get; set; } = true;

        // Propriedades de Navegação (Foreign Keys)

        [ForeignKey(nameof(CdTipoEquipe))]
        public virtual TipoEquipe TipoEquipe { get; set; } = null!;

        [ForeignKey(nameof(CdPais))]
        public virtual Pais Pais { get; set; } = null!;

        [ForeignKey(nameof(CdSubDivisaoPais))]
        public virtual SubDivisaoPais? SubDivisaoPais { get; set; }
    }
}
