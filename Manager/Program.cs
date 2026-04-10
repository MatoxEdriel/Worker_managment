using Domain.Interfaces;
using TaskManagment;
using WorkerManagment.Workers;

var builder = Host.CreateApplicationBuilder(args);



builder.Services.AddHostedService<Worker>();
builder.Services.AddSingleton<IManagerTask>();


//Repasar conceptos 
//Scopes  y manager task 
builder.Services.AddSingleton<IManagerTask, CleanLogsTask>();

var host = builder.Build();
host.Run();