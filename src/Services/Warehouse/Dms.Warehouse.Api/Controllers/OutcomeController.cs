using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Commands.Outcome;
using Dms.Warehouse.Domain.Queries.Outcome;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Dms.Warehouse.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OutcomeController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OutcomeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(OutcomeModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> Create(CreateOutcomeCommand command)
        {
            var response = await _mediator.Send(command);

            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(OutcomeModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> Get(Guid id)
        {
            var response = await _mediator.Send(new GetOutcomeQuery(id));

            return Ok(response);
        }

        [HttpGet]
        [ProducesResponseType(typeof(OutcomeModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _mediator.Send(new GetOutcomesQuery());

            return Ok(response);
        }

        [HttpPut]
        [ProducesResponseType(typeof(OutcomeModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> Update(UpdateOutcomeCommand command)
        {
            var response = await _mediator.Send(command);

            return Ok(response);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(OutcomeModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var response = await _mediator.Send(new DeleteOutcomeCommand(id));

            return Ok(response);
        }
    }
}
