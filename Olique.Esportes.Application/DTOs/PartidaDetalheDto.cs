using System.ComponentModel.DataAnnotations;

namespace Olique.Esportes.Application
{
    public class PartidaDetalheDto
    {
        public int CdPartidaDetalhe { get; set; }

        [Required(ErrorMessage = "A partida é obrigatória.")]
        [Range(1, int.MaxValue, ErrorMessage = "Selecione uma partida válida.")]
        public int CdPartida { get; set; }

        [Required(ErrorMessage = "A equipe é obrigatória.")]
        [Range(1, int.MaxValue, ErrorMessage = "Selecione uma equipe válida.")]
        public int CdEquipe { get; set; }

        [Range(0, short.MaxValue)]
        public short NrFaltas { get; set; }

        [Range(0, short.MaxValue)]
        public short NrCartaoAmarelo { get; set; }

        [Range(0, short.MaxValue)]
        public short NrCartaoVermelho { get; set; }

        [Range(0, short.MaxValue)]
        public short NrImpedimentos { get; set; }

        [Range(0, short.MaxValue)]
        public short NrEscanteios { get; set; }

        [Range(0, 100, ErrorMessage = "A posse de bola deve estar entre 0 e 100%.")]
        public decimal PcPosse { get; set; }

        [Range(0, short.MaxValue)]
        public short NrChutesGol { get; set; }

        [Range(0, short.MaxValue)]
        public short NrChutes { get; set; }

        // Objetos relacionados

        public EquipeDto? Equipe { get; set; }
    }
}
