using FinanceCore.Models;
using FinanceCore.Services;
using Xunit;

namespace FinanceCore.Tests;

public class RiskAssessorTests
{
    private readonly RiskAssessor _assessor = new();

    // Problem: doesn't check actual category — only that it's approved
    [Fact]
    public void Assess_StrongProfile_ShouldBeApproved()
    {
        var score = new CreditScore(820);
        var result = _assessor.Assess(score, 800_000, 1_500_000);
        Assert.True(result.IsApproved);
    }

    // Problem: no verification that category is actually Low (could be Medium and still pass)
    [Fact]
    public void Assess_GoodScore_ReturnsApproval()
    {
        var score = new CreditScore(750);
        var result = _assessor.Assess(score, 600_000, 1_200_000);
        Assert.NotNull(result);
    }

    // Problem: missing boundary values — score 399 vs 400, LTI 10.0 vs 10.01
    [Fact]
    public void Assess_LowScore_ShouldBeRejected()
    {
        var score = new CreditScore(300);
        var result = _assessor.Assess(score, 500_000, 1_000_000);
        Assert.False(result.IsApproved);
    }

    // Problem: no test that High-risk gives correct interest premium (2.00m)
    // Problem: no test that Low-risk gives 0 interest premium
    [Fact]
    public void Assess_HighRisk_StillApproved()
    {
        var score = new CreditScore(520);
        var result = _assessor.Assess(score, 400_000, 2_000_000);
        Assert.NotNull(result);
    }

    // Problem: doesn't test exact boundary LTI > 10 = Rejected
    [Fact]
    public void Assess_VeryHighLTI_ShouldNotBeApproved()
    {
        var score = new CreditScore(750);
        var result = _assessor.Assess(score, 300_000, 4_000_000);
        Assert.False(result.IsApproved);
    }

    // Problem: no test for invalid input (0 income, negative amount)
    // Problem: no check of Reason field
    [Fact]
    public void Assess_MedianProfile_ReturnsResult()
    {
        var score = new CreditScore(640);
        var result = _assessor.Assess(score, 550_000, 1_800_000);
        Assert.True(result.IsApproved || !result.IsApproved);  // always true
    }
}
