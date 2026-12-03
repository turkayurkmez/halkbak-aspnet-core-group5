using ECommerce.API.Options;
using ECommerce.Application.Features.Products.Commands;
using ECommerce.Application.Requests;
using ECommerce.Application.Services;
using ECommerce.Domain;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {

        private readonly ShopOptions shopOptions;
        private readonly IProductService productService;
        private readonly IValidator<CreateProductRequest> validator;

       // private readonly CreateProductCommandHandler createProductCommandHandler;

       private readonly IMediator mediator;
        public ProductsController(IOptions<ShopOptions> options, 
                                  IProductService productService, 
                                  IValidator<CreateProductRequest> validator, 
                                  IMediator mediator)
        {
            shopOptions = options.Value;
            this.productService = productService;
            this.validator = validator;
            this.mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {

            return Ok(await productService.GetProductsAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {

            return Ok(await productService.GetProductAsync(id));
        }


        [HttpGet("summary")]
        public async Task<IActionResult> GetSummaries()
        {
            return Ok(await productService.GetProductSummariesAsync());
        }

        [HttpGet("get-by-category/{id:int}")]
        public async Task<IActionResult> GetWithCategory(int id)
        {
            return Ok(await productService.GetProductsWithCategory(id));
        }


        [HttpPost]
        public async Task<IActionResult> Create(CreateProductRequest request)
        {
            var result = await validator.ValidateAsync(request);
            if (!result.IsValid)
            {
                return BadRequest(result.Errors.Select(e=> new {e.PropertyName, e.ErrorMessage}));
            }


            var product = await mediator.Send(request);
            return CreatedAtAction(nameof(GetProduct), routeValues: new { id = product.Id }, value: product);
        }

        [HttpGet("info")]
        public IActionResult GetShopInfo()
        {
            return Ok(shopOptions);
        }


    }
}
