// See https://aka.ms/new-console-template for more information
using System;
internal class program
{
    static void Main(string[] args)
    {
        double basePrice = 12.50;
        double finalPrice;
        Console.Write("Enter Your Age :");
       int age = Convert.ToInt32(Console.ReadLine());

        Console.Write("Are you a student? (yes/no): ");
        string student = Console.ReadLine().ToLower();

       
        if (age <= 12 || age >= 65)
        {
            
            finalPrice = basePrice * 0.50;
        }
        else if (student == "yes")
        {
           
            finalPrice = basePrice * 0.75;
        }
        else
        {
           
            finalPrice = basePrice;
        }

      
        Console.WriteLine("Final ticket price: $" + finalPrice);
    }
}
    
