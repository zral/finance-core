namespace FinanceCore.Domain;

public class CreditApplication
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string ApplicantName { get; init; }
    public required int Age { get; init; }
    public required decimal AnnualIncome { get; init; }
    public required decimal ExistingDebt { get; init; }
    public required decimal RequestedAmount { get; init; }
    public required int TermMonths { get; init; }
    public required int CreditHistoryYears { get; init; }
    public required int NumberOfDefaults { get; init; }
    public required LoanPurpose Purpose { get; init; }
    public DateTime ApplicationDate { get; init; } = DateTime.UtcNow;
}

public enum LoanPurpose
{
    Mortgage,
    CarLoan,
    PersonalLoan,
    BusinessLoan,
    StudentLoan
}
