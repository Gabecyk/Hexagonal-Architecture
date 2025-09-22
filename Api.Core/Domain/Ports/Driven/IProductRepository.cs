using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdaptersPorts.Api.Core.Domain.Ports.Driven
{
    public interface IProductRepository
    {
        Task SaveAsync(Product product);
        Task<Product?> GetByAsync(Guid id);
    }
}