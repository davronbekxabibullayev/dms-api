using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Commands.ServiceCategory;
using Dms.Common.Domain.Queries.ServiceCategory;
using Dms.Common.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using PrimeNG.TableFilter.Models;

namespace Dms.Common.Api.Controllers
{
    [Route("api/service-categories")]
    [ApiController]
    public class ServiceCategoryController : ControllerBase
    {
        public readonly IMediator _mediator;

        public ServiceCategoryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(ServiceCategoryModel), StatusCodes.Status201Created)]
        public async Task<Guid> CreateServiceCategory(CreateServiceCategoryCommand command)
        {
            var response = _mediator.Send(command);

            return await response;
        }

        [HttpPut]
        [ProducesResponseType(typeof(ServiceCategoryModel), StatusCodes.Status202Accepted)]
        public async Task<Guid> UpdateServiceCategory(UpdateServiceCategoryCommand command)
        {
            var result = await _mediator.Send(command);

            return result;
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResult<bool>), StatusCodes.Status204NoContent)]
        public async Task<ApiResult<bool>> DeleteServiceCategory(Guid Id)
        {
            var result = await _mediator.Send(new DeleteServiceCategoryCommand(Id));

            return result;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ServiceCategoryModel), StatusCodes.Status200OK)]
        public async Task<ServiceCategoryModel> GetServiceCategory(Guid id)
        {
            var result = await _mediator.Send(new GetServiceCategoryQuery(id));

            return result;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ServiceCategoryModel), StatusCodes.Status200OK)]
        public async Task<IEnumerable<ServiceCategoryModel>> GetServiceCategory()
        {
            var result = await _mediator.Send(new GetServiceCategoriesQuery());

            return result;
        }

        [HttpGet("{code}")]
        [ProducesResponseType(typeof(ServiceCategoryModel), StatusCodes.Status200OK)]
        public async Task<ServiceCategoryModel> SearchCodeServiceCategory(string code)
        {
            var result = await _mediator.Send(new SearchCodeServiceCategoryQuery(code));

            return result;
        }

        [HttpGet("{name}")]
        [ProducesResponseType(typeof(ServiceCategoryModel), StatusCodes.Status200OK)]
        public async Task<IEnumerable<ServiceCategoryModel>> SearchServiceCategories(string name)
        {
            var result = await _mediator.Send(new SearchServiceCategoriesQuery(name));

            return result;
        }

        [HttpPost("{codes}")]
        [ProducesResponseType(typeof(IEnumerable<ServiceCategoryModel>), StatusCodes.Status200OK)]
        public async Task<IEnumerable<ServiceCategoryModel>> SearchCodeServiceCategories([FromBody] string[] codes)
        {
            var result = await _mediator.Send(new SearchCodeServiceCategoriesQuery(codes));

            return result;
        }


        [HttpPost("table-list")]
        [ProducesResponseType(typeof(TableDataResult), StatusCodes.Status200OK)]
        public async Task<TableDataResult> TableList([FromBody] TableFilterModel filter)
        {
            var result = await _mediator.Send(new GetServiceCategoriesTableQuery(filter));
            return result;
        }

    }
}
