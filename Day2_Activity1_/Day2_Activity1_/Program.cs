// See https://aka.ms/new-console-template for more information
using System;
class program
{
    static void Main(string[] args)
    {
        Console.Write("Enter Your Age:");

        int age = Convert.ToInt32(Console.ReadLine());

        if (age > 18)
        {
            Console.WriteLine("You are eligible to vote");
        }
        else {
            Console.WriteLine("You are not eligible to vote");
        }
        
    }

}
