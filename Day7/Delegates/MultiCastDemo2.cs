// now create two print methods one for printing (Page1 )the actual invoice and second print method (page 2) for deduction of 100% from tution fees
using System;

class DelegateExample
{
    // Delegate to calculate invoice
    public delegate int Admin(int tuitionFees, int transportFees);

    // Delegate to print invoice
    public delegate void Print(int tuitionFees, int transportFees);

    // Method to calculate total (tuition + transport)
    public static int CalculateInvoice(int tuitionFees, int transportFees)
    {
        return tuitionFees + transportFees;
    }

    // Page 1: Print actual invoice
    public static void PrintActualInvoice(int tuitionFees, int transportFees)
    {
        int total = tuitionFees + transportFees;
        Console.WriteLine("------ Page 1: Original Invoice ------");
        Console.WriteLine($"Tuition Fees: ₹{tuitionFees}");
        Console.WriteLine($"Transport Fees: ₹{transportFees}");
        Console.WriteLine($"Total Invoice Amount: ₹{total}");
        Console.WriteLine("--------------------------------------\n");
    }

    // Page 2: Print invoice with 100% tuition fee deduction
    public static void PrintWithFullTuitionDiscount(int tuitionFees, int transportFees)
    {
        int total = 0 + transportFees;  // tuition = 0
        Console.WriteLine("------ Page 2: After 100% Tuition Discount ------");
        Console.WriteLine($"Tuition Fees: ₹0 (100% Discount Applied)");
        Console.WriteLine($"Transport Fees: ₹{transportFees}");
        Console.WriteLine($"Total Invoice Amount: ₹{total}");
        Console.WriteLine("-----------------------------------------------\n");
    }

    static void Main()
    {
        int tuition = 50000;
        int transport = 10000;

        // Delegates
        Admin calculate = new Admin(CalculateInvoice);
        int total = calculate(tuition, transport);

        // Page 1
        Print page1 = new Print(PrintActualInvoice);
        page1(tuition, transport);

        // Page 2
        Print page2 = new Print(PrintWithFullTuitionDiscount);
        page2(tuition, transport);
    }
}
