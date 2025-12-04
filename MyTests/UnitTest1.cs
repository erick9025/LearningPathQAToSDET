using CoreFramework.Classes;
using CoreFramework.Utilities;
using NUnit.Framework;

namespace MyTests
{
    public class Tests
    {
        private int myNum = 0;

        /*#region Test annotations (Nunit)

        // Code that is executed ONCE before every TEST (test level: will be visible on each test output)
        [SetUp]
        public void SetUp()
        {
            Console.WriteLine("SetUp before");
            Console.WriteLine("Adding 3");
            myNum += 3;
        }

        // Code that is executed ONCE after every TEST (test level: will be visible on each test output)
        [TearDown]
        public void TearDown()
        {
            Console.WriteLine("TearDown after");
            Console.WriteLine("Value of the number so far: " + myNum);
        }

        // Code that is executed ONCE before every RUN (test level: won't be visible on each test output, only on logs)
        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            Console.WriteLine("OneTimeSetUp before");
            //myNum = myNum + 1;
            myNum++; // This increment happened ONLY once BEFORE any of the 2 (or n) tests run
        }

        // Code that is executed ONCE after every RUN
        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            Console.WriteLine("OneTimeTearDown after");
        }

        #endregion Test annotations (Nunit)*/

        #region My test cases

        [Test]
        public void Test1()
        {
            Console.WriteLine("Hola Mundo 1");
        }

        [Test]
        public void Test2_DebitCards()
        {
            DebitCard d1 = new DebitCard();

            d1.firstName = "Sharon";
            d1.lastName = "Duran";
            d1.balance = 100123;
            d1.cardBrand = CardProviders.MasterCard;
            d1.cardNumber16 = 4152001100221234;
            d1.expiration = new DateTime(2029, 11, 30);

            Console.WriteLine("Initial balance: " + d1.balance);

            d1.Deposit(100);
            Console.WriteLine("After Deposit balance: " + d1.balance);

            d1.Withdraw(25);
            Console.WriteLine("After Withdraw balance: " + d1.balance);

            // Lock Sharon's card:
            d1.isActive = false; // active false = LOCKED/BLOCKED/TURNED OFF

            Console.WriteLine("--------------------------------------------");

            DebitCard d2 = new DebitCard();
            DebitCard d3 = new DebitCard();

            d2.firstName = "Erick";
            d2.lastName = "Jimenez";
            d2.balance = 1500.99;
            d2.cardBrand = CardProviders.Visa;
            d2.cardNumber16 = 5154001100229876;
            d2.expiration = new DateTime(2029, 04, 15);

            Console.WriteLine("Initial balance: " + d2.balance.ToString("C"));

            d1.Deposit(100);
            Console.WriteLine("After Deposit balance: " + d2.balance.ToString("C"));

            d1.Withdraw(25);
            Console.WriteLine("After Withdraw balance: " + d2.balance.ToString("C"));

            Console.WriteLine("--------------------------------------------");

            d1.PrintCardDetails();
            d2.PrintCardDetails();
            d3.PrintCardDetails();
        }

        #endregion My test cases
    }
}