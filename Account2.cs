public class Accountt
{
    private string name;
    private double balance;

    public Accountt(string name, double balance)
    {
        this.name = name;
        this.balance = balance;
    }

    public void Withdraw(double amount)
    {
        balance = balance - amount;
    }

    public void Deposit(double amount)
    {
        balance = balance + amount;
    }

    public override string ToString()
    {
        return name + " balance: " + balance;
    }
}