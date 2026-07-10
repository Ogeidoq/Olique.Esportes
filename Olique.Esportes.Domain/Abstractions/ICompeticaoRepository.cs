namespace Olique.Esportes.Domain
{
    public interface ICompeticaoRepository : IBaseRepository<Competicao>
    {
        Task<Competicao> ObterPorIdWithReferencesAsync(int id);
        Task<IEnumerable<Competicao>> GetAllWithReferencesAsync();
    }
}
