namespace BankSystemAppt.Data.Models;

public class Customer
{
    public string FullName { get; set; } = null!;   
    public int CustomerId { get; set; }
    public string Email { get; set; } = null!;
    public decimal AccountBalance { get; set; }
}
