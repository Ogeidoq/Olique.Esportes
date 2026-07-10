using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Olique.Esportes.Domain
{
    public class TipoEquipe
    {
        [Key]
        [Column("CD_TIPO_EQUIPE")]
        public int CdTipoEquipe { get; set; }

        [Required]
        [Column("NM_TIPO_EQUIPE")]
        [MaxLength(50)]
        public string NmTipoEquipe { get; set; } = string.Empty;

        // Navegação
        public virtual ICollection<Equipe> Equipes { get; set; }
            = new List<Equipe>();
    }
}
