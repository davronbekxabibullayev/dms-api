using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Commands.Diagnose;
using Dms.Common.Domain.Queries.Diagnose;
using Dms.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PrimeNG.TableFilter.Models;

namespace Dms.Common.Api.Controllers
{
    [Route("api/diagnoses")]
    [ApiController]
    public class DiagnoseController : ControllerBase
    {
        public readonly IMediator _mediator;

        public DiagnoseController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(DiagnoseModel), StatusCodes.Status201Created)]
        public async Task<Guid> CreateDiagnose(CreateDiagnoseCommand command)
        {
            var response = await _mediator.Send(command);

            return response;
        }



        [HttpPut]
        [ProducesResponseType(typeof(DiagnoseModel), StatusCodes.Status202Accepted)]
        public async Task<Guid> UpdateDiagnose(UpdateDiagnoseCommand command)
        {
            var result = await _mediator.Send(command);

            return result;
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResult<bool>), StatusCodes.Status204NoContent)]
        public async Task<ApiResult<bool>> DeleteDiagnose(Guid Id)
        {
            var result = await _mediator.Send(new DeleteDiagnoseCommand(Id));

            return result;
        }

        [HttpPost("delete-range")]
        [ProducesResponseType(typeof(ApiResult<bool>), StatusCodes.Status204NoContent)]
        public async Task<ApiResult<bool>> DeleteRange(Guid[] id)
        {
            var result = await _mediator.Send(new DeleteDiagnossesCommand(id));

            return result;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(DiagnoseModel), StatusCodes.Status200OK)]
        public async Task<DiagnoseModel> GetDiagnose(Guid id)
        {
            var result = await _mediator.Send(new GetDiagnoseQuery(id));

            return result;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<DiagnoseModel>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<DiagnoseModel>> GetDiagnose()
        {
            var result = await _mediator.Send(new GetDiagnosesQuery());

            return result;
        }

        [HttpPost("table-list")]
        [ProducesResponseType(typeof(TableDataResult), StatusCodes.Status200OK)]
        public async Task<TableDataResult> TableList([FromBody] TableFilterModel filter)
        {
            var result = await _mediator.Send(new GetDiagnossesTableQuery(filter));
            return result;
        }

        [HttpGet("search")]
        [ProducesResponseType(typeof(DiagnoseModel), StatusCodes.Status200OK)]
        public async Task<IEnumerable<DiagnoseModel>> SearchDiagnoses(string queryText)
        {
            var result = await _mediator.Send(new SearchDiagnosesQuery(queryText));

            return result;
        }
    }
}

