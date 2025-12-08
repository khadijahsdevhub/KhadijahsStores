
using KhadijahsStores.Simple_tests;

//Student khadijah = new Student(001, "Khadijah", "Olaniyi", 33);
//Student sophie = new Student(002, "Sophie", "Obomighie", 26);
//Student anne = new Student(003, "Anne", "Stanford", 13);
//Student banny = new Student(004, "Banny", "Willy", 16);
//Student ahmad = new Student(005, "Ahmad", "Tijani", 23);
//Student mike = new Student(006, "Mike", "John", 14);
//Student lucas = new Student(007, "Lucas", "Babados", 43);
//Student betty = new Student(008, "Betty", "Rose", 18);

//Console.WriteLine("Introducing the class monitor.");
//khadijah.DisplayStudentDetails();

//Student[] students = new Student[]
//{ khadijah, sophie,anne, betty,banny, ahmad, lucas, mike };
//SelectEligbleStudent(students);

//Sentence sentence = new Sentence("He raced to the grocery store. He went inside but realized he forgot his wallet. He raced back home to grab it. Once he found it, he raced to the car again and drove back to the grocery store.");
//sentence.ShowPassage();
//var Mq = sentence.MostFrequentWords();
//Console.WriteLine($"Most frequent word: {Mq}");

//NumberSort rawList = new NumberSort([22, 45, 56, 11, 7, 50, 33, 75]);
//rawList.ListNumbers();
//rawList.Sort();
//rawList.Reverse();
//rawList.SelectionSort();

//static List<Student> SelectEligbleStudent(Student[] students)
//{
   
//    Console.WriteLine("\nEligibility status:");
//    foreach (Student s in students)
//    {
//        CheckEligibility(s);

//    }
//    var selected = students
//        .Where(student => student.Age >= 18)
//        .ToList();
//    Console.WriteLine("\n Selected Students (18+):");
//    foreach(Student s in selected)
//    {
//        Console.WriteLine($"{s.Name} - {s.Age} years old");
//    }

//    return selected;

//}

//static void CheckEligibility(Student student)
//{
//    if (student.Age >= 18)
//    {
//        Console.WriteLine($"{student.Name} is eligible");
//    }
//    else
//    {
//        Console.WriteLine($"{student.Name} is ineligible ");
//    }

//}


Book bookOne = new Book("Atomic Habit", "James Clear", new DateOnly(2010,09,05));
Book bookTwo = new Book("Feel the fear and do it anyway", "Jeffers Susan", new DateOnly(2011, 11, 15));
Book bookThree = new Book("The Secret of Divine Love", "A.Helwa Clear", new DateOnly(2008, 03, 22));

Console.WriteLine(bookOne.GetInfo());
Console.WriteLine(bookTwo.GetInfo());
Console.WriteLine(bookThree.GetInfo());

BankAccount accountOne = new BankAccount(205);
accountOne.GetBalance();
accountOne.Deposit(100);
accountOne.Withdraw(70);

Dog myDog = new Dog();
// Create an instance of the Cat class
Cat myCat = new Cat();

// Call the Speak method on the Dog instance and print the result
Console.WriteLine($"The dog says: {myDog.Speak()}");

// Call the Speak method on the Cat instance and print the result
Console.WriteLine($"The cat says: {myCat.Speak()}");
Console.WriteLine("--- Part A: Method Overriding with List<Animal> ---");

List<Animal> farmAnimals = new List<Animal>
{
    new Dog(),
    new Cat(),
    new Animal()
};

foreach(Animal animal in farmAnimals)
{
    Console.WriteLine(animal.Speak());

}
Console.WriteLine();

Console.WriteLine("--- Part B: Method Overloading");

Dog jerry = new Dog();

jerry.Play();
jerry.Play("tennis ball");
jerry.Play(10, "frisbee");
