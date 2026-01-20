using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Commands.City;
using Dms.Common.Domain.Queries.City;
using Dms.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PrimeNG.TableFilter.Models;

namespace Dms.Common.Api.Controllers
{
    [Route("api/cities")]
    [ApiController]
    public class CityController : ControllerBase
    {
        public readonly IMediator _mediator;

        public CityController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
        public async Task<Guid> CreateCity(CreateCityCommand command)
        {
            var response = _mediator.Send(command);

            return await response;
        }
        [HttpPost("table-list")]
        [ProducesResponseType(typeof(TableDataResult), StatusCodes.Status200OK)]
        public async Task<TableDataResult> TableList([FromBody] TableFilterModel filter)
        {
            var result = await _mediator.Send(new GetCitiesTableQuery(filter));
            return result;
        }

        [HttpPut]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status202Accepted)]
        public async Task<Guid> UpdateCity(UpdateCityCommand command)
        {
            var result = await _mediator.Send(command);

            return result;
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResult<bool>), StatusCodes.Status204NoContent)]
        public async Task<ApiResult<bool>> DeleteCity(Guid Id)
        {
            var result = await _mediator.Send(new DeleteCityCommand(Id));

            return result;
        }

        [HttpPost("delete-range")]
        [ProducesResponseType(typeof(ApiResult<bool>), StatusCodes.Status204NoContent)]
        public async Task<ApiResult<bool>> DeleteRange(Guid[] id)
        {
            var result = await _mediator.Send(new DeleteCitiesCommand(id));

            return result;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(CityModel), StatusCodes.Status200OK)]
        public async Task<CityModel> GetCity(Guid id)
        {
            var result = await _mediator.Send(new GetCityQuery(id));

            return result;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<CityModel>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<CityModel>> GetCity()
        {
            var result = await _mediator.Send(new GetCitiesQuery());

            return result;
        }

        [HttpGet("code/{code}")]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
        public async Task<CityModel> SearchCodeCity(string code)
        {
            var result = await _mediator.Send(new SearchCodeCityQuery(code));

            return result;
        }

        [HttpGet("name/{name}")]
        [ProducesResponseType(typeof(IEnumerable<CityModel>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<CityModel>> SearchCities(string name)
        {
            var result = await _mediator.Send(new SearchCitiesQuery(name));

            return result;
        }

        [HttpPost("{codes}")]
        [ProducesResponseType(typeof(IEnumerable<CityModel>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<CityModel>> SearchCodeCities([FromBody] string[] codes)
        {
            var result = await _mediator.Send(new SearchCodeCitiesQuery(codes));

            return result;
        }

        [HttpGet("region/{id}/cities")]//done
        [ProducesResponseType(typeof(IEnumerable<CityModel>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<CityModel>> GetRegionsCountry(Guid id)
        {
            var result = await _mediator.Send(new GetCitiesRegionQuery(id));

            return result;
        }
    }
}
