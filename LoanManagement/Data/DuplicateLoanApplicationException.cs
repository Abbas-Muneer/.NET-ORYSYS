namespace LoanManagement.Mvc.Data;

public sealed class DuplicateLoanApplicationException : Exception
{
    public DuplicateLoanApplicationException()
        : base("A loan application for this NIC and loan type already exists.")
    {
    }
}
