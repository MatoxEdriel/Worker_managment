using Domain.Interfaces;
using WorkerManagment.Workers;

namespace TaskManagment.ServicesExtenser;

public static class ServicesExtensers
{

    public static IServiceCollection AddWorkerServices(this IServiceCollection services)
    {
        services.AddHostedService<Worker>();
        services.AddSingleton<IManagerTask, CleanLogsTask>();
        return services;
    }


}