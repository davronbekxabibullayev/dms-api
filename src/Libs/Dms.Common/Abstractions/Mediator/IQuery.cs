using MediatR;

namespace Dms.Common.Abstractions.Mediator
{
    public interface IQuery<out TResponse> : IRequest<TResponse>
    {
    }
}
