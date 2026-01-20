using Dms.Appointment.Api.Application.Queries.Schedule;
using Dms.Appointment.Contracts.Application.Queries.Schedule;
using Dms.Appointment.Contracts.Models;
using Dms.Appointment.Contracts.Requests.Schedule;
using Dms.Appointment.Domain.Commands.Schedule;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Dms.Appointment.Api.Controllers
{
    [Route("api/schedule")]
    [ApiController]
    public class ScheduleController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ScheduleController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
        public async Task<Guid> Create(CreateScheduleRequest command)
        {
            var response = _mediator.Send(new CreateScheduleCommand(command));

            return await response;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ScheduleModel), StatusCodes.Status200OK)]
        public async Task<ScheduleModel> Get(Guid id)
        {
            var response = await _mediator.Send(new GetScheduleQuery(id));

            return response;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ScheduleModel>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<ScheduleModel>> GetAll()
        {
            var response = await _mediator.Send(new GetSchedulesQuery());

            return response;
        }

        [HttpPut]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
        public async Task<Guid> Update(UpdateScheduleCommand command)
        {
            var response = await _mediator.Send(command);

            return response;
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> Delete(Guid id)
        {
            var response = await _mediator.Send(new DeleteScheduleCommand(id));

            return response;
        }
    }
}
