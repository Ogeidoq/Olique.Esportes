using Olique.Esportes.Domain;

namespace Olique.Esportes.Application
{
    public static class CompeticaoMapper
    {
        public static Competicao ToEntity(this CompeticaoDto dto)
        {
            if (dto == null) return null!;

            return new Competicao
            {
                CdCompeticao = dto.CdCompeticao,
                CdEsporte = dto.CdEsporte,
                CdTipoEquipe = dto.CdTipoEquipe,
                CdPais = dto.CdPais,
                CdSubDivisaoPais = dto.CdSubDivisaoPais,
                NmCompeticao = dto.NmCompeticao,
                FlAtivo = dto.FlAtivo
            };
        }

        public static CompeticaoDto ToDto(this Competicao entity)
        {
            if (entity == null) return null!;

            return new CompeticaoDto
            {
                CdCompeticao = entity.CdCompeticao,
                CdEsporte = entity.CdEsporte,
                CdPais = entity.CdPais,
                CdTipoEquipe = entity.CdTipoEquipe,
                CdSubDivisaoPais = entity.CdSubDivisaoPais,
                NmCompeticao = entity.NmCompeticao,
                FlAtivo = entity.FlAtivo,
                Esporte = entity.Esporte != null ? entity.Esporte.ToDto() : null,
                TipoEquipe = entity.TipoEquipe != null ? entity.TipoEquipe.ToDto() : null,
                Pais = entity.Pais != null ? entity.Pais.ToDto() : null,
                SubDivisaoPais = entity.SubDivisaoPais != null ? entity.SubDivisaoPais.ToDto() : null,

                // Mapeia a lista de edições se ela tiver sido carregada do banco
                Edicoes = entity.Edicoes != null
                    ? entity.Edicoes.ToDtoList().ToList()
                    : new List<CompeticaoEdicaoDto>()
            };
        }

        public static IEnumerable<Competicao> ToEntityList(this IEnumerable<CompeticaoDto> dtos)
        {
            if (dtos == null)
                return Enumerable.Empty<Competicao>();

            return dtos.Select(dto => dto.ToEntity());
        }

        public static IEnumerable<CompeticaoDto> ToDtoList(this IEnumerable<Competicao> entities)
        {
            if (entities == null)
                return Enumerable.Empty<CompeticaoDto>();

            return entities.Select(entity => entity.ToDto());
        }

        public static void UpdateFromDto(this Competicao entity, CompeticaoDto dto)
        {
            if (entity == null || dto == null) return;

            entity.CdCompeticao = dto.CdCompeticao;
            entity.CdEsporte = dto.CdEsporte;
            entity.CdTipoEquipe = dto.CdTipoEquipe;
            entity.CdPais = dto.CdPais;
            entity.CdSubDivisaoPais = dto.CdSubDivisaoPais;
            entity.NmCompeticao = dto.NmCompeticao;
            entity.FlAtivo = dto.FlAtivo;
        }
    }
}
