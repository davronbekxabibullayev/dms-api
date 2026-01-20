using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Commands.Sku;
using Dms.Warehouse.Domain.Queries.Sku;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Dms.Warehouse.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SkuController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SkuController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(SkuModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> Create(CreateSkuCommand command)
        {
            var response = await _mediator.Send(command);

            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(SkuModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> Get(Guid id)
        {
            var response = await _mediator.Send(new GetSkuQuery(id));

            return Ok(response);
        }

        [HttpGet]
        [ProducesResponseType(typeof(SkuModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _mediator.Send(new GetSkuesQuery()); ; ;

            return Ok(response);
        }

        [HttpPut]
        [ProducesResponseType(typeof(SkuModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> Update(UpdateSkuCommand command)
        {
            var response = await _mediator.Send(command);

            return Ok(response);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(SkuModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var response = await _mediator.Send(new DeleteSkuCommand(id));

            return Ok(response);
        }
    }
}
