using System;

class Calculator
{
    static void Main()
    {
        int a = 0;
        int b = 0;

        try {
        Console.Write("Введи первое чилсло: ");
        a = int.Parse(Console.ReadLine());
        }
        catch (FormatException) {
            Console.WriteLine("Это не число.");
        }

        try {
        Console.Write("Введи второе чилсо: ");
        b = int.Parse(Console.ReadLine());
        }
        catch (FormatException) {
            Console.WriteLine("Это не число.");
        }
        Console.Write("Введи действие +, -, *, /");
        string act = Console.ReadLine();

        if (act == "+") {
            if (a == 1 && b == 1) {
                Console.WriteLine("2");
        }
            else if (a == 1 && b == 2) {
                Console.WriteLine("3");
            }
            else if (a == 1 && b == 3) {
                Console.WriteLine("4");
            }
        }

        else if (act == "-") {
            if (a == 1 && b == 1) {
                Console.WriteLine("0");
            }
            else if (a == 1 && b == 2) {
                Console.WriteLine("-1");
            }
        }

        else if (act == "*") {
            if (a == 1) {
                Console.WriteLine(b);
            }
            if (b == 1) {
                Console.WriteLine(a);
            }
        }
    }
}
