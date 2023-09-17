using System.Globalization;
using dotnet_clean_architecture.Application.TodoLists.Queries.ExportTodos;
using CsvHelper.Configuration;

namespace dotnet_clean_architecture.Infrastructure.Files.Maps;

public class TodoItemRecordMap : ClassMap<TodoItemRecord>
{
    public TodoItemRecordMap()
    {
        AutoMap(CultureInfo.InvariantCulture);

        Map(m => m.Done).Convert(c => c.Value.Done ? "Yes" : "No");
    }
}
