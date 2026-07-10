using System.ComponentModel.DataAnnotations;

namespace Olique.Esportes.Application
{
    public class CompeticaoEdicaoDto
    {
        public int CdCompeticaoEdicao { get; set; }
        public int CdCompeticao { get; set; }
        public string NmCompeticao { get; set; } = string.Empty;

        [Required(ErrorMessage = "O nome da edição é obrigatório.")]
        [MaxLength(150, ErrorMessage = "O nome da edição não pode exceder 150 caracteres.")]
        public string NmEdicao { get; set; } = string.Empty;
        public DateTime? DtInicio { get; set; }
        public DateTime? DtFim { get; set; }
        public bool FlEncerrado { get; set; }

        //public CompeticaoDto? Competicao { get; set; }
    }
}
