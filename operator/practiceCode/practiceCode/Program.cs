/*
using System;

class Test
{
    static void Main(string[] args)
    {
        Console.WriteLine("---The Weather Converter---");

        Console.Write("Enter Temp in Celcious: ");
        int celcious = Convert.ToInt32(Console.ReadLine());

        double fahrenheit = (celcious * (9.0 / 5.0)) + 32;

        Console.WriteLine("fahrenheit : " + fahrenheit);
    }
}
*/

/*
using System;
class Test
{
    static void Main(string[] args)
    {
        Console.Write("Enter Radius : ");
        double radius = Convert.ToDouble(Console.ReadLine());

        double circleArea = Math.PI * radius * radius;

        double circlePerimeter = 2 * Math.PI * radius;

        Console.WriteLine("Area of circle: " + circleArea + ", Perimeter of circle: " + circlePerimeter);

        
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter Total Days: ");
        int days = Convert.ToInt32(Console.ReadLine());

        int Year = days / 365;
        int remainingDaysAfterYear = days % 365;
        int remainingWeeks = remainingDaysAfterYear / 7;
        int remainingDays = remainingDaysAfterYear % 7;
        int remainingMonths = remainingDaysAfterYear / 30;
        int remainingDaysAfterMonth = remainingDaysAfterYear % 30;

        Console.WriteLine("Year: " + Year);
        Console.WriteLine("remaining Days After Year: " + remainingDaysAfterYear);
        Console.WriteLine("remaining Weeks: " + remainingWeeks);
        Console.WriteLine("remaining Days: " + remainingDays);
        Console.WriteLine("remaining Months: " + remainingMonths);
        Console.WriteLine("remaining Days After Month: " + remainingDaysAfterMonth);
    }
}
*/

/*
using System;
class Test
{
    static void Main(String[] args)
    {
        Console.WriteLine("Enter Total Amount: ");
        int amount = Convert.ToInt32(Console.ReadLine());

        int twoThousendCurrency = amount / 2000;
        int remainingAfterTwoThousend = amount % 2000;
        int fiveHunddredCurrency = remainingAfterTwoThousend / 500;
        int remainingAfterFiveHunddred = remainingAfterTwoThousend % 500;
        int twoHunddredCurrency = remainingAfterFiveHunddred / 200;
        int remainingAfterTwoHunddred = remainingAfterFiveHunddred % 200;
        int oneHunddredCurrency = remainingAfterTwoHunddred / 100;
        int remainingAfterOneHunddred = remainingAfterTwoHunddred % 100;

        Console.WriteLine("Total Amount: " + amount);
        Console.WriteLine("Two Thousend Currency: " + twoThousendCurrency);
        Console.WriteLine("Five Hunddred Currency: " + fiveHunddredCurrency);
        Console.WriteLine("Two Hunddred Currency: " + twoHunddredCurrency);
        Console.WriteLine("One Hunddred Currency: " + oneHunddredCurrency);
        
    }
}
*/

using System;

class Test
{
    static void Main(String[] args) 
    {
        Console.WriteLine("Enter Totel Ammount (3600.0): ");
        double ammount = Convert.ToDouble(Console.ReadLine());

        double percentage = (ammount * 20) / 100;
        double totalAmount = ammount - percentage;

        Console.WriteLine("Total Amount: " + ammount);
        Console.WriteLine("20% Discount: " + percentage);
        Console.WriteLine("Amount after Discount: " + totalAmount);
    }
}