using System.ComponentModel.DataAnnotations;

namespace Olique.Esportes.Application
{
    public class SubDivisaoPaisDto
    {
        public int CdSubDivisaoPais { get; set; }
        [Required(ErrorMessage = "O país é obrigatório.")]
        [Range(1, int.MaxValue, ErrorMessage = "Selecione um país válido.")]
        public int CdPais { get; set; }

        [Required(ErrorMessage = "O nome da subdivisão é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome da subdivisão deve possuir no máximo 100 caracteres.")]
        public string NmSubDivisao { get; set; } = string.Empty;

        [StringLength(10, ErrorMessage = "A sigla deve possuir no máximo 10 caracteres.")]
        public string? SgSubDivisao { get; set; }

        [Required(ErrorMessage = "O tipo de subdivisão é obrigatório.")]
        [Range(1, int.MaxValue, ErrorMessage = "Selecione um tipo de subdivisão válido.")]
        public int CdTipoSubDivisao { get; set; }
        public bool FlAtivo { get; set; } = true;
        public PaisDto? Pais { get; set; } = null!;
        public TipoSubDivisaoDto? TipoSubDivisao { get; set; } = null!;
    }
}
