using FinanceCore.Domain;
using FinanceCore.Services;
using Xunit;

namespace FinanceCore.Tests;

public class CreditScorerTests
{
    private readonly CreditScorer _scorer = new();

    private static CreditApplication DefaultApplication(Action<CreditApplicationBuilder>? configure = null)
    {
        var builder = new CreditApplicationBuilder();
        configure?.Invoke(builder);
        return builder.Build();
    }

    // Problem: doesn't check actual score value
    [Fact]
    public void Calculate_ValidApplication_ReturnsScore()
    {
        var application = DefaultApplication();
        var result = _scorer.Calculate(application);
        Assert.NotNull(result);
    }

    // Problem: "high income" — no boundary values tested, no concrete expected score
    [Fact]
    public void Calculate_HighIncomeApplicant_ShouldReturnGoodScore()
    {
        var application = DefaultApplication(b => b.WithIncome(1_200_000).WithRequestedAmount(2_000_000));
        var result = _scorer.Calculate(application);
        Assert.True(result.Value > 500);
    }

    // Problem: missing test for age = 17 (should throw exception)
    // Problem: missing test for age = 18 (boundary value that should be accepted)
    // Problem: missing test for age = 75 and 76
    [Fact]
    public void Calculate_TypicalApplicant_Works()
    {
        var application = DefaultApplication(b => b.WithAge(35));
        var result = _scorer.Calculate(application);
        Assert.True(result.Value >= 0);
    }

    // Problem: assert only checks that score is lower, not the concrete expected difference
    [Fact]
    public void Calculate_WithDefaults_LowerScore()
    {
        var clean = DefaultApplication();
        var withDefault = DefaultApplication(b => b.WithDefaults(1));

        var cleanScore = _scorer.Calculate(clean);
        var defaultScore = _scorer.Calculate(withDefault);

        Assert.True(defaultScore.Value < cleanScore.Value);
    }

    // Problem: no test for 0 credit history (no history → penalty)
    // Problem: no test for Rating enum values
    [Fact]
    public void Calculate_LongCreditHistory_ShouldHelp()
    {
        var application = DefaultApplication(b => b.WithCreditHistory(15));
        var result = _scorer.Calculate(application);
        Assert.True(result.Value > 0);
    }

    // Problem: doesn't test that negative debt throws exception
    // Problem: doesn't test that 0 income throws exception
    [Fact]
    public void Calculate_ZeroDebt_ReturnsResult()
    {
        var application = DefaultApplication(b => b.WithExistingDebt(0));
        var result = _scorer.Calculate(application);
        Assert.NotNull(result);
    }
}

internal class CreditApplicationBuilder
{
    private int _age = 35;
    private decimal _income = 650_000;
    private decimal _debt = 50_000;
    private decimal _requestedAmount = 1_500_000;
    private int _creditHistoryYears = 8;
    private int _numberOfDefaults = 0;

    public CreditApplicationBuilder WithAge(int age) { _age = age; return this; }
    public CreditApplicationBuilder WithIncome(decimal income) { _income = income; return this; }
    public CreditApplicationBuilder WithExistingDebt(decimal debt) { _debt = debt; return this; }
    public CreditApplicationBuilder WithRequestedAmount(decimal amount) { _requestedAmount = amount; return this; }
    public CreditApplicationBuilder WithCreditHistory(int years) { _creditHistoryYears = years; return this; }
    public CreditApplicationBuilder WithDefaults(int count) { _numberOfDefaults = count; return this; }

    public CreditApplication Build() => new()
    {
        ApplicantName = "Test User",
        Age = _age,
        AnnualIncome = _income,
        ExistingDebt = _debt,
        RequestedAmount = _requestedAmount,
        TermMonths = 300,
        CreditHistoryYears = _creditHistoryYears,
        NumberOfDefaults = _numberOfDefaults,
        Purpose = LoanPurpose.Mortgage
    };
}
