using Microsoft.Extensions.DependencyInjection;
using Pedidos.Application;

namespace Pedidos.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IPedidoRepository, PedidoRepositorioEmMemoria>();
        return services;
    }
}
