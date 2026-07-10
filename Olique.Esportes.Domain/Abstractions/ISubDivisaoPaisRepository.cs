namespace Olique.Esportes.Domain
{
    public interface ISubDivisaoPaisRepository : IBaseRepository<SubDivisaoPais>
    {
        Task<SubDivisaoPais> ObterPorIdWithReferencesAsync(int id);
        Task<IEnumerable<SubDivisaoPais>> GetAllWithReferencesAsync();
        Task<IEnumerable<SubDivisaoPais>> ObterPorPaisAsync(int cdPais);
    }
}
