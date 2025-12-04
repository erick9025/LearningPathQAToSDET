using CoreFramework.Utilities;
using System.Text.RegularExpressions;

namespace CoreFramework.Classes
{
    public class DebitCard
    {
        //Basically a class has 2 things
        //..1) Attributes/Properties
        //..2) Behaviors/Methods/Functions

        // Attributes
        public long cardNumber16;
        public double balance;
        public string firstName;
        public string lastName;
        public DateTime expiration;
        public int ccv;
        public CardProviders cardBrand = CardProviders.AmericanExpress; //Visa or Mastercard or Amex
        public bool isActive; // on/off

        public DebitCard()
        {
            Random random = new Random();
            ccv = random.Next(1, 999);
            isActive = true;
        }

        // Methods
        public void Withdraw(double amount)
        {
            // Below 2 lines do the exact same (just different syntax)
            //this.balance = this.balance - amount;
            balance -= amount;
        }

        public void Deposit(double amount)
        {
            // Below 2 lines do the exact same (just different syntax)
            balance = balance + amount;
            //this.balance += amount;
        }

        public void AssignNewExpiration(DateTime expiration)
        {
            this.expiration = expiration;
        }

        public void PrintCardDetails()
        {
            Console.WriteLine("CARD DETAILS BELOW:");
            //Console.WriteLine("...Card Number: " + this.cardNumber16); // standard format to concatenate
            Console.WriteLine("...Card Number: " + Regex.Replace(cardNumber16.ToString(), ".{4}", "$0-").TrimEnd('-')); // standard format to concatenate
            Console.WriteLine($"...First Name: {firstName}"); // pro format without many double quotes open/close
            Console.WriteLine($"...Last Name: {lastName}");
            Console.WriteLine($"...Card Brand: {cardBrand}");
            Console.WriteLine($"...Expiration: {expiration:MM/yyyy}"); // chat gpt way
            Console.WriteLine($"...Expiration: {expiration.ToString("MM/yyyy")}"); // erick way
            Console.WriteLine($"...CCV: {ccv}");
            Console.WriteLine($"...Balance: {balance.ToString("C")}");
            Console.WriteLine($"...Is Active: {isActive}");
            Console.WriteLine();
        }

    }
}
