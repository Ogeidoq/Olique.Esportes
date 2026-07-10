using Microsoft.EntityFrameworkCore;
using Olique.Esportes.Domain;

namespace Olique.Esportes.Infrastructure
{
    public class PartidaRepository : BaseRepository<Partida>, IPartidaRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
        public PartidaRepository(IDbContextFactory<ApplicationDbContext> contextFactory)
            : base(contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<IEnumerable<Partida>> GetAllWithReferencesAsync()
        {
            await using var context = _contextFactory.CreateDbContext();

            return await context.Partidas!
                .Include(x => x.CompeticaoEdicao)
                .Include(x => x.Fase)
                .Include(x => x.EquipeMandante)
                .Include(x => x.EquipeVisitante)
                .Include(x => x.Detalhes)
                .ToListAsync();
        }

        public async Task<Partida> ObterPorIdWithReferencesAsync(int id)
        {
            await using var context = _contextFactory.CreateDbContext();

            return await context.Partidas!
                .Include(x => x.CompeticaoEdicao)
                .Include(x => x.Fase)
                .Include(x => x.EquipeMandante)
                .Include(x => x.EquipeVisitante)
                .Include(x => x.Detalhes)
                .SingleAsync(x => x.CdPartida == id);
        }

        public async Task CriarPartidaAsync(Partida partida)
        {
            await using var context = _contextFactory.CreateDbContext();

            await context.Partidas.AddAsync(partida);

            await context.SaveChangesAsync();
        }

        public async Task AtualizarPartidaAsync(Partida partida)
        {
            await using var context = _contextFactory.CreateDbContext();

            var partidaDb = await context.Partidas
                .Include(x => x.Detalhes)
                .SingleAsync(x => x.CdPartida == partida.CdPartida);

            context.Entry(partidaDb).CurrentValues.SetValues(partida);

            foreach (var detalhe in partida.Detalhes)
            {
                var detalheDb = partidaDb.Detalhes
                    .FirstOrDefault(x => x.CdPartidaDetalhe == detalhe.CdPartidaDetalhe);

                if (detalheDb == null)
                {
                    partidaDb.Detalhes.Add(detalhe);
                }
                else
                {
                    context.Entry(detalheDb).CurrentValues.SetValues(detalhe);
                }
            }

            foreach (var detalheDb in partidaDb.Detalhes.ToList())
            {
                if (!partida.Detalhes.Any(x => x.CdPartidaDetalhe == detalheDb.CdPartidaDetalhe))
                {
                    context.Remove(detalheDb);
                }
            }

            await context.SaveChangesAsync();
        }

        public async Task ExcluirPartidaAsync(int cdPartida)
        {
            await using var context = _contextFactory.CreateDbContext();

            var partida = await context.Partidas
                .Include(x => x.Detalhes)
                .SingleAsync(x => x.CdPartida == cdPartida);

            context.PartidaDetalhes.RemoveRange(partida.Detalhes);

            context.Partidas.Remove(partida);

            await context.SaveChangesAsync();
        }

        public async Task AdicionarDetalheAsync(PartidaDetalhe detalhe)
        {
            await using var context = _contextFactory.CreateDbContext();

            await context.PartidaDetalhes.AddAsync(detalhe);

            await context.SaveChangesAsync();
        }

        public async Task AtualizarDetalheAsync(PartidaDetalhe detalhe)
        {
            await using var context = _contextFactory.CreateDbContext();

            context.PartidaDetalhes.Update(detalhe);

            await context.SaveChangesAsync();
        }

        public async Task ExcluirDetalheAsync(int cdPartidaDetalhe)
        {
            await using var context = _contextFactory.CreateDbContext();

            var detalhe = await context.PartidaDetalhes
                .SingleAsync(x => x.CdPartidaDetalhe == cdPartidaDetalhe);

            context.PartidaDetalhes.Remove(detalhe);

            await context.SaveChangesAsync();
        }
    }
}
