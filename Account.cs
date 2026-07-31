public class Account
{
    private double balance;

    public Account(double Balance)
    {
        balance = Balance;
    }

    public void Deposit(double amount)
    {
        balance = balance + amount;
    }

    public double GetBalance()
    {
        return balance;
    }
}