using LoanManagement.Mvc.Models;

namespace LoanManagement.Mvc.ViewModels;

public sealed class LoanApplicationDashboardViewModel
{
    public string SearchTerm { get; set; } = string.Empty;
    public LoanStatus? Status { get; set; }
    public LoanType? LoanType { get; set; }
    public string SortById { get; set; } = "desc";
    public IReadOnlyList<LoanApplication> Items { get; set; } = [];
}
