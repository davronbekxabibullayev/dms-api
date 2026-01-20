using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Commands.Tooth;
using Dms.Common.Domain.Queries.Tooth;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Dms.Common.Api.Controllers
{
    [Route("api/tooth")]
    [ApiController]
    public class TeethController : ControllerBase
    {
        public readonly IMediator _mediator;

        public TeethController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(ToothModel), StatusCodes.Status201Created)]
        public async Task<Guid> CreateTeeth(CreateToothCommand command)
        {
            var result = await _mediator.Send(command);

            return result;
        }

        [HttpPut]
        [ProducesResponseType(typeof(ToothModel), StatusCodes.Status202Accepted)]
        public async Task<Guid> UpdateTeeth(UpdateToothCommand command)
        {
            var result = await _mediator.Send(command);

            return result;
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ToothModel), StatusCodes.Status204NoContent)]
        public async Task<bool> DeleteTeeth(DeleteToothCommand command)
        {
            var result = await _mediator.Send(command);

            return result;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ToothModel), StatusCodes.Status200OK)]
        public async Task<ToothModel> GetTeeth(Guid id)
        {
            var result = await _mediator.Send(new GetTeethQuery(id));

            return result;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ToothModel>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<ToothModel>> GetTeeth()
        {
            var result = await _mediator.Send(new GetToothQuery());

            return result;
        }

        [HttpGet("{code}")]
        [ProducesResponseType(typeof(ToothModel), StatusCodes.Status200OK)]
        public async Task<ToothModel> SearchCodeTeeth(string code)
        {
            var result = await _mediator.Send(new SearchCodeTeethQuery(code));

            return result;
        }

        [HttpPost("{codes}")]
        [ProducesResponseType(typeof(IEnumerable<ToothModel>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<ToothModel>> SearchCodeTooth([FromBody] string[] codes)
        {
            var result = await _mediator.Send(new SearchCodeToothQuery(codes));

            return result;
        }

    }
}
