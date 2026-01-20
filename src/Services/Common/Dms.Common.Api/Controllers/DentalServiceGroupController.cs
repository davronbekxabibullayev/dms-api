
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Commands.DentalServiceGroup;
using Dms.Common.Domain.Queries.DentalServiceGroup;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Dms.Common.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DentalServiceGroupController : ControllerBase
    {
        public readonly IMediator _mediator;

        public DentalServiceGroupController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(DentalServiceGroupModel), StatusCodes.Status201Created)]
        public async Task<Guid> CreateDentalServiceGroup(CreateDentalServiceGroupCommand command)
        {
            var response = _mediator.Send(command);

            return await response;
        }

        [HttpPut]
        [ProducesResponseType(typeof(DentalServiceGroupModel), StatusCodes.Status202Accepted)]
        public async Task<Guid> UpdateDentalServiceGroup(UpdateDentalServiceGroupCommand command)
        {
            var result = await _mediator.Send(command);

            return result;
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(DentalServiceGroupModel), StatusCodes.Status204NoContent)]
        public async Task<bool> DeleteDentalServiceGroup(DeleteDentalServiceGroupCommand command)
        {
            var result = await _mediator.Send(command);

            return result;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(DentalServiceGroupModel), StatusCodes.Status200OK)]
        public async Task<DentalServiceGroupModel> GetDentalServiceGroup(Guid id)
        {
            var result = await _mediator.Send(new GetDentalServiceGroupQuery(id));

            return result;
        }

        [HttpGet]
        [ProducesResponseType(typeof(DentalServiceGroupModel), StatusCodes.Status200OK)]
        public async Task<IEnumerable<DentalServiceGroupModel>> GetDentalServiceGroup()
        {
            var result = await _mediator.Send(new GetDentalServiceGroupsQuery());

            return result;
        }
    }
}
