using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_Report
{
    /*
    abstract class Payment
    {
        protected string customerName;
        protected double amount;

        // Constructor
        public Payment(string name, double amt)
        {
            customerName = name;
            amount = amt;
        }

        // Abstract Methods
        public abstract void ProcessPayment();
        public abstract void DisplayPaymentDetails();
    }

    // Credit Card Class
    class CreditCard : Payment
    {
        public CreditCard(string name, double amt)
            : base(name, amt)
        {
        }

        public override void ProcessPayment()
        {
            Console.WriteLine("Processing Credit Card Payment...");
        }

        public override void DisplayPaymentDetails()
        {
            Console.WriteLine("Customer Name: " + customerName);
            Console.WriteLine("Amount: " + amount);
            Console.WriteLine("Payment Type: Credit Card");
        }
    }

    // Debit Card Class
    class DebitCard : Payment
    {
        public DebitCard(string name, double amt)
            : base(name, amt)
        {
        }

        public override void ProcessPayment()
        {
            Console.WriteLine("Processing Debit Card Payment...");
        }

        public override void DisplayPaymentDetails()
        {
            Console.WriteLine("Customer Name: " + customerName);
            Console.WriteLine("Amount: " + amount);
            Console.WriteLine("Payment Type: Debit Card");
        }
    }

    // Digital Wallet Class
    class DigitalWallet : Payment
    {
        public DigitalWallet(string name, double amt)
            : base(name, amt)
        {
        }

        public override void ProcessPayment()
        {
            Console.WriteLine("Processing Digital Wallet Payment...");
        }

        public override void DisplayPaymentDetails()
        {
            Console.WriteLine("Customer Name: " + customerName);
            Console.WriteLine("Amount: " + amount);
            Console.WriteLine("Payment Type: Digital Wallet");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Runtime Polymorphism
            Payment p;

            p = new CreditCard("Shreya", 5000);
            p.ProcessPayment();
            p.DisplayPaymentDetails();

            Console.WriteLine();

            p = new DebitCard("Shriya", 3000);
            p.ProcessPayment();
            p.DisplayPaymentDetails();

            Console.WriteLine();

            p = new DigitalWallet("Riya", 2000);
            p.ProcessPayment();
            p.DisplayPaymentDetails();
        }
    }
    */
}