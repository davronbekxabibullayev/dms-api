using Dms.Appointment.Api.Application.Queries.ScheduleOption;
using Dms.Appointment.Contracts.Models;
using Dms.Appointment.Domain.Commands.ScheduleOption;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Dms.Appointment.Api.Controllers
{
    [Route("api/schedule-option")]
    [ApiController]
    public class ScheduleOptionController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ScheduleOptionController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
        public async Task<Guid> Create(CreateScheduleOptionCommand command)
        {
            var response = _mediator.Send(command);

            return await response;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ScheduleOptionModel), StatusCodes.Status200OK)]
        public async Task<ScheduleOptionModel> Get(Guid id)
        {
            var response = await _mediator.Send(new GetScheduleOptionQuery(id));

            return response;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ScheduleOptionModel>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<ScheduleOptionModel>> GetAll()
        {
            var response = await _mediator.Send(new GetScheduleOptionsQuery());

            return response;
        }

        [HttpPut]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
        public async Task<Guid> Update(UpdateScheduleOptionCommand command)
        {
            var response = await _mediator.Send(command);

            return response;
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> Delete(Guid id)
        {
            var response = await _mediator.Send(new DeleteScheduleOptionCommand(id));

            return response;
        }
    }
}
