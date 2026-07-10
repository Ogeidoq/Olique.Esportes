using Microsoft.EntityFrameworkCore;
using Olique.Esportes.Domain;

namespace Olique.Esportes.Infrastructure
{
    public class SubDivisaoPaisRepository : BaseRepository<SubDivisaoPais>, ISubDivisaoPaisRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public SubDivisaoPaisRepository(IDbContextFactory<ApplicationDbContext> contextFactory)
            : base(contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<IEnumerable<SubDivisaoPais>> GetAllWithReferencesAsync()
        {
            await using var context = _contextFactory.CreateDbContext();
            return await context.SubDivisoesPais!
                .Include(x => x.Pais)
                .Include(x => x.TipoSubDivisao)
                .ToListAsync();
        }

        public async Task<SubDivisaoPais> ObterPorIdWithReferencesAsync(int id)
        {
            await using var context = _contextFactory.CreateDbContext();

            return await context.SubDivisoesPais!
                .Include(x => x.Pais)
                .Include(x => x.TipoSubDivisao)
                .SingleAsync(x => x.CdSubDivisaoPais == id);
        }

        public async Task<IEnumerable<SubDivisaoPais>> ObterPorPaisAsync(int cdPais)
        {
            await using var context = _contextFactory.CreateDbContext();

            return await context.SubDivisoesPais!
                .Where(x => x.CdPais == cdPais)
                .Include(x => x.Pais)
                .Include(x => x.TipoSubDivisao)
                .ToListAsync();
        }
    }
}
