using System;

namespace SalesCommission;

internal class Program
{
    public static void Main(string[] args)
    {
        // ========== EMPLOYEE DATA ==========
        string employeeName = "Mona Adel";
        decimal basicSalary = 8000.00m;
        decimal grossSales = 210000.00m;
        decimal returnedProducts = 6000.00m;
        decimal monthlyTarget = 120000.00m;

        // ========== VALIDATION ==========
        bool isValid = true;
        string errorMessage = "";

        if (basicSalary < 0 || grossSales < 0 || returnedProducts < 0 )
        {
            isValid = false;
            errorMessage = "Error: None of the basicSalary, grossSales, or returnedProducts can be negative.";
        }
        else if (returnedProducts > grossSales)
        {
            isValid = false;
            errorMessage = "Error: Returned products value cannot exceed gross sales.";
        }
         if (monthlyTarget < 0 )
        {
            isValid = false;
            errorMessage = "Error: Monthly target cannot be negative.";
        }

        else if (isValid)
        {
            // bussiness rules
            decimal netSales = grossSales - returnedProducts;

            // Display the results
            Console.WriteLine($"Employee Name : {employeeName}");
            Console.WriteLine($"Basic Salary  : {basicSalary:N2} EGP");
            Console.WriteLine($"Net Sales     : {netSales:N2} EGP");
        }
        else
        {
            Console.WriteLine("Error: " + errorMessage);
        }
    }
}
