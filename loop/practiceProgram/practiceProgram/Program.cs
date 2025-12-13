/*
using System;

class Test
{
    static void Main(string[] args)
    {
        Console.WriteLine("Printer Started...");

        int count = 1;

        while(count <= 5)
        {
            Console.WriteLine("Printing Copy number: " + count);
            count++;
        }
        Console.WriteLine("Task Finished.");
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        Console.Write("enter number: ");
        int count = Convert.ToInt32(Console.ReadLine());

        while(count >= 1)
        {
            Console.WriteLine(count);
            count--;
        }
        Console.WriteLine("Blast Off");
        
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        Console.Write("Enter number: ");
        int num = Convert.ToInt32(Console.ReadLine());

        int table = 0;
        for(int i = 1; i <= 10; i++)
        {
            table = num * i;
            Console.WriteLine(num + " " + i + " " + table);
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
        Console.Write("Enter days: ");
        int day = Convert.ToInt32(Console.ReadLine());

        int i = 1;
        int totalRs = 0;
        while(day >= i)
        {
            totalRs = totalRs + i;
            i++;
        }

        Console.WriteLine("Total Rs: " + totalRs);
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        Console.Write("Enter number of books: ");
        int books = Convert.ToInt32(Console.ReadLine());
        
        int i = 1;
        int totalBook = 1;
        while (books >= i)
        {
            totalBook = totalBook * i;
            i++;
        }
        Console.WriteLine("total book: " + totalBook);
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- ATM PIN Security ---");

        int correctPin = 1234;
        int pin = 0; 

        do
        {

            Console.Write("Enter your 4-digit PIN: ");
            pin = Convert.ToInt32(Console.ReadLine());

        } while (correctPin != pin);

        Console.WriteLine("Access Granted! Welcome.");
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        for(int i = 1; i<= 15; i++)
        {
            if(i == 13)
            {
                continue;
            }
            Console.WriteLine("Stopping at Floor: " + i);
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
        for(int i = 1; i <= 10; i++)
        {
            if(i % 2 == 0)
            {
                Console.WriteLine("Car " + i + " is Even");
            }
            else
            {
                Console.WriteLine("Car " + i + " is Odd");
            }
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
        int totalBill = 0;

        int itemPrice = 0;

        String addMoreItem; 
        do
        {
            Console.Write("Enter item price: ");
            itemPrice = Convert.ToInt32(Console.ReadLine());

            totalBill = totalBill + itemPrice;

            Console.Write("Add more items? (yes/no): ");
            addMoreItem = Console.ReadLine();

        } while (addMoreItem == "yes");

        Console.WriteLine("Total bill amount: " + totalBill);
    }
}
*/

/*
using System;
class Test
{
    static void Main(string[] args)
    {
        string[] day = { "monday", "tuesday", "wednesday", "thursday", "friday", "saturday", "sunday"};
        for(int i = 1; i <= 4; i++)
        {
            for(int j = 0; j <= 6; j++)
            {
                Console.WriteLine("week: " + i + " , " + "day: " + (j+1) + " " + day[j]);
                
            }
            Console.WriteLine();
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
        int[] arr = { 101, 105, 202, 555, 999 };

        Console.Write("enter product id: ");
        // Correction 1: Semicolon lagaya
        int pId = Convert.ToInt32(Console.ReadLine());

        int i = 0;

        // Jhanda (Flag) - Maan ke chalte hain abhi nahi mila
        bool milGaya = false;

        // Correction 2: '<=' hata kar sirf '<' kiya
        while (i < arr.Length)
        {
            if (pId == arr[i])
            {
                Console.WriteLine("Haan, mil gaya!");
                milGaya = true; // Jhanda utha diya ki mil gaya hai
                break; // Loop roko
            }
            i++;
        }

        // Loop ke bahar check karein: Kya jhanda utha tha?
        // Correction 3: Agar 'milGaya' abhi bhi false hai, matlab item nahi tha.
        if (milGaya == false)
        {
            Console.WriteLine("Sorry, nahi mila (Not Found).");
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
        int[] marks = { 45, 92, 76, 33, 99 };

        int max = marks[0];

        for (int i = 0; i < marks.Length; i++)
        {
            if (marks[i] > max)
            {
                max = marks[i];
            }
        } 
        Console.WriteLine("Highest Marks: " + max);
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        int[] marks = { 1200, 550, 890, 430, 1500 };

        int min = marks[0];

        for(int i = 0; i < marks.Length; i++)
        {
            if (marks[i] < min)
            {
                min = marks[i];
            }
        }
        Console.WriteLine("Lowest Marks: " + min);
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        int[] marks = { 23, 45, 12, 89, 35, 67 };

        int count = 0;

        for (int i = 0; i < marks.Length; i++)
        {
            if (marks[i] >= 35)
            {
                count++;
            }
        }
        Console.WriteLine("Total Students Passed: " + count);
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        int[] marks = { 50, 60, 70, 80, 90 };

        int sum = 0;

        for(int i = 0; i < marks.Length; i++)
        {
            sum = sum + marks[i];
        }

        int average = (sum / marks.Length);

        Console.WriteLine("Total marks: " + sum + " average: " + average);
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        string[] name = { "Raju", "Sham", "Baburao", "Anjali", "Priya" };
        int[] marks = { 45, 88, 33, 92, 75 };

        Console.Write("Enter name to search: ");
        string sName = Console.ReadLine();

        // Pehle maan lete hain ki nahi mila
        bool isFound = false;

        for (int i = 0; i < name.Length; i++)
        {
            if (sName == name[i])
            {
                Console.WriteLine(name[i] + " : " + marks[i]);
                isFound = true; // Jhanda utha diya: Mil gaya!
                break; // Loop roko, kaam ho gaya
            }
        }

        // Loop ke bahar check: Kya jhanda utha tha?
        if (isFound == false)
        {
            Console.WriteLine("Name not found");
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
        int[] marks = { 32, 55, 28, 90, 34 };

        for(int i = 0; i < marks.Length; i++)
        {
            if(marks[i] < 35)
            {
                marks[i] = 35;
            }
        }

        for(int i = 0; i < marks.Length; i++)
        {
            Console.Write(marks[i] + " ");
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
        int[] data = { 10, 20, 30, 40, 50 };

        for (int i = (data.Length - 1); i >= 0; i--)
        {
            Console.WriteLine(data[i]);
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
        int a = 1, b = 2;

        int c = a;
        a = b;
        b = c;

        Console.WriteLine("a: " + a + " b: " + b);
    }
}
*/

/*
using System;

class Test
{
    static void Main(String[] args)
    {
        int[] original = { 10, 20, 30, 40, 50 };
        int[] reversed = new int[original.Length];

        int j = 0;

        for(int i = (original.Length - 1); i >= 0; i--)
        {
            reversed[j] = original[i];
            j++;
        }

        for(int i = 0; i < reversed.Length; i++)
        {
            Console.Write(reversed[i] + " ");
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
        int[] arr = { 10, 20, 30, 40, 50 };

        // Logic: Left Shift
        // Hum loop ko "Length - 1" tak hi chalayenge.
        // Kyunki Last element ke aage kuch nahi hai, toh use shift nahi kar sakte.
        for (int i = 0; i < arr.Length - 1; i++)
        {
            arr[i] = arr[i + 1]; // Agla number (i+1) pichli jagah (i) par aa gaya
        }

        // Loop khatam hone ke baad, Last jagah khali ho gayi, wahan 0 daal diya
        arr[arr.Length - 1] = 0;

        // Output Print karna
        for (int i = 0; i < arr.Length; i++)
        {
            Console.Write(arr[i] + " ");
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
        int[] arr = { 1, 2, 3, 4, 5 };

        for(int i = arr.Length - 1; i > 0; i--)
        {
            arr[i] = arr[i - 1];
        }

        arr[0] = 0;

        for (int i = 0; i < arr.Length; i++)
        {
            Console.WriteLine(arr[i]);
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
        int[] arr = { 1, 2, 3, 4, 5 };

        int i = 0;
        int j = arr.Length - 1;

        while(i < j)
        {
            int temp = arr[i];
            arr[i] = arr[j];
            arr[j] = temp;
            i++;
            j--;
        }

        int k = 1;
        int l = arr.Length - 1;

        while (k < l)
        {
            int temp = arr[k];
            arr[k] = arr[l];
            arr[l] = temp;
            k++;
            l--;
        }

        for (int m = 0; m < arr.Length; m++)
        {
            Console.WriteLine(arr[m]);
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
        int[] ids = { 102, 215, 102, 334, 590 };
        int count = 0;

        for(int i = 0; i < ids.Length; i++)
        {
            for(int j = (i+1); j < ids.Length; j++)
            {
                if (ids[i] == ids[j])
                {
                    count += 1;
                }
            }
        }

        Console.WriteLine("Duplicate Found: " + count);
    }
}
*/

/*
using System;

class Test 
{ 
    static void Main(string[] args)
    {
        int[] arr = { 45, 12, 85, 32, 8 };

        for(int i = 0; i < arr.Length; i++)
        {
            for(int j = i+1; j < arr.Length; j++)
            {
                if (arr[i] > arr[j])
                {
                    int temp = arr[i];
                    arr[i] = arr[j];
                    arr[j] = temp;
                }
            }
        }

        for (int i = 0; i < arr.Length; i++)
        {
            Console.WriteLine(arr[i]);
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
        int[] teamA = { 10, 20, 30 }, teamB = { 40, 50 };

        int length = teamA.Length + teamB.Length;
        int[] teamC = new int[length];

        for(int i = 0; i < teamA.Length; i++)
        {
            teamC[i] = teamA[i];
        }
        int k = 0;
        for(int j = teamA.Length; j < (teamA.Length + teamB.Length); j++)
        {
            teamC[j] = teamB[k++];
        }

        for (int i = 0; i < teamC.Length; i++)
        {
            Console.WriteLine(teamC[i]);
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
        int[,] hall = {
            { 0, 1, 0 },  
            { 1, 1, 0 },  
            { 0, 0, 1 }   
        };

        for(int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                Console.Write(hall[i, j] + " ");
            }
            Console.WriteLine();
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
        int[,] hall = {
            { 0, 1, 0 },
            { 1, 1, 0 },
            { 0, 0, 1 }
        };

        int totalBookSeat = 0;

        for(int i = 0; i < hall.GetLength(0); i++)
        {
            for(int j = 0; j < hall.GetLength(1); j++)
            {
                if (hall[i, j] == 1)
                {
                    totalBookSeat += 1;
                }
            }
        }

        Console.WriteLine("Total Booked Seats: " + totalBookSeat);
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        int[,] marks = {
            { 50, 60, 70 }, 
            { 80, 90, 80 }, 
            { 40, 30, 40 }  
        };

        for(int i = 0; i < marks.GetLength(0); i++)
        {
            int sum = 0;
            for (int j = 0; j < marks.GetLength(1); j++)
            {
                sum = sum + marks[i, j];
            }
            Console.WriteLine(sum);
        }

    }
}
*/


using System;
class Teat
{
    static void Main(string[] args)
    {
        int[,] marks = {
            { 50, 60, 70 },
            { 80, 90, 80 }
        };

        for(int j = 0; j < marks.GetLength(1); j++)
        {
            for(int i = 0; i < marks.GetLength(0); i++)
            {
                Console.Write(marks[i, j] + " ");
            }
            Console.WriteLine();
        }
    }
}