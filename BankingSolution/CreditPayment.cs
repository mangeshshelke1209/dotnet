namespace OnlinePayment;
class CreditPayment : Payment
{
    public decimal Amount {get; set;}

    public CreditPayment(string name, int mob, decimal amount) : base(name, mob)
    {
        this.Amount = amount;
    }
    

    public override double PaymentProcessing();

    if(Amount > 0)
    {
      Console.WriteLine($" Current Balance{Balance + Amount}");
    }
    else
    {
        Console.WriteLine($" Current Balance"{Balance})
    }
     

}