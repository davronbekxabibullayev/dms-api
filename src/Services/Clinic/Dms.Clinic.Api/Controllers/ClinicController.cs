using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Commands.Clinic;
using Dms.Clinic.Domain.Queries.Clinic;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Dms.Clinic.Api.Controllers
{
    [Route("api/clinic")]
    [ApiController]
    public class ClinicController : Controller
    {
        private readonly IMediator _mediator;

        public ClinicController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
        public async Task<Guid> Create(CreateClinicCommand command)
        {
            var result = await _mediator.Send(command);
            return result;
        }

        [HttpPost("with-address")]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
        public async Task<Guid> CreateWithAddress(CreateClinicWithAddressCommand command)
        {
            var result = await _mediator.Send(command);
            return result;
        }


        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ClinicModel), StatusCodes.Status200OK)]
        public async Task<ClinicModel> Get(Guid id)
        {
            var result = await _mediator.Send(new GetClinicQuery(id));
            return result;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ClinicModel>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<ClinicModel>> GetAll()
        {
            var result = await _mediator.Send(new GetAllClinicQuery());
            return result;
        }

        [HttpDelete]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> Delete(Guid id)
        {
            var result = await _mediator.Send(new DeleteClinicCommand(id));
            return result;
        }

        [HttpPut]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
        public async Task<Guid> Update(UpdateClinicCommand command)
        {
            var result = await _mediator.Send(command);
            return result;
        }
    }
}
