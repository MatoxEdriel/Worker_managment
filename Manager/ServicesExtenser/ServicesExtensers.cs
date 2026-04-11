using Domain.Interfaces;
using WorkerManagment.Workers;

namespace TaskManagment.ServicesExtenser;

public static class ServicesExtensers
{

    public static IServiceCollection AddWorkerServices(this IServiceCollection services)
    {
        
        /*_
        Worker hereda de la clase Backgraound Service, donde se tienesu metodo principal 
        de lo cual se ejecuta continuamenet 
        */
        
        //se registra el worker como un servicio alojado 
        services.AddHostedService<Worker>();
        services.AddSingleton<IManagerTask, CleanLogsTask>();
        return services;
    }


}