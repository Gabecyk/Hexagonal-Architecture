using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AdaptersPorts.Api.Core.Domain;
using AdaptersPorts.Api.Core.Domain.Ports.Driven;

namespace AdaptersPorts.Api.Infrastructure.Persistence
{
    public class MySqlProductRepository : IProductRepository
{
    private readonly ProductDbContext _context;

    // Injeta o DbContext via construtor.
    public MySqlProductRepository(ProductDbContext context)
    {
        _context = context;
    }

    public async Task SaveAsync(Product product)
    {
        // Adiciona a nova entidade ao rastreador de mudanças do EF Core.
        await _context.Products.AddAsync(product);
        
        // Efetivamente salva as mudanças no banco de dados.
        await _context.SaveChangesAsync();
    }

    public async Task<Product?> GetByAsync(Guid id)
    {
        // Usa o método FindAsync, que é otimizado para buscar pela chave primária.
        return await _context.Products.FindAsync(id);
    }
}
}