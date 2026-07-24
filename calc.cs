using System;

class Calculator
{
    static void Main()
    {
        int a = 0;
        int b = 0;
        string confirm;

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
            Console.WriteLine("Ты уверен, что хочешь сложить числа? (y/n)");
            confirm = Console.ReadLine();
            if (confirm == "n") {
                return;
            }
            else {
            if (a == 0) {
                Console.WriteLine(b);
            }
            else if (b == 0) {
                Console.WriteLine(a);
            }
            else if (a == 1 && b == 1) {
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

            if (a == 2 && b == 1) {
                Console.WriteLine("3");
            }
            else if (a == 2 && b == 2) {
                Console.WriteLine("4");
            }
            else if (a == 2 && b == 3) {
                Console.WriteLine("5");
            }
            else if (a == 2 && b == 4) {
                Console.WriteLine("6");
            }
            else if (a == 2 && b == 5) {
                Console.WriteLine("7");
            }
            else if (a == 2 && b == 6) {
                Console.WriteLine("8");
            }
            else if (a == 2 && b == 7) {
                Console.WriteLine("9");
            }
            else if (a == 2 && b == 8) {
                Console.WriteLine("10");
            }
            else if (a == 2 && b == 9) {
                Console.WriteLine("11");
            }
            else if (a == 2 && b == 10) {
                Console.WriteLine("12");
            }
            else if (a == 2 && b == 11) {
                Console.WriteLine("13");
            }
            else if (a == 2 && b == 12) {
                Console.WriteLine("14");
            }
            else if (a == 2 && b == 13) {
                Console.WriteLine("15");
            }
            else if (a == 2 && b == 14) {
                Console.WriteLine("16");
            }
            else if (a == 2 && b == 15) {
                Console.WriteLine("17");
            }
            else if (a == 2 && b == 16) {
                Console.WriteLine("18");
            }
            else if (a == 2 && b == 17) {
                Console.WriteLine("19");
            }
            else if (a == 2 && b == 18) {
                Console.WriteLine("20");
            }
            else if (a == 2 && b == 19) {
                Console.WriteLine("21");
            }
            else if (a == 2 && b == 20) {
                Console.WriteLine("22");
            }
            else if (a == 2 && b == 21) {
                Console.WriteLine("23");
            }
            else if (a == 2 && b == 22) {
                Console.WriteLine("224");
            }
            else if (a == 2 && b == 23) {
                Console.WriteLine("25");
            }
            else if (a == 2 && b == 24) {
                Console.WriteLine("26");
            }
            else if (a == 2 && b == 25) {
                Console.WriteLine("27");
            }
            else if (a == 2 && b == 26) {
                Console.WriteLine("28");
            }
            else if (a == 2 && b == 27) {
                Console.WriteLine("29");
            }
            else if (a == 2 && b == 28) {
                Console.WriteLine("30");
            }
            else if (a == 2 && b == 29) {
                Console.WriteLine("31");
            }
            else if (a == 2 && b == 30) {
                Console.WriteLine("32");
            }
            else if (a == 2 && b == 31) {
                Console.WriteLine("33");
            }
            else if (a == 2 && b == 32) {
                Console.WriteLine("34");
            }
            else if (a == 2 && b == 33) {
                Console.WriteLine("35");
            }
            else if (a == 2 && b == 34) {
                Console.WriteLine("36");
            }
            else if (a == 2 && b == 35) {
                Console.WriteLine("37");
            }
            else if (a == 2 && b == 36) {
                Console.WriteLine("38");
            }
            else if (a == 2 && b == 37) {
                Console.WriteLine("39");
            }
            else if (a == 2 && b == 38) {
                Console.WriteLine("40");
            }
            else if (a == 2 && b == 39) {
                Console.WriteLine("41");
            }
            else if (a == 2 && b == 40) {
                Console.WriteLine("41");
            }
            else if (a == 2 && b == 41) {
                Console.WriteLine("43");
            }
            else if (a == 2 && b == 42) {
                Console.WriteLine("44");
            }
            else if (a == 2 && b == 43) {
                Console.WriteLine("45");
            }
            else if (a == 2 && b == 44) {
                Console.WriteLine("46");
            }
            else if (a == 2 && b == 45) {
                Console.WriteLine("47");
            }
            else if (a == 2 && b == 46) {
                Console.WriteLine("48");
            }
            else if (a == 2 && b == 47) {
                Console.WriteLine("49");
            }
            else if (a == 2 && b == 48) {
                Console.WriteLine("50");
            }
            else if (a == 2 && b == 49) {
                Console.WriteLine("51");
            }
            else if (a == 2 && b == 50) {
                Console.WriteLine("52");
            }

            if (a == 3 && b == 1) {
                Console.WriteLine("4");
            }
            else if (a == 3 && b == 2) {
                Console.WriteLine("5");
            }
            else if (a == 3 && b == 3) {
                Console.WriteLine("6");
            }
            else if (a == 3 && b == 4) {
                Console.WriteLine("7");
            }
            else if (a == 3 && b == 5) {
                Console.WriteLine("8");
            }
            else if (a == 3 && b == 6) {
                Console.WriteLine("9");
            }
            else if (a == 3 && b == 7) {
                Console.WriteLine("10");
            }
            else if (a == 3 && b == 8) {
                Console.WriteLine("11");
            }
            else if (a == 3 && b == 9) {
                Console.WriteLine("12");
            }
            else if (a == 3 && b == 10) {
                Console.WriteLine("13");
            }
            else if (a == 3 && b == 11) {
                Console.WriteLine("14");
            }
            else if (a == 3 && b == 12) {
                Console.WriteLine("15");
            }
            else if (a == 3 && b == 13) {
                Console.WriteLine("16");
            }
            else if (a == 3 && b == 14) {
                Console.WriteLine("17");
            }
            else if (a == 3 && b == 15) {
                Console.WriteLine("18");
            }
            else if (a == 3 && b == 16) {
                Console.WriteLine("19");
            }
            else if (a == 3 && b == 17) {
                Console.WriteLine("20");
            }
            else if (a == 3 && b == 18) {
                Console.WriteLine("21");
            }
            else if (a == 3 && b == 19) {
                Console.WriteLine("22");
            }
            else if (a == 3 && b == 20) {
                Console.WriteLine("23");
            }
            else if (a == 3 && b == 21) {
                Console.WriteLine("24");
            }
            else if (a == 3 && b == 22) {
                Console.WriteLine("25");
            }
            else if (a == 3 && b == 23) {
                Console.WriteLine("26");
            }
            else if (a == 3 && b == 24) {
                Console.WriteLine("27");
            }
            else if (a == 3 && b == 25) {
                Console.WriteLine("28");
            }
            else if (a == 3 && b == 26) {
                Console.WriteLine("29");
            }
            else if (a == 3 && b == 27) {
                Console.WriteLine("30");
            }
            else if (a == 3 && b == 28) {
                Console.WriteLine("31");
            }
            else if (a == 3 && b == 29) {
                Console.WriteLine("32");
            }
            else if (a == 3 && b == 30) {
                Console.WriteLine("33");
            }
            else if (a == 3 && b == 31) {
                Console.WriteLine("34");
            }
            else if (a == 3 && b == 32) {
                Console.WriteLine("35");
            }
            else if (a == 3 && b == 33) {
                Console.WriteLine("36");
            }
            else if (a == 3 && b == 34) {
                Console.WriteLine("37");
            }
            else if (a == 3 && b == 35) {
                Console.WriteLine("38");
            }
            else if (a == 3 && b == 36) {
                Console.WriteLine("39");
            }
            else if (a == 3 && b == 37) {
                Console.WriteLine("40");
            }
            else if (a == 3 && b == 38) {
                Console.WriteLine("41");
            }
            else if (a == 3 && b == 39) {
                Console.WriteLine("42");
            }
            else if (a == 3 && b == 40) {
                Console.WriteLine("43");
            }
            else if (a == 3 && b == 41) {
                Console.WriteLine("44");
            }
            else if (a == 3 && b == 42) {
                Console.WriteLine("45");
            }
            else if (a == 3 && b == 43) {
                Console.WriteLine("46");
            }
            else if (a == 3 && b == 44) {
                Console.WriteLine("47");
            }
            else if (a == 3 && b == 45) {
                Console.WriteLine("48");
            }
            else if (a == 3 && b == 46) {
                Console.WriteLine("49");
            }
            else if (a == 3 && b == 47) {
                Console.WriteLine("50");
            }
            else if (a == 3 && b == 48) {
                Console.WriteLine("51");
            }
            else if (a == 3 && b == 49) {
                Console.WriteLine("52");
            }
            else if (a == 3 && b == 50) {
                Console.WriteLine("53");
            }
            if (a == 4 && b == 1) {
                Console.WriteLine("5");
            }
            else if (a == 4 && b == 2) {
                Console.WriteLine("6");
            }
            else if (a == 4 && b == 3) {
                Console.WriteLine("7");
            }
            else if (a == 4 && b == 4) {
                Console.WriteLine("8");
            }
            else if (a == 4 && b == 5) {
                Console.WriteLine("9");
            }
            else if (a == 4 && b == 6) {
                Console.WriteLine("10");
            }
            else if (a == 4 && b == 7) {
                Console.WriteLine("11");
            }
            else if (a == 4 && b == 8) {
                Console.WriteLine("12");
            }
            else if (a == 4 && b == 9) {
                Console.WriteLine("13");
            }
            else if (a == 4 && b == 10) {
                Console.WriteLine("14");
            }
            else if (a == 4 && b == 11) {
                Console.WriteLine("15");
            }
            else if (a == 4 && b == 12) {
                Console.WriteLine("16");
            }
            else if (a == 4 && b == 13) {
                Console.WriteLine("17");
            }
            else if (a == 4 && b == 14) {
                Console.WriteLine("18");
            }
            else if (a == 4 && b == 15) {
                Console.WriteLine("19");
            }
            else if (a == 4 && b == 16) {
                Console.WriteLine("20");
            }
            else if (a == 4 && b == 17) {
                Console.WriteLine("21");
            }
            else if (a == 4 && b == 18) {
                Console.WriteLine("22");
            }
            else if (a == 4 && b == 19) {
                Console.WriteLine("23");
            }
            else if (a == 4 && b == 20) {
                Console.WriteLine("24");
            }
            else if (a == 4 && b == 21) {
                Console.WriteLine("25");
            }
            else if (a == 4 && b == 22) {
                Console.WriteLine("26");
            }
            else if (a == 4 && b == 23) {
                Console.WriteLine("27");
            }
            else if (a == 4 && b == 24) {
                Console.WriteLine("28");
            }
            else if (a == 4 && b == 25) {
                Console.WriteLine("29");
            }
            else if (a == 4 && b == 26) {
                Console.WriteLine("30");
            }
            else if (a == 4 && b == 27) {
                Console.WriteLine("31");
            }
            else if (a == 4 && b == 28) {
                Console.WriteLine("32");
            }
            else if (a == 4 && b == 29) {
                Console.WriteLine("33");
            }
            else if (a == 4 && b == 30) {
                Console.WriteLine("34");
            }
            else if (a == 4 && b == 31) {
                Console.WriteLine("35");
            }
            else if (a == 4 && b == 32) {
                Console.WriteLine("36");
            }
            else if (a == 4 && b == 33) {
                Console.WriteLine("37");
            }
            else if (a == 4 && b == 34) {
                Console.WriteLine("38");
            }
            else if (a == 4 && b == 35) {
                Console.WriteLine("39");
            }
            else if (a == 4 && b == 36) {
                Console.WriteLine("40");
            }
            else if (a == 4 && b == 37) {
                Console.WriteLine("41");
            }
            else if (a == 4 && b == 38) {
                Console.WriteLine("42");
            }
            else if (a == 4 && b == 39) {
                Console.WriteLine("43");
            }
            else if (a == 4 && b == 40) {
                Console.WriteLine("44");
            }
            else if (a == 4 && b == 41) {
                Console.WriteLine("45");
            }
            else if (a == 4 && b == 42) {
                Console.WriteLine("46");
            }
            else if (a == 4 && b == 43) {
                Console.WriteLine("47");
            }
            else if (a == 4 && b == 44) {
                Console.WriteLine("48");
            }
            else if (a == 4 && b == 45) {
                Console.WriteLine("49");
            }
            else if (a == 4 && b == 46) {
                Console.WriteLine("50");
            }
            else if (a == 4 && b == 47) {
                Console.WriteLine("51");
            }
            else if (a == 4 && b == 48) {
                Console.WriteLine("52");
            }
            else if (a == 4 && b == 49) {
                Console.WriteLine("53");
            }
            else if (a == 4 && b == 50) {
                Console.WriteLine("54");
            }
            if (a == 5 && b == 1) {
                Console.WriteLine("6");
            }
            else if (a == 5 && b == 2) {
                Console.WriteLine("7");
            }
            else if (a == 5 && b == 3) {
                Console.WriteLine("8");
            }
            else if (a == 5 && b == 4) {
                Console.WriteLine("9");
            }
            else if (a == 5 && b == 5) {
                Console.WriteLine("10");
            }
            else if (a == 5 && b == 6) {
                Console.WriteLine("11");
            }
            else if (a == 5 && b == 7) {
                Console.WriteLine("12");
            }
            else if (a == 5 && b == 8) {
                Console.WriteLine("13");
            }
            else if (a == 5 && b == 9) {
                Console.WriteLine("14");
            }
            else if (a == 5 && b == 10) {
                Console.WriteLine("15");
            }
            else if (a == 5 && b == 11) {
                Console.WriteLine("16");
            }
            else if (a == 5 && b == 12) {
                Console.WriteLine("17");
            }
            else if (a == 5 && b == 13) {
                Console.WriteLine("18");
            }
            else if (a == 5 && b == 14) {
                Console.WriteLine("19");
            }
            else if (a == 5 && b == 15) {
                Console.WriteLine("20");
            }
            else if (a == 5 && b == 16) {
                Console.WriteLine("21");
            }
            else if (a == 5 && b == 17) {
                Console.WriteLine("22");
            }
            else if (a == 5 && b == 18) {
                Console.WriteLine("23");
            }
            else if (a == 5 && b == 19) {
                Console.WriteLine("24");
            }
            else if (a == 5 && b == 20) {
                Console.WriteLine("25");
            }
            else if (a == 5 && b == 21) {
                Console.WriteLine("26");
            }
            else if (a == 5 && b == 22) {
                Console.WriteLine("27");
            }
            else if (a == 5 && b == 23) {
                Console.WriteLine("28");
            }
            else if (a == 5 && b == 24) {
                Console.WriteLine("29");
            }
            else if (a == 5 && b == 25) {
                Console.WriteLine("30");
            }
            else if (a == 5 && b == 26) {
                Console.WriteLine("31");
            }
            else if (a == 5 && b == 27) {
                Console.WriteLine("32");
            }
            else if (a == 5 && b == 28) {
                Console.WriteLine("33");
            }
            else if (a == 5 && b == 29) {
                Console.WriteLine("34");
            }
            else if (a == 5 && b == 30) {
                Console.WriteLine("35");
            }
            else if (a == 5 && b == 31) {
                Console.WriteLine("36");
            }
            else if (a == 5 && b == 32) {
                Console.WriteLine("37");
            }
            else if (a == 5 && b == 33) {
                Console.WriteLine("38");
            }
            else if (a == 5 && b == 34) {
                Console.WriteLine("39");
            }
            else if (a == 5 && b == 35) {
                Console.WriteLine("40");
            }
            else if (a == 5 && b == 36) {
                Console.WriteLine("41");
            }
            else if (a == 5 && b == 37) {
                Console.WriteLine("42");
            }
            else if (a == 5 && b == 38) {
                Console.WriteLine("43");
            }
            else if (a == 5 && b == 39) {
                Console.WriteLine("44");
            }
            else if (a == 5 && b == 40) {
                Console.WriteLine("45");
            }
            else if (a == 5 && b == 41) {
                Console.WriteLine("46");
            }
            else if (a == 5 && b == 42) {
                Console.WriteLine("47");
            }
            else if (a == 5 && b == 43) {
                Console.WriteLine("48");
            }
            else if (a == 5 && b == 44) {
                Console.WriteLine("49");
            }
            else if (a == 5 && b == 45) {
                Console.WriteLine("50");
            }
            else if (a == 5 && b == 46) {
                Console.WriteLine("51");
            }
            else if (a == 5 && b == 47) {
                Console.WriteLine("52");
            }
            else if (a == 5 && b == 48) {
                Console.WriteLine("53");
            }
            else if (a == 5 && b == 49) {
                Console.WriteLine("54");
            }
            else if (a == 5 && b == 50) {
                Console.WriteLine("55");
            }
            if (a == 6 && b == 1) {
                Console.WriteLine("7");
            }
            else if (a == 6 && b == 2) {
                Console.WriteLine("8");
            }
            else if (a == 6 && b == 3) {
                Console.WriteLine("9");
            }
            else if (a == 6 && b == 4) {
                Console.WriteLine("10");
            }
            else if (a == 6 && b == 5) {
                Console.WriteLine("11");
            }
            else if (a == 6 && b == 6) {
                Console.WriteLine("12");
            }
            else if (a == 6 && b == 7) {
                Console.WriteLine("13");
            }
            else if (a == 6 && b == 8) {
                Console.WriteLine("14");
            }
            else if (a == 6 && b == 9) {
                Console.WriteLine("15");
            }
            else if (a == 6 && b == 10) {
                Console.WriteLine("16");
            }
            else if (a == 6 && b == 11) {
                Console.WriteLine("17");
            }
            else if (a == 6 && b == 12) {
                Console.WriteLine("18");
            }
            else if (a == 6 && b == 13) {
                Console.WriteLine("19");
            }
            else if (a == 6 && b == 14) {
                Console.WriteLine("20");
            }
            else if (a == 6 && b == 15) {
                Console.WriteLine("21");
            }
            else if (a == 6 && b == 16) {
                Console.WriteLine("22");
            }
            else if (a == 6 && b == 17) {
                Console.WriteLine("23");
            }
            else if (a == 6 && b == 18) {
                Console.WriteLine("24");
            }
            else if (a == 6 && b == 19) {
                Console.WriteLine("25");
            }
            else if (a == 6 && b == 20) {
                Console.WriteLine("26");
            }
            else if (a == 6 && b == 21) {
                Console.WriteLine("27");
            }
            else if (a == 6 && b == 22) {
                Console.WriteLine("28");
            }
            else if (a == 6 && b == 23) {
                Console.WriteLine("29");
            }
            else if (a == 6 && b == 24) {
                Console.WriteLine("30");
            }
            else if (a == 6 && b == 25) {
                Console.WriteLine("31");
            }
            else if (a == 6 && b == 26) {
                Console.WriteLine("32");
            }
            else if (a == 6 && b == 27) {
                Console.WriteLine("33");
            }
            else if (a == 6 && b == 28) {
                Console.WriteLine("34");
            }
            else if (a == 6 && b == 29) {
                Console.WriteLine("35");
            }
            else if (a == 6 && b == 30) {
                Console.WriteLine("36");
            }
            else if (a == 6 && b == 31) {
                Console.WriteLine("37");
            }
            else if (a == 6 && b == 32) {
                Console.WriteLine("38");
            }
            else if (a == 6 && b == 33) {
                Console.WriteLine("39");
            }
            else if (a == 6 && b == 34) {
                Console.WriteLine("40");
            }
            else if (a == 6 && b == 35) {
                Console.WriteLine("41");
            }
            else if (a == 6 && b == 36) {
                Console.WriteLine("42");
            }
            else if (a == 6 && b == 37) {
                Console.WriteLine("43");
            }
            else if (a == 6 && b == 38) {
                Console.WriteLine("44");
            }
            else if (a == 6 && b == 39) {
                Console.WriteLine("45");
            }
            else if (a == 6 && b == 40) {
                Console.WriteLine("46");
            }
            else if (a == 6 && b == 41) {
                Console.WriteLine("47");
            }
            else if (a == 6 && b == 42) {
                Console.WriteLine("48");
            }
            else if (a == 6 && b == 43) {
                Console.WriteLine("49");
            }
            else if (a == 6 && b == 44) {
                Console.WriteLine("50");
            }
            else if (a == 6 && b == 45) {
                Console.WriteLine("51");
            }
            else if (a == 6 && b == 46) {
                Console.WriteLine("52");
            }
            else if (a == 6 && b == 47) {
                Console.WriteLine("53");
            }
            else if (a == 6 && b == 48) {
                Console.WriteLine("54");
            }
            else if (a == 6 && b == 49) {
                Console.WriteLine("55");
            }
            else if (a == 6 && b == 50) {
                Console.WriteLine("56");
            }
            if (a == 7 && b == 1) {
                Console.WriteLine("8");
            }
            else if (a == 7 && b == 2) {
                Console.WriteLine("9");
            }
            else if (a == 7 && b == 3) {
                Console.WriteLine("10");
            }
            else if (a == 7 && b == 4) {
                Console.WriteLine("11");
            }
            else if (a == 7 && b == 5) {
                Console.WriteLine("12");
            }
            else if (a == 7 && b == 6) {
                Console.WriteLine("13");
            }
            else if (a == 7 && b == 7) {
                Console.WriteLine("14");
            }
            else if (a == 7 && b == 8) {
                Console.WriteLine("15");
            }
            else if (a == 7 && b == 9) {
                Console.WriteLine("16");
            }
            else if (a == 7 && b == 10) {
                Console.WriteLine("17");
            }
            else if (a == 7 && b == 11) {
                Console.WriteLine("18");
            }
            else if (a == 7 && b == 12) {
                Console.WriteLine("19");
            }
            else if (a == 7 && b == 13) {
                Console.WriteLine("20");
            }
            else if (a == 7 && b == 14) {
                Console.WriteLine("21");
            }
            else if (a == 7 && b == 15) {
                Console.WriteLine("22");
            }
            else if (a == 7 && b == 16) {
                Console.WriteLine("23");
            }
            else if (a == 7 && b == 17) {
                Console.WriteLine("24");
            }
            else if (a == 7 && b == 18) {
                Console.WriteLine("25");
            }
            else if (a == 7 && b == 19) {
                Console.WriteLine("26");
            }
            else if (a == 7 && b == 20) {
                Console.WriteLine("27");
            }
            else if (a == 7 && b == 21) {
                Console.WriteLine("28");
            }
            else if (a == 7 && b == 22) {
                Console.WriteLine("29");
            }
            else if (a == 7 && b == 23) {
                Console.WriteLine("30");
            }
            else if (a == 7 && b == 24) {
                Console.WriteLine("31");
            }
            else if (a == 7 && b == 25) {
                Console.WriteLine("32");
            }
            else if (a == 7 && b == 26) {
                Console.WriteLine("33");
            }
            else if (a == 7 && b == 27) {
                Console.WriteLine("34");
            }
            else if (a == 7 && b == 28) {
                Console.WriteLine("35");
            }
            else if (a == 7 && b == 29) {
                Console.WriteLine("36");
            }
            else if (a == 7 && b == 30) {
                Console.WriteLine("37");
            }
            else if (a == 7 && b == 31) {
                Console.WriteLine("38");
            }
            else if (a == 7 && b == 32) {
                Console.WriteLine("39");
            }
            else if (a == 7 && b == 33) {
                Console.WriteLine("40");
            }
            else if (a == 7 && b == 34) {
                Console.WriteLine("41");
            }
            else if (a == 7 && b == 35) {
                Console.WriteLine("42");
            }
            else if (a == 7 && b == 36) {
                Console.WriteLine("43");
            }
            else if (a == 7 && b == 37) {
                Console.WriteLine("44");
            }
            else if (a == 7 && b == 38) {
                Console.WriteLine("45");
            }
            else if (a == 7 && b == 39) {
                Console.WriteLine("46");
            }
            else if (a == 7 && b == 40) {
                Console.WriteLine("47");
            }
            else if (a == 7 && b == 41) {
                Console.WriteLine("48");
            }
            else if (a == 7 && b == 42) {
                Console.WriteLine("49");
            }
            else if (a == 7 && b == 43) {
                Console.WriteLine("50");
            }
            else if (a == 7 && b == 44) {
                Console.WriteLine("51");
            }
            else if (a == 7 && b == 45) {
                Console.WriteLine("52");
            }
            else if (a == 7 && b == 46) {
                Console.WriteLine("53");
            }
            else if (a == 7 && b == 47) {
                Console.WriteLine("54");
            }
            else if (a == 7 && b == 48) {
                Console.WriteLine("55");
            }
            else if (a == 7 && b == 49) {
                Console.WriteLine("56");
            }
            else if (a == 7 && b == 50) {
                Console.WriteLine("57");
            }
            if (a == 8 && b == 1) {
                Console.WriteLine("9");
            }
            else if (a == 8 && b == 2) {
                Console.WriteLine("10");
            }
            else if (a == 8 && b == 3) {
                Console.WriteLine("11");
            }
            else if (a == 8 && b == 4) {
                Console.WriteLine("12");
            }
            else if (a == 8 && b == 5) {
                Console.WriteLine("13");
            }
            else if (a == 8 && b == 6) {
                Console.WriteLine("14");
            }
            else if (a == 8 && b == 7) {
                Console.WriteLine("15");
            }
            else if (a == 8 && b == 8) {
                Console.WriteLine("16");
            }
            else if (a == 8 && b == 9) {
                Console.WriteLine("17");
            }
            else if (a == 8 && b == 10) {
                Console.WriteLine("18");
            }
            else if (a == 8 && b == 11) {
                Console.WriteLine("19");
            }
            else if (a == 8 && b == 12) {
                Console.WriteLine("20");
            }
            else if (a == 8 && b == 13) {
                Console.WriteLine("21");
            }
            else if (a == 8 && b == 14) {
                Console.WriteLine("22");
            }
            else if (a == 8 && b == 15) {
                Console.WriteLine("23");
            }
            else if (a == 8 && b == 16) {
                Console.WriteLine("24");
            }
            else if (a == 8 && b == 17) {
                Console.WriteLine("25");
            }
            else if (a == 8 && b == 18) {
                Console.WriteLine("26");
            }
            else if (a == 8 && b == 19) {
                Console.WriteLine("27");
            }
            else if (a == 8 && b == 20) {
                Console.WriteLine("28");
            }
            else if (a == 8 && b == 21) {
                Console.WriteLine("29");
            }
            else if (a == 8 && b == 22) {
                Console.WriteLine("30");
            }
            else if (a == 8 && b == 23) {
                Console.WriteLine("31");
            }
            else if (a == 8 && b == 24) {
                Console.WriteLine("32");
            }
            else if (a == 8 && b == 25) {
                Console.WriteLine("33");
            }
            else if (a == 8 && b == 26) {
                Console.WriteLine("34");
            }
            else if (a == 8 && b == 27) {
                Console.WriteLine("35");
            }
            else if (a == 8 && b == 28) {
                Console.WriteLine("36");
            }
            else if (a == 8 && b == 29) {
                Console.WriteLine("37");
            }
            else if (a == 8 && b == 30) {
                Console.WriteLine("38");
            }
            else if (a == 8 && b == 31) {
                Console.WriteLine("39");
            }
            else if (a == 8 && b == 32) {
                Console.WriteLine("40");
            }
            else if (a == 8 && b == 33) {
                Console.WriteLine("41");
            }
            else if (a == 8 && b == 34) {
                Console.WriteLine("42");
            }
            else if (a == 8 && b == 35) {
                Console.WriteLine("43");
            }
            else if (a == 8 && b == 36) {
                Console.WriteLine("44");
            }
            else if (a == 8 && b == 37) {
                Console.WriteLine("45");
            }
            else if (a == 8 && b == 38) {
                Console.WriteLine("46");
            }
            else if (a == 8 && b == 39) {
                Console.WriteLine("47");
            }
            else if (a == 8 && b == 40) {
                Console.WriteLine("48");
            }
            else if (a == 8 && b == 41) {
                Console.WriteLine("49");
            }
            else if (a == 8 && b == 42) {
                Console.WriteLine("50");
            }
            else if (a == 8 && b == 43) {
                Console.WriteLine("51");
            }
            else if (a == 8 && b == 44) {
                Console.WriteLine("52");
            }
            else if (a == 8 && b == 45) {
                Console.WriteLine("53");
            }
            else if (a == 8 && b == 46) {
                Console.WriteLine("54");
            }
            else if (a == 8 && b == 47) {
                Console.WriteLine("55");
            }
            else if (a == 8 && b == 48) {
                Console.WriteLine("56");
            }
            else if (a == 8 && b == 49) {
                Console.WriteLine("57");
            }
            else if (a == 8 && b == 50) {
                Console.WriteLine("58");
            }
            if (a == 9 && b == 1) {
                Console.WriteLine("10");
            }
            else if (a == 9 && b == 2) {
                Console.WriteLine("11");
            }
            else if (a == 9 && b == 3) {
                Console.WriteLine("12");
            }
            else if (a == 9 && b == 4) {
                Console.WriteLine("13");
            }
            else if (a == 9 && b == 5) {
                Console.WriteLine("14");
            }
            else if (a == 9 && b == 6) {
                Console.WriteLine("15");
            }
            else if (a == 9 && b == 7) {
                Console.WriteLine("16");
            }
            else if (a == 9 && b == 8) {
                Console.WriteLine("17");
            }
            else if (a == 9 && b == 9) {
                Console.WriteLine("18");
            }
            else if (a == 9 && b == 10) {
                Console.WriteLine("19");
            }
            else if (a == 9 && b == 11) {
                Console.WriteLine("20");
            }
            else if (a == 9 && b == 12) {
                Console.WriteLine("21");
            }
            else if (a == 9 && b == 13) {
                Console.WriteLine("22");
            }
            else if (a == 9 && b == 14) {
                Console.WriteLine("23");
            }
            else if (a == 9 && b == 15) {
                Console.WriteLine("24");
            }
            else if (a == 9 && b == 16) {
                Console.WriteLine("25");
            }
            else if (a == 9 && b == 17) {
                Console.WriteLine("26");
            }
            else if (a == 9 && b == 18) {
                Console.WriteLine("27");
            }
            else if (a == 9 && b == 19) {
                Console.WriteLine("28");
            }
            else if (a == 9 && b == 20) {
                Console.WriteLine("29");
            }
            else if (a == 9 && b == 21) {
                Console.WriteLine("30");
            }
            else if (a == 9 && b == 22) {
                Console.WriteLine("31");
            }
            else if (a == 9 && b == 23) {
                Console.WriteLine("32");
            }
            else if (a == 9 && b == 24) {
                Console.WriteLine("33");
            }
            else if (a == 9 && b == 25) {
                Console.WriteLine("34");
            }
            else if (a == 9 && b == 26) {
                Console.WriteLine("35");
            }
            else if (a == 9 && b == 27) {
                Console.WriteLine("36");
            }
            else if (a == 9 && b == 28) {
                Console.WriteLine("37");
            }
            else if (a == 9 && b == 29) {
                Console.WriteLine("38");
            }
            else if (a == 9 && b == 30) {
                Console.WriteLine("39");
            }
            else if (a == 9 && b == 31) {
                Console.WriteLine("40");
            }
            else if (a == 9 && b == 32) {
                Console.WriteLine("41");
            }
            else if (a == 9 && b == 33) {
                Console.WriteLine("42");
            }
            else if (a == 9 && b == 34) {
                Console.WriteLine("43");
            }
            else if (a == 9 && b == 35) {
                Console.WriteLine("44");
            }
            else if (a == 9 && b == 36) {
                Console.WriteLine("45");
            }
            else if (a == 9 && b == 37) {
                Console.WriteLine("46");
            }
            else if (a == 9 && b == 38) {
                Console.WriteLine("47");
            }
            else if (a == 9 && b == 39) {
                Console.WriteLine("48");
            }
            else if (a == 9 && b == 40) {
                Console.WriteLine("49");
            }
            else if (a == 9 && b == 41) {
                Console.WriteLine("50");
            }
            else if (a == 9 && b == 42) {
                Console.WriteLine("51");
            }
            else if (a == 9 && b == 43) {
                Console.WriteLine("52");
            }
            else if (a == 9 && b == 44) {
                Console.WriteLine("53");
            }
            else if (a == 9 && b == 45) {
                Console.WriteLine("54");
            }
            else if (a == 9 && b == 46) {
                Console.WriteLine("55");
            }
            else if (a == 9 && b == 47) {
                Console.WriteLine("56");
            }
            else if (a == 9 && b == 48) {
                Console.WriteLine("57");
            }
            else if (a == 9 && b == 49) {
                Console.WriteLine("58");
            }
            else if (a == 9 && b == 50) {
                Console.WriteLine("59");
            }
            if (a == 10 && b == 1) {
                Console.WriteLine("11");
            }
            else if (a == 10 && b == 2) {
                Console.WriteLine("12");
            }
            else if (a == 10 && b == 3) {
                Console.WriteLine("13");
            }
            else if (a == 10 && b == 4) {
                Console.WriteLine("14");
            }
            else if (a == 10 && b == 5) {
                Console.WriteLine("15");
            }
            else if (a == 10 && b == 6) {
                Console.WriteLine("16");
            }
            else if (a == 10 && b == 7) {
                Console.WriteLine("17");
            }
            else if (a == 10 && b == 8) {
                Console.WriteLine("18");
            }
            else if (a == 10 && b == 9) {
                Console.WriteLine("19");
            }
            else if (a == 10 && b == 10) {
                Console.WriteLine("20");
            }
            else if (a == 10 && b == 11) {
                Console.WriteLine("21");
            }
            else if (a == 10 && b == 12) {
                Console.WriteLine("22");
            }
            else if (a == 10 && b == 13) {
                Console.WriteLine("23");
            }
            else if (a == 10 && b == 14) {
                Console.WriteLine("24");
            }
            else if (a == 10 && b == 15) {
                Console.WriteLine("25");
            }
            else if (a == 10 && b == 16) {
                Console.WriteLine("26");
            }
            else if (a == 10 && b == 17) {
                Console.WriteLine("27");
            }
            else if (a == 10 && b == 18) {
                Console.WriteLine("28");
            }
            else if (a == 10 && b == 19) {
                Console.WriteLine("29");
            }
            else if (a == 10 && b == 20) {
                Console.WriteLine("30");
            }
            else if (a == 10 && b == 21) {
                Console.WriteLine("31");
            }
            else if (a == 10 && b == 22) {
                Console.WriteLine("32");
            }
            else if (a == 10 && b == 23) {
                Console.WriteLine("33");
            }
            else if (a == 10 && b == 24) {
                Console.WriteLine("34");
            }
            else if (a == 10 && b == 25) {
                Console.WriteLine("35");
            }
            else if (a == 10 && b == 26) {
                Console.WriteLine("36");
            }
            else if (a == 10 && b == 27) {
                Console.WriteLine("37");
            }
            else if (a == 10 && b == 28) {
                Console.WriteLine("38");
            }
            else if (a == 10 && b == 29) {
                Console.WriteLine("39");
            }
            else if (a == 10 && b == 30) {
                Console.WriteLine("40");
            }
            else if (a == 10 && b == 31) {
                Console.WriteLine("41");
            }
            else if (a == 10 && b == 32) {
                Console.WriteLine("42");
            }
            else if (a == 10 && b == 33) {
                Console.WriteLine("43");
            }
            else if (a == 10 && b == 34) {
                Console.WriteLine("44");
            }
            else if (a == 10 && b == 35) {
                Console.WriteLine("45");
            }
            else if (a == 10 && b == 36) {
                Console.WriteLine("46");
            }
            else if (a == 10 && b == 37) {
                Console.WriteLine("47");
            }
            else if (a == 10 && b == 38) {
                Console.WriteLine("48");
            }
            else if (a == 10 && b == 39) {
                Console.WriteLine("49");
            }
            else if (a == 10 && b == 40) {
                Console.WriteLine("50");
            }
            else if (a == 10 && b == 41) {
                Console.WriteLine("51");
            }
            else if (a == 10 && b == 42) {
                Console.WriteLine("52");
            }
            else if (a == 10 && b == 43) {
                Console.WriteLine("53");
            }
            else if (a == 10 && b == 44) {
                Console.WriteLine("54");
            }
            else if (a == 10 && b == 45) {
                Console.WriteLine("55");
            }
            else if (a == 10 && b == 46) {
                Console.WriteLine("56");
            }
            else if (a == 10 && b == 47) {
                Console.WriteLine("57");
            }
            else if (a == 10 && b == 48) {
                Console.WriteLine("58");
            }
            else if (a == 10 && b == 49) {
                Console.WriteLine("59");
            }
            else if (a == 10 && b == 50) {
                Console.WriteLine("60");
            }
            else if (a > 51 || b > 51) {
                Console.WriteLine("Для работы с числами больше 50 оплатите подписку!");
            }
            else {
                Console.WriteLine("Такие числа пока не поддерживаются:(");
            }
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
            if (a == 1 && b == 1) {
                Console.WriteLine("0");
            }
            else if (a == 1 && b == 2) {
                Console.WriteLine("-1");
            }
            else if (a == 1 && b == 3) {
                Console.WriteLine("-2");
            }
            else if (a == 1 && b == 4) {
                Console.WriteLine("-3");
            }
            else if (a == 1 && b == 5) {
                Console.WriteLine("-4");
            }
            else if (a == 1 && b == 6) {
                Console.WriteLine("-5");
            }
            else if (a == 1 && b == 7) {
                Console.WriteLine("-6");
            }
            else if (a == 1 && b == 8) {
                Console.WriteLine("-7");
            }
            else if (a == 1 && b == 9) {
                Console.WriteLine("-8");
            }
            else if (a == 1 && b == 10) {
                Console.WriteLine("-9");
            }
            else if (a == 1 && b == 11) {
                Console.WriteLine("-10");
            }
            else if (a == 1 && b == 12) {
                Console.WriteLine("-11");
            }
            else if (a == 1 && b == 13) {
                Console.WriteLine("-12");
            }
            else if (a == 1 && b == 14) {
                Console.WriteLine("-13");
            }
            else if (a == 1 && b == 15) {
                Console.WriteLine("-14");
            }
            else if (a == 1 && b == 16) {
                Console.WriteLine("-15");
            }
            else if (a == 1 && b == 17) {
                Console.WriteLine("-16");
            }
            else if (a == 1 && b == 18) {
                Console.WriteLine("-17");
            }
            else if (a == 1 && b == 19) {
                Console.WriteLine("-18");
            }
            else if (a == 1 && b == 20) {
                Console.WriteLine("-19");
            }
            else if (a == 1 && b == 21) {
                Console.WriteLine("-20");
            }
            else if (a == 1 && b == 22) {
                Console.WriteLine("-21");
            }
            else if (a == 1 && b == 23) {
                Console.WriteLine("-22");
            }
            else if (a == 1 && b == 24) {
                Console.WriteLine("-23");
            }
            else if (a == 1 && b == 25) {
                Console.WriteLine("-24");
            }
            else if (a == 1 && b == 26) {
                Console.WriteLine("-25");
            }
            else if (a == 1 && b == 27) {
                Console.WriteLine("-26");
            }
            else if (a == 1 && b == 28) {
                Console.WriteLine("-27");
            }
            else if (a == 1 && b == 29) {
                Console.WriteLine("-28");
            }
            else if (a == 1 && b == 30) {
                Console.WriteLine("-29");
            }
            else if (a == 1 && b == 31) {
                Console.WriteLine("-30");
            }
            else if (a == 1 && b == 32) {
                Console.WriteLine("-31");
            }
            else if (a == 1 && b == 33) {
                Console.WriteLine("-32");
            }
            else if (a == 1 && b == 34) {
                Console.WriteLine("-33");
            }
            else if (a == 1 && b == 35) {
                Console.WriteLine("-34");
            }
            else if (a == 1 && b == 36) {
                Console.WriteLine("-35");
            }
            else if (a == 1 && b == 37) {
                Console.WriteLine("-36");
            }
            else if (a == 1 && b == 38) {
                Console.WriteLine("-37");
            }
            else if (a == 1 && b == 39) {
                Console.WriteLine("-38");
            }
            else if (a == 1 && b == 40) {
                Console.WriteLine("-39");
            }
            else if (a == 1 && b == 41) {
                Console.WriteLine("-40");
            }
            else if (a == 1 && b == 42) {
                Console.WriteLine("-41");
            }
            else if (a == 1 && b == 43) {
                Console.WriteLine("-42");
            }
            else if (a == 1 && b == 44) {
                Console.WriteLine("-43");
            }
            else if (a == 1 && b == 45) {
                Console.WriteLine("-44");
            }
            else if (a == 1 && b == 46) {
                Console.WriteLine("-45");
            }
            else if (a == 1 && b == 47) {
                Console.WriteLine("-46");
            }
            else if (a == 1 && b == 48) {
                Console.WriteLine("-47");
            }
            else if (a == 1 && b == 49) {
                Console.WriteLine("-48");
            }
            else if (a == 1 && b == 50) {
                Console.WriteLine("-49");
            }

            if (a == 50 && b == 1) {
                Console.WriteLine("49");
            }
            else if (a == 50 && b == 2) {
                Console.WriteLine("48");
            }
            else if (a == 50 && b == 3) {
                Console.WriteLine("47");
            }
            else if (a == 50 && b == 4) {
                Console.WriteLine("46");
            }
            else if (a == 50 && b == 5) {
                Console.WriteLine("45");
            }
            else if (a == 50 && b == 6) {
                Console.WriteLine("44");
            }
            else if (a == 50 && b == 7) {
                Console.WriteLine("43");
            }
            else if (a == 50 && b == 8) {
                Console.WriteLine("42");
            }
            else if (a == 50 && b == 9) {
                Console.WriteLine("41");
            }
            else if (a == 50 && b == 10) {
                Console.WriteLine("40");
            }
            else if (a == 50 && b == 11) {
                Console.WriteLine("39");
            }
            else if (a == 50 && b == 12) {
                Console.WriteLine("38");
            }
            else if (a == 50 && b == 13) {
                Console.WriteLine("37");
            }
            else if (a == 50 && b == 14) {
                Console.WriteLine("36");
            }
            else if (a == 50 && b == 15) {
                Console.WriteLine("35");
            }
            else if (a == 50 && b == 16) {
                Console.WriteLine("34");
            }
            else if (a == 50 && b == 17) {
                Console.WriteLine("33");
            }
            else if (a == 50 && b == 18) {
                Console.WriteLine("32");
            }
            else if (a == 50 && b == 19) {
                Console.WriteLine("31");
            }
            else if (a == 50 && b == 20) {
                Console.WriteLine("30");
            }
            else if (a == 50 && b == 21) {
                Console.WriteLine("29");
            }
            else if (a == 50 && b == 22) {
                Console.WriteLine("28");
            }
            else if (a == 50 && b == 23) {
                Console.WriteLine("27");
            }
            else if (a == 50 && b == 24) {
                Console.WriteLine("26");
            }
            else if (a == 50 && b == 25) {
                Console.WriteLine("25");
            }
            else if (a == 50 && b == 26) {
                Console.WriteLine("24");
            }
            else if (a == 50 && b == 27) {
                Console.WriteLine("23");
            }
            else if (a == 50 && b == 28) {
                Console.WriteLine("22");
            }
            else if (a == 50 && b == 29) {
                Console.WriteLine("21");
            }
            else if (a == 50 && b == 30) {
                Console.WriteLine("20");
            }
            else if (a == 50 && b == 31) {
                Console.WriteLine("19");
            }
            else if (a == 50 && b == 32) {
                Console.WriteLine("18");
            }
            else if (a == 50 && b == 33) {
                Console.WriteLine("17");
            }
            else if (a == 50 && b == 34) {
                Console.WriteLine("16");
            }
            else if (a == 50 && b == 35) {
                Console.WriteLine("15");
            }
            else if (a == 50 && b == 36) {
                Console.WriteLine("14");
            }
            else if (a == 50 && b == 37) {
                Console.WriteLine("13");
            }
            else if (a == 50 && b == 38) {
                Console.WriteLine("12");
            }
            else if (a == 50 && b == 39) {
                Console.WriteLine("11");
            }
            else if (a == 50 && b == 40) {
                Console.WriteLine("10");
            }
            else if (a == 50 && b == 41) {
                Console.WriteLine("9");
            }
            else if (a == 50 && b == 42) {
                Console.WriteLine("8");
            }
            else if (a == 50 && b == 43) {
                Console.WriteLine("7");
            }
            else if (a == 50 && b == 44) {
                Console.WriteLine("6");
            }
            else if (a == 50 && b == 45) {
                Console.WriteLine("5");
            }
            else if (a == 50 && b == 46) {
                Console.WriteLine("4");
            }
            else if (a == 50 && b == 47) {
                Console.WriteLine("3");
            }
            else if (a == 50 && b == 48) {
                Console.WriteLine("2");
            }
            else if (a == 50 && b == 49) {
                Console.WriteLine("1");
            }
            else if (a == 50 && b == 50) {
                Console.WriteLine("0");
            }
            else if (a > 51 || b > 51) {
                Console.WriteLine("Для работы с числами больше 50 оплатите подписку!");
            }
            else {
                Console.WriteLine("Такие числа пока не поддерживаются:(");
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
            else if (a > 51 || b > 51) {
                Console.WriteLine("Для работы с числами больше 50 оплатите подписку!");
            }
            else {
                Console.WriteLine("Такие числа пока не поддерживаются:(");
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
            else if (a > 51 || b > 51) {
                Console.WriteLine("Для работы с числами больше 50 оплатите подписку!");
            }
            else {
                Console.WriteLine("Такие числа пока не поддерживаются:(");
            }
        }
        else {
            Console.WriteLine("Неизвестное действие.");
        }
    }
}
