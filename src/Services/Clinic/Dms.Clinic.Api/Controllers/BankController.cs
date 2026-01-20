using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Commands.Bank;
using Dms.Clinic.Domain.Queries.Bank;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Dms.Clinic.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize]
    public class BankController : ControllerBase
    {
        private readonly IMediator _mediator;
        public BankController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("All")]
        [ProducesResponseType(typeof(IEnumerable<BankModel>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Get()
        {
            var result = await _mediator.Send(new GetAllBanksQuery());
            return Ok(result);
        }

        [HttpPost]
        [ProducesResponseType(typeof(BankModel), StatusCodes.Status200OK)]
        public async Task<IActionResult> Create(CreateBankCommand command)
        {
            var result = await _mediator.Send(command);

            return Ok(result);
        }

    }

}
