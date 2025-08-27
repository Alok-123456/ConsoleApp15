
using System;

class Program
{
    static void Main()
    {
        int[] transactions = { 200, -150, 340, 500, -100 };
        int totalSum = CalculateTotalSum(transactions);
        Console.WriteLine("Total sum of transactions: " + totalSum);
    }

    static int CalculateTotalSum(int[] transactions)
    {
        int totalSum = 0;
        foreach (int transaction in transactions)
        {
            totalSum += transaction;
        }
        return totalSum;
    }
}
