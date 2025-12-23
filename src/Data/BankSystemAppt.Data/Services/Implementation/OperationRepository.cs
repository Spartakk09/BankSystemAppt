using BankSystemAppt.Data.Configs;
using BankSystemAppt.Data.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;

namespace BankSystemAppt.Data.Services.Implementation;

public class OperationRepository : IOperationRepository
{
    private readonly string? _connectionString;

    public OperationRepository(IOptions<DataBaseOptions> options)
    {
        _connectionString = options.Value.ConnectionString;
    }

    public virtual async Task<int?> CreateOperationAsync(Operation operation, CancellationToken ct)
    {
        await using var cn = new SqlConnection(_connectionString);
        await cn.OpenAsync(ct);
        await using var cmd = new SqlCommand("core.Operation_Create", cn)
        {
            CommandType = CommandType.StoredProcedure
        };
        cmd.Parameters.Add(new SqlParameter("@CustomerId", SqlDbType.Int) { Value = operation.CustomerId });
        cmd.Parameters.Add(new SqlParameter("@Amount", SqlDbType.Decimal) { Value = operation.Amount });
        cmd.Parameters.Add(new SqlParameter("@Type", SqlDbType.NVarChar, 50) { Value = operation.Type });

        var outputId = new SqlParameter("@OperationId", SqlDbType.Int)
        {
            Direction = ParameterDirection.Output
        };
        cmd.Parameters.Add(outputId);
        await cmd.ExecuteNonQueryAsync(ct);
        return (int?)outputId.Value;
    }

    public async Task DepositingMoneyAsync(int customerId, decimal amount, CancellationToken ct)
    {
        await using var cn = new SqlConnection(_connectionString);
        await cn.OpenAsync(ct);
        await using var cmd = new SqlCommand("core.Operation_Deposit", cn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add(new SqlParameter("@CustomerId", SqlDbType.Int) { Value = customerId });
        cmd.Parameters.Add(new SqlParameter("@Amount", SqlDbType.Decimal) { Value = amount });

        await cmd.ExecuteNonQueryAsync(ct);
    }

    public virtual async Task WithDrawMoneyAsync(int customerId, decimal amount, CancellationToken ct)
    {
        await using var cn = new SqlConnection(_connectionString);
        await cn.OpenAsync(ct);

        await using var cmd = new SqlCommand("core.Operation_WithDraw", cn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add(new SqlParameter("@CustomerId", SqlDbType.Int) { Value = customerId });
        cmd.Parameters.Add(new SqlParameter("@Amount", SqlDbType.Decimal) { Value = amount });

        await cmd.ExecuteNonQueryAsync(ct);
    }
}
