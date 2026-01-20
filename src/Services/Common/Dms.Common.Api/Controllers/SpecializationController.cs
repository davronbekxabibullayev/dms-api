using Dms.Common.Api.Application.QueryHandlers.Specialization;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Commands.Specialization;
using Dms.Common.Domain.Queries.Specialization;
using Dms.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PrimeNG.TableFilter.Models;

namespace Dms.Common.Api.Controllers
{
    [Route("api/specializations")]
    [ApiController]
    public class SpecializationController : ControllerBase
    {
        public readonly IMediator _mediator;

        public SpecializationController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(SpecializationModel), StatusCodes.Status201Created)]
        public async Task<Guid> CreateSpecialization(CreateSpecializationCommand command)
        {
            var response = _mediator.Send(command);

            return await response;
        }

        [HttpPut]
        [ProducesResponseType(typeof(SpecializationModel), StatusCodes.Status202Accepted)]
        public async Task<Guid> UpdateSpecialization(UpdateSpecializationCommand command)
        {
            var result = await _mediator.Send(command);

            return result;
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResult<bool>), StatusCodes.Status204NoContent)]
        public async Task<ApiResult<bool>> DeleteSpecialization(DeleteSpecializationCommand command)
        {
            var result = await _mediator.Send(command);

            return result;
        }
        [HttpPost("delete-range")]
        [ProducesResponseType(typeof(ApiResult<bool>), StatusCodes.Status204NoContent)]
        public async Task<ApiResult<bool>> DeleteRange(Guid[] id)
        {
            var result = await _mediator.Send(new DeleteSpecializationsCommand(id));

            return result;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(SpecializationModel), StatusCodes.Status200OK)]
        public async Task<SpecializationModel> GetSpecialization(Guid id)
        {
            var result = await _mediator.Send(new GetSpecializationQuery(id));

            return result;
        }

        [HttpGet("all")]
        [ProducesResponseType(typeof(SpecializationModel), StatusCodes.Status200OK)]
        public async Task<IEnumerable<SpecializationModel>> GetSpecialization()
        {
            var result = await _mediator.Send(new GetSpecializationsQuery());

            return result;
        }

        [HttpGet("{code}")]
        [ProducesResponseType(typeof(SpecializationModel), StatusCodes.Status200OK)]
        public async Task<SpecializationModel> SearchCodeSpecialization(string code)
        {
            var result = await _mediator.Send(new SearchCodeSpecializationQuery(code));

            return result;
        }

        [HttpGet("{name}")]
        [ProducesResponseType(typeof(SpecializationModel), StatusCodes.Status200OK)]
        public async Task<IEnumerable<SpecializationModel>> SearchSpecializations(string name)
        {
            var result = await _mediator.Send(new SearchSpecializationQuery(name));

            return result;
        }

        [HttpPost("{codes}")]
        [ProducesResponseType(typeof(IEnumerable<SpecializationModel>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<SpecializationModel>> SearchCodeSpecializations([FromBody] string[] codes)
        {
            var result = await _mediator.Send(new SearchCodeSpecializationsQuery(codes));

            return result;
        }


        [HttpPost("table-list")]
        [ProducesResponseType(typeof(TableDataResult), StatusCodes.Status200OK)]
        public async Task<TableDataResult> TableList([FromBody] TableFilterModel filter)
        {
            var result = await _mediator.Send(new GetSpecializationsTableQuery(filter));
            return result;
        }

    }
}
