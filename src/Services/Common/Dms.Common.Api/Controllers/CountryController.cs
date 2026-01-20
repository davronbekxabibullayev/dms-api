
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Commands.Country;
using Dms.Common.Domain.Queries.Country;
using Dms.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PrimeNG.TableFilter.Models;

namespace Dms.Common.Api.Controllers
{
    [Route("api/countries")]
    [ApiController]
    public class CountryController : ControllerBase
    {
        public readonly IMediator _mediator;

        public CountryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(CountryModel), StatusCodes.Status201Created)]
        public async Task<Guid> Post(CreateCountryCommand command)
        {
            var response = _mediator.Send(command);

            return await response;
        }

        [HttpPut]
        [ProducesResponseType(typeof(CountryModel), StatusCodes.Status202Accepted)]
        public async Task<Guid> Put(UpdateCountryCommand command)
        {
            var result = await _mediator.Send(command);

            return result;
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResult<bool>), StatusCodes.Status204NoContent)]
        public async Task<ApiResult<bool>> Delete(Guid id)
        {
            var result = await _mediator.Send(new DeleteCountryCommand(id));

            return result;
        }

        [HttpPost("delete-range")]
        [ProducesResponseType(typeof(ApiResult<bool>), StatusCodes.Status204NoContent)]
        public async Task<ApiResult<bool>> DeleteRange(Guid[] id)
        {
            var result = await _mediator.Send(new DeleteCountriesCommand(id));

            return result;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(CountryModel), StatusCodes.Status200OK)]
        public async Task<CountryModel> Get(Guid id)
        {
            var result = await _mediator.Send(new GetCountryQuery(id));

            return result;
        }

        [HttpGet("all")]
        [ProducesResponseType(typeof(CountryModel), StatusCodes.Status200OK)]
        public async Task<IEnumerable<CountryModel>> Get()
        {
            var result = await _mediator.Send(new GetCountriesQuery());

            return result;
        }

        [HttpPost("table-list")]
        [ProducesResponseType(typeof(TableDataResult), StatusCodes.Status200OK)]
        public async Task<TableDataResult> TableList([FromBody] TableFilterModel filter)
        {
            var result = await _mediator.Send(new GetCountriesTableQuery(filter));
            return result;
        }

        [HttpGet("code/{code}")]
        [ProducesResponseType(typeof(CountryModel), StatusCodes.Status200OK)]
        public async Task<CountryModel> SearchCodeCountry(string code)
        {
            var result = await _mediator.Send(new SearchCodeCountryQuery(code));

            return result;
        }

        [HttpGet("name/{name}")]
        [ProducesResponseType(typeof(CountryModel), StatusCodes.Status200OK)]
        public async Task<IEnumerable<CountryModel>> SearchCountries(string name)
        {
            var result = await _mediator.Send(new SearchCountriesQuery(name));

            return result;
        }

        [HttpPost("codes")]
        [ProducesResponseType(typeof(CountryModel), StatusCodes.Status200OK)]
        public async Task<IEnumerable<CountryModel>> SearchCodeCountries([FromBody] string[] codes)
        {
            var result = await _mediator.Send(new SearchCodeCountriesQuery(codes));

            return result;
        }

    }
}
