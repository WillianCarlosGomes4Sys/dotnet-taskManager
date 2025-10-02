using TaskManager.Communication.Responses;

namespace TaskManager.Application.UseCases.Tasks.GetById;
public class GetTaskByIdUseCase
{
    public ResponseTaskJson Execute(int id)
    {
        return new ResponseTaskJson 
        { 
            Id = id,
            Name = "Implementar API de Tarefas",
            Description = "Desenvolver uma API REST para gerenciamento de tarefas com operações CRUD completas",
            Priority = Communication.Enums.TaskPriority.Alta,
            Status = Communication.Enums.TaskStatus.EmAndamento,
            DueDate = new DateTime(2024, 12, 31)
        };
    }
}
