using ECommerce.API.Options;
using ECommerce.Application.Features.Products.Commands;
using ECommerce.Application.Requests;
using ECommerce.Application.Services;
using ECommerce.Domain;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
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
            var request = new GetProductsRequest();
            return Ok(await mediator.Send(request));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            var product = await productService.GetProductAsync(id);
            if (product is null)
            {
                return NotFound($"Ürün bulunamadı: id'si: {id} ");
            }
 
            return Ok(product);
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


        [Authorize(Roles = Roles.Admin)] 
        [HttpPost]        
        public async Task<IActionResult> Create(CreateProductRequest request)
        {
            // var result = await validator.ValidateAsync(request);
            // if (!result.IsValid)
            // {
            //     return BadRequest(result.Errors.Select(e=> new {e.PropertyName, e.ErrorMessage}));
            // }


            var product = await mediator.Send(request);
            return CreatedAtAction(nameof(GetProduct), routeValues: new { id = product.Id }, value: product);
        }


        [Authorize(Policy ="Admin")]
        [HttpPut("{id:int}")]

        public async Task<IActionResult> Update(int id, UpdateProductRequest request)
        {
            if (id != request.Id)
            {
                return BadRequest(new { message = "güncellemek istediğiniz ürün bilgileri tutarsız" });
            }

            await mediator.Send(request);
            return NoContent();
        }





        [HttpGet("info")]
        public IActionResult GetShopInfo()
        {
            return Ok(shopOptions);
        }


    }
}
