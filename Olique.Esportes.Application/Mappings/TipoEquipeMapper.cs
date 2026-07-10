using Olique.Esportes.Domain;

namespace Olique.Esportes.Application
{
    public static class TipoEquipeMapper
    {
        public static TipoEquipe ToEntity(this TipoEquipeDto dto)
        {
            return new TipoEquipe
            {
                CdTipoEquipe = dto.CdTipoEquipe,
                NmTipoEquipe = dto.NmTipoEquipe
            };
        }

        public static TipoEquipeDto ToDto(this TipoEquipe entity)
        {
            return new TipoEquipeDto
            {
                CdTipoEquipe = entity.CdTipoEquipe,
                NmTipoEquipe = entity.NmTipoEquipe
            };
        }

        public static IEnumerable<TipoEquipe> ToEntityList(this IEnumerable<TipoEquipeDto> dtos)
        {
            if (dtos == null)
                return Enumerable.Empty<TipoEquipe>();

            return dtos.Select(dto => dto.ToEntity());
        }

        public static IEnumerable<TipoEquipeDto> ToDtoList(this IEnumerable<TipoEquipe> entities)
        {
            if (entities == null)
                return Enumerable.Empty<TipoEquipeDto>();

            return entities.Select(entity => entity.ToDto());
        }

        public static void UpdateFromDto(this TipoEquipe entity, TipoEquipeDto dto)
        {
            entity.CdTipoEquipe = dto.CdTipoEquipe;
            entity.NmTipoEquipe = dto.NmTipoEquipe;
        }
    }
}
