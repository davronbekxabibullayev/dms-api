using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Commands.MeasurementUnit;
using Dms.Warehouse.Domain.Queries.MeasurementUnit;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Dms.Warehouse.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MesurementUnitController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MesurementUnitController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(MeasurementUnitModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> Create(CreateMeasurementUnitCommand command)
        {
            var response = await _mediator.Send(command);

            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(MeasurementUnitModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> Get([FromRoute] Guid id)
        {
            var response = await _mediator.Send(new GetMeasurementUnitQuery(id));

            return Ok(response);
        }

        [HttpGet]
        [ProducesResponseType(typeof(MeasurementUnitModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _mediator.Send(new GetMeasurementUnitsQuery());

            return Ok(response);
        }

        [HttpPut]
        [ProducesResponseType(typeof(MeasurementUnitModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> Update(UpdateMeasurementUnitCommand command)
        {
            var response = await _mediator.Send(command);

            return Ok(response);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(MeasurementUnitModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var response = await _mediator.Send(new DeleteMeasurementUnitCommand(id));

            return Ok(response);
        }
    }
}
