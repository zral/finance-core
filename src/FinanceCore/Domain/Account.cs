namespace FinanceCore.Domain;

public class Account
{
    private readonly List<Transaction> _transactions = [];

    public Guid Id { get; } = Guid.NewGuid();
    public required string AccountNumber { get; init; }
    public required string OwnerName { get; init; }
    public required AccountType Type { get; init; }
    public decimal Balance { get; private set; }
    public decimal OverdraftLimit { get; init; }
    public IReadOnlyList<Transaction> Transactions => _transactions.AsReadOnly();

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Deposit amount must be positive.", nameof(amount));

        Balance += amount;
        _transactions.Add(new Transaction(TransactionType.Deposit, amount, Balance, DateTime.UtcNow));
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Withdrawal amount must be positive.", nameof(amount));

        if (Balance - amount < -OverdraftLimit)
            throw new InvalidOperationException(
                $"Insufficient funds. Available: {Balance + OverdraftLimit:C}, Requested: {amount:C}");

        Balance -= amount;
        _transactions.Add(new Transaction(TransactionType.Withdrawal, amount, Balance, DateTime.UtcNow));
    }

    public void Transfer(Account destination, decimal amount)
    {
        if (destination is null)
            throw new ArgumentNullException(nameof(destination));
        if (destination.Id == Id)
            throw new InvalidOperationException("Cannot transfer to the same account.");

        Withdraw(amount);
        destination.Deposit(amount);
    }
}

public enum AccountType
{
    Checking,
    Savings,
    Business
}
