using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Commands.Patient;
using Dms.Clinic.Domain.Queries.Patient;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Dms.Clinic.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    // [Authorize]
    public class PatientController : ControllerBase
    {
        public readonly IMediator _mediator;

        public PatientController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(PatientModel), StatusCodes.Status201Created)]
        public async Task<PatientModel> CreatePatient(CreatePatientCommand command)
        {
            var response = await _mediator.Send(command);
            var patient = await _mediator.Send(new GetPatientQuery(response));

            return patient;
        }

        [HttpPut]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status202Accepted)]
        public async Task<Guid> UpdatePatient(UpdatePatientCommand command)
        {
            var result = await _mediator.Send(command);

            return result;
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status204NoContent)]
        public async Task<bool> DeletePatient(Guid Id)
        {
            var result = await _mediator.Send(new DeletePatientCommand(Id));

            return result;
        }



        [HttpGet("{id}")]
        [ProducesResponseType(typeof(PatientModel), StatusCodes.Status200OK)]
        public async Task<PatientModel> GetPatient(Guid id)
        {
            var result = await _mediator.Send(new GetPatientQuery(id));

            return result;
        }

        [HttpGet("All")]
        [ProducesResponseType(typeof(IEnumerable<PatientModel>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<PatientModel>> GetPatient()
        {
            var result = await _mediator.Send(new GetAllPatientQuery());

            return result;
        }

        /*[HttpGet("AllIsDeleted")]
        [ProducesResponseType(typeof(IEnumerable<PatientModel>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<PatientModel>> GetPatientIsDeleted()
        {
            var result = await _mediator.Send(new GetAllPatientByIsDeletedQuery());

            return result;
        }*/

        [HttpGet("search")]
        [ProducesResponseType(typeof(IEnumerable<PatientModel>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<FullEmployeeModel>> SearchPatients(string query)
        {
            var result = await _mediator.Send(new GetAllPatientByNameQuery(query));

            return result;
        }

    }
}
