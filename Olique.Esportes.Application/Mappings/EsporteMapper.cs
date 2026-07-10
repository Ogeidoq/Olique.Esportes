using Olique.Esportes.Domain;

namespace Olique.Esportes.Application
{
    public static class EsporteMapper
    {
        public static Esporte ToEntity(this EsporteDto dto)
        {
            return new Esporte
            {
                CdEsporte = dto.CdEsporte,
                NmEsporte = dto.NmEsporte,
                FlAtivo = dto.FlAtivo
            };
        }

        public static EsporteDto ToDto(this Esporte entity)
        {
            return new EsporteDto
            {
                CdEsporte = entity.CdEsporte,
                NmEsporte = entity.NmEsporte,
                FlAtivo = entity.FlAtivo
            };
        }

        public static IEnumerable<Esporte> ToEntityList(this IEnumerable<EsporteDto> dtos)
        {
            if (dtos == null)
                return Enumerable.Empty<Esporte>();

            return dtos.Select(dto => dto.ToEntity());
        }

        public static IEnumerable<EsporteDto> ToDtoList(this IEnumerable<Esporte> entities)
        {
            if (entities == null)
                return Enumerable.Empty<EsporteDto>();

            return entities.Select(entity => entity.ToDto());
        }

        public static void UpdateFromDto(this Esporte entity, EsporteDto dto)
        {
            entity.CdEsporte = dto.CdEsporte;
            entity.NmEsporte = dto.NmEsporte;
            entity.FlAtivo = dto.FlAtivo;
        }
    }
}
