namespace LoanManagement.Mvc.Models;

public sealed class LoanApplication
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string NicPassportNumber { get; set; } = string.Empty;
    public LoanType LoanType { get; set; }
    public decimal InterestRate { get; set; }
    public decimal LoanAmount { get; set; }
    public int DurationMonths { get; set; }
    public LoanStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
}
