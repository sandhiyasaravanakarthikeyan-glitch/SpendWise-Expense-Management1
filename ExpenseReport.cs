
using System;
using System.Collections.Generic;
using System.Linq;

class ExpenseReport
{
    // TOTAL EXPENSE REPORT
    public void ShowTotal(List<Expense> expenses)
    {
        decimal total = expenses.Sum(e => e.Amount);

        Console.WriteLine("\n===== TOTAL EXPENSE REPORT =====");
        Console.WriteLine("Total Amount: Rs." + total);
    }

    // HIGHEST EXPENSE
    public void ShowHighestExpense(List<Expense> expenses)
    {
        Console.WriteLine("\n===== HIGHEST EXPENSE =====");

        if (expenses.Count == 0)
        {
            Console.WriteLine("No Expenses Found!");
            return;
        }

        Expense highest = expenses.OrderByDescending(e => e.Amount).First();

        Console.WriteLine("Name: " + highest.Name);
        Console.WriteLine("Amount: Rs." + highest.Amount);
        Console.WriteLine("Category: " + highest.Category);
    }

    // LOWEST EXPENSE
    public void ShowLowestExpense(List<Expense> expenses)
    {
        Console.WriteLine("\n===== LOWEST EXPENSE =====");

        if (expenses.Count == 0)
        {
            Console.WriteLine("No Expenses Found!");
            return;
        }

        Expense lowest = expenses.OrderBy(e => e.Amount).First();

        Console.WriteLine("Name: " + lowest.Name);
        Console.WriteLine("Amount: Rs." + lowest.Amount);
        Console.WriteLine("Category: " + lowest.Category);
    }

    // CATEGORY-WISE REPORT
    public void ShowCategoryReport(List<Expense> expenses)
    {
        Console.WriteLine("\n===== CATEGORY WISE REPORT =====");

        if (expenses.Count == 0)
        {
            Console.WriteLine("No Expenses Found!");
            return;
        }

        var report = expenses.GroupBy(e => e.Category);

        foreach (var category in report)
        {
            decimal total = category.Sum(e => e.Amount);

            Console.WriteLine(
                category.Key + " : Rs." + total
            );
        }
    }
}
