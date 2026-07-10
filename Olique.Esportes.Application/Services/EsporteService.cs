using Olique.Esportes.Domain;

namespace Olique.Esportes.Application
{
    public class EsporteService : IEsporteService
    {
        private readonly IEsporteRepository _esporteRepository;

        public EsporteService(IEsporteRepository esporteRepository)
        {
            _esporteRepository = esporteRepository;
        }

        public async Task<EsporteDto> AdicionarAsync(EsporteDto dto)
        {
            var entity = dto.ToEntity();

            await _esporteRepository.AddAsync(entity);
            await _esporteRepository.SaveChangesAsync();

            return entity.ToDto();
        }

        public async Task AtualizarAsync(EsporteDto dto)
        {
            var existing = await _esporteRepository.GetByIdAsync(dto.CdEsporte);

            if (existing == null)
                throw new KeyNotFoundException("Esporte não encontrado.");

            existing.UpdateFromDto(dto);

            await _esporteRepository.UpdateAsync(existing);
            await _esporteRepository.SaveChangesAsync();
        }

        public async Task ExcluirAsync(int id)
        {
            var entity = await _esporteRepository.GetByIdAsync(id);

            if (entity == null)
                throw new KeyNotFoundException("Esporte não encontrado.");

            await _esporteRepository.DeleteAsync(entity);
            await _esporteRepository.SaveChangesAsync();
        }

        public async Task<bool> ExisteAsync(int id)
        {
            var entity = await _esporteRepository.GetByIdAsync(id);
            return entity != null;
        }

        public async Task<EsporteDto?> ObterPorIdAsync(int id)
        {
            var entity = await _esporteRepository.GetByIdAsync(id);

            if (entity == null)
                return null;

            return entity.ToDto();
        }

        public async Task<IEnumerable<EsporteDto>> ObterTodosAsync()
        {
            var entities = await _esporteRepository.GetAllAsync();

            if (entities == null)
                return Enumerable.Empty<EsporteDto>();

            return entities.ToDtoList();
        }
    }
}
