using dotnet_clean_architecture.Application.TodoLists.Queries.GetTodos;
using dotnet_clean_architecture.Domain.Entities;
using dotnet_clean_architecture.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace dotnet_clean_architecture.Application.IntegrationTests.TodoLists.Queries;

public class GetTodosTests : BaseTestFixture
{
    public GetTodosTests(CustomWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task ShouldReturnPriorityLevels()
    {
        var query = new GetTodosQuery();

        var result = await SendAsync(query);

        result.PriorityLevels.Should().NotBeEmpty();
    }

    [Fact]
    public async Task ShouldReturnAllListsAndItems()
    {
        await AddAsync(new TodoList
        {
            Title = "Shopping",
            Colour = Colour.Blue,
            Items =
                    {
                        new TodoItem { Title = "Apples", Done = true },
                        new TodoItem { Title = "Milk", Done = true },
                        new TodoItem { Title = "Bread", Done = true },
                        new TodoItem { Title = "Toilet paper" },
                        new TodoItem { Title = "Pasta" },
                        new TodoItem { Title = "Tissues" },
                        new TodoItem { Title = "Tuna" }
                    }
        });

        var query = new GetTodosQuery();

        var result = await SendAsync(query);

        result.Lists.Should().HaveCount(1);
        result.Lists.First().Items.Should().HaveCount(7);
    }
}
