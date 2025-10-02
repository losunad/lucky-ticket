using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите номер билета: ");
        int ticket = int.Parse(Console.ReadLine());
        
        int sumFirstHalf = 0;
        int sumSecondHalf = 0;
        
        // Сумма первых трех цифр
        for (int i = 5; i >= 3; i--)
        {
            int digit = (ticket / (int)Math.Pow(10, i)) % 10;
            sumFirstHalf += digit;
        }
        
        // Сумма последних трех цифр
        for (int i = 2; i >= 0; i--)
        {
            int digit = (ticket / (int)Math.Pow(10, i)) % 10;
            sumSecondHalf += digit;
        }
        
        bool isLucky = sumFirstHalf == sumSecondHalf;
        Console.WriteLine(isLucky);
    }
}