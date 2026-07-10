using Olique.Esportes.Domain;

namespace Olique.Esportes.Application
{
    public class TipoEquipeService : ITipoEquipeService
    {
        private readonly ITipoEquipeRepository _tipoEquipeRepository;

        public TipoEquipeService(ITipoEquipeRepository tipoEquipeRepository)
        {
            _tipoEquipeRepository = tipoEquipeRepository;
        }

        public async Task<TipoEquipeDto> AdicionarAsync(TipoEquipeDto dto)
        {
            var entity = dto.ToEntity();

            await _tipoEquipeRepository.AddAsync(entity);
            await _tipoEquipeRepository.SaveChangesAsync();

            return entity.ToDto();
        }

        public async Task AtualizarAsync(TipoEquipeDto dto)
        {
            var existing = await _tipoEquipeRepository.GetByIdAsync(dto.CdTipoEquipe);

            if (existing == null)
                throw new KeyNotFoundException("Tipo de equipe não encontrado.");

            existing.UpdateFromDto(dto);

            await _tipoEquipeRepository.UpdateAsync(existing);
            await _tipoEquipeRepository.SaveChangesAsync();
        }

        public async Task ExcluirAsync(int id)
        {
            var entity = await _tipoEquipeRepository.GetByIdAsync(id);

            if (entity == null)
                throw new KeyNotFoundException("Tipo de equipe não encontrado.");

            await _tipoEquipeRepository.DeleteAsync(entity);
            await _tipoEquipeRepository.SaveChangesAsync();
        }

        public async Task<bool> ExisteAsync(int id)
        {
            var entity = await _tipoEquipeRepository.GetByIdAsync(id);
            return entity != null;
        }

        public async Task<TipoEquipeDto?> ObterPorIdAsync(int id)
        {
            var entity = await _tipoEquipeRepository.GetByIdAsync(id);

            if (entity == null)
                return null;

            return entity.ToDto();
        }

        public async Task<IEnumerable<TipoEquipeDto>> ObterTodosAsync()
        {
            var entities = await _tipoEquipeRepository.GetAllAsync();

            if (entities == null)
                return Enumerable.Empty<TipoEquipeDto>();

            return entities.ToDtoList();
        }
    }
}
