using dotnet_clean_architecture.Application.Common.Exceptions;
using dotnet_clean_architecture.Application.TodoItems.Commands.CreateTodoItem;
using dotnet_clean_architecture.Application.TodoLists.Commands.CreateTodoList;
using dotnet_clean_architecture.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace dotnet_clean_architecture.Application.IntegrationTests.TodoItems.Commands;

public class CreateTodoItemTests : BaseTestFixture
{
    public CreateTodoItemTests(CustomWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task ShouldRequireMinimumFields()
    {
        var command = new CreateTodoItemCommand();

        await FluentActions.Invoking(() =>
            SendAsync(command)).Should().ThrowAsync<ValidationException>();
    }

    [Fact]
    public async Task ShouldCreateTodoItem()
    {
        var listId = await SendAsync(new CreateTodoListCommand
        {
            Title = "New List"
        });

        var command = new CreateTodoItemCommand
        {
            ListId = listId,
            Title = "Tasks"
        };

        var itemId = await SendAsync(command);

        var item = await FindAsync<TodoItem>(itemId);

        item.Should().NotBeNull();
        item!.ListId.Should().Be(command.ListId);
        item.Title.Should().Be(command.Title);
        item.Created.Should().BeCloseTo(DateTime.Now, TimeSpan.FromMilliseconds(10000));
        item.LastModified.Should().BeCloseTo(DateTime.Now, TimeSpan.FromMilliseconds(10000));
    }
}
