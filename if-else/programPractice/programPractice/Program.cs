/*
using System;

class Test
{
    static void Main(string[] args)
    {
        Console.WriteLine("---The Free Shipping Validator---");

        Console.Write("Order amount: ");
        double orderAmonut = Convert.ToDouble(Console.ReadLine());

        if(orderAmonut >= 500)
        {
            Console.WriteLine("Free Shipping");
        }
        else
        {
            Console.WriteLine("Shipping Charge: 50 Rs.");
        }
    }
}
*/

/*
using System;
    
class Test
{
    static void Main(String[] args)
    {
        Console.WriteLine("--- The Exam Result Generator ---");

        Console.Write("Enter your marks: ");
        int marks = Convert.ToInt32(Console.ReadLine());

        if(marks >= 40)
        {
            Console.WriteLine("Congratulations! You have Passed.");
        }
        else
        {
            Console.WriteLine("Sorry, You have Failed. Try again.");
        }
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- The Odd-Even Sorter ---");

        Console.Write("Enter number: ");
        int num = Convert.ToInt32(Console.ReadLine());

        if(num % 2 == 0)
        {
            Console.WriteLine("The number is Even");
        }
        else
        {
            Console.WriteLine("The number is Odd");
        }
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- The Number Duel ---");

        Console.Write("Enter first number: ");
        int numOne = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter second number: ");
        int numSec = Convert.ToInt32(Console.ReadLine());

        if(numOne > numSec)
        {
            Console.WriteLine("The first number is greater.");
        }
        else
        {
            Console.WriteLine("The second number is greater.");
        }
    }
}
*/

/*
using System;

class Test
{
    static void Main()
    {
        Console.WriteLine("--- The Positivity Checker ---");

        Console.Write("Enter number: ");
        int num = Convert.ToInt32(Console.ReadLine());

        if(num >= 0)
        {
            Console.WriteLine("The number is Positive");
        }
        else
        {
            Console.WriteLine("The number is Negative");
        }
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- The Weekend Planner ---");

        Console.Write("Enter day name: ");
        string days = Console.ReadLine();

        if((days == "Saturday") || (days == "Sunday"))
        {
            Console.WriteLine("It's Weekend! Party Time!");
        }
        else
        {
            Console.WriteLine("It's a Weekday. Time to Work!");
        }
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- The Secret Door ---");

        Console.Write("enter password: ");
        string password = Console.ReadLine();
        
        if(password == "OpenSesame")
        {
            Console.WriteLine("Welcome, Master!");
        }
        else
        {
            Console.WriteLine("Intruder Alert! Get Out!");
        }
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- The Profit or Loss Tracker ---");

        Console.Write("Enter Cost Pice: ");
        int costPrice = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter selling Pice: ");
        int sellingPrice = Convert.ToInt32(Console.ReadLine());

        if(costPrice > sellingPrice)
        {
            Console.WriteLine("You incurred a Loss of : " + (costPrice - sellingPrice));
        }
        else
        {
            Console.WriteLine("You made a Profit of : " + (sellingPrice - costPrice));
        }
    }
}
*/

/*
using System;
class Test
{ 
    static void Main(string[] args)
    {
        Console.Write("Enter your name: ");
        string name = Console.ReadLine();
        Console.Write("Enter your age: ");
        int age = Convert.ToInt32(Console.ReadLine());

        if(age >= 18)
        {
            Console.WriteLine("Hello " + name + ", You can Vote!");
        }
        else
        {
            Console.WriteLine("Sorry " + name + ", You are too young to Vote.");
        }
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        Console.Write("enter temperature: ");
        double temp = Convert.ToDouble(Console.ReadLine());

        if(temp > 60)
        {
            Console.WriteLine("DANGER! Temperature is too High! Turn off the machine.");
        }
        else
        {
            Console.WriteLine("Temperature is Normal. Safe to operate.");
        }
    }
}
*/

/*
using System;

class Test 
{
    static void Main(string[] args)
    {
        Console.Write("Enter signal color: ");
        string signalColor = Console.ReadLine();

        if(signalColor == "Red")
        {
            Console.WriteLine("Stop! Do not go.");
        } 
        else if(signalColor == "Yellow")
        {
            Console.WriteLine("Get Ready! Wait.");
        } 
        else if(signalColor == "Green")
        {
            Console.WriteLine("Go! Have a safe journey.");
        }
        else
        {
            Console.WriteLine("Error: Invalid Signal Color!");
        }
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- The Grading System ---");

        Console.Write("Enter marks: ");
        int marks = Convert.ToInt32(Console.ReadLine());

        if(marks >= 90)
        {
            Console.WriteLine("Grade: A+ (Excellent)");
        } 
        else if (marks >= 80)
        {
            Console.WriteLine("Grade: A (Very Good)");
        }
        else if(marks >= 70)
        {
            Console.WriteLine("Grade: B (Good)");
        }
        else if (marks >= 60)
        {
            Console.WriteLine("Grade: C (Average)");
        }
        else
        {
            Console.WriteLine("Grade: F (Fail)");
        }
    }
}
*/

/*
using System;

class Test 
{ 
    static void Main(string[] args)
    {
        Console.WriteLine("--- The Tax Calculator ---");

        Console.Write("Enter your income: ");
        double income = Convert.ToDouble(Console.ReadLine());
        double taxAmount = 0;

        if (income >= 1000000)
        {
            taxAmount = (income * 30) / 100;
        }
        else if(income >= 500000)
        {
            taxAmount = (income * 20) / 100;
        }
        else if (income >= 250000)
        {
            taxAmount = (income * 10) / 100;
        }
        else
        {
            Console.WriteLine("No Tax! Enjoy your money.");
        }

        Console.WriteLine("Your Tax is: " + taxAmount);
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- The ATM Withdrawal System ---");

        double accountBalance = 10000.0;

        Console.Write("Enter Amount to Withdraw: ");
        double withdrawAmmount = Convert.ToDouble(Console.ReadLine());

        if(withdrawAmmount <= 0)
        {
            Console.WriteLine("Invalid Amount. Please enter positive value.");
        }
        else if(withdrawAmmount > accountBalance)
        {
            Console.WriteLine("Error: \"Insufficient Balance.");
        }
        else
        {
            accountBalance = accountBalance - withdrawAmmount;
            Console.WriteLine("Withdrawal Successful! Remaining Balance:" + accountBalance);
        }
        
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- The Movie Ticket Machine ---");

        Console.Write("Enter Your Age: ");
        int age = Convert.ToInt32(Console.ReadLine());

        if(age < 12)
        {
            Console.WriteLine("Price: ₹100");
        }
        else if(age >= 60)
        {
            Console.WriteLine("Price: ₹150");
        }
        else
        {
            Console.WriteLine("Price: ₹250");
        }
    }
}
*/

/*
using System;

class Test 
{ 
    static void Main(string[] args)
    {
        string uName = "user@test.com";
        string pWord = "123456";

        Console.Write("Username: ");
        string username = Console.ReadLine();

        if(uName == username)
        {
            Console.Write("Password: ");
            string password = Console.ReadLine();

            if(pWord == password)
            {
                Console.Write("Welcome, User");
            }
            else
            {
                Console.Write("Incorrect Password.");
            }
        }
        else
        {
            Console.Write("Invalid Email Address.");
        }
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- The Simple Calculator ---");

        Console.Write("Enter First Number: ");
        int numOne = Convert.ToInt32(Console.ReadLine());
        
        Console.Write("Enter operator +, - , /, *, %: ");
        char symbol = Convert.ToChar(Console.ReadLine());

        Console.Write("Enter Second Number: ");
        int numSec = Convert.ToInt32(Console.ReadLine());

        switch(symbol)
        {
            case '+':
                Console.WriteLine("total: " + (numOne + numSec));
                break;
            case '-':
                Console.WriteLine("total: " + (numOne - numSec));
                break;
            case '*':
                Console.WriteLine("total: " + (numOne * numSec));
                break;
            case '/':
                Console.WriteLine("total: " + (numOne / numSec));
                break;
            default:
                Console.WriteLine("total: " + (numOne % numSec));
                break;
        }
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- The ATM Menu System ---");

        int accountBalance = 10000;
        string pin = "1234";

        Console.Write("PIN: ");
        string enterPin = Console.ReadLine();
        Console.WriteLine();

        if (enterPin == pin)
        {
            Console.WriteLine("---------------");
            Console.WriteLine("Choose Option");
            Console.WriteLine("---------------");
            Console.WriteLine();
            Console.WriteLine("---------------------");
            Console.WriteLine("| 1. Check Balance  |");
            Console.WriteLine("| 2. Withdraw Money |");
            Console.WriteLine("| 3. Deposit Money  |");
            Console.WriteLine("---------------------");
            Console.WriteLine();
            Console.Write("enter number (1, 2, 3): ");
            int option = Convert.ToInt32(Console.ReadLine());
            
            switch(option)
            {
                case 1:
                    Console.WriteLine("account Balance: " + accountBalance);
                    break;
                case 2:
                    Console.Write("Enter amount to Withdraw: ");
                    int withdrawAmount = Convert.ToInt32(Console.ReadLine());
                    if (withdrawAmount < accountBalance)
                    {
                        accountBalance = accountBalance - withdrawAmount;
                        Console.Write("Withdrawal Successful! Remaining Balance: " + accountBalance);
                    }
                    else
                    {
                        Console.Write("Insufficient Balance!");
                    }
                        break;
                case 3:
                    Console.Write("Enter amount to Deposit: ");
                    int depositAmount = Convert.ToInt32(Console.ReadLine());
                    accountBalance = accountBalance + depositAmount;
                    break;
            }
        }
        else
        {
            Console.WriteLine("Wrong PIN!");
        }
    }
} 
*/

/*
using System;

class Test 
{ 
    static void Main(string[] args)
    {
        Console.WriteLine("--- The Championship Winner ---");

        Console.Write("Enter team A score(out of 10): ");
        int teamAScore = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter team B score(out of 10): ");
        int teamBScore = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter team C score(out of 10): ");
        int teamCScore = Convert.ToInt32(Console.ReadLine());
    
        if((teamAScore > teamBScore) && (teamAScore > teamCScore))
        {
            Console.WriteLine("team A is winnwer");
        }
        else if((teamBScore > teamAScore) && (teamBScore > teamCScore))
        {
            Console.WriteLine("team B is winnwer");
        }
        else
        {
            Console.WriteLine("team C is winnwer");
        }
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- The Universal Converter ---");

        Console.WriteLine("--------------------------------");
        Console.WriteLine("Press 1 for Length Conversion");
        Console.WriteLine("--------------------------------");
        Console.WriteLine("Press 2 for Length Conversion");
        Console.WriteLine("--------------------------------");

        int option = Convert.ToInt32(Console.ReadLine());

        if(option == 1)
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine("Press 1 for Kilometers to Miles");
            Console.WriteLine("--------------------------------");
            Console.WriteLine("Press 2 for Miles to Kilometers");
            Console.WriteLine("--------------------------------");

            int lengthOption = Convert.ToInt32(Console.ReadLine());

            if(lengthOption == 1)
            {
                Console.WriteLine("enter km: ");
                double km = Convert.ToDouble(Console.ReadLine());
                

                double miles = km * 0.621371;
                Console.WriteLine("Miles: " + miles);
            }
            else
            {
                Console.WriteLine("enter miles: ");
                double miles = Convert.ToDouble(Console.ReadLine());
                

                double km = miles * 1.60;
                Console.WriteLine("Miles: " + km);
            }
        }
        else
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine("Press 1 for KG to Pounds");
            Console.WriteLine("--------------------------------");
            Console.WriteLine("Press 2 for Pounds to KG");
            Console.WriteLine("--------------------------------");

            int weightOption = Convert.ToInt32(Console.ReadLine());

            if(weightOption == 1)
            {
                Console.WriteLine("enter kg: ");
                double kg = Convert.ToDouble(Console.ReadLine());
                

                double pounds = kg * 2.20;
                Console.WriteLine("pounds: " + pounds);
            }
            else
            {
                // yaha ka explanation aap de dijia
                Console.WriteLine("process");
            }
        }
    }
}
*/