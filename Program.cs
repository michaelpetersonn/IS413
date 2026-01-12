// See https://aka.ms/new-console-template for more information

using System;

internal class Program
{
    public static void Main(string[] args)
    {
        string name = "";
        
        Console.WriteLine("Please enter your name");
        name = Console.ReadLine();
        
        Console.WriteLine(PrintName(name));
    }


    private static string PrintName(string n)
    {
        Console.WriteLine("Hello, " + "!");
    }
}