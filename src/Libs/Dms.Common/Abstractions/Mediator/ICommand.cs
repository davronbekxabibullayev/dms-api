using MediatR;

namespace Dms.Common.Abstractions.Mediator
{
    public interface ICommand<out TResponse> : IRequest<TResponse>
    {
    }
}
