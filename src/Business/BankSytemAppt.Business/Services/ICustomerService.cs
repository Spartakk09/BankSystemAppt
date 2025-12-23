using BankSytemAppt.Business.Models;
using System.Runtime.CompilerServices;

namespace BankSytemAppt.Business.Services;

public interface ICustomerService
{
    public Task<BaseResponse> CreateCustomerAsync(CustomerCreateRequestModel model, CancellationToken ct);
    public Task<BaseResponse> ViewOperationHistoryAsync(int customerId, int skip = 0, int take = 10, CancellationToken ct = default);
    public Task<BaseResponse> CreateOperationAsync(OperationCreateRequestModel model, CancellationToken ct);
}
