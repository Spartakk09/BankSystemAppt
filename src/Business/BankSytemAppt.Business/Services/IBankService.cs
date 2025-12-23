using BankSytemAppt.Business.Models;

namespace BankSytemAppt.Business.Services;

public interface IBankService
{
    Task<BaseResponse> DepositingMoneyAsync(int customerId, decimal amount, CancellationToken ct);
    Task<BaseResponse> WithDrawMoneyAsync(int customerId, decimal amount, CancellationToken ct);
}
