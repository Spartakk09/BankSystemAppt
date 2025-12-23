
using BankSystemAppt.Data.Configs;
using BankSystemAppt.Data.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;
using System.Runtime.InteropServices;

namespace BankSystemAppt.Data.Services.Implementation;

public class CustomerRepository : ICustomerRepository
{
    private readonly string? _connectionString;
    public CustomerRepository(IOptions<DataBaseOptions> options)
    {
        _connectionString = options.Value.ConnectionString;
    }

    public virtual async Task<int?> CreateCustomerAsync(Customer customer, CancellationToken ct)
    {
        await using var cn = new SqlConnection(_connectionString);
        await cn.OpenAsync(ct);

        await using var cmd = new SqlCommand("core.Customer_Create", cn)
        {
            CommandType = CommandType.StoredProcedure
        };
        cmd.Parameters.Add(new SqlParameter("@FullName", SqlDbType.NVarChar, 150) { Value = customer.FullName });
        cmd.Parameters.Add(new SqlParameter("@Email", SqlDbType.NVarChar, 150) { Value = customer.Email });
        cmd.Parameters.Add(new SqlParameter("@AccountBalance", SqlDbType.Decimal) { Value = customer.AccountBalance });


        var outputId = new SqlParameter("@CustomerId", SqlDbType.Int)
        {
            Direction = ParameterDirection.Output
        };
        cmd.Parameters.Add(outputId);

        await cmd.ExecuteNonQueryAsync(ct);
        return (int?)outputId.Value;
    }

    public virtual async Task<Customer?> GetCustomerByIdAsync(int customerId, CancellationToken ct)
    {
        await using var cn = new SqlConnection(_connectionString);
        await cn.OpenAsync(ct);
        await using var cmd = new SqlCommand("core.Customer_GetById", cn)
        {
            CommandType = CommandType.StoredProcedure
        };
        cmd.Parameters.Add(new SqlParameter("@CustomerId", SqlDbType.Int) { Value = customerId });
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct))
            return null;

        return new Customer
        {
            CustomerId = reader.GetInt32(reader.GetOrdinal("CustomerId")),
            FullName = reader.GetString(reader.GetOrdinal("FullName")),
            Email = reader.GetString(reader.GetOrdinal("Email")),
            AccountBalance = reader.GetDecimal(reader.GetOrdinal("AccountBalance"))
        };
    }

    public virtual async Task<IEnumerable<Operation?>> GetOperationsByCustomerIdAsync(int customerId, int skip, int take, CancellationToken ct)
    {
       await using var cn = new SqlConnection(_connectionString);
        await cn.OpenAsync(ct);

        await using var cmd = new SqlCommand("core.OperationHistory_GetByCustomerId", cn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add(new SqlParameter("@CustomerId", SqlDbType.Int) { Value = customerId });
        cmd.Parameters.Add(new SqlParameter("@Skip", SqlDbType.Int) { Value = skip });
        cmd.Parameters.Add(new SqlParameter("@Take", SqlDbType.Int) { Value = take });

        await using var reader = await cmd.ExecuteReaderAsync(ct);
        var operations = new List<Operation>();

        while (await reader.ReadAsync(ct))
        {
            operations.Add(new Operation
            {
                OperationId = reader.GetInt32(reader.GetOrdinal("OperationId")),
                CustomerId = reader.GetInt32(reader.GetOrdinal("CustomerId")),
                Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
                Type = reader.GetString(reader.GetOrdinal("Type")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
            });
        }

        return operations;
    }
}
