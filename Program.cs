using System;

public class Program
{
    public static void Main(string[] args)
    {
        // Object 1
        Student s1 = new Student();
        s1.name = "Ram";
        s1.age = 20;
        s1.address = "Kathmandu";

        // Object 2
        Student s2 = new Student();
        s2.name = "Aashish";
        s2.age = 22;
        s2.address = "Pokhara";

        // Display values of object 1
        Console.WriteLine("---- Student 1 ----");
        Console.WriteLine("Name: " + s1.name);
        Console.WriteLine("Age: " + s1.age);
        Console.WriteLine("Address: " + s1.address);

        // Display values of object 2
        Console.WriteLine("\n---- Student 2 ----");
        Console.WriteLine("Name: " + s2.name);
        Console.WriteLine("Age: " + s2.age);
        Console.WriteLine("Address: " + s2.address);

        // Display static field
        Console.WriteLine("\nCollege Name (Static Field): " + Student.collegeName);


        // Task 2

        Calculator calc = new Calculator();

        
        calc.PrintWelcome();

       
        int sum = calc.Add(5, 7);
        Console.WriteLine("Sum: " + sum);

       
        int mul1 = calc.Multiply(4, 3);
        Console.WriteLine("Multiplication (4 * 3): " + mul1);

        int mul2 = calc.Multiply(6);
        Console.WriteLine("Multiplication with default (6 * 1): " + mul2);


        // Task 3//
        ParameterDemo pd = new ParameterDemo();

       
        int value = 5;
        pd.Increase(ref value);
        Console.WriteLine("Value after Increase: " + value);

       
        string fullName;  
        pd.GetFullName(out fullName);
        Console.WriteLine("Full Name: " + fullName);

       
        int total = pd.SumAll(5, 10, 20, 15);
        Console.WriteLine("Sum of all numbers: " + total);


        // Task 4//

        //  Object using default constructor 
        Player p1 = new Player();  

        
        Console.WriteLine("Player 1 Name: " + p1.playerName);
        Console.WriteLine("Player 1 Level: " + p1.level);
        Console.WriteLine("Player 1 Health: " + p1.health);

        Console.WriteLine(); 
        Player p2 = new Player("Aashish", 5, 100);

   
        Console.WriteLine("Player 2 Name: " + p2.playerName);
        Console.WriteLine("Player 2 Level: " + p2.level);
        Console.WriteLine("Player 2 Health: " + p2.health);

        // Task 5//
        //  ENUM PART

        Console.Write("Enter a day: ");
        string dayInput = Console.ReadLine().Trim().ToLower();  

        DayType dayType;

        
        if (dayInput == "friday" || dayInput == "saturday")
        {
            dayType = DayType.Weekend;
        }
        else
        {
            dayType = DayType.Weekday;
        }

        Console.WriteLine("It is: " + dayType);
        Console.WriteLine();

        // RECORD PART

       
        Book book1 = new Book("C# Basics", "John Doe", 599.99);

      
        Book book2 = book1 with { title = "Advanced C#", price = 799.99 };

     
        Console.WriteLine("Book 1:");
        Console.WriteLine(book1);

        Console.WriteLine();

        
        var (title, author, price) = book2;

        Console.WriteLine("Book 2 (Deconstructed):");
        Console.WriteLine("Title: " + title);
        Console.WriteLine("Author: " + author);
        Console.WriteLine("Price: " + price);


        // Task 6//
        Console.Write("Enter marks: ");
        int.TryParse(Console.ReadLine(), out int marks);

        Console.Write("Enter total marks: ");
        int.TryParse(Console.ReadLine(), out int total);

        // BREAKPOINT 1 → set here
        double percentage = marks / total * 100;

        // BREAKPOINT 2 → set here
        Console.WriteLine("Percentage: " + percentage + "%");


        // Why is the output incorrect?

        // The output is incorrect because the program uses integer division(marks / total), which results in 0 instead of a decimal percentage.

        //How do we correct the program?

        // We correct it by converting one value to double, for example: (double)marks / total * 100.






    }
}
