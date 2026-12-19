
using System;
using System.Collections.Generic;

class CategoryManager
{
    private List<string> categories = new List<string>()
    {
        "Food",
        "Travel",
        "Shopping",
        "Education",
        "Personal",
        "Medical",
        "Other"
    };

    // VIEW CATEGORIES
    public void ViewCategories()
    {
        Console.WriteLine("\n===== EXPENSE CATEGORIES =====");

        foreach (string category in categories)
        {
            Console.WriteLine("- " + category);
        }
    }

    // ADD CATEGORY
    public void AddCategory()
    {
        Console.Write("\nEnter New Category: ");

        string name = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Category cannot be empty!");
            return;
        }

        if (categories.Exists(c =>
            c.Equals(name, StringComparison.OrdinalIgnoreCase)))
        {
            Console.WriteLine("Category Already Exists!");
            return;
        }

        categories.Add(name);

        Console.WriteLine("Category Added Successfully!");
    }

    // SEARCH CATEGORY
    public void SearchCategory()
    {
        Console.Write("\nEnter Category to Search: ");

        string name = Console.ReadLine() ?? "";

        bool found = categories.Exists(c =>
            c.Equals(name, StringComparison.OrdinalIgnoreCase));

        if (found)
        {
            Console.WriteLine("Category Found: " + name);
        }
        else
        {
            Console.WriteLine("Category Not Found!");
        }
    }
}
