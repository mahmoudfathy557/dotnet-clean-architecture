using dotnet_clean_architecture.Application.Common.Models;
using dotnet_clean_architecture.Application.TodoItems.Commands.CreateTodoItem;
using dotnet_clean_architecture.Application.TodoItems.Commands.DeleteTodoItem;
using dotnet_clean_architecture.Application.TodoItems.Commands.UpdateTodoItem;
using dotnet_clean_architecture.Application.TodoItems.Commands.UpdateTodoItemDetail;
using dotnet_clean_architecture.Application.TodoItems.Queries.GetTodoItemsWithPagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dotnet_clean_architecture.WebUI.Controllers;

[Authorize]
public sealed class TodoItemsController : ApiControllerBase
{
    /// <summary>
    /// Gets a page of Todo Items from Data Source
    /// </summary>
    /// <param name="query">Paginated Params</param>
    /// <returns>A page of Todo Items</returns>
    [HttpGet]
    public async Task<ActionResult<PaginatedList<TodoItemBriefDto>>> GetTodoItemsWithPagination([FromQuery] GetTodoItemsWithPaginationQuery query)
    {
        return await Mediator.Send(query);
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create(CreateTodoItemCommand command)
    {
        return await Mediator.Send(command);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, UpdateTodoItemCommand command)
    {
        if (id != command.Id)
        {
            return BadRequest();
        }

        await Mediator.Send(command);

        return NoContent();
    }

    [HttpPut("[action]")]
    public async Task<ActionResult> UpdateItemDetails(int id, UpdateTodoItemDetailCommand command)
    {
        if (id != command.Id)
        {
            return BadRequest();
        }

        await Mediator.Send(command);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        await Mediator.Send(new DeleteTodoItemCommand(id));

        return NoContent();
    }
}
