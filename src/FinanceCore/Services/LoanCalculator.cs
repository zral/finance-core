using FinanceCore.Models;

namespace FinanceCore.Services;

public class LoanCalculator
{
    public decimal CalculateMonthlyPayment(decimal principal, decimal annualInterestRatePercent, int termMonths)
    {
        if (principal <= 0)
            throw new ArgumentException("Principal must be positive.", nameof(principal));
        if (annualInterestRatePercent < 0)
            throw new ArgumentException("Interest rate cannot be negative.", nameof(annualInterestRatePercent));
        if (termMonths <= 0)
            throw new ArgumentException("Term must be positive.", nameof(termMonths));

        if (annualInterestRatePercent == 0)
            return Math.Round(principal / termMonths, 2);

        var monthlyRate = annualInterestRatePercent / 100m / 12m;
        var compoundFactor = (decimal)Math.Pow(1 + (double)monthlyRate, termMonths);
        var payment = principal * monthlyRate * compoundFactor / (compoundFactor - 1);
        return Math.Round(payment, 2);
    }

    public decimal CalculateTotalInterest(decimal principal, decimal annualInterestRatePercent, int termMonths)
    {
        var monthlyPayment = CalculateMonthlyPayment(principal, annualInterestRatePercent, termMonths);
        return Math.Round(monthlyPayment * termMonths - principal, 2);
    }

    public decimal CalculateEffectiveAnnualRate(decimal nominalRatePercent, int compoundingPeriodsPerYear)
    {
        if (compoundingPeriodsPerYear <= 0)
            throw new ArgumentException("Compounding periods must be positive.", nameof(compoundingPeriodsPerYear));
        if (nominalRatePercent < 0)
            throw new ArgumentException("Nominal rate cannot be negative.", nameof(nominalRatePercent));

        var effective = Math.Pow(1 + (double)nominalRatePercent / 100 / compoundingPeriodsPerYear, compoundingPeriodsPerYear) - 1;
        return Math.Round((decimal)effective * 100, 4);
    }

    public List<AmortizationEntry> GenerateAmortizationSchedule(decimal principal, decimal annualInterestRatePercent, int termMonths)
    {
        var schedule = new List<AmortizationEntry>(termMonths);
        var monthlyPayment = CalculateMonthlyPayment(principal, annualInterestRatePercent, termMonths);
        var monthlyRate = annualInterestRatePercent / 100m / 12m;
        var balance = principal;

        for (int month = 1; month <= termMonths; month++)
        {
            var interestPayment = Math.Round(balance * monthlyRate, 2);
            var principalPayment = Math.Round(monthlyPayment - interestPayment, 2);
            balance = Math.Max(0, Math.Round(balance - principalPayment, 2));

            schedule.Add(new AmortizationEntry(month, principalPayment, interestPayment, balance));
        }

        return schedule;
    }
}
