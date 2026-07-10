using Microsoft.EntityFrameworkCore;
using Olique.Esportes.Domain;

namespace Olique.Esportes.Infrastructure
{
    public class CompeticaoRepository : BaseRepository<Competicao>, ICompeticaoRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
        public CompeticaoRepository(IDbContextFactory<ApplicationDbContext> contextFactory)
            : base(contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<IEnumerable<Competicao>> GetAllWithReferencesAsync()
        {
            await using var context = _contextFactory.CreateDbContext();

            return await context.Competicoes!
                .Include(x => x.Esporte)
                .Include(x => x.TipoEquipe)
                .Include(x => x.Pais)
                .Include(x => x.SubDivisaoPais)
                .ToListAsync();
        }

        public async Task<Competicao> ObterPorIdWithReferencesAsync(int id)
        {
            await using var context = _contextFactory.CreateDbContext();

            return await context.Competicoes!
                .Include(x => x.Esporte)
                .Include(x => x.TipoEquipe)
                .Include(x => x.Pais)
                .Include(x => x.SubDivisaoPais)
                .SingleAsync(x => x.CdCompeticao == id);
        }
    }
}
