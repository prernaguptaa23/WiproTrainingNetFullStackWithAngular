using System;
using System.Linq;

// Namespace can be optional if running a quick test or in a single file
// But kept here for clarity
namespace ConsoleApp2
{
    // Sealed class (you can't inherit from it)
    public sealed class OldService
    {
        public int x = 300;

        public void Test1()
        {
            Console.WriteLine("Test 1 method created :");
        }

        public void Test2()
        {
            Console.WriteLine("Test 2 method created :");
        }
    }

    // Static class for extension methods
    public static class NewService
    {
        // Extension method without parameters
        public static void Test4(this OldService ser)
        {
            Console.WriteLine("New extension Method :");
        }

        // Extension method with parameters
        public static void Test5(this OldService ser1, int x, int y)
        {
            int result = x + y;
            Console.WriteLine($"Sum: {result}");
            Console.WriteLine($"OldService x value: {ser1.x}");
        }

        // Extension method for string
        public static bool IsPalindrome(this string s)
        {
            var rev = new string(s.Reverse().ToArray());
            return s.Equals(rev, StringComparison.OrdinalIgnoreCase);
        }
    }

    // Entry point of the program
    class Program
    {
        static void Main()
        {
            OldService sobj = new OldService();

            // Calling normal methods
            sobj.Test1();
            sobj.Test2();

            // Calling extension methods
            sobj.Test4();
            sobj.Test5(600, 700);

            // String extension method
            string s = "Madam";
            Console.WriteLine($"Is '{s}' a palindrome? {s.IsPalindrome()}");
        }
    }
}
