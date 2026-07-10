using Olique.Esportes.Domain;

namespace Olique.Esportes.Application
{
    public class EquipeService : IEquipeService
    {
        private readonly IEquipeRepository _equipeRepository;

        public EquipeService(IEquipeRepository equipeRepository)
        {
            _equipeRepository = equipeRepository;
        }

        public async Task<EquipeDto> AdicionarAsync(EquipeDto dto)
        {
            var entity = dto.ToEntity();

            await _equipeRepository.AddAsync(entity);
            await _equipeRepository.SaveChangesAsync();

            return entity.ToDto();
        }

        public async Task ExcluirAsync(int cdEquipe)
        {
            var equipe = await _equipeRepository.GetByIdAsync(cdEquipe);
            if (equipe == null)
                throw new KeyNotFoundException("Equipe não encontrada.");

            await _equipeRepository.DeleteAsync(equipe);
            await _equipeRepository.SaveChangesAsync();
        }

        public async Task<bool> ExisteAsync(int id)
        {
            var equipe = await _equipeRepository.GetByIdAsync(id);
            return equipe != null;
        }

        public async Task<EquipeDto?> ObterPorIdAsync(int id)
        {
            var entity = await _equipeRepository.ObterPorIdWithReferencesAsync(id);

            if (entity == null)
                return null;

            return entity.ToDto();
        }

        public async Task<IEnumerable<EquipeDto>> ObterTodosAsync()
        {
            var entities = await _equipeRepository.GetAllWithReferencesAsync();

            if (entities == null)
                return Enumerable.Empty<EquipeDto>();

            return entities.ToDtoList();
        }

        public async Task AtualizarAsync(EquipeDto dto)
        {
            var existing = await _equipeRepository.GetByIdAsync(dto.CdEquipe);

            if (existing == null)
                throw new KeyNotFoundException("Subdivisão não encontrada.");

            existing.UpdateFromDto(dto);

            await _equipeRepository.UpdateAsync(existing);
            await _equipeRepository.SaveChangesAsync();
        }
    }
}
