using dotnet_clean_architecture.Application.Common.Exceptions;
using dotnet_clean_architecture.Application.TodoItems.Commands.CreateTodoItem;
using dotnet_clean_architecture.Application.TodoItems.Commands.DeleteTodoItem;
using dotnet_clean_architecture.Application.TodoLists.Commands.CreateTodoList;
using dotnet_clean_architecture.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace dotnet_clean_architecture.Application.IntegrationTests.TodoItems.Commands;

public class DeleteTodoItemTests : BaseTestFixture
{
    public DeleteTodoItemTests(CustomWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task ShouldRequireValidTodoItemId()
    {
        var command = new DeleteTodoItemCommand(99);

        await FluentActions.Invoking(() =>
            SendAsync(command)).Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task ShouldDeleteTodoItem()
    {
        var listId = await SendAsync(new CreateTodoListCommand
        {
            Title = "New List"
        });

        var itemId = await SendAsync(new CreateTodoItemCommand
        {
            ListId = listId,
            Title = "New Item"
        });

        await SendAsync(new DeleteTodoItemCommand(itemId));

        var item = await FindAsync<TodoItem>(itemId);

        item.Should().BeNull();
    }
}
