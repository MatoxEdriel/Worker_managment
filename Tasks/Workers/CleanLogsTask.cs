using Domain.Interfaces;

namespace WorkerManagment.Workers;

public class CleanLogsTask : IManagerTask
{
    //sugerido
    ///public string NameTask { get; }
    ///
    
    public string NameTask => "CleanLogs";
    
    public async Task ExecuteTask(CancellationToken ct)
    {
        Console.WriteLine("Working....");
        await Task.Delay(5000, ct); 
    }
}