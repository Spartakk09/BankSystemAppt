using BankSystemAppt.Data.Models;

namespace BankSystemAppt.Data.Services;

public interface IOperationRepository
{
    public Task<int?> CreateOperationAsync(Operation operation, CancellationToken ct);
    public Task DepositingMoneyAsync(int customerId, decimal amount, CancellationToken ct);
    public Task WithDrawMoneyAsync(int customerId, decimal amount, CancellationToken ct);
}
