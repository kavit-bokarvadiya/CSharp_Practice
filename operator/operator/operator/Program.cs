/*
using System;
class Test
{
    static void Main(String[] args)
    {
        Console.WriteLine("Enter total chocolate : ");
        int totalChocolate = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter total student : ");
        int totalStudent = Convert.ToInt32(Console.ReadLine());

        int chocolatePerStudent = totalChocolate / totalStudent;
        int remainingChocolate = totalChocolate % totalStudent;

        Console.WriteLine("chocolate Per Student : " + chocolatePerStudent
            + ", remaining Chocolate : " + remainingChocolate
            );
    }
}
*/

/*
using System;
class Test
{
    static void Main(string[] args)
    {
        Console.Write("Enter Maths Marks: ");
        int mathMarks = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter Science Marks: ");
        int sciMark = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter English Marks: ");
        int engMarks = Convert.ToInt32(Console.ReadLine());

        double everage = (mathMarks + sciMark + engMarks) / 3.0;

        Console.WriteLine("percentage : " + everage);
    }
}
*/

/*
using System;

class Test
{
    static void Main(String[] args)
    {
        Console.Write("Enter first number :: ");
        int numberOne = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter second number :: ");
        int numberTwo = Convert.ToInt32(Console.ReadLine());

        int numberThree = numberOne;
        numberOne = numberTwo;
        numberTwo = numberThree;

        Console.WriteLine(numberOne + " " + numberTwo);
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        Console.Write("Enter your ticket number :: ");
        int num = Convert.ToInt32(Console.ReadLine());

        int lastDigit = num % 10;

        Console.WriteLine("last digit :: " + lastDigit);
    }
}
*/

/*
using System;
class Test
{
    static void Main(string[] args)
    {
        Console.Write("enter totel minutes :: ");
        int totalMinutes = Convert.ToInt32(Console.ReadLine());

        int hours = totalMinutes / 60;
        int minutes = totalMinutes % 60;

        Console.WriteLine(totalMinutes + " minutes = " + hours + " hours and " + minutes + " Minutes.");
    }
}
*/

using System;
class Test
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter Principle ammonunt : ");
        int p = Convert.ToInt32(Console.ReadLine());    
        Console.WriteLine("Enter Rate Of Intreast: ");
        double d = Convert.ToDouble(Console.ReadLine());    
        Console.WriteLine("Enter Time In Year: ");
        int t = Convert.ToInt32(Console.ReadLine());

        double si = (p * d * t) / 100;

        Console.WriteLine("intrest : " + si);
    }
}