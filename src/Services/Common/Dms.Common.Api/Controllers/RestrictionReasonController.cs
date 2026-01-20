using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Commands.RestrictionReason;
using Dms.Common.Domain.Queries.Country;
using Dms.Common.Domain.Queries.Region;
using Dms.Common.Domain.Queries.RestrictionReason;
using Dms.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PrimeNG.TableFilter.Models;

namespace Dms.Common.Api.Controllers
{
    [Route("api/restriction-reasons")]
    [ApiController]
    public class RestrictionReasonController : ControllerBase
    {
        public readonly IMediator _mediator;

        public RestrictionReasonController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
        public async Task<Guid> Post(CreateRestrictionReasonCommand command)
        {
            var response = _mediator.Send(command);

            return await response;
        }

        [HttpPut]
        [ProducesResponseType(typeof(CountryModel), StatusCodes.Status202Accepted)]
        public async Task<Guid> Put(UpdateRestrictionReasonCommand command)
        {
            var result = await _mediator.Send(command);

            return result;
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResult<bool>), StatusCodes.Status204NoContent)]
        public async Task<ApiResult<bool>> Delete(Guid id)
        {
            var result = await _mediator.Send(new DeleteRestrictionReasonCommand(id));

            return result;
        }

        [HttpPost("delete-range")]
        [ProducesResponseType(typeof(ApiResult<bool>), StatusCodes.Status204NoContent)]
        public async Task<ApiResult<bool>> DeleteRange(Guid[] ids)
        {
            var result = await _mediator.Send(new DeleteRestrictionReasonsCommand(ids));

            return result;
        }
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<RestrictionReasonModel>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<RestrictionReasonModel>> Get()
        {
            var result = await _mediator.Send(new GetRestrictionReasonsQuery());

            return result;
        }
        //[HttpGet("all")]
        //[ProducesResponseType(typeof(CountryModel), StatusCodes.Status200OK)]
        //public async Task<IEnumerable<CountryModel>> Get()
        //{
        //    var result = await _mediator.Send(new ());

        //    return result;
        //}

        [HttpPost("table-list")]
        [ProducesResponseType(typeof(TableDataResult), StatusCodes.Status200OK)]
        public async Task<TableDataResult> TableList([FromBody] TableFilterModel filter)
        {
            var result = await _mediator.Send(new GetRestrictionReasonsTableQuery(filter));
            return result;
        }

    }
}
