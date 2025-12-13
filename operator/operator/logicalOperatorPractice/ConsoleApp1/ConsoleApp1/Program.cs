/*
using System;

class Test
{
    static void Main()
    {
        Console.WriteLine("--- Job Eligibility Checker ---");

        Console.Write("Enter Your Age: ");
        int age = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter You Experience: ");
        double experience = Convert.ToDouble(Console.ReadLine());

        bool isEligibility = (age >= 21) && (experience >= 2);

        Console.WriteLine("Eligible or not: " + isEligibility);
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- The ID Verifier ---");
        Console.WriteLine();
        Console.WriteLine("---------------------------------");

        Console.Write("Do you have Voter ID? (true/false): ");
        bool hasVoterId = Convert.ToBoolean(Console.ReadLine());
        Console.Write("Do you have aadhar card? (true/false): ");
        bool hasAadharCard = Convert.ToBoolean(Console.ReadLine());

        bool isEligible = hasVoterId || hasAadharCard;

        Console.WriteLine();
        Console.WriteLine("---------------------------------");
        Console.WriteLine("Entry Allowed: " + isEligible);
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- The Emergency Stop ---");
        Console.Write("Is Emergency Button Pressed? (true/false): ");
        bool isEmergencyPressed = Convert.ToBoolean(Console.ReadLine());

        bool isMachineRunning = !isEmergencyPressed;

        Console.WriteLine("Is Machine Running? " + isMachineRunning);
    }
}
*/

/*
using System;

class Test 
{ 
    static void Main(string[] args)
    {
        Console.WriteLine("--- The Login System ---");

        Console.WriteLine("Username: ");
        string username = Console.ReadLine();
        Console.WriteLine("Password: ");
        string password = Console.ReadLine();

        bool isAllowed = ((username == "Admin") && (password == "12345"));

        Console.WriteLine("Login Successful: " + isAllowed);
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- The Result Declare ---");

        Console.Write("Enter Marks Obtained: ");
        int marks = Convert.ToInt32(Console.ReadLine());

        string result = (marks >= 40) ? "pass" : "fail";

        Console.WriteLine("result: " + result);
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter year (e.g., 2024): ");

        int year = Convert.ToInt32(Console.ReadLine());

        bool leapYear = (((year % 4 == 0) && (year % 100 != 0)) || (year % 400 == 0));

        Console.WriteLine("Is Leap Year: " + leapYear);
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- enter tringle side size ---");

        Console.Write("enter first tringle side: ");
        int sideOne = Convert.ToInt32(Console.ReadLine());
        Console.Write("enter second tringle side: ");
        int sideSecond = Convert.ToInt32(Console.ReadLine());
        Console.Write("enter third tringle side: ");
        int sideThird = Convert.ToInt32(Console.ReadLine());

        bool oneAndTwo = (sideOne + sideSecond) > sideThird;
        bool oneAndThird = (sideOne + sideThird) > sideSecond;
        bool secondAndThird = (sideThird + sideSecond) > sideOne;

        bool isTringle = oneAndTwo && oneAndThird && secondAndThird;
        Console.WriteLine("Is Valid Triangle: " + isTringle);
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        Console.WriteLine("---The Bank Loan System---");

        Console.Write("Enter your salary: ");
        int salary = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter your credit score: ");
        int creditScore = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter Guarantor (true / false): ");
        bool guarantor = Convert.ToBoolean(Console.ReadLine());
        Console.Write("Enter Criminal Record (true / false): ");
        bool criminalRecord = Convert.ToBoolean(Console.ReadLine());

        bool isLoanApprove = (((salary > 50000) && (creditScore > 700) || guarantor) && (!criminalRecord));

        Console.WriteLine("Is Loan Approve: " + isLoanApprove);
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- The Scholarship System ---");
        
        Console.Write("Enter Your Marks: ");
        int marks = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter your family income: ");
        int familyIncome = Convert.ToInt32(Console.ReadLine());
        Console.Write("Are you is sport quota? (true/false): ");
        bool sportsQuota = Convert.ToBoolean(Console.ReadLine());

        bool isLoanAprove = (((marks > 90) || ((marks > 80) && (sportsQuota))) && (familyIncome < 500000));

        Console.WriteLine("Ls Loan Aprove : " + isLoanAprove);
    }
}
*/

using System;

class Test
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- The Server Room Security ---");

        Console.Write("are you admin? (true/false): ");
        bool isAdmin = Convert.ToBoolean(Console.ReadLine());
        Console.Write("are you employee? (true/false): ");
        bool isEmployee = Convert.ToBoolean(Console.ReadLine());
        Console.Write("has id card? (true/false): ");
        bool hasIDCard = Convert.ToBoolean(Console.ReadLine());
        Console.Write("fire alarm is on or off? (true/false): ");
        bool isFireAlarmOn = Convert.ToBoolean(Console.ReadLine());

        bool isAccessGrantedForAdmin = isAdmin || hasIDCard;
        bool isAccessGrantedForEmployee = isEmployee && hasIDCard;
        bool isAccessGranted = (isAccessGrantedForAdmin || isAccessGrantedForEmployee) && (!isFireAlarmOn);

        Console.WriteLine("Is Access Granted: " + isAccessGranted);
    }
}