namespace FinanceCore.Models;

public record CreditScore
{
    public int Value { get; }

    public CreditScore(int value)
    {
        if (value < 0 || value > 1000)
            throw new ArgumentOutOfRangeException(nameof(value), "Credit score must be between 0 and 1000.");
        Value = value;
    }

    public CreditRating Rating => Value switch
    {
        >= 800 => CreditRating.Excellent,
        >= 700 => CreditRating.Good,
        >= 600 => CreditRating.Fair,
        >= 500 => CreditRating.Poor,
        _      => CreditRating.VeryPoor
    };

    public override string ToString() => $"{Value} ({Rating})";
}

public enum CreditRating
{
    Excellent,
    Good,
    Fair,
    Poor,
    VeryPoor
}
