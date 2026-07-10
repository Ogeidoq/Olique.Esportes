using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Olique.Esportes.Domain
{
    [Table("TB_SUBDIVISAO_PAIS")]
    public class SubDivisaoPais
    {
        [Key]
        [Column("CD_SUBDIVISAO_PAIS")]
        public int CdSubDivisaoPais { get; set; }

        [Required]
        [Column("CD_PAIS")]
        public int CdPais { get; set; }

        [Required]
        [Column("NM_SUBDIVISAO")]
        [MaxLength(150)]
        public string NmSubDivisao { get; set; } = string.Empty;

        [Column("SG_SUBDIVISAO")]
        [MaxLength(10)]
        public string? SgSubDivisao { get; set; }

        [Required]
        [Column("CD_TIPO_SUBDIVISAO")]
        public int CdTipoSubDivisao { get; set; }

        [Required]
        [Column("FL_ATIVO")]
        public bool FlAtivo { get; set; } = true;

        // Navegação
        [ForeignKey(nameof(CdPais))]
        public virtual Pais Pais { get; set; } = null!;

        [ForeignKey(nameof(CdTipoSubDivisao))]
        public virtual TipoSubDivisao TipoSubDivisao { get; set; } = null!;

        // Navegação
        public virtual ICollection<Equipe> Equipes { get; set; }
            = new List<Equipe>();
    }
}
