using BankSystemAppt.Data.Models;
using BankSystemAppt.Data.Services;
using BankSytemAppt.Business.Models;
using Microsoft.Data.SqlClient;

namespace BankSytemAppt.Business.Services.Implementation;

public class BankService : IBankService
{
    protected readonly ICustomerRepository _customerRepository;
    protected readonly IOperationRepository _operationRepository;

    public BankService(IOperationRepository operationRepository, ICustomerRepository customerRepository)
    {
        _operationRepository = operationRepository;
        _customerRepository = customerRepository;
    }

    public virtual async Task<BaseResponse> DepositingMoneyAsync(int customerId, decimal amount, CancellationToken ct)
    {
        try
        {
            if (customerId <= 0)
                return new BaseResponse { Status = BaseResponseStatus.ValidationError, Message = "Invalid Customer Id." };

            if (amount <= 0)
                return new BaseResponse { Status = BaseResponseStatus.ValidationError, Message = "Deposit amount must be greater than zero." };

            var customerExists = await _customerRepository.GetCustomerByIdAsync(customerId, ct);
            if (customerExists == null)
                return new BaseResponse { Status = BaseResponseStatus.InvalidCustomer, Message = "Customer does not exist." };

            await _operationRepository.DepositingMoneyAsync(customerId, amount, ct);

            return new BaseResponse { Status = BaseResponseStatus.Success, Message = "Deposit completed successfully." };
        }
        catch (SqlException)
        {
            return new BaseResponse
            {
                Status = BaseResponseStatus.DataBaseError,
                Message = $"A database error occurred while depositing money"
            };
        }
        catch (Exception)
        {
            return new BaseResponse
            {
                Status = BaseResponseStatus.UnknownError,
                Message = $"Unknown error occurred while depositing money"
            };
        }
    }

    public virtual async Task<BaseResponse> WithDrawMoneyAsync(int customerId, decimal amount, CancellationToken ct)
    {
        try
        {
            if (customerId <= 0)
                return new BaseResponse { Status = BaseResponseStatus.ValidationError, Message = "Invalid Customer Id." };

            if (amount <= 0)
                return new BaseResponse { Status = BaseResponseStatus.ValidationError, Message = "Withdrawal amount must be greater than zero." };

            Customer? customerExists = await _customerRepository.GetCustomerByIdAsync(customerId, ct);
            if (customerExists == null)
                return new BaseResponse { Status = BaseResponseStatus.InvalidCustomer, Message = "Customer does not exist." };

            await _operationRepository.WithDrawMoneyAsync(customerId, amount, ct);

            return new BaseResponse { Status = BaseResponseStatus.Success, Message = "Withdrawal completed successfully." };
        }
        catch (SqlException)
        {
            return new BaseResponse
            {
                Status = BaseResponseStatus.DataBaseError,
                Message = $"A database error occurred while withdrawing money"
            };
        }
        catch (Exception)
        {
            return new BaseResponse
            {
                Status = BaseResponseStatus.UnknownError,
                Message = $"Unknown error occurred while withdrawing money"
            };
        }
    }
}
