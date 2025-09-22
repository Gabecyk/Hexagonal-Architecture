using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdaptersPorts.Api.Core.Domain.Ports.Driving
{
    public interface ICreateProductUseCase
    {
        Task<Guid> HandleAsync(string name, decimal price);
    }
}