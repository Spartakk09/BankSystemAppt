namespace BankSytemAppt.Business.Models;

public class OperationCreateRequestModel
{
    public int CustomerId { get; set; }
    public decimal Amount { get; set; }
    public string Type { get; set; } = null!;
}
