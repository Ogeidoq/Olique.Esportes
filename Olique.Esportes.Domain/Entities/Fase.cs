using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Olique.Esportes.Domain
{
    [Table("TB_FASE")]
    public class Fase
    {
        [Key]
        [Column("CD_FASE")]
        public int CdFase { get; set; }

        [Required]
        [StringLength(100)]
        [Column("NM_FASE")]
        public string NmFase { get; set; } = string.Empty;

        [Required]
        [Column("FL_ATIVO")]
        public bool FlAtivo { get; set; } = true;
    }
}
