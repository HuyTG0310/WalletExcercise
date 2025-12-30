public class Transaction
{
    public string type {get; set;}

    public double? amount {get; set;}

    public DateTime time {get; set;} = DateTime.Now;
}