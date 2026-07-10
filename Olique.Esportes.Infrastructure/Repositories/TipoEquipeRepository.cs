using Microsoft.EntityFrameworkCore;
using Olique.Esportes.Domain;

namespace Olique.Esportes.Infrastructure
{
    public class TipoEquipeRepository : BaseRepository<TipoEquipe>, ITipoEquipeRepository
    {
        public TipoEquipeRepository(IDbContextFactory<ApplicationDbContext> contextFactory)
            : base(contextFactory)
        {
        }
    }
}
