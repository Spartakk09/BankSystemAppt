using BankSytemAppt.Business.Models;
using BankSytemAppt.Business.Services;
using Microsoft.AspNetCore.Mvc;

namespace BankSystemAppt.API.Controllers;
[Route("api/[controller]")]
[ApiController]
public class CustomerController : ControllerBase
{
    protected readonly ICustomerService _customerService;

    public CustomerController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [Route("Create")]
    [HttpPost]
    public async Task<BaseResponse> CreateCustmerAsync([FromBody] CustomerCreateRequestModel model, CancellationToken ct)
    {
        var response  = await _customerService.CreateCustomerAsync(model, ct);
        return response;
    }

    [Route("ViewOperationHistory/{customerId}")]
    [HttpGet]
    public async Task<BaseResponse> ViewOperationHistoryAsync(int customerId, int skip =0, int take = 10,CancellationToken ct = default)
    {
        var response = await _customerService.ViewOperationHistoryAsync(customerId,skip,take,ct);
        return response;
    }
}
