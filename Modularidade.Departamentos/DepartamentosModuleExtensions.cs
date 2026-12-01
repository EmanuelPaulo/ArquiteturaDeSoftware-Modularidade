using Microsoft.Extensions.DependencyInjection;
using Modularidade.Departamentos.Repositories;
using Modularidade.Departamentos.Services;

namespace Modularidade.Departamentos
{
    public static class DepartamentosModuleExtensions
    {
        public static IServiceCollection AddModuloDepartamentos(this IServiceCollection services)
        {
            services.AddSingleton<IDepartamentoService, InMemoryDepartamentoRepository>();
            return services;
        }
    }
}