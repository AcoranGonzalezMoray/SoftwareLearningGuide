using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SoftwareLearningGuide.Application.Command.Ports;
using SoftwareLearningGuide.Infraestructure.Data.Context;
using SoftwareLearningGuide.Infraestructure.Services;

namespace SoftwareLearningGuide.Infraestructure;






public static class Dependencies {
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString) {

        services.AddDbContext<ApplicationDbContext>(options => {
            options.UseSqlServer(connectionString);
        });


        services.AddScoped<IOutboxWriter, OutboxWriter>();

        return services;
    }
}
