using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Olique.Esportes.Domain
{
    [Table("TB_TIPO_SUBDIVISAO")]
    public class TipoSubDivisao
    {
        [Key]
        [Column("CD_TIPO_SUBDIVISAO")]
        public int CdTipoSubDivisao { get; set; }

        [Required]
        [Column("NM_TIPO_SUBDIVISAO")]
        [MaxLength(100)]
        public string NmTipoSubDivisao { get; set; } = string.Empty;

        [Required]
        [Column("FL_ATIVO")]
        public bool FlAtivo { get; set; } = true;

        // Navegação
        public virtual ICollection<SubDivisaoPais> SubdivisoesPais { get; set; }
            = new List<SubDivisaoPais>();
    }
}
