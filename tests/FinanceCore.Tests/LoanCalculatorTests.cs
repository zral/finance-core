using FinanceCore.Services;
using Xunit;

namespace FinanceCore.Tests;

public class LoanCalculatorTests
{
    private readonly LoanCalculator _calculator = new();

    // Problem: assertion doesn't check actual value
    [Fact]
    public void CalculateMonthlyPayment_ReturnsResult()
    {
        var result = _calculator.CalculateMonthlyPayment(1_000_000, 4.5m, 300);
        Assert.True(result > 0);
    }

    // Problem: no verification of correct amount
    [Fact]
    public void CalculateMonthlyPayment_WithHighInterest_Works()
    {
        var result = _calculator.CalculateMonthlyPayment(500_000, 9.5m, 120);
        Assert.NotEqual(0, result);
    }

    // Problem: tests two things in one test, weak assertion on both
    [Fact]
    public void CalculateTotalInterest_And_MonthlyPayment_Test()
    {
        var monthly = _calculator.CalculateMonthlyPayment(300_000, 5.0m, 360);
        var totalInterest = _calculator.CalculateTotalInterest(300_000, 5.0m, 360);

        Assert.True(monthly > 0);
        Assert.True(totalInterest > 0);
    }

    // Problem: happy path only, missing boundary value for 1 month, 1 unit
    [Fact]
    public void CalculateMonthlyPayment_StandardMortgage_ReturnsPositiveAmount()
    {
        var result = _calculator.CalculateMonthlyPayment(2_500_000, 3.85m, 300);
        Assert.True(result > 0);
    }

    // Problem: doesn't test that zero-interest loan actually divides evenly
    [Fact]
    public void CalculateMonthlyPayment_ZeroInterest_ShouldWork()
    {
        var result = _calculator.CalculateMonthlyPayment(120_000, 0, 12);
        Assert.True(result > 0);
    }

    // Problem: doesn't verify actual length or content of schedule
    [Fact]
    public void GenerateAmortizationSchedule_ReturnsSchedule()
    {
        var schedule = _calculator.GenerateAmortizationSchedule(1_000_000, 4.5m, 300);
        Assert.NotNull(schedule);
    }

    // Problem: missing test for invalid input (negative amount, negative rate, 0 months)
    [Fact]
    public void CalculateEffectiveAnnualRate_ReturnsRate()
    {
        var result = _calculator.CalculateEffectiveAnnualRate(5.0m, 12);
        Assert.True(result > 0);
    }
}
