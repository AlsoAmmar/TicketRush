namespace Catalog.Application.Abstractions.Features;

public interface ICommandHandler<in TCommand, TResponse> where TCommand : ICommand<TResponse>
{
    Task<TResponse> Handle(TCommand request, CancellationToken cancellationToken);
}

public interface ICommandHandler<in TCommand>
{
    Task Handle(TCommand request, CancellationToken cancellationToken);
}
