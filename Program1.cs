
using System;

class Program
{
    static void Main(string[] args)
    {
        ExpenseManager manager = new ExpenseManager();
        ExpenseReport report = new ExpenseReport();
        CategoryManager categoryManager = new CategoryManager();

        int choice = 0;

        do
        {
            Console.WriteLine("\n==========================================");
            Console.WriteLine("          WELCOME TO SPENDWISE");
            Console.WriteLine("       PERSONAL EXPENSE MANAGEMENT");
            Console.WriteLine("==========================================");

            Console.WriteLine("\n               MAIN MENU");
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("  1. Add New Expense");
            Console.WriteLine("  2. View All Expenses");
            Console.WriteLine("  3. Update Expense");
            Console.WriteLine("  4. Delete Expense");
            Console.WriteLine("  5. Calculate Total Expense");
            Console.WriteLine("  6. Exit Application");

            Console.WriteLine("------------------------------------------");
            Console.WriteLine("              REPORT SECTION");
            Console.WriteLine("  7. View Expense Report");

            Console.WriteLine("------------------------------------------");
            Console.WriteLine("             CATEGORY SECTION");
            Console.WriteLine("  8. View Categories");
            Console.WriteLine("  9. Add New Category");
            Console.WriteLine("  10. Search Category");
            Console.WriteLine("==========================================");

            Console.Write("\nEnter Your Choice: ");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Invalid Input! Enter a number.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    manager.AddExpense();
                    break;

                case 2:
                    manager.ViewExpenses();
                    break;

                case 3:
                    manager.UpdateExpense();
                    break;

                case 4:
                    manager.DeleteExpense();
                    break;

                case 5:
                    manager.TotalExpense();
                    break;

                case 6:
                    Console.WriteLine("\nThank You For Using SpendWise!");
                    break;

                case 7:
                    report.ShowTotal(manager.GetExpenses());
                    report.ShowHighestExpense(manager.GetExpenses());
                    report.ShowLowestExpense(manager.GetExpenses());
                    report.ShowCategoryReport(manager.GetExpenses());
                    break;

                case 8:
                    categoryManager.ViewCategories();
                    break;

                case 9:
                    categoryManager.AddCategory();
                    break;

                case 10:
                    categoryManager.SearchCategory();
                    break;

                default:
                    Console.WriteLine("Invalid Choice! Select 1 to 10.");
                    break;
            }

        } while (choice != 6);
    }
}
