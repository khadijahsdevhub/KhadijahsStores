//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace KhadijahsStores.Simple_tests
//{
//    internal class Recap
//    {
//        public int[] numberList { get; set; }

//        public Recap(int[] numberlist)
//        {
//            this.numberList = numberlist;
//        }

//        public void ListNumbers()
//        {

//            Console.WriteLine("\nOriginal Number List:");
//            foreach (int number in numberList)
//            {
//                Console.WriteLine($"{number}\n");
//            }
//        }
//        public void ManualSort()
//        {
//            Console.WriteLine("\nManual Sort Recap");

//            int[] tempList = (int[])numberList.Clone();

//            for (int i = 0; i < tempList.Length - 1; i++)
//            {
//                int minIndex = i;

//                // Find the minimum element in the unsorted part
//                for (int j = i + 1; j < tempList.Length; j++)
//                {
//                    if (tempList[j] < tempList[minIndex])
//                    {
//                        minIndex = j;
//                    }
//                }

//                // Swap ONCE after inner loop completes
//                int swap = tempList[i];
//                tempList[i] = tempList[minIndex];
//                tempList[minIndex] = swap;

//                // Debug output (optional)
//                Console.WriteLine($"After placing smallest number in position {i}:");
//                Console.WriteLine(string.Join(", ", tempList));
//            }

//            Console.WriteLine("\nFinal Sorted List:");
//            Console.WriteLine(string.Join(", ", tempList));
//        }

//    }
//}
