using Olique.Esportes.Domain;

namespace Olique.Esportes.Application
{
    public static class FaseMapper
    {
        public static Fase ToEntity(this FaseDto dto)
        {
            return new Fase
            {
                CdFase = dto.CdFase,
                NmFase = dto.NmFase,
                FlAtivo = dto.FlAtivo
            };
        }

        public static FaseDto ToDto(this Fase entity)
        {
            return new FaseDto
            {
                CdFase = entity.CdFase,
                NmFase = entity.NmFase,
                FlAtivo = entity.FlAtivo
            };
        }

        public static IEnumerable<Fase> ToEntityList(this IEnumerable<FaseDto> dtos)
        {
            if (dtos == null)
                return Enumerable.Empty<Fase>();

            return dtos.Select(dto => dto.ToEntity());
        }

        public static IEnumerable<FaseDto> ToDtoList(this IEnumerable<Fase> entities)
        {
            if (entities == null)
                return Enumerable.Empty<FaseDto>();

            return entities.Select(entity => entity.ToDto());
        }

        public static void UpdateFromDto(this Fase entity, FaseDto dto)
        {
            entity.CdFase = dto.CdFase;
            entity.NmFase = dto.NmFase;
            entity.FlAtivo = dto.FlAtivo;
        }
    }
}
