public class Wallet
{
    public double total {get; set;} = 0;

    public List<Transaction> historyTransaction {get; set;} = new List<Transaction>();

    public void Deposit(double? amount)
    {
        total += amount?? 0;
    }

    public void Withdraw(double? amount)
    {
        total -= amount?? 0;

    }
}


