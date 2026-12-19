
using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;

class FileHandler
{
    private string filePath = Path.Combine(
        AppDomain.CurrentDomain.BaseDirectory,
        "expenses.txt"
    );

    // SAVE EXPENSES
    public void SaveExpenses(List<Expense> expenses)
    {
        try
        {
            List<string> lines = new List<string>();

            foreach (Expense expense in expenses)
            {
                string line = expense.Id + "|" +
                              expense.Name + "|" +
                              expense.Amount.ToString(CultureInfo.InvariantCulture) + "|" +
                              expense.Category;

                lines.Add(line);
            }

            File.WriteAllLines(filePath, lines);
            Console.WriteLine("Data Saved Successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("File Saving Error: " + ex.Message);
        }
    }

    // LOAD EXPENSES
    public List<Expense> LoadExpenses()
    {
        List<Expense> expenses = new List<Expense>();

        try
        {
            if (!File.Exists(filePath))
            {
                return expenses;
            }

            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                string[] data = line.Split('|');

                if (data.Length == 4 &&
                    int.TryParse(data[0], out int id) &&
                    decimal.TryParse(
                        data[2],
                        NumberStyles.Number,
                        CultureInfo.InvariantCulture,
                        out decimal amount))
                {
                    Expense expense = new Expense(
                        id,
                        data[1],
                        amount,
                        data[3]
                    );

                    expenses.Add(expense);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("File Loading Error: " + ex.Message);
        }

        return expenses;
    }
}