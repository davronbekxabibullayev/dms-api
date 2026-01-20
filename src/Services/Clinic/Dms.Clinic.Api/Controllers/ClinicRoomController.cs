using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Commands.ClinicRoom;
using Dms.Clinic.Domain.Queries.ClinicRoom;
using Dms.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Dms.Clinic.Api.Controllers
{
    [Route("api/clinic-room")]
    [ApiController]
    public class ClinicRoomController : Controller
    {
        private readonly IMediator _mediator;
        public ClinicRoomController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
        public async Task<Guid> Create(CreateClinicRoomCommand command)
        {
            var result = await _mediator.Send(command);
            return result;
        }


        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ClinicRoomModel), StatusCodes.Status200OK)]
        public async Task<ClinicRoomModel> Get(Guid id)
        {
            var result = await _mediator.Send(new GetClinicRoomQuery(id));
            return result;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ClinicRoomModel>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<ClinicRoomModel>> GetAll()
        {
            var result = await _mediator.Send(new GetAllClinicRoomsQuery());
            return result;
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<bool> Delete(Guid id)
        {
            var result = await _mediator.Send(new DeleteClinicRoomCommand(id));
            return result;
        }

        [HttpPost("{delete-range}")]
        [ProducesResponseType(typeof(ApiResult<bool>), StatusCodes.Status200OK)]
        public async Task<ApiResult<bool>> DeleteRange(Guid[] id)
        {
            var result = await _mediator.Send(new DeleteClinicRoomsCommand(id));
            return result;
        }

        [HttpPut]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
        public async Task<Guid> Update(UpdateClinicRoomCommand command)
        {
            var result = await _mediator.Send(command);
            return result;
        }
    }
}
