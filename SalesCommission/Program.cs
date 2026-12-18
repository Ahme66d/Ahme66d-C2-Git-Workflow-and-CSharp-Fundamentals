using System;

class Program
{
    static void Main(string[] args)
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
        if (isValid)
        {
            // bussiness rules
            decimal netSales = grossSales - returnedProducts;

            decimal targetAchievement = (netSales / monthlyTarget) * 100;

            // Display the results
            Console.WriteLine($"Employee Name       : {employeeName}");
            Console.WriteLine($"Basic Salary        : {basicSalary:N2} EGP");
            Console.WriteLine($"Net Sales           : {netSales:N2} EGP");
            Console.WriteLine($"Target Achievement  : {targetAchievement}%");
        }
        else
        {
            Console.WriteLine("Error: " + errorMessage);
        }
    }
}
