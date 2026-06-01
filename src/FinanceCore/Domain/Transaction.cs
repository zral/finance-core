namespace FinanceCore.Domain;

public record Transaction(
    TransactionType Type,
    decimal Amount,
    decimal BalanceAfter,
    DateTime Timestamp);

public enum TransactionType
{
    Deposit,
    Withdrawal,
    Transfer
}
