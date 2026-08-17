using System.Security.Cryptography.X509Certificates;

namespace taskOOP03;
internal class Program
{
    static void Main(string[] args)
    {


        CreditCard creditCard1 = new CreditCard(300m, 500m);
        DebitCard debitCard1 = new DebitCard(500m);

        ProcessPayment(creditCard1, 700);
        ProcessPayment(debitCard1, 700);
            
    }
    public static void ProcessPayment(PaymentMethod paymentMethod, decimal amount)
    {
        bool success = paymentMethod.Charge(amount);

        if (success)
        {
            Console.WriteLine($"Success | {paymentMethod}");
        }
        else
        {
            Console.WriteLine($"Failed  | {paymentMethod}");
        }
    }

}

