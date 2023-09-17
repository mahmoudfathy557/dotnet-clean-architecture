using dotnet_clean_architecture.Application.Common.Exceptions;
using dotnet_clean_architecture.Application.Common.Interfaces;
using dotnet_clean_architecture.Domain.Entities;
using MediatR;

namespace dotnet_clean_architecture.Application.TodoLists.Commands.UpdateTodoList;

public sealed record UpdateTodoListCommand : IRequest
{
    public int Id { get; init; }

    public string? Title { get; init; }
}

internal sealed class UpdateTodoListCommandHandler : IRequestHandler<UpdateTodoListCommand>
{
    private readonly IApplicationDbContext _context;

    public UpdateTodoListCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(UpdateTodoListCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.TodoLists
            .FindAsync(new object[] { request.Id }, cancellationToken) ?? throw new NotFoundException(nameof(TodoList), request.Id);
        
        entity.Title = request.Title;

        await _context.SaveChangesAsync(cancellationToken);
    }
}
