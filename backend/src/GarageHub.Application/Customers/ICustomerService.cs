using GarageHub.Contracts.Common;
using GarageHub.Contracts.Customers;

namespace GarageHub.Application.Customers;

public interface ICustomerService
{
    Task<PagedResponse<CustomerListItemResponse>> GetPageAsync(
        int page,
        int pageSize,
        string? search,
        CancellationToken cancellationToken);

    Task<CustomerResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Guid> CreateAsync(CreateCustomerRequest request, CancellationToken cancellationToken);
    Task UpdateAsync(Guid id, UpdateCustomerRequest request, CancellationToken cancellationToken);
    Task ArchiveAsync(Guid id, CancellationToken cancellationToken);
}
