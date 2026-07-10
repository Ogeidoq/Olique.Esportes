using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Olique.Esportes.Application;
using Olique.Esportes.Domain;
using Olique.Esportes.Infrastructure;

namespace Olique.Esportes.CrossCutting
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
                                 this IServiceCollection services,
                                 IConfiguration configuration)
        {
            var connectionString = configuration
                          .GetConnectionString("DefaultConnection");

            services.AddDbContextFactory<ApplicationDbContext>(opt =>
                                 opt.UseNpgsql(connectionString));
            // Service
            services.AddScoped <IPaisService, PaisService>();
            services.AddScoped<ITipoSubDivisaoService, TipoSubDivisaoService>();
            services.AddScoped<ISubDivisaoPaisService, SubDivisaoPaisService>();
            services.AddScoped<IEsporteService, EsporteService>();
            services.AddScoped<ITipoEquipeService, TipoEquipeService>();
            services.AddScoped<IEquipeService, EquipeService>();
            services.AddScoped<ICompeticaoService, CompeticaoService>();
            services.AddScoped<ICompeticaoEdicaoService, CompeticaoEdicaoService>();
            services.AddScoped<IFaseService, FaseService>();
            services.AddScoped<IPartidaService, PartidaService>();

            // Repository
            services.AddScoped<IPaisRepository, PaisRepository>();
            services.AddScoped<ITipoSubDivisaoRepository, TipoSubDivisaoRepository>();
            services.AddScoped<ISubDivisaoPaisRepository, SubDivisaoPaisRepository>();
            services.AddScoped<IEsporteRepository, EsporteRepository>();
            services.AddScoped<ITipoEquipeRepository, TipoEquipeRepository>();
            services.AddScoped<IEquipeRepository, EquipeRepository>();
            services.AddScoped<ICompeticaoRepository, CompeticaoRepository>();
            services.AddScoped<ICompeticaoEdicaoRepository, CompeticaoEdicaoRepository>();
            services.AddScoped<IFaseRepository, FaseRepository>();
            services.AddScoped<IPartidaRepository, PartidaRepository>();

            return services;
        }
    }
}
