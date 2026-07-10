using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Olique.Esportes.Domain
{
    [Table("TB_COMPETICAO_EDICAO")]
    public class CompeticaoEdicao
    {
        [Key]
        [Column("CD_COMPETICAO_EDICAO")]
        public int CdCompeticaoEdicao { get; set; }

        [Required]
        [Column("CD_COMPETICAO")]
        public int CdCompeticao { get; set; }

        [Required]
        [Column("NM_EDICAO")]
        [MaxLength(150)]
        public string NmEdicao { get; set; } = string.Empty;

        [Column("DT_INICIO")]
        public DateTime? DtInicio { get; set; }

        [Column("DT_FIM")]
        public DateTime? DtFim { get; set; }

        [Required]
        [Column("FL_ENCERRADO")]
        public bool FlEncerrado { get; set; } = false;

        // Propriedades de Navegação (Foreign Keys)

        [ForeignKey(nameof(CdCompeticao))]
        public virtual Competicao Competicao { get; set; } = null!;
    }
}
