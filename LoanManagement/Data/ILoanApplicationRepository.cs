using LoanManagement.Mvc.Models;

namespace LoanManagement.Mvc.Data;

public interface ILoanApplicationRepository
{
    Task<IReadOnlyList<LoanApplication>> GetAllAsync();
    Task<LoanApplication?> GetByIdAsync(int id);
    Task<bool> ExistsByNicAndLoanTypeAsync(string nicPassportNumber, LoanType loanType);
    Task<int> CreateAsync(LoanApplication loanApplication);
    Task<bool> UpdateStatusAndDurationAsync(int id, LoanStatus status, int durationMonths);
    Task<bool> DeleteAsync(int id);
}
