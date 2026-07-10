using Olique.Esportes.Domain;

namespace Olique.Esportes.Application
{
    public static class PartidaMapper
    {
        public static Partida ToEntity(this PartidaDto dto)
        {
            if (dto == null) return null!;

            return new Partida
            {
                CdPartida = dto.CdPartida,
                CdCompeticaoEdicao = dto.CdCompeticaoEdicao,
                CdFase = dto.CdFase,
                CdEquipeMandante = dto.CdEquipeMandante,
                CdEquipeVisitante = dto.CdEquipeVisitante,
                NmGrupo = dto.NmGrupo,
                NrRodada = dto.NrRodada,
                DtPartida = dto.DtPartida,
                NrGolsMandante = dto.NrGolsMandante,
                NrGolsVisitante = dto.NrGolsVisitante,
                NrGolsProrrogacaoMandante = dto.NrGolsProrrogacaoMandante,
                NrGolsProrrogacaoVisitante = dto.NrGolsProrrogacaoVisitante,
                NrPenaltisMandante = dto.NrPenaltisMandante,
                NrPenaltisVisitante = dto.NrPenaltisVisitante,
                FlHouveProrrogacao = dto.FlHouveProrrogacao,
                FlHouvePenaltis = dto.FlHouvePenaltis,
                FlEncerrada = dto.FlEncerrada,

                Detalhes = dto.Detalhes != null
                    ? dto.Detalhes.ToEntityList().ToList()
                    : new List<PartidaDetalhe>()
            };
        }

        public static PartidaDto ToDto(this Partida entity)
        {
            if (entity == null) return null!;

            return new PartidaDto
            {
                CdPartida = entity.CdPartida,
                CdCompeticaoEdicao = entity.CdCompeticaoEdicao,
                CdFase = entity.CdFase,
                CdEquipeMandante = entity.CdEquipeMandante,
                CdEquipeVisitante = entity.CdEquipeVisitante,
                NmGrupo = entity.NmGrupo,
                NrRodada = entity.NrRodada,
                DtPartida = entity.DtPartida,
                NrGolsMandante = entity.NrGolsMandante,
                NrGolsVisitante = entity.NrGolsVisitante,
                NrGolsProrrogacaoMandante = entity.NrGolsProrrogacaoMandante,
                NrGolsProrrogacaoVisitante = entity.NrGolsProrrogacaoVisitante,
                NrPenaltisMandante = entity.NrPenaltisMandante,
                NrPenaltisVisitante = entity.NrPenaltisVisitante,
                FlHouveProrrogacao = entity.FlHouveProrrogacao,
                FlHouvePenaltis = entity.FlHouvePenaltis,
                FlEncerrada = entity.FlEncerrada,

                CompeticaoEdicao = entity.CompeticaoEdicao?.ToDto(),
                Fase = entity.Fase?.ToDto(),
                EquipeMandante = entity.EquipeMandante?.ToDto(),
                EquipeVisitante = entity.EquipeVisitante?.ToDto(),

                Detalhes = entity.Detalhes != null
                    ? entity.Detalhes.ToDtoList().ToList()
                    : new List<PartidaDetalheDto>()
            };
        }

        public static IEnumerable<Partida> ToEntityList(this IEnumerable<PartidaDto> dtos)
        {
            if (dtos == null)
                return Enumerable.Empty<Partida>();

            return dtos.Select(dto => dto.ToEntity());
        }

        public static IEnumerable<PartidaDto> ToDtoList(this IEnumerable<Partida> entities)
        {
            if (entities == null)
                return Enumerable.Empty<PartidaDto>();

            return entities.Select(entity => entity.ToDto());
        }

        public static void UpdateFromDto(this Partida entity, PartidaDto dto)
        {
            if (entity == null || dto == null) return;

            entity.CdCompeticaoEdicao = dto.CdCompeticaoEdicao;
            entity.CdFase = dto.CdFase;
            entity.CdEquipeMandante = dto.CdEquipeMandante;
            entity.CdEquipeVisitante = dto.CdEquipeVisitante;
            entity.NmGrupo = dto.NmGrupo;
            entity.NrRodada = dto.NrRodada;
            entity.DtPartida = dto.DtPartida;
            entity.NrGolsMandante = dto.NrGolsMandante;
            entity.NrGolsVisitante = dto.NrGolsVisitante;
            entity.NrGolsProrrogacaoMandante = dto.NrGolsProrrogacaoMandante;
            entity.NrGolsProrrogacaoVisitante = dto.NrGolsProrrogacaoVisitante;
            entity.NrPenaltisMandante = dto.NrPenaltisMandante;
            entity.NrPenaltisVisitante = dto.NrPenaltisVisitante;
            entity.FlHouveProrrogacao = dto.FlHouveProrrogacao;
            entity.FlHouvePenaltis = dto.FlHouvePenaltis;
            entity.FlEncerrada = dto.FlEncerrada;
        }
    }
}
