
using System;

class Expense
{
    public int Id { get; set; }

    public string Name { get; set; }

    public decimal Amount { get; set; }

    public string Category { get; set; }

    // CONSTRUCTOR
    public Expense(int id, string name, decimal amount, string category)
    {
        Id = id;
        Name = name;
        Amount = amount;
        Category = category;
    }

    // DISPLAY EXPENSE DETAILS
    public override string ToString()
    {
        return "\nExpense ID: " + Id +
               "\nName: " + Name +
               "\nAmount: Rs." + Amount +
               "\nCategory: " + Category +
               "\n--------------------------";
    }
}
