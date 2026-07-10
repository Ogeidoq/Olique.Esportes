namespace Olique.Esportes.Application
{
    public interface IBaseService<T> where T : class
    {
        Task<IEnumerable<T>> ObterTodosAsync();

        Task<T?> ObterPorIdAsync(int id);

        Task<T> AdicionarAsync(T dto);

        Task AtualizarAsync(T dto);

        Task ExcluirAsync(int id);

        Task<bool> ExisteAsync(int id);
    }
}
