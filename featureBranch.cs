using System;

namespace VsCodeProject
{
    class FeatureBranch
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Console.Write("Enter your name: ");
            string name = Console.ReadLine() ?? "Guest";

            Console.WriteLine($"Welcome, {name}!");
        }
    }
}
