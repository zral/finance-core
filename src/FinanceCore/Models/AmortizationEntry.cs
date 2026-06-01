namespace FinanceCore.Models;

public record AmortizationEntry(
    int Month,
    decimal PrincipalPayment,
    decimal InterestPayment,
    decimal RemainingBalance)
{
    public decimal TotalPayment => PrincipalPayment + InterestPayment;
}
