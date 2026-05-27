// See https://aka.ms/new-console-template for more information
using System;
internal class program
{
    static void Main(string[] args)
    {
        Console.Write("Enter a year: ");
        int year = Convert.ToInt32(Console.ReadLine());

        
        bool isLeapYear = (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);

       
        if (isLeapYear)
        {
            Console.WriteLine("It is a leap year.");
        }
        else
        {
            Console.WriteLine("It is not a leap year.");
        }
    }
}
    
