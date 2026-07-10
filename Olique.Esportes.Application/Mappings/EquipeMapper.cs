using Olique.Esportes.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Olique.Esportes.Application
{
    public static class EquipeMapper
    {
        public static Equipe ToEntity(this EquipeDto dto)
        {
            if (dto == null) return null!;

            return new Equipe
            {
                CdEquipe = dto.CdEquipe,
                CdTipoEquipe = dto.CdTipoEquipe,
                CdPais = dto.CdPais,
                CdSubDivisaoPais = dto.CdSubDivisaoPais,
                NmEquipe = dto.NmEquipe,
                SgEquipe = dto.SgEquipe,
                DtFundacao = dto.DtFundacao.HasValue
                    ? DateTime.SpecifyKind(dto.DtFundacao.Value, DateTimeKind.Utc)
                    : null,
                FlAtivo = dto.FlAtivo
            };
        }

        public static EquipeDto ToDto(this Equipe entity)
        {
            if (entity == null) return null!;

            return new EquipeDto
            {
                CdEquipe = entity.CdEquipe,
                CdTipoEquipe = entity.CdTipoEquipe,
                CdPais = entity.CdPais,
                CdSubDivisaoPais = entity.CdSubDivisaoPais,
                NmEquipe = entity.NmEquipe,
                SgEquipe = entity.SgEquipe,
                DtFundacao = entity.DtFundacao.HasValue
                    ? DateTime.SpecifyKind(entity.DtFundacao.Value, DateTimeKind.Unspecified)
                    : null,
                FlAtivo = entity.FlAtivo,
                TipoEquipe = entity.TipoEquipe != null ? TipoEquipeMapper.ToDto(entity.TipoEquipe) : null,
                Pais = entity.Pais != null ? PaisMapper.ToDto(entity.Pais) : null,
                SubDivisaoPais = entity.SubDivisaoPais != null ? SubDivisaoPaisMapper.ToDto(entity.SubDivisaoPais) : null
            };
        }

        public static IEnumerable<Equipe> ToEntityList(this IEnumerable<EquipeDto> dtos)
        {
            if (dtos == null)
                return Enumerable.Empty<Equipe>();

            return dtos.Select(dto => dto.ToEntity());
        }

        public static IEnumerable<EquipeDto> ToDtoList(this IEnumerable<Equipe> entities)
        {
            if (entities == null)
                return Enumerable.Empty<EquipeDto>();

            return entities.Select(entity => entity.ToDto());
        }

        public static void UpdateFromDto(this Equipe entity, EquipeDto dto)
        {
            if (entity == null || dto == null) return;

            entity.CdEquipe = dto.CdEquipe;
            entity.CdTipoEquipe = dto.CdTipoEquipe;
            entity.CdPais = dto.CdPais;
            entity.CdSubDivisaoPais = dto.CdSubDivisaoPais;
            entity.NmEquipe = dto.NmEquipe;
            entity.SgEquipe = dto.SgEquipe;
            entity.DtFundacao = dto.DtFundacao.HasValue
                    ? DateTime.SpecifyKind(dto.DtFundacao.Value, DateTimeKind.Utc)
                    : null;
            entity.FlAtivo = dto.FlAtivo;
        }
    }
}
