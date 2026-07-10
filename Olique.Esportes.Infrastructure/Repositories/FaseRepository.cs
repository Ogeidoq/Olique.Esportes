using Microsoft.EntityFrameworkCore;
using Olique.Esportes.Domain;

namespace Olique.Esportes.Infrastructure
{
    public class FaseRepository : BaseRepository<Fase>, IFaseRepository
    {
        public FaseRepository(IDbContextFactory<ApplicationDbContext> contextFactory)
            : base(contextFactory)
        {
        }
    }
}
