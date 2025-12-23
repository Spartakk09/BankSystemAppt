using BankSystemAppt.Data.Models;

namespace BankSystemAppt.Data.Services;

public interface ICustomerRepository
{
    public Task<int?> CreateCustomerAsync(Customer customer, CancellationToken ct);
    public Task<Customer?> GetCustomerByIdAsync(int customerId, CancellationToken ct);
    public Task<IEnumerable<Operation?>> GetOperationsByCustomerIdAsync(int customerId, int skip, int take, CancellationToken ct);
}
