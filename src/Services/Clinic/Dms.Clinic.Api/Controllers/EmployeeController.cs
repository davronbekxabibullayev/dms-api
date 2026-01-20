using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Queries.Employee;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Dms.Clinic.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IMediator _mediator;
        public EmployeeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("search")]
        [ProducesResponseType(typeof(IEnumerable<EmployeeModel>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<EmployeeModel>> searchEmployee(string query)
        {
            var result = await _mediator.Send(new GetAllEmployeeByNameQuery(query));

            return result;
        }


    }
}
