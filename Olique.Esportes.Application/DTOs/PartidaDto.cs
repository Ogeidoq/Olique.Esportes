using System.ComponentModel.DataAnnotations;

namespace Olique.Esportes.Application
{
    public class PartidaDto
    {
        public int CdPartida { get; set; }

        [Required(ErrorMessage = "A edição da competição é obrigatória.")]
        [Range(1, int.MaxValue, ErrorMessage = "Selecione uma edição válida.")]
        public int CdCompeticaoEdicao { get; set; }

        [Required(ErrorMessage = "A fase é obrigatória.")]
        [Range(1, int.MaxValue, ErrorMessage = "Selecione uma fase válida.")]
        public int CdFase { get; set; }

        [Required(ErrorMessage = "A equipe mandante é obrigatória.")]
        [Range(1, int.MaxValue, ErrorMessage = "Selecione uma equipe mandante válida.")]
        public int CdEquipeMandante { get; set; }

        [Required(ErrorMessage = "A equipe visitante é obrigatória.")]
        [Range(1, int.MaxValue, ErrorMessage = "Selecione uma equipe visitante válida.")]
        public int CdEquipeVisitante { get; set; }

        [MaxLength(10, ErrorMessage = "O grupo não pode exceder 10 caracteres.")]
        public string? NmGrupo { get; set; }

        [Range(1, short.MaxValue, ErrorMessage = "A rodada deve ser maior que zero.")]
        public short? NrRodada { get; set; }

        public DateTime? DtPartida { get; set; }

        public short? NrGolsMandante { get; set; }

        public short? NrGolsVisitante { get; set; }

        public short? NrGolsProrrogacaoMandante { get; set; }

        public short? NrGolsProrrogacaoVisitante { get; set; }

        public short? NrPenaltisMandante { get; set; }

        public short? NrPenaltisVisitante { get; set; }

        public bool FlHouveProrrogacao { get; set; }

        public bool FlHouvePenaltis { get; set; }

        public bool FlEncerrada { get; set; }

        // Objetos relacionados

        public CompeticaoEdicaoDto? CompeticaoEdicao { get; set; }

        public FaseDto? Fase { get; set; }

        public EquipeDto? EquipeMandante { get; set; }

        public EquipeDto? EquipeVisitante { get; set; }

        public List<PartidaDetalheDto> Detalhes { get; set; } = new();
    }
}
