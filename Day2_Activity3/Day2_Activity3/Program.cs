// See https://aka.ms/new-console-template for more information
using System;
class program
{
    static void Main(string[] args)
    {
        Console.Write("Enter weight in kilograms: ");
        double weight = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter height in meters: ");
        double height = Convert.ToDouble(Console.ReadLine());

         
        double bmi = weight / (height * height);

       
        Console.WriteLine($"\nYour BMI is: {bmi:F2}");

        
        if (bmi < 18.5)
        {
            Console.WriteLine("Category: Underweight");
        }
        else if (bmi >= 18.5 && bmi <= 24.9)
        {
            Console.WriteLine("Category: Normal weight");
        }
        else if (bmi >= 25 && bmi <= 29.9)
        {
            Console.WriteLine("Category: Overweight");
        }
        else
        {
            Console.WriteLine("Category: Obesity");
        }
    }
}
