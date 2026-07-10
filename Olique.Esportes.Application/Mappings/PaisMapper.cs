using Olique.Esportes.Domain;

namespace Olique.Esportes.Application
{
    public static class PaisMapper
    {
        public static Pais ToEntity(this PaisDto dto)
        {
            return new Pais
            {
                CdPais = dto.CdPais,
                NmPais = dto.NmPais,
                SgPais = dto.SgPais,
                FlAtivo = dto.FlAtivo
            };
        }

        public static PaisDto ToDto(this Pais entity)
        {
            return new PaisDto
            {
                CdPais = entity.CdPais,
                NmPais = entity.NmPais,
                SgPais = entity.SgPais,
                FlAtivo = entity.FlAtivo
            };
        }

        public static IEnumerable<Pais> ToEntityList(this IEnumerable<PaisDto> dtos)
        {
            if (dtos == null)
                return Enumerable.Empty<Pais>();

            return dtos.Select(dto => dto.ToEntity());
        }

        public static IEnumerable<PaisDto> ToDtoList(this IEnumerable<Pais> entities)
        {
            if (entities == null)
                return Enumerable.Empty<PaisDto>();

            return entities.Select(entity => entity.ToDto());
        }

        public static void UpdateFromDto(this Pais entity, PaisDto dto)
        {
            entity.CdPais = dto.CdPais;
            entity.NmPais = dto.NmPais;
            entity.SgPais = dto.SgPais;
            entity.FlAtivo = dto.FlAtivo;
        }
    }
}
