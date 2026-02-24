using System.ComponentModel.DataAnnotations;
using LoanManagement.Mvc.Models;

namespace LoanManagement.Mvc.ViewModels;

public sealed class LoanApplicationCreateViewModel
{
    [Required]
    [StringLength(150)]
    [Display(Name = "Customer Name")]
    public string CustomerName { get; set; } = string.Empty;

    [Required]
    [StringLength(12, MinimumLength = 12, ErrorMessage = "NIC must be exactly 12 digits.")]
    [RegularExpression(@"^\d{12}$", ErrorMessage = "NIC must be exactly 12 numeric digits.")]
    [Display(Name = "NIC/Passport Number")]
    public string NicPassportNumber { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Loan Type")]
    public LoanType? LoanType { get; set; }

    [Display(Name = "Interest Rate (%)")]
    [Range(0.01, 100)]
    public decimal InterestRate { get; set; }

    [Required]
    [Range(1, 1000000000)]
    [Display(Name = "Loan Amount")]
    public decimal? LoanAmount { get; set; }

    [Required]
    [Range(1, 480)]
    [Display(Name = "Duration (Months)")]
    public int? DurationMonths { get; set; }

    [Required]
    [Display(Name = "Status")]
    public LoanStatus? Status { get; set; }
}
