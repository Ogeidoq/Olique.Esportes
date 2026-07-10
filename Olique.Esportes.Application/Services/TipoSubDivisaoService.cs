using Olique.Esportes.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Olique.Esportes.Application
{
    public class TipoSubDivisaoService : ITipoSubDivisaoService
    {
        private readonly ITipoSubDivisaoRepository _tipoSubDivisaoRepository;

        public TipoSubDivisaoService(ITipoSubDivisaoRepository tipoSubDivisaoRepository)
        {
            _tipoSubDivisaoRepository = tipoSubDivisaoRepository;
        }

        public async Task<TipoSubDivisaoDto> AdicionarAsync(TipoSubDivisaoDto dto)
        {
            var entity = dto.ToEntity();

            await _tipoSubDivisaoRepository.AddAsync(entity);
            await _tipoSubDivisaoRepository.SaveChangesAsync();

            return entity.ToDto();
        }

        public async Task AtualizarAsync(TipoSubDivisaoDto dto)
        {
            var existing = await _tipoSubDivisaoRepository.GetByIdAsync(dto.CdTipoSubDivisao);

            if (existing == null)
                throw new KeyNotFoundException("Tipo Subdivisão não encontrada.");

            existing.UpdateFromDto(dto);

            await _tipoSubDivisaoRepository.UpdateAsync(existing);
            await _tipoSubDivisaoRepository.SaveChangesAsync();
        }

        public async Task ExcluirAsync(int cdPais)
        {
            var pais = await _tipoSubDivisaoRepository.GetByIdAsync(cdPais);
            if (pais == null)
                throw new KeyNotFoundException("Tipo Subdivisão não encontrada.");

            await _tipoSubDivisaoRepository.DeleteAsync(pais);
            await _tipoSubDivisaoRepository.SaveChangesAsync();
        }

        public async Task<bool> ExisteAsync(int id)
        {
            var pais = await _tipoSubDivisaoRepository.GetByIdAsync(id);
            return pais != null;
        }

        public async Task<TipoSubDivisaoDto?> ObterPorIdAsync(int id)
        {
            var entity = await _tipoSubDivisaoRepository.GetByIdAsync(id);

            if (entity == null)
                return null;

            return entity.ToDto();
        }

        public async Task<IEnumerable<TipoSubDivisaoDto>> ObterTodosAsync()
        {
            var entities = await _tipoSubDivisaoRepository.GetAllAsync();

            if (entities == null)
                return Enumerable.Empty<TipoSubDivisaoDto>();

            return entities.ToDtoList();
        }
    }
}
