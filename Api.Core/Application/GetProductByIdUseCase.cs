using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdaptersPorts.Api.Core.Domain;
using AdaptersPorts.Api.Core.Domain.Ports.Driven;
using AdaptersPorts.Api.Core.Domain.Ports.Driving;

namespace AdaptersPorts.Api.Core.Application
{
    public class GetProductByIdUseCase : IGetProductByIdUseCase
    {
        private readonly IProductRepository _productRepository;

        public GetProductByIdUseCase(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public Task<Product?> HandleAsync(Guid id)
        {
            return _productRepository.GetByAsync(id);
        }
    }
}