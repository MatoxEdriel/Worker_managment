namespace Domain.Interfaces;

public interface IManagerTask
{
    string NameTask { get; }
    //como practica se utiliza para cancelar un servicio de forma controlada
    //con esto en teoria me ayudaria en cancelar desde el exterior 
    Task ExecuteTask(CancellationToken ct); 
}