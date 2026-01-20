using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Commands.ClinicAddress;
using Dms.Clinic.Domain.Queries.Clinic;
using Dms.Clinic.Domain.Queries.ClinicAddress;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Dms.Clinic.Api.Controllers
{
    [Route("api/controller")]
    [ApiController]
    public class ClinicAddressController : Controller
    {
        private readonly IMediator _mediator;

        public ClinicAddressController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
        public async Task<Guid> Create(CreateClinicAddressForModelCommand command)
        {
            var result = await _mediator.Send(command);
            return result;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ClinicWithAddressRequest), StatusCodes.Status200OK)]
        public async Task<ClinicWithAddressRequest> Get(Guid id)
        {
            var result = await _mediator.Send(new ClinicAddressQuery(id));
            return result;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ClinicWithAddressRequest>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<ClinicWithAddressRequest>> GetAll()
        {
            var result = await _mediator.Send(new ClinicAllAddresssQuery());
            return result;
        }

        [HttpDelete]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> Delete(Guid id)
        {
            var result = await _mediator.Send(new DeleteClinicAddressCommand(id));
            return result;
        }

        [HttpPut]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
        public async Task<Guid> Update(CreateClinicAddressForModelCommand command)
        {
            var result = await _mediator.Send(command);
            return result;
        }
    }
}
