using dotnet_clean_architecture.Application.Common.Interfaces;
using MediatR;

namespace dotnet_clean_architecture.Application.TodoLists.Commands.PurgeTodoLists;

public sealed record PurgeTodoListsCommand : IRequest;

internal sealed class PurgeTodoListsCommandHandler : IRequestHandler<PurgeTodoListsCommand>
{
    private readonly IApplicationDbContext _context;

    public PurgeTodoListsCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(PurgeTodoListsCommand request, CancellationToken cancellationToken)
    {
        _context.TodoLists.RemoveRange(_context.TodoLists);

        await _context.SaveChangesAsync(cancellationToken);
    }
}
