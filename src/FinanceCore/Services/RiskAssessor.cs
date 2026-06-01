using FinanceCore.Models;

namespace FinanceCore.Services;

public class RiskAssessor
{
    public RiskAssessment Assess(CreditScore score, decimal annualIncome, decimal requestedAmount)
    {
        if (annualIncome <= 0)
            throw new ArgumentException("Annual income must be positive.", nameof(annualIncome));
        if (requestedAmount <= 0)
            throw new ArgumentException("Requested amount must be positive.", nameof(requestedAmount));

        var lti = requestedAmount / annualIncome;
        return Evaluate(score.Value, lti);
    }

    private static RiskAssessment Evaluate(int scoreValue, decimal lti) =>
        (scoreValue, lti) switch
        {
            ( < 400, _)     => new(RiskCategory.Rejected, "Credit score below minimum threshold."),
            (_, > 10m)      => new(RiskCategory.Rejected, "Loan-to-income ratio exceeds maximum limit."),
            ( >= 750, <= 3m) => new(RiskCategory.Low,    "Strong credit profile with conservative LTI."),
            ( >= 700, <= 4m) => new(RiskCategory.Low,    "Good credit profile."),
            ( >= 600, <= 5m) => new(RiskCategory.Medium, "Acceptable credit profile."),
            ( >= 500, <= 7m) => new(RiskCategory.High,   "Marginal credit profile — higher rate applies."),
            _                => new(RiskCategory.Rejected, "Does not meet minimum lending criteria.")
        };
}
