using Olique.Esportes.Domain;

namespace Olique.Esportes.Application
{
    public class SubDivisaoPaisService : ISubDivisaoPaisService
    {
        private readonly ISubDivisaoPaisRepository _subDivisaoPaisRepository;

        public SubDivisaoPaisService(ISubDivisaoPaisRepository subDivisaoPaisRepository)
        {
            _subDivisaoPaisRepository = subDivisaoPaisRepository;
        }
        public async Task<SubDivisaoPaisDto> AdicionarAsync(SubDivisaoPaisDto dto)
        {
            var entity = dto.ToEntity();

            await _subDivisaoPaisRepository.AddAsync(entity);
            await _subDivisaoPaisRepository.SaveChangesAsync();

            return entity.ToDto();
        }

        public async Task AtualizarAsync(SubDivisaoPaisDto dto)
        {
            var existing = await _subDivisaoPaisRepository.GetByIdAsync(dto.CdSubDivisaoPais);

            if (existing == null)
                throw new KeyNotFoundException("Subdivisão não encontrada.");

            existing.UpdateFromDto(dto);

            await _subDivisaoPaisRepository.UpdateAsync(existing);
            await _subDivisaoPaisRepository.SaveChangesAsync();
        }

        public async Task ExcluirAsync(int cdPais)
        {
            var pais = await _subDivisaoPaisRepository.GetByIdAsync(cdPais);
            if (pais == null)
                throw new KeyNotFoundException("Subdivisão não encontrada.");

            await _subDivisaoPaisRepository.DeleteAsync(pais);
            await _subDivisaoPaisRepository.SaveChangesAsync();
        }

        public async Task<bool> ExisteAsync(int id)
        {
            var pais = await _subDivisaoPaisRepository.GetByIdAsync(id);
            return pais != null;
        }

        public async Task<SubDivisaoPaisDto?> ObterPorIdAsync(int id)
        {
            var entity = await _subDivisaoPaisRepository.ObterPorIdWithReferencesAsync(id);

            if (entity == null)
                return null;

            return entity.ToDto();
        }

        public async Task<IEnumerable<SubDivisaoPaisDto>> ObterPorPaisAsync(int cdPais)
        {
            var entities = await _subDivisaoPaisRepository.ObterPorPaisAsync(cdPais);

            if (entities == null)
                return Enumerable.Empty<SubDivisaoPaisDto>();

            return entities.ToDtoList();
        }

        public async Task<IEnumerable<SubDivisaoPaisDto>> ObterTodosAsync()
        {
            var entities = await _subDivisaoPaisRepository.GetAllWithReferencesAsync();

            if (entities == null)
                return Enumerable.Empty<SubDivisaoPaisDto>();

            return entities.ToDtoList();
        }
    }
}
