namespace Olique.Esportes.Domain
{
    public interface IEquipeRepository : IBaseRepository<Equipe>
    {
        Task<Equipe> ObterPorIdWithReferencesAsync(int id);
        Task<IEnumerable<Equipe>> GetAllWithReferencesAsync();
    }
}
