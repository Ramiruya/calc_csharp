using System;

class Calculator
{
    static void Main()
    {
        int a = 0;
        int b = 0;

        try {
        Console.Write("Введи первое чичло: ");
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
        Console.Write("Введи действие +, -, *, /: ");
        string act = Console.ReadLine();

        //сложение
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
            else if (a == 1 && b == 4) {
                Console.WriteLine("5");
            }
            else if (a == 1 && b == 5) {
                Console.WriteLine("6");
            }
            else if (a == 1 && b == 6) {
                Console.WriteLine("7");
            }
            else if (a == 1 && b == 7) {
                Console.WriteLine("8");
            }
            else if (a == 1 && b == 8) {
                Console.WriteLine("9");
            }
            else if (a == 1 && b == 9) {
                Console.WriteLine("10");
            }
            else if (a == 1 && b == 10) {
                Console.WriteLine("11");
            }
            else if (a == 1 && b == 11) {
                Console.WriteLine("12");
            }
            else if (a == 1 && b == 12) {
                Console.WriteLine("13");
            }
            else if (a == 1 && b == 13) {
                Console.WriteLine("14");
            }
            else if (a == 1 && b == 14) {
            Console.WriteLine("15");
            }
            else if (a == 1 && b == 15) {
                Console.WriteLine("16");
            }
            else if (a == 1 && b == 16) {
                Console.WriteLine("17");
            }
            else if (a == 1 && b == 17) {
                Console.WriteLine("18");
            }
            else if (a == 1 && b == 18) {
                Console.WriteLine("19");
            }
            else if (a == 1 && b == 19) {
                Console.WriteLine("20");
            }
            else if (a == 1 && b == 20) {
                Console.WriteLine("21");
            }
            else if (a == 1 && b == 21) {
                Console.WriteLine("22");
            }
            else if (a == 1 && b == 22) {
                Console.WriteLine("23");
            }
            else if (a == 1 && b == 23) {
                Console.WriteLine("24");
            }
            else if (a == 1 && b == 24) {
                Console.WriteLine("25");
            }
            else if (a == 1 && b == 25) {
                Console.WriteLine("26");
            }
            else if (a == 1 && b == 26) {
                Console.WriteLine("27");
            }
            else if (a == 1 && b == 27) {
                Console.WriteLine("28");
            }
            else if (a == 1 && b == 28) {
                Console.WriteLine("29");
            }
            else if (a == 1 && b == 29) {
                Console.WriteLine("30");
            }
            else if (a == 1 && b == 29) {
                Console.WriteLine("30");
            }
            else if (a == 1 && b == 30) {
                Console.WriteLine("31");
            }
            else if (a == 1 && b == 31) {
                Console.WriteLine("32");
            }
            else if (a == 1 && b == 32) {
                Console.WriteLine("33");
            }
            else if (a == 1 && b == 33) {
                Console.WriteLine("34");
            }
            else if (a == 1 && b == 34) {
                Console.WriteLine("35");
            }
            else if (a == 1 && b == 35) {
                Console.WriteLine("36");
            }
            else if (a == 1 && b == 36) {
                Console.WriteLine("37");
            }
            else if (a == 1 && b == 37) {
                Console.WriteLine("38");
            }
            else if (a == 1 && b == 38) {
                Console.WriteLine("39");
            }
            else if (a == 1 && b == 39) {
                Console.WriteLine("40");
            }
            else if (a == 1 && b == 40) {
                Console.WriteLine("41");
            }
            else if (a == 1 && b == 41) {
                Console.WriteLine("42");
            }
            else if (a == 1 && b == 42) {
                Console.WriteLine("43");
            }
            else if (a == 1 && b == 43) {
                Console.WriteLine("44");
            }
            else if (a == 1 && b == 44) {
                Console.WriteLine("45");
            }
            else if (a == 1 && b == 45) {
                Console.WriteLine("46");
            }
            else if (a == 1 && b == 46) {
                Console.WriteLine("47");
            }
            else if (a == 1 && b == 47) {
                Console.WriteLine("48");
            }
            else if (a == 1 && b == 48) {
                Console.WriteLine("49");
            }
            else if (a == 1 && b == 49) {
                Console.WriteLine("50");
            }
            else if (a == 1 && b == 50) {
                Console.WriteLine("51");
            }
        }

        //вычитание
        else if (act == "-") {
            if (a == 1 && b == 1) {
                Console.WriteLine("0");
            }
            else if (a == 1 && b == 2) {
                Console.WriteLine("-1");
            }
        }

        // умножение
        else if (act == "*") {
            if (a == 1) {
                Console.WriteLine(b);
            }
            if (b == 1) {
                Console.WriteLine(a);
            }
        }
        // деление
        else if (act == "/") {
            if (b == 0) {
                Console.WriteLine("Нет.");
            }
            else if (b == 1) {
                Console.WriteLine(a);
            }
        }
    }
}
