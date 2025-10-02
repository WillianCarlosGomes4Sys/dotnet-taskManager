using TaskManager.Communication.Responses;

namespace TaskManager.Application.UseCases.Tasks.GetAll;
public class GetAllTasksUseCase
{
    public ResponseAllTasksJson Execute()
    {
        return new ResponseAllTasksJson()
        {
            Tasks = new List<ResponseShortTaskJson>
            {
                new ResponseShortTaskJson
                {
                    Id = 1,
                    Name = "Implementar API de Tarefas",
                    Priority = Communication.Enums.TaskPriority.Alta,
                    Status = Communication.Enums.TaskStatus.EmAndamento,
                    DueDate = new DateTime(2024, 12, 31)
                },
                new ResponseShortTaskJson
                {
                    Id = 2,
                    Name = "Documentar endpoints",
                    Priority = Communication.Enums.TaskPriority.Media,
                    Status = Communication.Enums.TaskStatus.Aguardando,
                    DueDate = new DateTime(2024, 12, 25)
                }
            }
        };
    }
}
