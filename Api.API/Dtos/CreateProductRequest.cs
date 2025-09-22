using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdaptersPorts.Api.API.Dtos
{
    public record CreateProductRequest(string name, decimal price);
}