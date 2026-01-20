using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Commands.Profession;
using Dms.Common.Domain.Queries.Profession;
using Dms.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PrimeNG.TableFilter.Models;

namespace Dms.Common.Api.Controllers
{
    [Route("api/professions")]
    [ApiController]
    public class ProfessionController : ControllerBase
    {
        public readonly IMediator _mediator;

        public ProfessionController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(ProfessionModel), StatusCodes.Status201Created)]
        public async Task<Guid> CreateProfession(CreateProfessionCommand command)
        {
            var response = await _mediator.Send(command);

            return response;
        }

        [HttpPut]
        [ProducesResponseType(typeof(ProfessionModel), StatusCodes.Status202Accepted)]
        public async Task<Guid> UpdateProfession(UpdateProfessionCommand command)
        {
            var result = await _mediator.Send(command);

            return result;
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResult<bool>), StatusCodes.Status204NoContent)]
        public async Task<ApiResult<bool>> DeleteProfession(Guid Id)
        {
            var result = await _mediator.Send(new DeleteProfessionCommand(Id));

            return result;
        }
        [HttpPost("delete-range")]
        [ProducesResponseType(typeof(ApiResult<bool>), StatusCodes.Status204NoContent)]
        public async Task<ApiResult<bool>> DeleteRange(Guid[] ids)
        {
            var result = await _mediator.Send(new DeleteProfessionsCommand(ids));

            return result;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ProfessionModel), StatusCodes.Status200OK)]
        public async Task<ProfessionModel> GetProfession(Guid id)
        {
            var result = await _mediator.Send(new GetProfessionQuery(id));

            return result;
        }

        [HttpGet("all")]
        [ProducesResponseType(typeof(ProfessionModel), StatusCodes.Status200OK)]
        public async Task<IEnumerable<ProfessionModel>> GetProfession()
        {
            var result = await _mediator.Send(new GetProfessionsQuery());

            return result;
        }

        [HttpGet("{code}")]
        [ProducesResponseType(typeof(ProfessionModel), StatusCodes.Status200OK)]
        public async Task<ProfessionModel> SearchCodeProfession(string code)
        {
            var result = await _mediator.Send(new SearchCodeProfessionQuery(code));

            return result;
        }

        [HttpGet("{name}")]
        [ProducesResponseType(typeof(ProfessionModel), StatusCodes.Status200OK)]
        public async Task<IEnumerable<ProfessionModel>> SearchProfessions(string name)
        {
            var result = await _mediator.Send(new SearchProfessionsQuery(name));

            return result;
        }

        [HttpPost("{codes}")]
        [ProducesResponseType(typeof(IEnumerable<ProfessionModel>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<ProfessionModel>> SearchCodeProfessions([FromBody] string[] codes)
        {
            var result = await _mediator.Send(new SearchCodeProfessionsQuery(codes));

            return result;
        }

        [HttpPost("table-list")]
        [ProducesResponseType(typeof(TableDataResult), StatusCodes.Status200OK)]
        public async Task<TableDataResult> TableList([FromBody] TableFilterModel filter)
        {
            var result = await _mediator.Send(new GetProfessionsTableQuery(filter));
            return result;
        }


    }
}
