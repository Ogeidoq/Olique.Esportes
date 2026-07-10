using Microsoft.EntityFrameworkCore;
using Olique.Esportes.Domain;

namespace Olique.Esportes.Infrastructure
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext>
            options) : base(options)
        { }
        public DbSet<Pais>? Paises { get; set; }
        public DbSet<TipoSubDivisao>? TipoSubDivisoes { get; set; }
        public DbSet<SubDivisaoPais>? SubDivisoesPais { get; set; }
        public DbSet<Esporte>? Esportes { get; set; }
        public DbSet<TipoEquipe>? TipoEquipes { get; set; }
        public DbSet<Equipe>? Equipes { get; set; }
        public DbSet<Competicao>? Competicoes { get; set; }
        public DbSet<CompeticaoEdicao>? CompeticaoEdicoes { get; set; }
        public DbSet<Fase>? Fases { get; set; }
        public DbSet<Partida>? Partidas { get; set; }
        public DbSet<PartidaDetalhe>? PartidaDetalhes { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(
                typeof(ApplicationDbContext).Assembly);
        }
    }
}
