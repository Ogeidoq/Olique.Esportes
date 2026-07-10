using System.ComponentModel.DataAnnotations;

namespace Olique.Esportes.Application
{
    public class TipoEquipeDto
    {
        public int CdTipoEquipe { get; set; }

        [Required(ErrorMessage = "O nome do tipo de equipe é obrigatório.")]
        [StringLength(50, ErrorMessage = "O nome do tipo de equipe deve possuir no máximo 50 caracteres.")]
        public string NmTipoEquipe { get; set; } = string.Empty;
    }
}
