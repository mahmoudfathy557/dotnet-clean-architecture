using dotnet_clean_architecture.Application.Common.Exceptions;
using dotnet_clean_architecture.Application.TodoLists.Commands.CreateTodoList;
using dotnet_clean_architecture.Application.TodoLists.Commands.PurgeTodoLists;
using dotnet_clean_architecture.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace dotnet_clean_architecture.Application.IntegrationTests.TodoLists.Commands;

public class PurgeTodoListsTests : BaseTestFixture
{
    public PurgeTodoListsTests(CustomWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task ShouldAllowAdministrator()
    {
        var command = new PurgeTodoListsCommand();

        var action = () => SendAsync(command);

        await action.Should().NotThrowAsync<ForbiddenAccessException>();
    }

    [Fact]
    public async Task ShouldDeleteAllLists()
    {
        await SendAsync(new CreateTodoListCommand
        {
            Title = "New List #1"
        });

        await SendAsync(new CreateTodoListCommand
        {
            Title = "New List #2"
        });

        await SendAsync(new CreateTodoListCommand
        {
            Title = "New List #3"
        });

        await SendAsync(new PurgeTodoListsCommand());

        var count = await CountAsync<TodoList>();

        count.Should().Be(0);
    }
}
