using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Olique.Esportes.Domain
{
    [Table("TB_PARTIDA_DETALHE")]
    public class PartidaDetalhe
    {
        [Key]
        [Column("CD_PARTIDA_DETALHE")]
        public int CdPartidaDetalhe { get; set; }

        [Required]
        [Column("CD_PARTIDA")]
        public int CdPartida { get; set; }

        [Required]
        [Column("CD_EQUIPE")]
        public int CdEquipe { get; set; }

        [Required]
        [Column("NR_FALTAS")]
        public short NrFaltas { get; set; } = 0;

        [Required]
        [Column("NR_CARTAO_AMARELO")]
        public short NrCartaoAmarelo { get; set; } = 0;

        [Required]
        [Column("NR_CARTAO_VERMELHO")]
        public short NrCartaoVermelho { get; set; } = 0;

        [Required]
        [Column("NR_IMPEDIMENTOS")]
        public short NrImpedimentos { get; set; } = 0;

        [Required]
        [Column("NR_ESCANTEIOS")]
        public short NrEscanteios { get; set; } = 0;

        [Required]
        [Column("PC_POSSE", TypeName = "numeric(5,2)")]
        public decimal PcPosse { get; set; } = 0;

        [Required]
        [Column("NR_CHUTES_GOL")]
        public short NrChutesGol { get; set; } = 0;

        [Required]
        [Column("NR_CHUTES")]
        public short NrChutes { get; set; } = 0;

        // Propriedades de Navegação

        [ForeignKey(nameof(CdPartida))]
        public virtual Partida Partida { get; set; } = null!;

        [ForeignKey(nameof(CdEquipe))]
        public virtual Equipe Equipe { get; set; } = null!;
    }
}
