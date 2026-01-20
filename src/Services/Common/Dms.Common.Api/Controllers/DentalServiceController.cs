
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Commands.DentalService;
using Dms.Common.Domain.Queries.DentalService;
using Dms.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PrimeNG.TableFilter.Models;

namespace Dms.Common.Api.Controllers
{
    [Route("api/dental-services")]
    [ApiController]
    public class DentalServiceController : ControllerBase
    {
        public readonly IMediator _mediator;

        public DentalServiceController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(DentalServiceModel), StatusCodes.Status201Created)]
        public async Task<Guid> CreateDentalService(CreateDentalServiceCommand command)
        {
            var response = _mediator.Send(command);

            return await response;
        }

        [HttpPut]
        [ProducesResponseType(typeof(DentalServiceModel), StatusCodes.Status202Accepted)]
        public async Task<Guid> UpdateDentalService(UpdateDentalServiceCommand command)
        {
            var result = await _mediator.Send(command);

            return result;
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(DentalServiceModel), StatusCodes.Status204NoContent)]
        public async Task<bool> DeleteDentalService(Guid Id)
        {
            var result = await _mediator.Send(new DeleteDentalServiceCommand(Id));

            return result;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(DentalServiceModel), StatusCodes.Status200OK)]
        public async Task<DentalServiceModel> GetDentalService(Guid id)
        {
            var result = await _mediator.Send(new GetDentalServiceQuery(id));

            return result;
        }

        [HttpGet("all")]
        [ProducesResponseType(typeof(DentalServiceModel), StatusCodes.Status200OK)]
        public async Task<IEnumerable<DentalServiceModel>> GetDentalService()
        {
            var result = await _mediator.Send(new GetDentalServicesQuery());

            return result;
        }

        [HttpGet("{code}")]
        [ProducesResponseType(typeof(DentalServiceModel), StatusCodes.Status200OK)]
        public async Task<DentalServiceModel> SearchCodeDentalService(string code)
        {
            var result = await _mediator.Send(new SearchCodeDentalServiceQuery(code));

            return result;
        }

        [HttpGet("{name}")]
        [ProducesResponseType(typeof(DentalServiceModel), StatusCodes.Status200OK)]
        public async Task<IEnumerable<DentalServiceModel>> SearchDentalServices(string name)
        {
            var result = await _mediator.Send(new SearchDentalServicesQuery(name));

            return result;
        }

        [HttpGet("{codes}")]
        [ProducesResponseType(typeof(DentalServiceModel), StatusCodes.Status200OK)]
        public async Task<IEnumerable<DentalServiceModel>> SearchCodeDentalServices(string[] codes)
        {
            var result = await _mediator.Send(new SearchCodeDentalServicesQuery(codes));

            return result;
        }

        [HttpPost("table-list")]
        [ProducesResponseType(typeof(TableDataResult), StatusCodes.Status200OK)]
        public async Task<TableDataResult> TableList([FromBody] TableFilterModel filter)
        {
            var result = await _mediator.Send(new GetDentalServicesTableQuery(filter));
            return result;
        }

        [HttpPost("delete-range")]
        [ProducesResponseType(typeof(ApiResult<bool>), StatusCodes.Status204NoContent)]
        public async Task<ApiResult<bool>> DeleteRange(Guid[] id)
        {
            var result = await _mediator.Send(new DeleteDentalServicesCommand(id));

            return result;
        }

    }
}
