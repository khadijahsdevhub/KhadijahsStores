//namespace KhadijahsStores.Simple_tests
//{
//    //Level 3: Collections + LINQ



//    //Given a sentence, return the most frequent word.

//    //Sort a list of integers without using .Sort() (implement selection sort manually).
//    internal class Student
//    {
//        public int Id { get; set; }
//        public string Name { get; set; }
//        public string FirstName { get; set; }
//        public string LastName { get; set; }
//        public int Age { get; set; }

//        //Given a list of students with ages, return only those above 18.
//        public Student(int id, string firstName, string lastName, int age)
//        {
//            Id = id;
//            Name = $"{firstName} {lastName}";
//            FirstName = firstName;
//            LastName = lastName;
//            Age = age;

//        }

//        public void DisplayStudentDetails()
//        {
//            Console.WriteLine($"Fullname: {Name}\nAge: {Age}");
//        }


//        //  public Student(int id, string firstName, string lastName, string age ): this(id,firstName,lastName,age) { }

//    }

//    internal class Sentence
//    {
//        public string passage { get; set; }

//        public Sentence(string writing)
//        {
//            passage = writing;
//        }

//        public void ShowPassage()
//        {
//            Console.WriteLine("");
//            Console.WriteLine(passage);
//        }

//        public string MostFrequentWords()
//        {
//            var words = passage
//                .ToLower()
//                .Split(new[] { ' ', ',', '.', '!', '?', ';', ':' }, StringSplitOptions.RemoveEmptyEntries);

//            var mostFrequentWords = words.GroupBy(w => w)
//                .OrderByDescending(g => g.Count())
//                .First()
//                .Key;

//            return mostFrequentWords;

//        }
//    }

//    internal class NumberSort
//    {
//        public int[] numberlist { get; set; }


//        public NumberSort(int[] numbers)
//        {
//            numberlist = numbers;
//        }

//        public void ListNumbers()
//        {
//            Console.WriteLine("");
//            Console.WriteLine("Original Number List:");
//            foreach (int number in numberlist)
//            {
//                Console.WriteLine($"{number}\n");
//            }
//        }
//        public void Sort()
//        {
//            Console.WriteLine("");
//            Console.WriteLine("Sorted Number List:");
//            var temp = numberlist.ToArray();
//            Array.Sort(temp);
//            foreach (int number in temp)
//            {
//                Console.WriteLine($"{number}\n");
//            }
//        }

//        public void Reverse()
//        {
//            Console.WriteLine("");
//            Console.WriteLine("Reversed Number List:");
//            var temp = numberlist.ToArray();
//            Array.Reverse(temp);
//            foreach (int number in temp)
//            {
//                Console.WriteLine($"{number}\n");
//            }
//        }

//        public void SelectionSort()
//        {
//            Console.WriteLine("\nManual Selection Sorted List:");

//            int[] temp = (int[])numberlist.Clone();

//            for (int i = 0; i < temp.Length - 1; i++)
//            {
//                int minIndex = i;

//                for (int j = i + 1; j < temp.Length; j++)
//                {
//                    if (temp[j] < temp[minIndex])
//                        minIndex = j;
//                }

//                // swap
//                int swap = temp[i];
//                temp[i] = temp[minIndex];
//                temp[minIndex] = swap;
//            }

//            foreach (var number in temp)
//                Console.WriteLine(number);
//        }

//        public void ManualReverse()
//        {
//            Console.WriteLine("\nManual Reversed List:");

//            int[] temp = (int[])numberlist.Clone();

//            int left = 0;
//            int right = temp.Length - 1;

//            while (left < right)
//            {
//                int swap = temp[left];
//                temp[left] = temp[right];
//                temp[right] = swap;

//                left++;
//                right--;
//            }

//            foreach (var number in temp)
//                Console.WriteLine(number);
//        }


//    }
//}
