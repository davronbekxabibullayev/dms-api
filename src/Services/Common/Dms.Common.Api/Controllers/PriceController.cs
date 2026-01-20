using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Commands.Price;
using Dms.Common.Domain.Queries.Price;
using Dms.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Dms.Common.Api.Controllers
{
    [Route("api/prices")]
    [ApiController]
    public class PriceController : ControllerBase
    {
        public readonly IMediator _mediator;

        public PriceController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(PriceModel), StatusCodes.Status201Created)]
        public async Task<Guid> CreatePrice(CreatePriceCommand command)
        {
            var response = _mediator.Send(command);

            return await response;
        }

        [HttpPut]
        [ProducesResponseType(typeof(PriceModel), StatusCodes.Status202Accepted)]
        public async Task<Guid> UpdatePrice(UpdatePriceCommand command)
        {
            var result = await _mediator.Send(command);

            return result;
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResult<bool>), StatusCodes.Status204NoContent)]
        public async Task<ApiResult<bool>> DeletePrice(Guid Id)
        {
            var result = await _mediator.Send(new DeletePriceCommand(Id));

            return result;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(PriceModel), StatusCodes.Status200OK)]
        public async Task<PriceModel> GetPrice(Guid id)
        {
            var result = await _mediator.Send(new GetPriceQuery(id));

            return result;
        }

        [HttpGet]
        [ProducesResponseType(typeof(PriceModel), StatusCodes.Status200OK)]
        public async Task<IEnumerable<PriceModel>> GetPrice()
        {
            var result = await _mediator.Send(new GetPricesQuery());

            return result;
        }
        [HttpGet("dental-service/{id}")]
        [ProducesResponseType(typeof(IEnumerable<PriceModel>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<PriceModel>> GetDentalServiePrices(Guid id)
        {
            var result = await _mediator.Send(new GetDentalServicePricesQuery(id));

            return result;
        }
    }
}
