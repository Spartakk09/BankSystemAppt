using BankSytemAppt.Business.Models;
using BankSytemAppt.Business.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BankSystemAppt.API.Controllers;
[Route("api/[controller]")]
[ApiController]
public class BankController : ControllerBase
{
    protected readonly IBankService _bankService;
    public BankController(IBankService bankService)
    {
        _bankService = bankService;
    }

    [Route("DepositMoney/{customerId}")]
    [HttpPost]
    public async Task<BaseResponse> DepositMoneyAsync(int customerId, decimal amount,CancellationToken ct)
    {
        var response = await _bankService.DepositingMoneyAsync(customerId, amount, ct);
        return response;
    }

    [Route("WithdrawMoney/{customerId}")]
    [HttpPost]
    public async Task<BaseResponse> WithdrawMoneyAsync(int customerId, decimal amount, CancellationToken ct)
    {
        var response = await _bankService.WithDrawMoneyAsync(customerId, amount, ct);
        return response;
    }
}
