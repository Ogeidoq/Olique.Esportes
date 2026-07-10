using System.ComponentModel.DataAnnotations;

namespace Olique.Esportes.Application
{
    public class CompeticaoDto
    {
        public int CdCompeticao { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "O esporte é obrigatório.")]
        public int CdEsporte { get; set; }

        [Required(ErrorMessage = "O tipo de equipe é obrigatório.")]
        [Range(1, int.MaxValue, ErrorMessage = "Selecione um tipo de equipe válido.")]
        public int CdTipoEquipe { get; set; }

        public int? CdPais { get; set; }

        public int? CdSubDivisaoPais { get; set; }

        [Required(ErrorMessage = "O nome da competição é obrigatório.")]
        [MaxLength(150, ErrorMessage = "O nome da competição não pode exceder 150 caracteres.")]
        public string NmCompeticao { get; set; } = string.Empty;

        [Required(ErrorMessage = "O status ativo/inativo é obrigatório.")]
        public bool FlAtivo { get; set; } = true;

        public EsporteDto? Esporte { get; set; }
        public TipoEquipeDto? TipoEquipe { get; set; }
        public PaisDto? Pais { get; set; }
        public SubDivisaoPaisDto? SubDivisaoPais { get; set; }

        // Lista de edições simplificada para o retorno de relacionamentos
        public List<CompeticaoEdicaoDto> Edicoes { get; set; } = new List<CompeticaoEdicaoDto>();
    }
}
