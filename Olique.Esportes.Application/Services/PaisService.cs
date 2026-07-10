using Olique.Esportes.Domain;

namespace Olique.Esportes.Application
{
    public class PaisService : IPaisService
    {
        private readonly IPaisRepository _paisRepository;

        public PaisService(IPaisRepository paisRepository)
        {
            _paisRepository = paisRepository;
        }

        public async Task<PaisDto> AdicionarAsync(PaisDto dto)
        {
            var entity = dto.ToEntity();

            await _paisRepository.AddAsync(entity);
            await _paisRepository.SaveChangesAsync();

            return entity.ToDto();
        }

        public async Task AtualizarAsync(PaisDto dto)
        {
            var existing = await _paisRepository.GetByIdAsync(dto.CdPais);

            if (existing == null)
                throw new KeyNotFoundException("País não encontrado.");

            existing.UpdateFromDto(dto);

            await _paisRepository.UpdateAsync(existing);
            await _paisRepository.SaveChangesAsync();
        }

        public async Task ExcluirAsync(int id)
        {
            var entity = await _paisRepository.GetByIdAsync(id);
            if (entity == null)
                throw new KeyNotFoundException("País não encontrado.");

            await _paisRepository.DeleteAsync(entity);
            await _paisRepository.SaveChangesAsync();
        }

        public async Task<bool> ExisteAsync(int id)
        {
            var entity = await _paisRepository.GetByIdAsync(id);
            return entity != null;
        }

        public async Task<PaisDto?> ObterPorIdAsync(int id)
        {
            var entity = await _paisRepository.GetByIdAsync(id);

            if (entity == null)
                return null;

            return entity.ToDto();
        }

        public async Task<IEnumerable<PaisDto>> ObterTodosAsync()
        {
            var entities = await _paisRepository.GetAllAsync();

            if (entities == null)
                return Enumerable.Empty<PaisDto>();

            return entities.ToDtoList();
        }
    }
}
