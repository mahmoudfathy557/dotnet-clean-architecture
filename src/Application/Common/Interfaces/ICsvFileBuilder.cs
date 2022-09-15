using dotnet_clean_architecture.Application.TodoLists.Queries.ExportTodos;

namespace dotnet_clean_architecture.Application.Common.Interfaces;

public interface ICsvFileBuilder
{
    byte[] BuildTodoItemsFile(IEnumerable<TodoItemRecord> records);
}
