using System.Data;

namespace BankSystemAppt.Data.Models;

public class Operation
{
    public int OperationId { get; set; }
    public int CustomerId { get; set; }
    public decimal Amount { get; set; }
    public string Type { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}
