using Olique.Esportes.Domain;

namespace Olique.Esportes.Application
{
    public class FaseService : IFaseService
    {
        private readonly IFaseRepository _faseRepository;

        public FaseService(IFaseRepository faseRepository)
        {
            _faseRepository = faseRepository;
        }

        public async Task<FaseDto> AdicionarAsync(FaseDto dto)
        {
            var entity = dto.ToEntity();

            await _faseRepository.AddAsync(entity);
            await _faseRepository.SaveChangesAsync();

            return entity.ToDto();
        }

        public async Task AtualizarAsync(FaseDto dto)
        {
            var existing = await _faseRepository.GetByIdAsync(dto.CdFase);

            if (existing == null)
                throw new KeyNotFoundException("Fase não encontrada.");

            existing.UpdateFromDto(dto);

            await _faseRepository.UpdateAsync(existing);
            await _faseRepository.SaveChangesAsync();
        }

        public async Task ExcluirAsync(int id)
        {
            var entity = await _faseRepository.GetByIdAsync(id);

            if (entity == null)
                throw new KeyNotFoundException("Fase não encontrada.");

            await _faseRepository.DeleteAsync(entity);
            await _faseRepository.SaveChangesAsync();
        }

        public async Task<bool> ExisteAsync(int id)
        {
            var entity = await _faseRepository.GetByIdAsync(id);
            return entity != null;
        }

        public async Task<FaseDto?> ObterPorIdAsync(int id)
        {
            var entity = await _faseRepository.GetByIdAsync(id);

            if (entity == null)
                return null;

            return entity.ToDto();
        }

        public async Task<IEnumerable<FaseDto>> ObterTodosAsync()
        {
            var entities = await _faseRepository.GetAllAsync();

            if (entities == null)
                return Enumerable.Empty<FaseDto>();

            return entities.ToDtoList();
        }
    }
}
