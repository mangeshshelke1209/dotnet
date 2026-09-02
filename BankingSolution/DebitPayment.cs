namespace OnlinePayment;
class DebitPayment : Payment
{
    public decimal Amount {get; set;}

    public DebitPayment(string name, int mob, decimal amount) : base(name, mob)
    {
        this.Amount = amount;
    }
    

    public override double PaymentProcessing();

     if (Balance > 0 && Amount < Balance)
     {
      Console.WriteLine($"Current Balance = {Balance - Amount}");
     }
     else 
     {
      Console.WriteLine("Insufficent Balance");
     }
     

}
