using Olique.Esportes.Domain;

namespace Olique.Esportes.Application
{
    public class CompeticaoService : ICompeticaoService
    {
        private readonly ICompeticaoRepository _competicaoRepository;

        public CompeticaoService(ICompeticaoRepository competicaoRepository)
        {
            _competicaoRepository = competicaoRepository;
        }

        public async Task<CompeticaoDto> AdicionarAsync(CompeticaoDto dto)
        {
            var entity = dto.ToEntity();

            await _competicaoRepository.AddAsync(entity);
            await _competicaoRepository.SaveChangesAsync();

            return entity.ToDto();
        }

        public async Task ExcluirAsync(int cdCompeticao)
        {
            var competicao = await _competicaoRepository.GetByIdAsync(cdCompeticao);
            if (competicao == null)
                throw new KeyNotFoundException("Competição não encontrada.");

            await _competicaoRepository.DeleteAsync(competicao);
            await _competicaoRepository.SaveChangesAsync();
        }

        public async Task<bool> ExisteAsync(int id)
        {
            var competicao = await _competicaoRepository.GetByIdAsync(id);
            return competicao != null;
        }

        public async Task<CompeticaoDto?> ObterPorIdAsync(int id)
        {
            // Seguindo o padrão de buscar com os Includes necessários (Esporte, Pais, Edicoes, etc.)
            var entity = await _competicaoRepository.ObterPorIdWithReferencesAsync(id);

            if (entity == null)
                return null;

            return entity.ToDto();
        }

        public async Task<IEnumerable<CompeticaoDto>> ObterTodosAsync()
        {
            var entities = await _competicaoRepository.GetAllWithReferencesAsync();

            if (entities == null)
                return Enumerable.Empty<CompeticaoDto>();

            return entities.ToDtoList();
        }

        public async Task AtualizarAsync(CompeticaoDto dto)
        {
            var existing = await _competicaoRepository.ObterPorIdWithReferencesAsync(dto.CdCompeticao);

            if (existing == null)
                throw new KeyNotFoundException("Competição não encontrada.");

            existing.UpdateFromDto(dto);

            await _competicaoRepository.UpdateAsync(existing);
            await _competicaoRepository.SaveChangesAsync();
        }
    }
}
