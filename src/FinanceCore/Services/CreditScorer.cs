using FinanceCore.Domain;
using FinanceCore.Models;

namespace FinanceCore.Services;

public class CreditScorer
{
    private const int BaseScore = 850;
    private const int MinAge = 18;
    private const int MaxAge = 75;

    public CreditScore Calculate(CreditApplication application)
    {
        ValidateApplication(application);

        var score = BaseScore;

        score += AgeAdjustment(application.Age);
        score += LoanToIncomeAdjustment(application.RequestedAmount, application.AnnualIncome);
        score += DebtRatioAdjustment(application.ExistingDebt, application.AnnualIncome);
        score += CreditHistoryAdjustment(application.CreditHistoryYears);
        score += DefaultPenalty(application.NumberOfDefaults);
        score += PurposeAdjustment(application.Purpose);

        return new CreditScore(Math.Clamp(score, 0, 1000));
    }

    private static int AgeAdjustment(int age) => age switch
    {
        < 25 => -60,
        <= 35 => 0,
        <= 55 => 20,
        _     => -20
    };

    private static int LoanToIncomeAdjustment(decimal requestedAmount, decimal annualIncome)
    {
        var lti = requestedAmount / annualIncome;
        return lti switch
        {
            <= 2m  =>  50,
            <= 3m  =>   0,
            <= 5m  => -100,
            <= 8m  => -250,
            _      => -500
        };
    }

    private static int DebtRatioAdjustment(decimal existingDebt, decimal annualIncome)
    {
        var ratio = existingDebt / annualIncome;
        return ratio switch
        {
            <= 0.1m =>  30,
            <= 0.3m =>   0,
            <= 0.5m => -100,
            _       => -250
        };
    }

    private static int CreditHistoryAdjustment(int years) => years switch
    {
        0     => -150,
        <= 1  => -100,
        <= 3  => -50,
        <= 7  =>   0,
        _     =>  50
    };

    private static int DefaultPenalty(int numberOfDefaults) => numberOfDefaults switch
    {
        0 =>    0,
        1 => -200,
        2 => -400,
        _ => -600
    };

    private static int PurposeAdjustment(LoanPurpose purpose) => purpose switch
    {
        LoanPurpose.Mortgage     =>  30,
        LoanPurpose.StudentLoan  =>  10,
        LoanPurpose.CarLoan      =>   0,
        LoanPurpose.BusinessLoan => -20,
        LoanPurpose.PersonalLoan => -30,
        _                        =>   0
    };

    private static void ValidateApplication(CreditApplication application)
    {
        if (application.Age < MinAge)
            throw new ArgumentException($"Applicant must be at least {MinAge} years old.", nameof(application));
        if (application.Age > MaxAge)
            throw new ArgumentException($"Applicant cannot be older than {MaxAge}.", nameof(application));
        if (application.RequestedAmount <= 0)
            throw new ArgumentException("Requested amount must be positive.", nameof(application));
        if (application.AnnualIncome <= 0)
            throw new ArgumentException("Annual income must be positive.", nameof(application));
        if (application.ExistingDebt < 0)
            throw new ArgumentException("Existing debt cannot be negative.", nameof(application));
        if (application.NumberOfDefaults < 0)
            throw new ArgumentException("Number of defaults cannot be negative.", nameof(application));
    }
}
