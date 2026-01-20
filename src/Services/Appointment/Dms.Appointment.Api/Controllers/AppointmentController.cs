using Dms.Appointment.Contracts.Models;
using Dms.Appointment.Domain.Commands.Appointment;
using Dms.Appointment.Domain.Queries.Appointment;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Dms.Appointment.Api.Controllers
{
    [Route("api/appointment")]
    [ApiController]
    public class AppointmentController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AppointmentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
        public async Task<Guid> Create(CreateAppointmentCommand command)
        {
            var result = await _mediator.Send(command);
            return result;
        }

        [HttpPost("anonym-with-city")]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
        public async Task<Guid> Create(CreateAnonymAppointmentRequestCommand command)
        {
            var result = await _mediator.Send(command);
            return result;
        }


        [HttpPost("anonym")]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
        public async Task<Guid> Create(CreateAnonymAppointmentCommand command)
        {
            var result = await _mediator.Send(command);
            return result;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(AppointmentModel), StatusCodes.Status200OK)]
        public async Task<AppointmentModel> Get(Guid id)
        {
            var response = await _mediator.Send(new GetAppointmentQuery(id));

            return response;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<AppointmentModel>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<AppointmentModel>> GetAll()
        {
            var response = await _mediator.Send(new GetAppointmentsQuery());

            return response;
        }

        [HttpPut]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
        public async Task<Guid> Update(UpdateAppointmentCommand command)
        {
            var response = await _mediator.Send(command);
            return response;
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> Delete(Guid id)
        {
            var response = await _mediator.Send(new DeleteAppointmentCommand(id));

            return response;
        }
    }
}
