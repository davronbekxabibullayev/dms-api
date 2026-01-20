using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Commands.ProductProvider;
using Dms.Warehouse.Domain.Queries.ProductProvider;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Dms.Warehouse.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductProviderController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ProductProviderController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(ProductProviderModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> Create(CreateProductProviderCommand command)
        {
            var response = await _mediator.Send(command);

            return Ok(response);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ProductProviderModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> Get(Guid id)
        {
            var response = await _mediator.Send(new GetProductProviderQuery(id));

            return Ok(response);
        }

        [HttpGet]
        [ProducesResponseType(typeof(ProductProviderModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _mediator.Send(new GetProductProvidersQuery());

            return Ok(response);
        }

        [HttpPut]
        [ProducesResponseType(typeof(ProductProviderModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> Update(UpdateProductProviderCommand command)
        {
            var response = await _mediator.Send(command);

            return Ok(response);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ProductProviderModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var response = await _mediator.Send(new DeleteProductProviderCommand(id));

            return Ok(response);
        }
    }
}
