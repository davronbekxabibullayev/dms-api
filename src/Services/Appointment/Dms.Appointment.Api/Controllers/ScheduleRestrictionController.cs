using Dms.Appointment.Api.Application.Queries.ScheduleRestriction;
using Dms.Appointment.Contracts.Models;
using Dms.Appointment.Domain.Commands.ScheduleRestriction;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Dms.Appointment.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ScheduleRestrictionController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ScheduleRestrictionController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
        public async Task<Guid> Create(CreateScheduleRestrictionCommand command)
        {
            var response = _mediator.Send(command);

            return await response;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ScheduleRestrictionModel), StatusCodes.Status200OK)]
        public async Task<ScheduleRestrictionModel> Get(Guid id)
        {
            var response = await _mediator.Send(new GetScheduleRestrictionQuery(id));

            return response;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ScheduleRestrictionModel>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<ScheduleRestrictionModel>> GetAll()
        {
            var response = await _mediator.Send(new GetScheduleRestrictionsQuery());

            return response;
        }

        [HttpPut]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
        public async Task<Guid> Update(UpdateScheduleRestrictionCommand command)
        {
            var response = await _mediator.Send(command);

            return response;
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> Delete(Guid id)
        {
            var response = await _mediator.Send(new DeleteScheduleRestrictionCommand(id));

            return response;
        }
    }
}
