using System;

class ExpenseValidator
{
    public bool ValidateId(int id)
    {
        return id > 0;
    }

    public bool ValidateName(string name)
    {
        return !string.IsNullOrWhiteSpace(name);
    }

    public bool ValidateAmount(decimal amount)
    {
        return amount > 0;
    }

    public bool ValidateCategory(string category)
    {
        return !string.IsNullOrWhiteSpace(category);
    }

    public void DisplayMessage(bool result)
    {
        if (result)
        {
            Console.WriteLine("Input is Valid!");
        }
        else
        {
            Console.WriteLine("Invalid Input!");
        }
    }
}