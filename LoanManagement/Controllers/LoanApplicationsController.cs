using LoanManagement.Mvc.Data;
using LoanManagement.Mvc.Filters;
using LoanManagement.Mvc.Models;
using LoanManagement.Mvc.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace LoanManagement.Mvc.Controllers;

[RequireLogin]
public sealed class LoanApplicationsController : Controller
{
    private readonly ILoanApplicationRepository _repository;

    public LoanApplicationsController(ILoanApplicationRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? searchTerm, LoanStatus? status, LoanType? loanType, string? sortById)
    {
        var items = await _repository.GetAllAsync();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();
            items = items
                .Where(x =>
                    x.CustomerName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    x.NicPassportNumber.Contains(term, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        if (status is not null)
        {
            items = items.Where(x => x.Status == status.Value).ToList();
        }

        if (loanType is not null)
        {
            items = items.Where(x => x.LoanType == loanType.Value).ToList();
        }

        var normalizedSort = string.Equals(sortById, "asc", StringComparison.OrdinalIgnoreCase)
            ? "asc"
            : "desc";

        items = normalizedSort == "asc"
            ? items.OrderBy(x => x.Id).ToList()
            : items.OrderByDescending(x => x.Id).ToList();

        var model = new LoanApplicationDashboardViewModel
        {
            SearchTerm = searchTerm?.Trim() ?? string.Empty,
            Status = status,
            LoanType = loanType,
            SortById = normalizedSort,
            Items = items
        };

        return View(model);
    }

    [HttpGet]
    public IActionResult Create()
    {
        var model = new LoanApplicationCreateViewModel
        {
            LoanType = Models.LoanType.Personal,
            InterestRate = GetInterestRate(Models.LoanType.Personal),
            Status = LoanStatus.New
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LoanApplicationCreateViewModel model)
    {
        if (model.LoanType is not null)
        {
            model.InterestRate = GetInterestRate(model.LoanType.Value);
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var normalizedNic = model.NicPassportNumber.Trim();
        var selectedLoanType = model.LoanType!.Value;
        var alreadyExists = await _repository.ExistsByNicAndLoanTypeAsync(normalizedNic, selectedLoanType);
        if (alreadyExists)
        {
            ModelState.AddModelError(string.Empty, "Already exists in this loan type.");
            return View(model);
        }

        var entity = new LoanApplication
        {
            CustomerName = model.CustomerName.Trim(),
            NicPassportNumber = normalizedNic,
            LoanType = selectedLoanType,
            InterestRate = model.InterestRate,
            LoanAmount = model.LoanAmount!.Value,
            DurationMonths = model.DurationMonths!.Value,
            Status = model.Status!.Value
        };

        try
        {
            await _repository.CreateAsync(entity);
        }
        catch (DuplicateLoanApplicationException)
        {
            ModelState.AddModelError(string.Empty, "Already exists in this loan type.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Loan application created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var item = await _repository.GetByIdAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        return View(item);
    }

    [HttpGet]
    public async Task<IActionResult> EditStatus(int id)
    {
        var item = await _repository.GetByIdAsync(id);
        if (item is null)
        {
            return NotFound();
        }

        var model = new LoanApplicationEditStatusViewModel
        {
            Id = item.Id,
            CustomerName = item.CustomerName,
            DurationMonths = item.DurationMonths,
            Status = item.Status
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditStatus(LoanApplicationEditStatusViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var updated = await _repository.UpdateStatusAndDurationAsync(
            model.Id,
            model.Status!.Value,
            model.DurationMonths!.Value);
        if (!updated)
        {
            TempData["ErrorMessage"] = "Unable to update. Loan application was not found.";
            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] = "Loan status and duration updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _repository.DeleteAsync(id);
        if (!deleted)
        {
            TempData["ErrorMessage"] = "Unable to delete. Loan application was not found.";
            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] = "Loan application deleted.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult AccessDenied()
    {
        return RedirectToAction("Login", "Auth");
    }

    private static decimal GetInterestRate(Models.LoanType loanType)
    {
        return loanType switch
        {
            Models.LoanType.Personal => 12.50m,
            Models.LoanType.Housing => 7.25m,
            Models.LoanType.Vehicle => 9.00m,
            _ => throw new ArgumentOutOfRangeException(nameof(loanType), loanType, "Unsupported loan type.")
        };
    }
}
