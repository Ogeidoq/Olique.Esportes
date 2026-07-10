using Microsoft.EntityFrameworkCore;
using Olique.Esportes.Domain;

namespace Olique.Esportes.Infrastructure
{
    public class EquipeRepository : BaseRepository<Equipe>, IEquipeRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public EquipeRepository(IDbContextFactory<ApplicationDbContext> contextFactory)
            : base(contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<IEnumerable<Equipe>> GetAllWithReferencesAsync()
        {
            await using var context = _contextFactory.CreateDbContext();

            return await context.Equipes!
                .Include(x => x.TipoEquipe)
                .Include(x => x.Pais)
                .Include(x => x.SubDivisaoPais)
                .ToListAsync();
        }

        public async Task<Equipe> ObterPorIdWithReferencesAsync(int id)
        {
            await using var context = _contextFactory.CreateDbContext();

            return await context.Equipes!
                .Include(x => x.TipoEquipe)
                .Include(x => x.Pais)
                .Include(x => x.SubDivisaoPais)
                .SingleAsync(x => x.CdEquipe == id);
        }
    }
}
