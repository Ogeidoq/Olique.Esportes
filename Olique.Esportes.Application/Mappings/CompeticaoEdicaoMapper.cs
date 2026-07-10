using Olique.Esportes.Domain;

namespace Olique.Esportes.Application
{
    public static class CompeticaoEdicaoMapper
    {
        public static CompeticaoEdicao ToEntity(this CompeticaoEdicaoDto dto)
        {
            if (dto == null) return null!;

            return new CompeticaoEdicao
            {
                CdCompeticaoEdicao = dto.CdCompeticaoEdicao,
                CdCompeticao = dto.CdCompeticao,
                NmEdicao = dto.NmEdicao,
                DtInicio = dto.DtInicio.HasValue
                    ? DateTime.SpecifyKind(dto.DtInicio.Value, DateTimeKind.Utc)
                    : null,
                DtFim = dto.DtFim.HasValue
                    ? DateTime.SpecifyKind(dto.DtFim.Value, DateTimeKind.Utc)
                    : null,
                FlEncerrado = dto.FlEncerrado
            };
        }

        public static CompeticaoEdicaoDto ToDto(this CompeticaoEdicao entity)
        {
            if (entity == null) return null!;

            return new CompeticaoEdicaoDto
            {
                CdCompeticaoEdicao = entity.CdCompeticaoEdicao,
                CdCompeticao = entity.CdCompeticao,
                NmCompeticao = entity.Competicao?.NmCompeticao ?? string.Empty,
                NmEdicao = entity.NmEdicao,
                DtInicio = entity.DtInicio.HasValue
                    ? DateTime.SpecifyKind(entity.DtInicio.Value, DateTimeKind.Unspecified)
                    : null,
                DtFim = entity.DtFim.HasValue
                    ? DateTime.SpecifyKind(entity.DtFim.Value, DateTimeKind.Unspecified)
                    : null,
                FlEncerrado = entity.FlEncerrado,
            };
        }

        public static IEnumerable<CompeticaoEdicao> ToEntityList(this IEnumerable<CompeticaoEdicaoDto> dtos)
        {
            if (dtos == null)
                return Enumerable.Empty<CompeticaoEdicao>();

            return dtos.Select(dto => dto.ToEntity());
        }

        public static IEnumerable<CompeticaoEdicaoDto> ToDtoList(this IEnumerable<CompeticaoEdicao> entities)
        {
            if (entities == null)
                return Enumerable.Empty<CompeticaoEdicaoDto>();

            return entities.Select(entity => entity.ToDto());
        }

        public static void UpdateFromDto(this CompeticaoEdicao entity, CompeticaoEdicaoDto dto)
        {
            if (entity == null || dto == null) return;

            entity.CdCompeticaoEdicao = dto.CdCompeticaoEdicao;
            entity.CdCompeticao = dto.CdCompeticao;
            entity.NmEdicao = dto.NmEdicao;
            entity.DtInicio = dto.DtInicio.HasValue
                ? DateTime.SpecifyKind(dto.DtInicio.Value, DateTimeKind.Utc)
                : null;
            entity.DtFim = dto.DtFim.HasValue
                ? DateTime.SpecifyKind(dto.DtFim.Value, DateTimeKind.Utc)
                : null;
            entity.FlEncerrado = dto.FlEncerrado;
        }
    }
}
