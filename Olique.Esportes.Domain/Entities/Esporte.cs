using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Olique.Esportes.Domain
{
    [Table("TB_ESPORTE")]
    public class Esporte
    {
        [Key]
        [Column("CD_ESPORTE")]
        public int CdEsporte { get; set; }

        [Required]
        [Column("NM_ESPORTE")]
        [StringLength(100)]
        public string NmEsporte { get; set; } = string.Empty;

        [Required]
        [Column("FL_ATIVO")]
        public bool FlAtivo { get; set; } = true;
    }
}
