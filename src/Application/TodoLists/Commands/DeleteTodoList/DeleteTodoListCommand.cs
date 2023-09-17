using dotnet_clean_architecture.Application.Common.Exceptions;
using dotnet_clean_architecture.Application.Common.Interfaces;
using dotnet_clean_architecture.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace dotnet_clean_architecture.Application.TodoLists.Commands.DeleteTodoList;

public sealed record DeleteTodoListCommand(int Id) : IRequest;

internal sealed class DeleteTodoListCommandHandler : IRequestHandler<DeleteTodoListCommand>
{
    private readonly IApplicationDbContext _context;

    public DeleteTodoListCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(DeleteTodoListCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.TodoLists
            .Where(l => l.Id == request.Id)
            .SingleOrDefaultAsync(cancellationToken) ?? throw new NotFoundException(nameof(TodoList), request.Id);
        
        _context.TodoLists.Remove(entity);

        await _context.SaveChangesAsync(cancellationToken);
    }
}
