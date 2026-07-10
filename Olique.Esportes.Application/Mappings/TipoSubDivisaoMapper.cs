using Olique.Esportes.Domain;

namespace Olique.Esportes.Application
{
    public static class TipoSubDivisaoMapper
    {
        public static TipoSubDivisao ToEntity(this TipoSubDivisaoDto dto)
        {
            return new TipoSubDivisao
            {
                CdTipoSubDivisao = dto.CdTipoSubDivisao,
                NmTipoSubDivisao = dto.NmTipoSubDivisao,
                FlAtivo = dto.FlAtivo
            };
        }

        public static TipoSubDivisaoDto ToDto(this TipoSubDivisao entity)
        {
            return new TipoSubDivisaoDto
            {
                CdTipoSubDivisao = entity.CdTipoSubDivisao,
                NmTipoSubDivisao = entity.NmTipoSubDivisao,
                FlAtivo = entity.FlAtivo
            };
        }

        public static IEnumerable<TipoSubDivisao> ToEntityList(this IEnumerable<TipoSubDivisaoDto> dtos)
        {
            if (dtos == null)
                return Enumerable.Empty<TipoSubDivisao>();

            return dtos.Select(dto => dto.ToEntity());
        }

        public static IEnumerable<TipoSubDivisaoDto> ToDtoList(this IEnumerable<TipoSubDivisao> entities)
        {
            if (entities == null)
                return Enumerable.Empty<TipoSubDivisaoDto>();

            return entities.Select(entity => entity.ToDto());
        }

        public static void UpdateFromDto(this TipoSubDivisao entity, TipoSubDivisaoDto dto)
        {
            entity.CdTipoSubDivisao = dto.CdTipoSubDivisao;
            entity.NmTipoSubDivisao = dto.NmTipoSubDivisao;
            entity.FlAtivo = dto.FlAtivo;
        }
    }
}
