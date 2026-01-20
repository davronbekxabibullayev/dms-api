using Dms.Common.Contracts.Models;
using Dms.Common.Contracts.Requests.ServiceGroup;
using Dms.Common.Domain.Commands.ServiceCategory;
using Dms.Common.Domain.Commands.ServiceGroup;
using Dms.Common.Domain.Queries.ServiceGroup;
using Dms.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PrimeNG.TableFilter.Models;

namespace Dms.Common.Api.Controllers
{
    [Route("api/service-groups")]
    [ApiController]
    public class ServiceGroupController : ControllerBase
    {
        public readonly IMediator _mediator;

        public ServiceGroupController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
        public async Task<Guid> CreateServiceGroup(CreateServiceGroupRequest request)
        {
            var response = _mediator.Send(new CreateServiceGroupCommand(request));

            return await response;
        }

        [HttpPut]
        [ProducesResponseType(typeof(Guid), StatusCodes.Status202Accepted)]
        public async Task<Guid> UpdateServiceGroup(UpdateServiceGroupRequest request)
        {
            var result = await _mediator.Send(new UpdateServiceGroupCommand(request));

            return result;
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ServiceGroupModel), StatusCodes.Status204NoContent)]
        public async Task<ApiResult<bool>> DeleteServiceGroup(Guid Id)
        {
            var result = await _mediator.Send(new DeleteServiceGroupCommand(Id));

            return new ApiResult<bool>(result, "SUCCESS");
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ServiceGroupModel), StatusCodes.Status200OK)]
        public async Task<ServiceGroupModel> GetServiceGroup(Guid id)
        {
            var result = await _mediator.Send(new GetServiceGroupQuery(id));

            return result;
        }

        [HttpPost("delete-range")]
        [ProducesResponseType(typeof(ApiResult<bool>), StatusCodes.Status204NoContent)]
        public async Task<ApiResult<bool>> DeleteRange(Guid[] id)
        {
            var result = await _mediator.Send(new DeleteServiceGroupsCommand(id));

            return result;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ServiceGroupModel), StatusCodes.Status200OK)]
        public async Task<IEnumerable<ServiceGroupModel>> GetServiceGroup()
        {
            var result = await _mediator.Send(new GetServiceGroupsQuery());

            return result;
        }

        [HttpGet("{code}")]
        [ProducesResponseType(typeof(ServiceGroupModel), StatusCodes.Status200OK)]
        public async Task<ServiceGroupModel> SearchCodeServiceGroup(string code)
        {
            var result = await _mediator.Send(new SearchCodeServiceGroupQuery(code));

            return result;
        }

        [HttpGet("{name}")]
        [ProducesResponseType(typeof(ServiceGroupModel), StatusCodes.Status200OK)]
        public async Task<IEnumerable<ServiceGroupModel>> SearchServiceGroups(string name)
        {
            var result = await _mediator.Send(new SearchServiceGroupsQuery(name));

            return result;
        }

        [HttpPost("{codes}")]
        [ProducesResponseType(typeof(IEnumerable<ServiceGroupModel>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<ServiceGroupModel>> SearchCodeServiceGroups([FromBody] string[] codes)
        {
            var result = await _mediator.Send(new SearchCodeServiceGroupsQuery(codes));

            return result;
        }

        [HttpPost("table-list")]
        [ProducesResponseType(typeof(TableDataResult), StatusCodes.Status200OK)]
        public async Task<TableDataResult> TableList([FromBody] TableFilterModel filter)
        {
            var result = await _mediator.Send(new GetServiceGroupsTableQuery(filter));
            return result;
        }

    }
}
