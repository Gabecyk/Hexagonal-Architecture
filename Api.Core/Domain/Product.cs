using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AdaptersPorts.Api.Core.Domain
{
    public class Product
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        public Product() {}
        public Product(string name, decimal price)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Nome do produto não pode ser vazio.");
            if (price <= 0)
                throw new ArgumentOutOfRangeException("O preço deve ser positivo.");

            Id = Guid.NewGuid();
            Name = name;
            Price = price;
        }
    }
}