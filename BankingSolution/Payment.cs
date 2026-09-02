namespace OnlinePayment;
public class abstract Payment
{
    public string Name {get; set;}
    public int Mob {get; set;}

    public Payment(string name, int mob)
    {
        this.Name = name;
        this.Mob = mob;
    }

    public abstract double PaymentProcessing();
}

