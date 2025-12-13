/*
using System;
class RevisionBillGenerator
{
    static void Main(string[] args)
    {
        Console.WriteLine("The E-Commerce Bill Generator");
        Console.WriteLine("-------------------------------");
        
        Console.Write("Enter Customer Name: ");
        string customer_name = Console.ReadLine();
        
        Console.Write("Enter Product Name: ");
        string product_name = Console.ReadLine();
        
        Console.WriteLine("Enter Prece Per Item: ");
        double price_per_item = Convert.ToDouble(Console.ReadLine());
        
        Console.WriteLine("Enter Quentity: ");
        int quentity = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Enter Membership status: Are you a prime member? (true/false)");
        bool is_prime_number = Convert.ToBoolean(Console.ReadLine());

        double base_amount = price_per_item * quentity;
        double tax = (base_amount * 18) / 100;
        double grand_total = base_amount + tax;

        Console.WriteLine("-------------------------------");
        Console.WriteLine("Customer Name: " + customer_name);
        Console.WriteLine("Membership status: " + is_prime_number);
        Console.WriteLine("Product details: " + "name - " + product_name + ", Quentity - " + quentity + ", price - " + price_per_item);
        Console.WriteLine("base amount : " + base_amount + ", tax : " + tax + ", grand_total : " + grand_total);
    }
}
*/

/*
using System;

class Test
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- The Health App (BMI Calculator) ---");
        Console.WriteLine("--------------------------------------------");
        Console.Write("Enter weight: ");
        double weight = Convert.ToDouble(Console.ReadLine());
        Console.Write("Enter height: ");
        double height = Convert.ToDouble(Console.ReadLine());

        double bmi = weight / (height * height);

        Console.WriteLine("--------------------------------------------");
        Console.WriteLine("BMI: " + bmi);
        Console.WriteLine("--------------------------------------------");
    }
}
*/