using System;

class Calculator
{
    static void Main()
    {
        Console.Write("Введи первое чилсло: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Введи второе чилсо: ");
        int b = int.Parse(Console.ReadLine());

        Console.Write("Введи действие +, -, *, /");
        string act = Console.ReadLine();

        if (act == "+") {
            if (a == 1 && b == 1) {
                Console.WriteLine("2");
        }
            else if (a == 1 && b == 2) {
                Console.WriteLine("3");
            }
        }
    }
}
