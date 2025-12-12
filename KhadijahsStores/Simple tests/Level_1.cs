//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Reflection.Emit;

//namespace KhadijahsStores.Simple_tests
//{
//    internal class Level_1
//    {
//        //LEVEL ONE
//        //Test 1: Write a program that prints your name and today’s date.

//        public static void Intro()
//        {
//            Console.WriteLine("What is your name?");
//            string name = Console.ReadLine();
//            DateTime todaysDate = DateTime.Now;
//            //DateTime hireDate = new DateTime() ;
//            Console.WriteLine("Hello" + " " + name);
//            Console.WriteLine(name + " " + "today's date is" + " " + todaysDate);

//            //Console.WriteLine($"Hello {name}");
//            //Console.WriteLine($"{name}, today’s date is {todaysDate:dddd, MMMM dd yyyy}");
//        }

//        //Test 2: Take two numbers from the user and print the sum, difference, product, and division.
//        public static void Sum()
//        {
//            Console.WriteLine("Let find the sum of two numbers");
//            Console.WriteLine("What's your first number?");
//            int firstNumber = int.Parse(Console.ReadLine());
//            Console.WriteLine("What's your second number?");
//            int secondNumber = int.Parse(Console.ReadLine());
//            int sum = firstNumber + secondNumber;
//            int diff = firstNumber - secondNumber;
//            int product = firstNumber * secondNumber;
//            double quotient = firstNumber / secondNumber;

//            Console.WriteLine("The sum of " + firstNumber + " and " + secondNumber + " " + "is " + sum);
//            Console.WriteLine("The difference of " + firstNumber + " and " + secondNumber + " " + "is " + diff);
//            Console.WriteLine("The product of " + firstNumber + " and " + secondNumber + " " + "is " + product);
//            Console.WriteLine("The quotient of " + firstNumber + " and " + secondNumber + " " + "is " + quotient);
//        }



//        //Test 3: Write a method that returns whether a number is even or odd.

//        static void EvenorOdd()
//        {
//            Console.WriteLine("Give a number.");
//            int num = int.Parse(Console.ReadLine());
//            int mod = num % 2;
//            if (mod == 0)
//            {
//                Console.WriteLine("The number is Even");

//            }
//            else
//            {
//                Console.WriteLine("The number is Odd");
//            }
//        }

//        static bool IsEven(int num)
//        {
//            return num % 2 == 0;
//        }

//        static void checkEvenOrOdd()
//        {
//            Console.WriteLine("Enter a number: ");
//            int num = int.Parse(Console.ReadLine());

//            if (IsEven(num))
//            {
//                Console.WriteLine("The number is Even");
//            }
//            else
//            {
//                Console.WriteLine("The number is Odd");
//            }
//        }
//    }
//}
