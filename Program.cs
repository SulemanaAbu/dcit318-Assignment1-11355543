using System;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("\nChoose an application:");
            Console.WriteLine("1. Grade Calculator");
            Console.WriteLine("2. Ticket Price Calculator");
            Console.WriteLine("3. Triangle Type Identifier");
            Console.WriteLine("4. Exit");
            Console.Write("Enter choice (1-4): ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    GradeCalculator();
                    break;
                case "2":
                    TicketPriceCalculator();
                    break;
                case "3":
                    TriangleTypeIdentifier();
                    break;
                case "4":
                    return;
                default:
                    Console.WriteLine("Invalid option. Try again.");
                    break;
            }
        }
    }

    static void GradeCalculator()
    {
        Console.Write("Enter a grade between 0 and 100: ");
        if (int.TryParse(Console.ReadLine(), out int grade) && grade >= 0 && grade <= 100)
        {
            if (grade >= 90)
                Console.WriteLine("Grade: A");
            else if (grade >= 80)
                Console.WriteLine("Grade: B");
            else if (grade >= 70)
                Console.WriteLine("Grade: C");
            else if (grade >= 60)
                Console.WriteLine("Grade: D");
            else
                Console.WriteLine("Grade: F");
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a number between 0 and 100.");
        }
    }
    static void TicketPriceCalculator()
    {
        Console.Write("Enter your age: ");
        if (int.TryParse(Console.ReadLine(), out int age) && age > 0)
        {
            if (age <= 12 || age >= 65)
                Console.WriteLine("Ticket Price: GHC7");
            else
                Console.WriteLine("Ticket Price: GHC10");
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a valid age.");
        }
    }
    static void TriangleTypeIdentifier()
    {
        Console.Write("Enter side A: ");
        double a = Convert.ToDouble(Console.ReadLine());
        Console.Write("Enter side B: ");
        double b = Convert.ToDouble(Console.ReadLine());
        Console.Write("Enter side C: ");
        double c = Convert.ToDouble(Console.ReadLine());

        if (a <= 0 || b <= 0 || c <= 0 || (a + b <= c) || (a + c <= b) || (b + c <= a))
        {
            Console.WriteLine("Invalid triangle.");
            return;
        }

        if (a == b && b == c)
            Console.WriteLine("Triangle Type: Equilateral");
        else if (a == b || a == c || b == c)
            Console.WriteLine("Triangle Type: Isosceles");
        else
            Console.WriteLine("Triangle Type: Scalene");
    }
}
