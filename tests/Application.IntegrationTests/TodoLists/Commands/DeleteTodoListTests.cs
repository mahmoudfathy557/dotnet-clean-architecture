using dotnet_clean_architecture.Application.Common.Exceptions;
using dotnet_clean_architecture.Application.TodoLists.Commands.CreateTodoList;
using dotnet_clean_architecture.Application.TodoLists.Commands.DeleteTodoList;
using dotnet_clean_architecture.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace dotnet_clean_architecture.Application.IntegrationTests.TodoLists.Commands;

public class DeleteTodoListTests : BaseTestFixture
{
    public DeleteTodoListTests(CustomWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task ShouldRequireValidTodoListId()
    {
        var command = new DeleteTodoListCommand(99);
        await FluentActions.Invoking(() => SendAsync(command)).Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task ShouldDeleteTodoList()
    {
        var listId = await SendAsync(new CreateTodoListCommand
        {
            Title = "New List"
        });

        await SendAsync(new DeleteTodoListCommand(listId));

        var list = await FindAsync<TodoList>(listId);

        list.Should().BeNull();
    }
}
