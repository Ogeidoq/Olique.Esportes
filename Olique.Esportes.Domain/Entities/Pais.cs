using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Olique.Esportes.Domain
{

    [Table("TB_PAIS")]
    public class Pais
    {
        [Key]
        [Column("CD_PAIS")]
        public int CdPais { get; set; }

        [Required]
        [Column("NM_PAIS")]
        [MaxLength(100)]
        public string NmPais { get; set; } = string.Empty;

        [Required]
        [Column("SG_PAIS")]
        [StringLength(3)]
        public string SgPais { get; set; } = string.Empty;

        [Required]
        [Column("FL_ATIVO")]
        public bool FlAtivo { get; set; } = true;

        // Navegação
        public virtual ICollection<SubDivisaoPais> SubDivisoes { get; set; }
            = new List<SubDivisaoPais>();

        public virtual ICollection<Equipe> Equipes { get; set; }
            = new List<Equipe>();

    }
}
