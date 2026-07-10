namespace Olique.Esportes.Domain
{
    public interface ICompeticaoEdicaoRepository : IBaseRepository<CompeticaoEdicao>
    {
        Task<CompeticaoEdicao> ObterPorIdWithReferencesAsync(int id);
        Task<IEnumerable<CompeticaoEdicao>> GetAllWithReferencesAsync();
    }
}
