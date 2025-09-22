using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdaptersPorts.Api.Core.Domain.Ports.Driving
{
    public interface IGetProductByIdUseCase
    {
        Task<Product?> HandleAsync(Guid id);
    }
}