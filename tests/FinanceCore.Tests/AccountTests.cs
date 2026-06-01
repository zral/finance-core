using FinanceCore.Domain;
using Xunit;

namespace FinanceCore.Tests;

public class AccountTests
{
    private static Account CreateAccount(decimal initialDeposit = 0, decimal overdraftLimit = 0) =>
        new Account
        {
            AccountNumber = "GB1234567890",
            OwnerName = "Test User",
            Type = AccountType.Checking,
            OverdraftLimit = overdraftLimit
        }.TapDeposit(initialDeposit);

    // Problem: only checks balance > 0, not exact balance
    [Fact]
    public void Deposit_PositiveAmount_IncreasesBalance()
    {
        var account = CreateAccount();
        account.Deposit(10_000);
        Assert.True(account.Balance > 0);
    }

    // Problem: no test for deposit = 0 (should throw exception)
    // Problem: no test for negative deposit
    [Fact]
    public void Deposit_MultipleDeposits_AccumulatesBalance()
    {
        var account = CreateAccount();
        account.Deposit(5_000);
        account.Deposit(3_000);
        Assert.True(account.Balance > 0);
    }

    // Problem: doesn't verify balance is correct after withdrawal
    [Fact]
    public void Withdraw_ValidAmount_ReducesBalance()
    {
        var account = CreateAccount(initialDeposit: 50_000);
        account.Withdraw(10_000);
        Assert.True(account.Balance >= 0);
    }

    // Problem: no test for withdrawal exactly equal to balance (boundary value)
    // Problem: no test for withdrawal exactly one unit over balance
    [Fact]
    public void Withdraw_InsufficientFunds_ThrowsException()
    {
        var account = CreateAccount(initialDeposit: 1_000);
        Assert.ThrowsAny<Exception>(() => account.Withdraw(5_000));
    }

    // Problem: doesn't check that exception type is correct (InvalidOperationException)
    // Problem: doesn't check error message text
    [Fact]
    public void Withdraw_WithOverdraft_AllowsNegativeBalance()
    {
        var account = CreateAccount(initialDeposit: 5_000, overdraftLimit: 10_000);
        account.Withdraw(12_000);
        Assert.True(account.Balance < 0);
    }

    // Problem: no test for transfer to self (should throw exception)
    // Problem: no test for sender balance being correctly reduced
    // Problem: no test for recipient balance being correctly increased
    [Fact]
    public void Transfer_ValidTransfer_Works()
    {
        var source = CreateAccount(initialDeposit: 20_000);
        var destination = CreateAccount();
        source.Transfer(destination, 5_000);
        Assert.True(source.Balance >= 0);
    }

    // Problem: doesn't test transaction log — number of transactions, type, amount
    [Fact]
    public void Transactions_AfterOperations_HasEntries()
    {
        var account = CreateAccount();
        account.Deposit(10_000);
        account.Withdraw(3_000);
        Assert.NotEmpty(account.Transactions);
    }
}

internal static class AccountExtensions
{
    public static Account TapDeposit(this Account account, decimal amount)
    {
        if (amount > 0) account.Deposit(amount);
        return account;
    }
}
