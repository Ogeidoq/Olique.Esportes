using Olique.Esportes.Domain;

namespace Olique.Esportes.Application
{
    public class PartidaService : IPartidaService
    {
        private readonly IPartidaRepository _partidaRepository;

        public PartidaService(IPartidaRepository partidaRepository)
        {
            _partidaRepository = partidaRepository;
        }

        public async Task<PartidaDto> AdicionarAsync(PartidaDto dto)
        {
            var entity = dto.ToEntity();

            await _partidaRepository.CriarPartidaAsync(entity);

            return entity.ToDto();
        }

        public async Task AtualizarAsync(PartidaDto dto)
        {
            var existing = await _partidaRepository.ObterPorIdWithReferencesAsync(dto.CdPartida);

            if (existing == null)
                throw new KeyNotFoundException("Partida não encontrada.");

            existing.UpdateFromDto(dto);

            // Atualiza a coleção de detalhes
            existing.Detalhes.Clear();

            foreach (var detalhe in dto.Detalhes)
            {
                existing.Detalhes.Add(detalhe.ToEntity());
            }

            await _partidaRepository.AtualizarPartidaAsync(existing);
        }

        public async Task ExcluirAsync(int cdPartida)
        {
            var partida = await _partidaRepository.ObterPorIdWithReferencesAsync(cdPartida);

            if (partida == null)
                throw new KeyNotFoundException("Partida não encontrada.");

            await _partidaRepository.ExcluirPartidaAsync(cdPartida);
        }

        public async Task<bool> ExisteAsync(int id)
        {
            var partida = await _partidaRepository.GetByIdAsync(id);
            return partida != null;
        }

        public async Task<PartidaDto?> ObterPorIdAsync(int id)
        {
            var entity = await _partidaRepository.ObterPorIdWithReferencesAsync(id);

            if (entity == null)
                return null;

            return entity.ToDto();
        }

        public async Task<IEnumerable<PartidaDto>> ObterTodosAsync()
        {
            var entities = await _partidaRepository.GetAllWithReferencesAsync();

            if (entities == null)
                return Enumerable.Empty<PartidaDto>();

            return entities.ToDtoList();
        }
    }
}
