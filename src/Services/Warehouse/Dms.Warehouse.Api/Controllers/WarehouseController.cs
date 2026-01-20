using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Commands.Warehouse;
using Dms.Warehouse.Domain.Queries.Warehouse;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Dms.Warehouse.Api.Controllers
{
    [Route("api/warehouse")]
    [ApiController]
    public class WareHouseController : ControllerBase
    {
        private readonly IMediator _mediator;

        public WareHouseController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(WareHouseModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> Create(CreateWarehouseCommand command)
        {
            var response = await _mediator.Send(command);

            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(WareHouseModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> Get(Guid id)
        {
            var response = await _mediator.Send(new GetWarehouseQuery(id));

            return Ok(response);
        }

        [HttpGet]
        [ProducesResponseType(typeof(WareHouseModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _mediator.Send(new GetWarehousesQuery());

            return Ok(response);
        }

        [HttpPut]
        [ProducesResponseType(typeof(WareHouseModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> Update(UpdateWareHouseCommand command)
        {
            var response = await _mediator.Send(command);

            return Ok(response);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(WareHouseModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var response = await _mediator.Send(new DeleteWarehouseCommand(id));

            return Ok(response);
        }
    }
}
