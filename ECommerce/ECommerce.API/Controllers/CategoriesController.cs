using ECommerce.Application.Features.Categories.Commands.CreateCategory;
using ECommerce.Application.Services;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController(ICategoryService categoryService, IMediator mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await categoryService.GetCategories());
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryRequest request)
        {
           var response = await mediator.Send(request);
           return Created("http://demo-url.com",response);
        }
    }
}
