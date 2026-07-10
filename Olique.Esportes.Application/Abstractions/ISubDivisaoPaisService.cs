namespace Olique.Esportes.Application
{
    public interface ISubDivisaoPaisService : IBaseService<SubDivisaoPaisDto>
    {
        Task<IEnumerable<SubDivisaoPaisDto>> ObterPorPaisAsync(int cdPais);
    }
}
