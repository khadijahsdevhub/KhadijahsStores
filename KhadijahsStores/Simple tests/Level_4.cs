//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace KhadijahsStores.Simple_tests
//{
//    internal class Book
//    {
//        public string Title { get; set; }
//        public string Author { get; set; }
//        public DateOnly PubYear { get; set; }
//        public Book(string title, string author, DateOnly year) {
        
//            Title = title;
//            Author = author;
//            PubYear = year;
//        } 

//        public string GetInfo()
//        {
//            return ($"{Title} by {Author} published in year {PubYear}");
//        }
//    }

//    internal class BankAccount
//    {
//        private decimal _balance;

//        public decimal Balance 
//        { 
//            get { return _balance; } 
//        }

//        public BankAccount(decimal initialBalance)
//        {
//            if (initialBalance < 0)
//            {
//                throw new ArgumentOutOfRangeException(nameof(initialBalance), "Initial balance cannot be negative.");
//            }
//            _balance = initialBalance;
//        }

//        public void Deposit(decimal amount)
//        {
//            if (amount <= 0)
//            {
//                Console.WriteLine("Deposit failed: Amount must be greater than 0.");
//                return;
//            }
//            _balance += amount;
//            Console.WriteLine("Transcation successful...");
//            Console.WriteLine($"Deposited Amount: {amount:C}  New balance: {_balance:C}");
//        }

//        public void Withdraw(decimal amount)
//        {
//            if (amount < 0)
//            {
//                Console.WriteLine("Withdrawal failed: Amount must be greater than 0.");
//                return;
//            }
//            if (amount > _balance)
//            {
//                Console.WriteLine("Withdrawal failed: Insufficient funds.");
//                return;
//            }
//            _balance -= amount;
//            Console.WriteLine("Transcation successful...");
//            Console.WriteLine($"Withdrawn Amount: {amount:C}  New balance: {_balance:C}");
//        }

//        public decimal GetBalance()
//        {
//            Console.WriteLine($"Current balance: {_balance:C} " );
//            return _balance;
//        }
//    }

//    internal class Animal
//    {
//        public virtual string Speak()
//        {
//            return "Some generic animal sound";
//        }
//    }

//    internal class Dog : Animal
//    {
//        public override string Speak()
//        {
//            return "Bark!";
//        }

//        public void Play()
//        {
//            Console.WriteLine("Dog is playing happily!");
//        }

//        public void Play(string toy)
//        {
//            Console.WriteLine($"Dog is playing with a {toy}.");
//        }

//        public void Play(int minutes, string toy)
//        {
//            Console.WriteLine($"Dog played with the {toy} for {minutes} minutes.");
//        }
//    }

//    internal class Cat : Animal
//    {
//        public override string Speak()
//        {
//            return "Meow!";
//        }
//    }
//}
