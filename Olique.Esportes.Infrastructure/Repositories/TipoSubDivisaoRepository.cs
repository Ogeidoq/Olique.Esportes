using Microsoft.EntityFrameworkCore;
using Olique.Esportes.Domain;

namespace Olique.Esportes.Infrastructure
{
    public class TipoSubDivisaoRepository : BaseRepository<TipoSubDivisao>, ITipoSubDivisaoRepository
    {
        public TipoSubDivisaoRepository(IDbContextFactory<ApplicationDbContext> contextFactory) : base(contextFactory)
        {
        }
    }
}
