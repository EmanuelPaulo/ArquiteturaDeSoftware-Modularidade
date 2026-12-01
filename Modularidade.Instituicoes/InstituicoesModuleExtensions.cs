using Microsoft.Extensions.DependencyInjection;
using Modularidade.Contratos;
using Modularidade.Instituicoes.Repositories;
using Modularidade.Instituicoes.Services;

namespace Modularidade.Instituicoes
{
    public static class InstituicoesModuleExtensions
    {
        public static IServiceCollection AddModuloInstituicoes(this IServiceCollection services)
        {
            services.AddSingleton<InMemoryInstituicaoRepository>();
            services.AddSingleton<IInstituicaoService>(sp => sp.GetRequiredService<InMemoryInstituicaoRepository>());
            services.AddSingleton<IInstituicaoConsultaService>(sp => sp.GetRequiredService<InMemoryInstituicaoRepository>());
            return services;
        }
    }
}