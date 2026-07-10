using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Olique.Esportes.Domain
{
    [Table("TB_PARTIDA")]
    public class Partida
    {
        [Key]
        [Column("CD_PARTIDA")]
        public int CdPartida { get; set; }

        [Required]
        [Column("CD_COMPETICAO_EDICAO")]
        public int CdCompeticaoEdicao { get; set; }

        [Required]
        [Column("CD_FASE")]
        public int CdFase { get; set; }

        [Required]
        [Column("CD_EQUIPE_MANDANTE")]
        public int CdEquipeMandante { get; set; }

        [Required]
        [Column("CD_EQUIPE_VISITANTE")]
        public int CdEquipeVisitante { get; set; }

        [Column("NM_GRUPO")]
        [MaxLength(10)]
        public string? NmGrupo { get; set; }

        [Column("NR_RODADA")]
        public short? NrRodada { get; set; }

        [Column("DT_PARTIDA", TypeName = "timestamp without time zone")]
        public DateTime? DtPartida { get; set; }

        [Column("NR_GOLS_MANDANTE")]
        public short? NrGolsMandante { get; set; }

        [Column("NR_GOLS_VISITANTE")]
        public short? NrGolsVisitante { get; set; }

        [Column("NR_GOLS_PRORROGACAO_MANDANTE")]
        public short? NrGolsProrrogacaoMandante { get; set; }

        [Column("NR_GOLS_PRORROGACAO_VISITANTE")]
        public short? NrGolsProrrogacaoVisitante { get; set; }

        [Column("NR_PENALTIS_MANDANTE")]
        public short? NrPenaltisMandante { get; set; }

        [Column("NR_PENALTIS_VISITANTE")]
        public short? NrPenaltisVisitante { get; set; }

        [Required]
        [Column("FL_HOUVE_PRORROGACAO")]
        public bool FlHouveProrrogacao { get; set; } = false;

        [Required]
        [Column("FL_HOUVE_PENALTIS")]
        public bool FlHouvePenaltis { get; set; } = false;

        [Required]
        [Column("FL_ENCERRADA")]
        public bool FlEncerrada { get; set; } = false;

        // Propriedades de Navegação

        [ForeignKey(nameof(CdCompeticaoEdicao))]
        public virtual CompeticaoEdicao CompeticaoEdicao { get; set; } = null!;

        [ForeignKey(nameof(CdFase))]
        public virtual Fase Fase { get; set; } = null!;

        [ForeignKey(nameof(CdEquipeMandante))]
        public virtual Equipe EquipeMandante { get; set; } = null!;

        [ForeignKey(nameof(CdEquipeVisitante))]
        public virtual Equipe EquipeVisitante { get; set; } = null!;

        // Relacionamento 1:N
        public virtual ICollection<PartidaDetalhe> Detalhes { get; set; } = new List<PartidaDetalhe>();
    }
}
