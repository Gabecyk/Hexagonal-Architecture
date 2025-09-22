using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdaptersPorts.Api.Core.Domain;
using AdaptersPorts.Api.Core.Domain.Ports.Driven;
using AdaptersPorts.Api.Core.Domain.Ports.Driving;

namespace AdaptersPorts.Api.Core.Application
{
    public class CreateProductUseCase : ICreateProductUseCase
    {
        private readonly IProductRepository _productRepository;

        public CreateProductUseCase(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task<Guid> HandleAsync(string name, decimal price)
        {
            var product = new Product(name, price);
            await _productRepository.SaveAsync(product);
            return product.Id;
        }
    }
}