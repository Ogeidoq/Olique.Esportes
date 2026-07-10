using Olique.Esportes.Domain;

namespace Olique.Esportes.Application
{
    public class CompeticaoEdicaoService : ICompeticaoEdicaoService
    {
        private readonly ICompeticaoEdicaoRepository _competicaoEdicaoRepository;

        public CompeticaoEdicaoService(ICompeticaoEdicaoRepository competicaoEdicaoRepository)
        {
            _competicaoEdicaoRepository = competicaoEdicaoRepository;
        }

        public async Task<CompeticaoEdicaoDto> AdicionarAsync(CompeticaoEdicaoDto dto)
        {
            var entity = dto.ToEntity();

            await _competicaoEdicaoRepository.AddAsync(entity);
            await _competicaoEdicaoRepository.SaveChangesAsync();

            return entity.ToDto();
        }

        public async Task ExcluirAsync(int cdCompeticaoEdicao)
        {
            var edicao = await _competicaoEdicaoRepository.GetByIdAsync(cdCompeticaoEdicao);
            if (edicao == null)
                throw new KeyNotFoundException("Edição da competição não encontrada.");

            await _competicaoEdicaoRepository.DeleteAsync(edicao);
            await _competicaoEdicaoRepository.SaveChangesAsync();
        }

        public async Task<bool> ExisteAsync(int id)
        {
            var edicao = await _competicaoEdicaoRepository.GetByIdAsync(id);
            return edicao != null;
        }

        public async Task<CompeticaoEdicaoDto?> ObterPorIdAsync(int id)
        {
            var entity = await _competicaoEdicaoRepository.ObterPorIdWithReferencesAsync(id);

            if (entity == null)
                return null;

            return entity.ToDto();
        }

        public async Task<IEnumerable<CompeticaoEdicaoDto>> ObterTodosAsync()
        {
            var entities = await _competicaoEdicaoRepository.GetAllWithReferencesAsync();

            if (entities == null)
                return Enumerable.Empty<CompeticaoEdicaoDto>();

            return entities.ToDtoList();
        }

        public async Task AtualizarAsync(CompeticaoEdicaoDto dto)
        {
            var existing = await _competicaoEdicaoRepository.GetByIdAsync(dto.CdCompeticaoEdicao);

            if (existing == null)
                throw new KeyNotFoundException("Edição da competição não encontrada.");

            existing.UpdateFromDto(dto);

            await _competicaoEdicaoRepository.UpdateAsync(existing);
            await _competicaoEdicaoRepository.SaveChangesAsync();
        }
    }
}
