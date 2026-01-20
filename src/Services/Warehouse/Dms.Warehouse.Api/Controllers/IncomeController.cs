using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Commands.Income;
using Dms.Warehouse.Domain.Queries.Income;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Dms.Warehouse.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IncomeController : ControllerBase
    {
        private readonly IMediator _mediator;

        public IncomeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(IncomeModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> Create(CreateIncomeCommand command)
        {
            var response = await _mediator.Send(command);

            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(IncomeModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> Get(Guid id)
        {
            var response = await _mediator.Send(new GetIncomeQuery(id));

            return Ok(response);
        }

        [HttpGet]
        [ProducesResponseType(typeof(IncomeModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _mediator.Send(new GetIncomesQuery());

            return Ok(response);
        }

        [HttpPut]
        [ProducesResponseType(typeof(IncomeModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> Update(UpdateIncomeCommand command)
        {
            var response = await _mediator.Send(command);

            return Ok(response);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(IncomeModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var response = await _mediator.Send(new DeleteIncomeCommand(id));

            return Ok(response);
        }
    }
}
