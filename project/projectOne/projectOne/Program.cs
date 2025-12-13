using System;

class ApnaBank
{
    // global variables - for same value over the program 

    static int balance = 10000;
    static int pin = 1234;
    static string[] history = new string[5]; // 5 transactions store karne ke lia
    static int transactionCount = 0; // yeh history ko trak karne k lia he ki history ke array me kitna transaction he

    // for login purpose
    static bool Login(int userPin)
    {
        // 3 time chance he login karne ke lia or log in ho toh true return karo varna false

        int attempets = 0;

        bool isLogin = false;

        //while loop entry control loop he isi lia 3 bar condition check kar raha he
        while (attempets < 2)
        {
            if (userPin == pin)
            {
                isLogin = true;
                break;
            }
            else
            {
                Console.Write("Incorrect Pin. Try Again: ");
                userPin = Convert.ToInt32(Console.ReadLine());
            }
            attempets++;
        }

        return isLogin;
    }

    // for balance checking
    static void CheckBalance()
    {
        //Console.WriteLine("-----------------------------------");
        Console.WriteLine("Your balance is: " + balance);
        Console.WriteLine("-----------------------------------");
    }

    static void HistoryUpdate(string updatedBalance)
    {
        for(int i = 0; i < history.Length; i++)
        {
            history[i] = updatedBalance;
        }
        Console.WriteLine("Success!");
        CheckBalance();
    }

    static void Deposit(int userInputAmmount)
    {
        if(userInputAmmount > 0)
        {
            balance = balance + userInputAmmount;
        }
        HistoryUpdate("Deposited: " + balance);
    }

    static void Withdraw(int userWithdrawAmount)
    {
        if(userWithdrawAmount > 0)
        {
            if(userWithdrawAmount < balance)
            {
                if(userWithdrawAmount % 100 == 0)
                {
                    balance = balance - userWithdrawAmount;
                    HistoryUpdate("Withdrawn: " + balance);
                    Console.WriteLine("Success");
                    //CheckBalance();
                }
                else
                {
                    Console.WriteLine("Please enter the amount in multiple of 100");
                    return;
                }
            }
            else
            {
                Console.WriteLine("Insufficient Balance");
            }
        }
        else
        {
            Console.WriteLine("enter valid amount bigger then 0");
        }
    }

    static void Main(string[] args)
    {
        Console.WriteLine("-----------------------------------");
        Console.WriteLine("Welcome to Apna Bank");
        Console.WriteLine("-----------------------------------");

        Console.Write("Enter Pin: ");
        int userPin = Convert.ToInt32(Console.ReadLine());
        bool isLogin = Login(userPin);

        Console.WriteLine("-----------------------------------");
        CheckBalance();

        Console.Write("Enter amount to deposit: ");
        int userInputAmmount = Convert.ToInt32(Console.ReadLine());
        Deposit(userInputAmmount);

        Console.WriteLine("-----------------------------------");
        Console.Write("Enter amount for Withdraw(amount is bigger then 0): ");
        int userWithdrawAmount = Convert.ToInt32(Console.ReadLine());
        Withdraw(userWithdrawAmount);
    }
}