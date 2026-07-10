using System.ComponentModel.DataAnnotations;

namespace Olique.Esportes.Application
{
    public class FaseDto
    {
        public int CdFase { get; set; }

        [Required(ErrorMessage = "O nome da fase é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome da fase deve possuir no máximo 100 caracteres.")]
        public string NmFase { get; set; } = string.Empty;

        public bool FlAtivo { get; set; } = true;
    }
}
