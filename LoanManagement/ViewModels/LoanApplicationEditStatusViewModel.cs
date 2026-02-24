using System.ComponentModel.DataAnnotations;
using LoanManagement.Mvc.Models;

namespace LoanManagement.Mvc.ViewModels;

public sealed class LoanApplicationEditStatusViewModel
{
    public int Id { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    [Required]
    [Range(1, 480)]
    [Display(Name = "Duration (Months)")]
    public int? DurationMonths { get; set; }

    [Required]
    [Display(Name = "Status")]
    public LoanStatus? Status { get; set; }
}
