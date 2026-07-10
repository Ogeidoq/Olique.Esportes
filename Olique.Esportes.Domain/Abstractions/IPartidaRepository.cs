namespace Olique.Esportes.Domain
{
    public interface IPartidaRepository : IBaseRepository<Partida>
    {
        Task<Partida> ObterPorIdWithReferencesAsync(int id);
        Task<IEnumerable<Partida>> GetAllWithReferencesAsync();

        Task CriarPartidaAsync(Partida partida);
        Task AtualizarPartidaAsync(Partida partida);
        Task ExcluirPartidaAsync(int cdPartida);

        Task AdicionarDetalheAsync(PartidaDetalhe detalhe);
        Task AtualizarDetalheAsync(PartidaDetalhe detalhe);
        Task ExcluirDetalheAsync(int cdPartidaDetalhe);
    }
}
