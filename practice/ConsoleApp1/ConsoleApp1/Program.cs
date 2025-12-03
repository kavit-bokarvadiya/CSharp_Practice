/*
using System;

class Test 
{ 
    static void Main(string[] args)
    {
        string employeeName = "kavit";
        int employeeAge = 25;

        Console.WriteLine("Hello " + employeeName + ", your age is " + employeeAge);
    }
}
*/

/*
using System;

class Test 
{ 
    static void Main(string[] args)
    {
        int sugarPrice = 50, oilPrice = 120, total = sugarPrice + oilPrice;

        Console.WriteLine("Total Bill Amount is: " + total);

    }
}
*/

/*
using System;
class Test 
{
    static void Main(String[] args)
    {
        string product = "Blootooth Headset";

        double price = 99.99;

        Console.WriteLine("The price of " + product + " is " + price + " rupees.");
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        char grade = 'A';

        Console.WriteLine("You pass the exam with Grade : " + grade);
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        bool isAdmin = true;

        Console.WriteLine("Is the current user Admin? " + isAdmin);
    }
}
*/

/*
using System;
class Test 
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter your name: ");
        string name = Console.ReadLine();

        Console.WriteLine("Your name is :: " + name);
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter Your Lucky Number : ");
        int LuckyNumber = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Your super lucky number is : " + (LuckyNumber + 100));
    }
}
*/

/*
using System;

class Test
{
    static void Main(String[] args)
    {
        Console.WriteLine("Enter your salary : ");
        double salary = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Your final salary with bonus is : " + (salary + 500.50));
    }
}*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        Console.Write("Enter plot length : ");
        int length = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter plot Width : ");
        int width = Convert.ToInt32(Console.ReadLine());

        int area = length * width;

        Console.WriteLine("The total area of the plot is : " + area);
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        Console.Write("Are you a student? (Type true or false) : ");
        bool isStudent = Convert.ToBoolean(Console.ReadLine());

        Console.WriteLine("User Status - Student : " + isStudent);
    }
}
*/


using System;

class Test
{
    static void Main(String[] args)
    {
        Console.Write("Enter your grade (A, B, C, etc.) : ");
        char grade = Convert.ToChar(Console.ReadLine());

        Console.WriteLine("Excellent! You secured Grade : " + grade);
    }
}