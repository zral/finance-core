using FinanceCore.Domain;
using FinanceCore.Models;

namespace FinanceCore.Services;

public class InterestRateService
{
    private const decimal BaseRate = 5.25m;

    public decimal GetApplicableRate(RiskAssessment assessment, LoanPurpose purpose, int termMonths)
    {
        if (!assessment.IsApproved)
            throw new InvalidOperationException("Cannot calculate rate for rejected application.");
        if (termMonths <= 0)
            throw new ArgumentException("Term must be positive.", nameof(termMonths));

        var rate = BaseRate;
        rate += assessment.InterestRatePremium;
        rate += PurposePremium(purpose);
        rate += TermPremium(termMonths);

        return Math.Round(rate, 2);
    }

    private static decimal PurposePremium(LoanPurpose purpose) => purpose switch
    {
        LoanPurpose.Mortgage     => -1.00m,
        LoanPurpose.StudentLoan  => -0.50m,
        LoanPurpose.CarLoan      =>  0.00m,
        LoanPurpose.BusinessLoan =>  0.75m,
        LoanPurpose.PersonalLoan =>  1.50m,
        _                        =>  0.00m
    };

    private static decimal TermPremium(int termMonths) => termMonths switch
    {
        <= 24  => -0.25m,
        <= 60  =>  0.00m,
        <= 120 =>  0.25m,
        <= 240 =>  0.50m,
        _      =>  0.75m
    };
}
