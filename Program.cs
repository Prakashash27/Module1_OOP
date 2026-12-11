using System;
using System.Collections.Generic;

namespace Module1_OOP;

public abstract class PaymentProcessor
{
    protected decimal Amount { get; set; }

    protected PaymentProcessor(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Payment amount must be greater than zero.");

        Amount = amount;
    }

    public abstract void ProcessPayment();

    public void PrintReceipt()
    {
        Console.WriteLine($"Receipt: Payment amount = {Amount:C}");
    }
}

public sealed class CreditCardProcessor : PaymentProcessor
{
    public CreditCardProcessor(decimal amount) : base(amount) { }

    public override void ProcessPayment()
    {
        Console.WriteLine($"Credit card: validating card details and authorizing {Amount:C}...");
        Console.WriteLine("Credit card payment authorized successfully.");
    }
}

public sealed class PayPalProcessor : PaymentProcessor
{
    public PayPalProcessor(decimal amount) : base(amount) { }

    public override void ProcessPayment()
    {
        Console.WriteLine($"PayPal: checking account login and approving {Amount:C}...");
        Console.WriteLine("PayPal payment completed successfully.");
    }
}

internal static class Program
{
    private static void Main()
    {
        List<PaymentProcessor> payments =
        [
            new CreditCardProcessor(1500.00m),
            new PayPalProcessor(799.50m)
        ];

        foreach (PaymentProcessor payment in payments)
        {
            payment.ProcessPayment();
            payment.PrintReceipt();
            Console.WriteLine(new string('-', 45));
        }
    }
}
