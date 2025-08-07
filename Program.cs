using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity_12_Monthly_Sales_Tracker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const int monthsCount = 12;
            float[] sales = new float[monthsCount];
            string[] monthNames =
            {
                 "January", "February", "March", "April", "May", "June",
            "July", "August", "September", "October", "November", "December"
            };

            Console.WriteLine("Enter the sales for each month:");
            for (int i = 0; i < monthsCount; i++)
            {
                Console.Write($"{monthNames[i]}: ");
                while (!float.TryParse(Console.ReadLine(), out sales[i]) || sales[i] < 0)
                {
                    Console.WriteLine("Invalid input. Please enter a non-negative number.");
                    Console.Write($"{monthNames[i]}: ");
                }
            }
            
            float highestSales = sales[0];
            float lowestSales = sales[0];
            float totalSales = 0;
            int highestMonthIndex = 0;
            int lowestMonthIndex = 0;

            for (int i = 0; i < monthsCount; i++)
            {
                totalSales += sales[i];

                if (sales[i] > highestSales)
                {
                    highestSales = sales[i];
                    highestMonthIndex = i;
                }

                if (sales[i] < lowestSales)
                {
                    lowestSales = sales[i];
                    lowestMonthIndex = i;
                }
            }

            float averageSales = totalSales / monthsCount;

            Console.WriteLine("\nSales Summary:");
            Console.WriteLine($"Highest Sales: {highestSales:C} in {monthNames[highestMonthIndex]}");
            Console.WriteLine($"Lowest Sales: {lowestSales:C} in {monthNames[lowestMonthIndex]}");
            Console.WriteLine($"Average Sales: {averageSales:C}");
        }
    }
}
