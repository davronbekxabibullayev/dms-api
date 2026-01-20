using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Commands.Product;
using Dms.Warehouse.Domain.Queries.Product;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Dms.Warehouse.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProductController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(WareHouseModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> Create(CreateProductCommand command)
        {
            var response = await _mediator.Send(command);

            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(WareHouseModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> Get(Guid id)
        {
            var response = await _mediator.Send(new GetProductQuery(id));

            return Ok(response);
        }

        [HttpGet]
        [ProducesResponseType(typeof(WareHouseModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _mediator.Send(new GetProductsQuery());

            return Ok(response);
        }

        [HttpPut]
        [ProducesResponseType(typeof(WareHouseModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> Update(UpdateProductCommand command)
        {
            var response = await _mediator.Send(command);

            return Ok(response);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(WareHouseModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var response = await _mediator.Send(new DeleteProductCommand(id));

            return Ok(response);
        }
    }
}
