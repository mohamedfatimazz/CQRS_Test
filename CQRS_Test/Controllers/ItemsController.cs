using CQRS_Lib.CQRS.Commands;
using CQRS_Lib.CQRS.Quaries;
using CQRS_Lib.Data.Models;
using CQRS_Lib.Reos;
using CQRS_Lib.Reos.ReosClass;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CQRS_Test.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemsController : ControllerBase
    {
        public ItemsController(IItemsRepos repos,IMediator mediator)
        {
            _repos = repos;
            _mediator = mediator;
        }
        private readonly IItemsRepos _repos;
        private readonly IMediator _mediator;
        [HttpGet]
        public async Task<IActionResult> GetItems()
        {
            //  return Ok(_repos.GetItems());
            var result = await _mediator.Send(new GatAllItemsQuery());
            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> InsertItem(Item item)
        {
            //_repos.InsertItem(item);
            //return Ok(item);
            var result = await _mediator.Send(new InsertItemCommand(item));
            return Ok(result);
        }
    }
}
