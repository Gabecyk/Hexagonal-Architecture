using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdaptersPorts.Api.API.Dtos;
using AdaptersPorts.Api.Core.Domain.Ports.Driving;
using Microsoft.AspNetCore.Mvc;

namespace AdaptersPorts.Api.API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ICreateProductUseCase _createProductUseCase;
        private readonly IGetProductByIdUseCase _getProductByIdUseCase;

        public ProductsController(ICreateProductUseCase createProductUseCase, IGetProductByIdUseCase getProductByIdUseCase)
        {
            _createProductUseCase = createProductUseCase;
            _getProductByIdUseCase = getProductByIdUseCase;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductRequest request)
        {
            var productId = await _createProductUseCase.HandleAsync(request.name, request.price);

            return CreatedAtAction(nameof(GetById), new { id = productId }, new { id = productId });
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var product = await _getProductByIdUseCase.HandleAsync(id);

            return product is not null ? Ok(product) : NotFound();
        }
    }
}