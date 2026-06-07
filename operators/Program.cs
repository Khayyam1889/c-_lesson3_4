using System;

class Operators
{
    static void Main()
    {
        Console.Write("1. ededi daxil edin: ");
        double num1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Emeliyyati daxil edin: ");
        char op = Convert.ToChar(Console.ReadLine());

        Console.Write("2. ededi daxil edin: ");
        double num2 = Convert.ToDouble(Console.ReadLine());

        switch (op)
        {
            case '+':
                Add(num1, num2);
                break;
            case '-':
                Subt(num1, num2);
                break;
            case '*':
                Mult(num1, num2);
                break;
            case '/':
                Div(num1, num2);
                break;
            default:
                Console.WriteLine("Yalnis emeliyyat daxil edilib!");
                break;
        }
    }

    static void Add(double a, double b)
    {
        Console.WriteLine("Netice: " + (a + b));
    }

    static void Subt(double a, double b)
    {
        Console.WriteLine("Netice: " + (a - b));
    }

    static void Mult(double a, double b)
    {
        Console.WriteLine("Netice: " + (a * b));
    }

    static void Div(double a, double b)
    {
        if (b == 0)
        {
            Console.WriteLine("Xeta: Sifira bolmek olmaz!");
        }
        else
        {
            Console.WriteLine("Netice: " + (a / b));
        }
    }
}