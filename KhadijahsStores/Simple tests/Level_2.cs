//using System;
//using System.Collections.Generic;
//using System.Diagnostics.Metrics;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

////Level 2: Conditions + Loops

//namespace KhadijahsStores.Simple_tests
//{
//    internal class Level_2
//    {

//        //Print numbers from 1 to 100 but replace multiples of 3 with “Fizz”, multiples of 5 with “Buzz”, and multiples of both with “FizzBuzz”.

//        public static void FizzBuzz()
//        {
//            int counter = 1;
//            string dispalyNumber = "";

//            while (counter <= 100)
//            {
//                if (counter % 5 == 0 && counter % 3 == 0)
//                {
//                    dispalyNumber = "FizzBuzz";
//                }
//                else if (counter % 3 == 0)
//                {
//                    dispalyNumber = "Fizz";
//                }
//                else if (counter % 5 == 0)
//                {
//                    dispalyNumber = "Buzz";
//                }
//                else
//                {
//                    dispalyNumber = counter.ToString();
//                }
//                Console.WriteLine(dispalyNumber);
//                counter++;
//            }
//        }



//        //Count how many vowels are in a string.

//        public static void VowelCount()
//        {
//            Console.WriteLine("Provide a word.");
//            string word = Console.ReadLine();
//            char[] vowels = ['a', 'e', 'i', 'o', 'u'];
//            int vowelCount = 0;
//            foreach (char letter in word.ToLower())
//            {

//                if (vowels.Contains(letter))
//                {
//                    vowelCount++;
//                }

//            }
//            Console.WriteLine($"There are {vowelCount} vowels in this word.");
//        }



//        //Print a multiplication table using nested loops.

//        public static void MultiplicationTables()
//        {
//            Console.WriteLine("Enter a number:");
//            int table = int.Parse(Console.ReadLine());
//            int multipler = 1;
//            for (int i = 1; i <= table; i++)
//            {
//                for (int j = 1; j <= 12; j++)
//                {
//                    multipler = i * j;
//                    Console.WriteLine($"{i} * {j} = {multipler}");
//                }


//            }
//        }
//    }

//}
