using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Commands.Region;
using Dms.Common.Domain.Queries.Region;
using Dms.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PrimeNG.TableFilter.Models;

namespace Dms.Common.Api.Controllers
{
    [Route("api/regions")]
    [ApiController]
    public class RegionController : ControllerBase
    {
        public readonly IMediator _mediator;

        public RegionController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]//done
        [ProducesResponseType(typeof(RegionModel), StatusCodes.Status201Created)]
        public async Task<Guid> CreateRegion(CreateRegionCommand command)
        {
            var response = _mediator.Send(command);

            return await response;
        }

        [HttpPut]//DONE
        [ProducesResponseType(typeof(Guid), StatusCodes.Status202Accepted)]
        public async Task<Guid> UpdateRegion(UpdateRegionCommand command)
        {
            var result = await _mediator.Send(command);
            return result;
        }

        [HttpDelete("{id}")]//done
        [ProducesResponseType(typeof(ApiResult<bool>), StatusCodes.Status204NoContent)]
        public async Task<ApiResult<bool>> DeleteRegion(Guid id)
        {
            var result = await _mediator.Send(new DeleteRegionCommand(id));

            return result;
        }

        [HttpPost("delete-range")]
        [ProducesResponseType(typeof(ApiResult<bool>), StatusCodes.Status204NoContent)]
        public async Task<ApiResult<bool>> DeleteRange(Guid[] id)
        {
            var result = await _mediator.Send(new DeleteRegionsCommand(id));

            return result;
        }

        [HttpGet("{id}")]//done
        [ProducesResponseType(typeof(RegionModel), StatusCodes.Status200OK)]
        public async Task<RegionModel> GetRegion(Guid id)
        {
            var result = await _mediator.Send(new GetRegionQuery(id));

            return result;
        }
        [HttpGet("country/{id}/regions")]//done
        [ProducesResponseType(typeof(IEnumerable<RegionModel>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<RegionModel>> GetRegionsCountry(Guid id)
        {
            var result = await _mediator.Send(new GetRegionsCountryQuery(id));

            return result;
        }

        [HttpPost("table-list")]
        [ProducesResponseType(typeof(TableDataResult), StatusCodes.Status200OK)]
        public async Task<TableDataResult> TableList([FromBody] TableFilterModel filter)
        {
            var result = await _mediator.Send(new GetRegionsTableQuery(filter));
            return result;
        }

        [HttpGet]//done
        [ProducesResponseType(typeof(RegionModel), StatusCodes.Status200OK)]
        public async Task<IEnumerable<RegionModel>> GetRegions()
        {
            var result = await _mediator.Send(new GetRegionsQuery());

            return result;
        }

        [HttpGet("code/{code}")]//done
        [ProducesResponseType(typeof(RegionModel), StatusCodes.Status200OK)]
        public async Task<RegionModel> SearchCodeRegion(string code)
        {
            var result = await _mediator.Send(new SearchCodeRegionQuery(code));

            return result;
        }

        [HttpGet("name/{name}")]//done
        [ProducesResponseType(typeof(IEnumerable<RegionModel>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<RegionModel>> SearchRegions(string name)
        {
            var result = await _mediator.Send(new SearchRegionsQuery(name));

            return result;
        }

        [HttpPost("codes")]//done 
        [ProducesResponseType(typeof(IEnumerable<RegionModel>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<RegionModel>> SearchCodeRegions([FromBody] string[] codes)
        {
            var result = await _mediator.Send(new SearchCodeRegionsQuery(codes));

            return result;
        }

    }
}
