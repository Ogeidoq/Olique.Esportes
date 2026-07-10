using System.ComponentModel.DataAnnotations;

namespace Olique.Esportes.Application
{
    public class EsporteDto
    {
        public int CdEsporte { get; set; }

        [Required(ErrorMessage = "O nome do esporte é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome do esporte deve possuir no máximo 100 caracteres.")]
        public string NmEsporte { get; set; } = string.Empty;

        public bool FlAtivo { get; set; } = true;
    }
}
