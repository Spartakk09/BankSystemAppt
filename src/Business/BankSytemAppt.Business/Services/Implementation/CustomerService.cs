using BankSystemAppt.Data.Models;
using BankSystemAppt.Data.Services;
using BankSytemAppt.Business.Models;
using Microsoft.Data.SqlClient;

namespace BankSytemAppt.Business.Services.Implementation;

public class CustomerService : ICustomerService
{
    protected readonly ICustomerRepository _customerRepository;
    protected readonly IOperationRepository _operationRepository;
    public CustomerService(ICustomerRepository customerRepository, IOperationRepository operationRepository)
    {
        _customerRepository = customerRepository;
        _operationRepository = operationRepository;
    }

    public virtual async Task<BaseResponse> CreateCustomerAsync(CustomerCreateRequestModel model, CancellationToken ct)
    {
        try
        {
            if (string.IsNullOrEmpty(model.FullName))
                return new BaseResponse { Status = BaseResponseStatus.ValidationError, Message = "Customer full name cannot be null or empty." };

            if (string.IsNullOrEmpty(model.Email))
                return new BaseResponse { Status = BaseResponseStatus.ValidationError, Message = "Customer Email name cannot be null or empty." };

            int? newId = await _customerRepository.CreateCustomerAsync(new Customer
            {
                FullName = model.FullName,
                Email = model.Email,
            }, ct);

            if (newId == null || newId <= 0)
                return new BaseResponse { Status = BaseResponseStatus.CreationFailed, Message = "Customer creation failed." };

            return BaseResponse<int?>.Success(newId, "Customer created successfully.");
        }
        catch (SqlException)
        {
            return new BaseResponse
            {
                Status = BaseResponseStatus.DataBaseError,
                Message = $"A database error occurred while creting customer"
            };
        }
        catch (Exception)
        {
            return new BaseResponse
            {
                Status = BaseResponseStatus.UnknownError,
                Message = $"Unknown error occurred while creating customer"
            };
        }
    }

    public virtual async Task<BaseResponse> CreateOperationAsync(OperationCreateRequestModel model, CancellationToken ct)
    {
        try
        {
            if (model.CustomerId <= 0)
                return new BaseResponse { Status = BaseResponseStatus.ValidationError, Message = "Customer ID must be a positive integer." };

            if (model.Amount <= 0)
                return new BaseResponse { Status = BaseResponseStatus.ValidationError, Message = "Operation amount must be a positive value." };

            if (string.IsNullOrEmpty(model.Type))
                return new BaseResponse { Status = BaseResponseStatus.ValidationError, Message = "Operation type cannot be null or empty." };

            var customerExists = await _customerRepository.GetCustomerByIdAsync(model.CustomerId, ct);
            if (customerExists == null)
                return new BaseResponse { Status = BaseResponseStatus.InvalidCustomer, Message = "Customer does not exist." };

            int? newId = await _operationRepository.CreateOperationAsync(new Operation
            {
                CustomerId = model.CustomerId,
                Amount = model.Amount,
                Type = model.Type
            }, ct);

            if (newId == null || newId <= 0)
                return new BaseResponse { Status = BaseResponseStatus.CreationFailed, Message = "Operation creation failed." };

            return BaseResponse<int?>.Success(newId, "Operation created successfully.");
        }
        catch (SqlException)
        {
            return new BaseResponse
            {
                Status = BaseResponseStatus.DataBaseError,
                Message = $"A database error occurred while creating operation"
            };
        }
        catch (Exception)
        {
            return new BaseResponse
            {
                Status = BaseResponseStatus.UnknownError,
                Message = $"Unknown error occurred while creating operation"
            };
        }
    }

    public virtual async Task<BaseResponse> ViewOperationHistoryAsync(int customerId, int skip = 0, int take = 10, CancellationToken ct = default)
    {
        try
        {
            if (customerId <= 0)
                return new BaseResponse { Status = BaseResponseStatus.ValidationError, Message = "Customer ID must be a positive integer." };

            var customerExists = await _customerRepository.GetCustomerByIdAsync(customerId, ct);
            if (customerExists == null)
                return new BaseResponse { Status = BaseResponseStatus.InvalidCustomer, Message = "Customer does not exist." };

            IEnumerable<Operation?> operations = await _customerRepository.GetOperationsByCustomerIdAsync(customerId, skip, take, ct);
            return BaseResponse<IEnumerable<Operation?>>.Success(operations, "Operation history retrieved successfully.");
        }
        catch (SqlException)
        {
            return new BaseResponse
            {
                Status = BaseResponseStatus.DataBaseError,
                Message = $"A database error occurred while retrieving operation history"
            };
        }
        catch (Exception)
        {
            return new BaseResponse
            {
                Status = BaseResponseStatus.UnknownError,
                Message = $"Unknown error occurred while retrieving operation history"
            };
        }
    }
}
