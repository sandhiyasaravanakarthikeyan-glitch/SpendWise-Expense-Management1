
using System;
using System.Collections.Generic;
using System.Linq;

class ExpenseManager
{
    private List<Expense> expenses = new List<Expense>();
    private ExpenseValidator validator = new ExpenseValidator();
    private FileHandler fileHandler = new FileHandler();

    public ExpenseManager()
    {
        expenses = fileHandler.LoadExpenses();
    }

    // ADD EXPENSE
    public void AddExpense()
    {
        try
        {
            Console.Write("Enter Expense ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id) ||
                !validator.ValidateId(id))
            {
                Console.WriteLine("Invalid ID!");
                return;
            }

            if (expenses.Any(e => e.Id == id))
            {
                Console.WriteLine("Expense ID already exists!");
                return;
            }

            Console.Write("Enter Expense Name: ");
            string name = Console.ReadLine() ?? "";

            if (!validator.ValidateName(name) || name.Contains("|"))
            {
                Console.WriteLine("Invalid Expense Name!");
                return;
            }

            Console.Write("Enter Amount: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal amount) ||
                !validator.ValidateAmount(amount))
            {
                Console.WriteLine("Invalid Amount!");
                return;
            }

            Console.Write("Enter Category: ");
            string category = Console.ReadLine() ?? "";

            if (!validator.ValidateCategory(category) ||
                category.Contains("|"))
            {
                Console.WriteLine("Invalid Category!");
                return;
            }

            Expense expense = new Expense(id, name, amount, category);
            expenses.Add(expense);

            fileHandler.SaveExpenses(expenses);

            Console.WriteLine("Expense Added Successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    // VIEW EXPENSES
    public void ViewExpenses()
    {
        if (expenses.Count == 0)
        {
            Console.WriteLine("No Expenses Found!");
            return;
        }

        Console.WriteLine("\n===== EXPENSE DETAILS =====");

        foreach (Expense expense in expenses)
        {
            Console.WriteLine(expense);
        }
    }

    // UPDATE EXPENSE
    public void UpdateExpense()
    {
        try
        {
            Console.Write("Enter Expense ID to Update: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID!");
                return;
            }

            Expense expense = expenses.FirstOrDefault(e => e.Id == id);

            if (expense == null)
            {
                Console.WriteLine("Expense Not Found!");
                return;
            }

            Console.Write("Enter New Name: ");
            string name = Console.ReadLine() ?? "";

            if (!validator.ValidateName(name) || name.Contains("|"))
            {
                Console.WriteLine("Invalid Name!");
                return;
            }

            Console.Write("Enter New Amount: ");

            if (!decimal.TryParse(Console.ReadLine(), out decimal amount) ||
                !validator.ValidateAmount(amount))
            {
                Console.WriteLine("Invalid Amount!");
                return;
            }

            Console.Write("Enter New Category: ");
            string category = Console.ReadLine() ?? "";

            if (!validator.ValidateCategory(category) ||
                category.Contains("|"))
            {
                Console.WriteLine("Invalid Category!");
                return;
            }

            expense.Name = name;
            expense.Amount = amount;
            expense.Category = category;

            fileHandler.SaveExpenses(expenses);

            Console.WriteLine("Expense Updated Successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    // DELETE EXPENSE
    public void DeleteExpense()
    {
        try
        {
            Console.Write("Enter Expense ID to Delete: ");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID!");
                return;
            }

            Expense expense = expenses.FirstOrDefault(e => e.Id == id);

            if (expense == null)
            {
                Console.WriteLine("Expense Not Found!");
                return;
            }

            expenses.Remove(expense);

            fileHandler.SaveExpenses(expenses);

            Console.WriteLine("Expense Deleted Successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    // TOTAL EXPENSE
    public void TotalExpense()
    {
        decimal total = expenses.Sum(e => e.Amount);

        Console.WriteLine("\nTotal Expense: Rs." + total);
    }

    // GET EXPENSE LIST FOR REPORT
    public List<Expense> GetExpenses()
    {
        return expenses;
    }
}
