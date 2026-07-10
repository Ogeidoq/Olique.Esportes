using Microsoft.EntityFrameworkCore;
using Olique.Esportes.Domain;

namespace Olique.Esportes.Infrastructure
{
    public class CompeticaoEdicaoRepository : BaseRepository<CompeticaoEdicao>, ICompeticaoEdicaoRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
        public CompeticaoEdicaoRepository(IDbContextFactory<ApplicationDbContext> contextFactory)
            : base(contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<IEnumerable<CompeticaoEdicao>> GetAllWithReferencesAsync()
        {
            await using var context = _contextFactory.CreateDbContext();

            return await context.CompeticaoEdicoes!
                .Include(x => x.Competicao)
                .ToListAsync();
        }

        public async Task<CompeticaoEdicao> ObterPorIdWithReferencesAsync(int id)
        {
            await using var context = _contextFactory.CreateDbContext();

            return await context.CompeticaoEdicoes!
                .Include(x => x.Competicao)
                .SingleAsync(x => x.CdCompeticaoEdicao == id);
        }
    }
}
