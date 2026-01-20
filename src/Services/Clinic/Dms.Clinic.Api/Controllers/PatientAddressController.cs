using MediatR;
using Microsoft.AspNetCore.Mvc;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Queries.PatientAddress;
using Dms.Clinic.Domain.Commands.PatientAddress;

namespace Dms.Clinic.Api.Controllers
{
    [Route("api/patient-address")]
    [ApiController]
    public class PatientAddressController : ControllerBase
    {
        public readonly IMediator _mediator;

        public PatientAddressController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(PatientAddressModel), StatusCodes.Status200OK)]
        public async Task<PatientAddressModel> Create(CreatePatientAddressCommand command)
        {
            var result = await _mediator.Send(command);
            
            var patientAddress = await _mediator.Send(new GetPatientAddressQuery(result));

            return patientAddress;
        }
    }
}
