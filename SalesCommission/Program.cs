using System;
using static System.Console;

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

            decimal targetAchievement = (netSales / monthlyTarget) * 100;

            decimal commissionRate = 0.0m;

            if (targetAchievement >= 150)
            {
                commissionRate = 0.08m;
            }
            else if (targetAchievement >= 100)
            {
                commissionRate = 0.05m;
            }
            else if (targetAchievement >= 50)
            {
                commissionRate = 0.02m;
            }
            else
            {
                commissionRate = 0m;
            }

            //Console.WriteLine(commissionRate);
            // return;

            decimal originalCommission = netSales * commissionRate;

            // Display the results
            WriteLine($"Employee Name       : {employeeName}");
            WriteLine($"Basic Salary        : {basicSalary:N2} EGP");
            WriteLine($"Net Sales           : {netSales:N2} EGP");
            WriteLine($"Target Achievement  : {targetAchievement}%");
            WriteLine($"Original Commission : {originalCommission:N2} EGP");
            WriteLine($"Commission Rate     : {commissionRate}");
        }
        else
        {
            WriteLine("Error: " + errorMessage);
        }
    }
}
