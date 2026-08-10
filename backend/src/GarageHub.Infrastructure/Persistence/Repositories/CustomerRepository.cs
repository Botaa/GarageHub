using GarageHub.Application.Customers;
using GarageHub.Domain.Customers;
using Microsoft.EntityFrameworkCore;

namespace GarageHub.Infrastructure.Persistence.Repositories;

internal sealed class CustomerRepository(GarageHubDbContext dbContext) : ICustomerRepository
{
    public async Task<(IReadOnlyList<Customer> Items, int TotalCount)> GetPageAsync(
        int page,
        int pageSize,
        string? search,
        CancellationToken cancellationToken)
    {
        IQueryable<Customer> query = dbContext.Customers
            .AsNoTracking()
            .Include(customer => customer.Vehicles);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(customer =>
                EF.Functions.ILike(customer.FirstName, $"%{term}%") ||
                EF.Functions.ILike(customer.LastName, $"%{term}%") ||
                (customer.Email != null && EF.Functions.ILike(customer.Email, $"%{term}%")) ||
                EF.Functions.ILike(customer.PhoneNumber, $"%{term}%"));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(customer => customer.LastName)
            .ThenBy(customer => customer.FirstName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Customers.SingleOrDefaultAsync(customer => customer.Id == id, cancellationToken);

    public async Task AddAsync(Customer customer, CancellationToken cancellationToken)
    {
        await dbContext.Customers.AddAsync(customer, cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
