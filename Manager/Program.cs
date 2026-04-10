using Domain.Interfaces;
using TaskManagment;
using TaskManagment.ServicesExtenser;
using WorkerManagment.Workers;

var builder = Host.CreateApplicationBuilder(args);



builder.Services.AddWorkerServices();

var host = builder.Build();
host.Run();