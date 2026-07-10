using System.ComponentModel.DataAnnotations;

namespace Olique.Esportes.Application
{
    public class EquipeDto
    {
        public int CdEquipe { get; set; }

        [Required(ErrorMessage = "O tipo de equipe é obrigatório.")]
        [Range(1, int.MaxValue, ErrorMessage = "Selecione um tipo de equipe válido.")]
        public int CdTipoEquipe { get; set; }

        [Required(ErrorMessage = "O país é obrigatório.")]
        [Range(1, int.MaxValue, ErrorMessage = "Selecione um país válido.")]
        public int CdPais { get; set; }

        // Opcional, por isso não tem o [Required] nem o [Range] obrigatório com erro fixo
        public int? CdSubDivisaoPais { get; set; }

        [Required(ErrorMessage = "O nome da equipe é obrigatório.")]
        [StringLength(200, ErrorMessage = "O nome da equipe deve possuir no máximo 200 caracteres.")]
        public string NmEquipe { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "A sigla deve possuir no máximo 20 caracteres.")]
        public string? SgEquipe { get; set; }

        public DateTime? DtFundacao { get; set; }

        public bool FlAtivo { get; set; } = true;

        // Propriedades de Navegação Dto
        public TipoEquipeDto? TipoEquipe { get; set; }
        public PaisDto? Pais { get; set; }
        public SubDivisaoPaisDto? SubDivisaoPais { get; set; }
    }
}
