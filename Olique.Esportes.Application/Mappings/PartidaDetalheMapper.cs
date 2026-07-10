using Olique.Esportes.Domain;

namespace Olique.Esportes.Application
{
    public static class PartidaDetalheMapper
    {
        public static PartidaDetalhe ToEntity(this PartidaDetalheDto dto)
        {
            if (dto == null) return null!;

            return new PartidaDetalhe
            {
                CdPartidaDetalhe = dto.CdPartidaDetalhe,
                CdPartida = dto.CdPartida,
                CdEquipe = dto.CdEquipe,
                NrFaltas = dto.NrFaltas,
                NrCartaoAmarelo = dto.NrCartaoAmarelo,
                NrCartaoVermelho = dto.NrCartaoVermelho,
                NrImpedimentos = dto.NrImpedimentos,
                NrEscanteios = dto.NrEscanteios,
                PcPosse = dto.PcPosse,
                NrChutesGol = dto.NrChutesGol,
                NrChutes = dto.NrChutes
            };
        }

        public static PartidaDetalheDto ToDto(this PartidaDetalhe entity)
        {
            if (entity == null) return null!;

            return new PartidaDetalheDto
            {
                CdPartidaDetalhe = entity.CdPartidaDetalhe,
                CdPartida = entity.CdPartida,
                CdEquipe = entity.CdEquipe,
                NrFaltas = entity.NrFaltas,
                NrCartaoAmarelo = entity.NrCartaoAmarelo,
                NrCartaoVermelho = entity.NrCartaoVermelho,
                NrImpedimentos = entity.NrImpedimentos,
                NrEscanteios = entity.NrEscanteios,
                PcPosse = entity.PcPosse,
                NrChutesGol = entity.NrChutesGol,
                NrChutes = entity.NrChutes,

                Equipe = entity.Equipe != null
                    ? entity.Equipe.ToDto()
                    : null
            };
        }

        public static IEnumerable<PartidaDetalhe> ToEntityList(this IEnumerable<PartidaDetalheDto> dtos)
        {
            if (dtos == null)
                return Enumerable.Empty<PartidaDetalhe>();

            return dtos.Select(dto => dto.ToEntity());
        }

        public static IEnumerable<PartidaDetalheDto> ToDtoList(this IEnumerable<PartidaDetalhe> entities)
        {
            if (entities == null)
                return Enumerable.Empty<PartidaDetalheDto>();

            return entities.Select(entity => entity.ToDto());
        }

        public static void UpdateFromDto(this PartidaDetalhe entity, PartidaDetalheDto dto)
        {
            if (entity == null || dto == null) return;

            entity.CdEquipe = dto.CdEquipe;
            entity.NrFaltas = dto.NrFaltas;
            entity.NrCartaoAmarelo = dto.NrCartaoAmarelo;
            entity.NrCartaoVermelho = dto.NrCartaoVermelho;
            entity.NrImpedimentos = dto.NrImpedimentos;
            entity.NrEscanteios = dto.NrEscanteios;
            entity.PcPosse = dto.PcPosse;
            entity.NrChutesGol = dto.NrChutesGol;
            entity.NrChutes = dto.NrChutes;
        }
    }
}
