namespace FinanceCore.Models;

public record RiskAssessment(RiskCategory Category, string Reason)
{
    public bool IsApproved => Category != RiskCategory.Rejected;

    public decimal InterestRatePremium => Category switch
    {
        RiskCategory.Low    => 0.00m,
        RiskCategory.Medium => 0.50m,
        RiskCategory.High   => 2.00m,
        _                   => 0.00m
    };
}

public enum RiskCategory
{
    Low,
    Medium,
    High,
    Rejected
}
