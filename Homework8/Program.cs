using System;

namespace PaymentSystem
{
    
    interface IPayable
    {
        decimal Amount { get; }
        void Pay();
    }

    
    abstract class Payment : IPayable, IComparable<Payment>
    {
        
        public static decimal TotalPaid { get; protected set; }

        public decimal Amount { get; }

        protected Payment(decimal amount)
        {
            Amount = amount;
        }

        public abstract void Pay();

        
        public int CompareTo(Payment other)
        {
            if (other == null) return 1;
            return Amount.CompareTo(other.Amount);
        }
    }

    
    class CreditCard : Payment
    {
        public CreditCard(decimal amount) : base(amount) { }

        public override void Pay()
        {
            TotalPaid += Amount;
            Console.WriteLine($"Paid {Amount:F2} TL with Credit Card.");
        }
    }

    class Cash : Payment
    {
        public Cash(decimal amount) : base(amount) { }

        public override void Pay()
        {
            TotalPaid += Amount;
            Console.WriteLine($"Paid {Amount:F2} TL in Cash.");
        }
    }

    class MobileWallet : Payment
    {
        public MobileWallet(decimal amount) : base(amount) { }

        public override void Pay()
        {
            TotalPaid += Amount;
            Console.WriteLine($"Paid {Amount:F2} TL with Mobile Wallet.");
        }
    }

   
    class Program
    {
        static void Main(string[] args)
        {
            Payment[] payments =
            {
                new CreditCard(250.50m),
                new Cash(75.00m),
                new MobileWallet(120.25m),
                new CreditCard(30.00m),
                new Cash(500.00m)
            };

            Array.Sort(payments); 

            foreach (Payment p in payments)
            {
                p.Pay();
            }

            Console.WriteLine("-----------------------------");
            Console.WriteLine($"Total Paid: {Payment.TotalPaid:F2} TL");
        }
    }
}
