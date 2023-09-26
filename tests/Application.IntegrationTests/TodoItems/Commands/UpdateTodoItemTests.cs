using dotnet_clean_architecture.Application.Common.Exceptions;
using dotnet_clean_architecture.Application.TodoItems.Commands.CreateTodoItem;
using dotnet_clean_architecture.Application.TodoItems.Commands.UpdateTodoItem;
using dotnet_clean_architecture.Application.TodoLists.Commands.CreateTodoList;
using dotnet_clean_architecture.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace dotnet_clean_architecture.Application.IntegrationTests.TodoItems.Commands;

public class UpdateTodoItemTests : BaseTestFixture
{
    public UpdateTodoItemTests(CustomWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task ShouldRequireValidTodoItemId()
    {
        var command = new UpdateTodoItemCommand { Id = 99, Title = "New Title" };
        await FluentActions.Invoking(() => SendAsync(command)).Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task ShouldUpdateTodoItem()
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

        var command = new UpdateTodoItemCommand
        {
            Id = itemId,
            Title = "Updated Item Title"
        };

        await SendAsync(command);

        var item = await FindAsync<TodoItem>(itemId);

        item.Should().NotBeNull();
        item!.Title.Should().Be(command.Title);
        item.LastModified.Should().NotBeNull();
        item.LastModified.Should().BeCloseTo(DateTime.Now, TimeSpan.FromMilliseconds(10000));
    }
}
