using Olique.Esportes.Domain;

namespace Olique.Esportes.Application
{
    public static class SubDivisaoPaisMapper
    {
        public static SubDivisaoPais ToEntity(this SubDivisaoPaisDto dto)
        {
            return new SubDivisaoPais
            {
                CdSubDivisaoPais = dto.CdSubDivisaoPais,
                CdPais = dto.CdPais,
                NmSubDivisao = dto.NmSubDivisao,
                SgSubDivisao = dto.SgSubDivisao,
                CdTipoSubDivisao = dto.CdTipoSubDivisao,
                FlAtivo = dto.FlAtivo
            };
        }

        public static SubDivisaoPaisDto ToDto(this SubDivisaoPais entity)
        {
            return new SubDivisaoPaisDto
            {
                CdSubDivisaoPais = entity.CdSubDivisaoPais,
                CdPais = entity.CdPais,
                NmSubDivisao = entity.NmSubDivisao,
                SgSubDivisao = entity.SgSubDivisao,
                CdTipoSubDivisao = entity.CdTipoSubDivisao,
                FlAtivo = entity.FlAtivo,
                Pais = entity.Pais != null ? PaisMapper.ToDto(entity.Pais) : null,
                TipoSubDivisao = entity.TipoSubDivisao != null ? TipoSubDivisaoMapper.ToDto(entity.TipoSubDivisao) : null
            };
        }

        public static IEnumerable<SubDivisaoPais> ToEntityList(this IEnumerable<SubDivisaoPaisDto> dtos)
        {
            if (dtos == null)
                return Enumerable.Empty<SubDivisaoPais>();

            return dtos.Select(dto => dto.ToEntity());
        }

        public static IEnumerable<SubDivisaoPaisDto> ToDtoList(this IEnumerable<SubDivisaoPais> entities)
        {
            if (entities == null)
                return Enumerable.Empty<SubDivisaoPaisDto>();

            return entities.Select(entity => entity.ToDto());
        }

        public static void UpdateFromDto(this SubDivisaoPais entity, SubDivisaoPaisDto dto)
        {
            entity.CdSubDivisaoPais = dto.CdSubDivisaoPais;
            entity.CdPais = dto.CdPais;
            entity.NmSubDivisao = dto.NmSubDivisao;
            entity.SgSubDivisao = dto.SgSubDivisao;
            entity.CdTipoSubDivisao = dto.CdTipoSubDivisao;
            entity.FlAtivo = dto.FlAtivo;
        }
    }
}
