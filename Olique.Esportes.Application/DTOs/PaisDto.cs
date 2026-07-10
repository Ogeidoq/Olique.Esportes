using System.ComponentModel.DataAnnotations;

namespace Olique.Esportes.Application
{
    public class PaisDto
    {
        public int CdPais { get; set; }

        [Required(ErrorMessage = "O nome do país é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome do país deve possuir no máximo 100 caracteres.")]
        public string NmPais { get; set; } = string.Empty;

        [Required(ErrorMessage = "A sigla do país é obrigatória.")]
        [StringLength(3, MinimumLength = 2, ErrorMessage = "A sigla do país deve possuir entre 2 e 3 caracteres.")]
        public string SgPais { get; set; } = string.Empty;
        public bool FlAtivo { get; set; } = true;
    }
}
