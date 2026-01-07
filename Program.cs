using System;
using System.Threading;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Clear();

            DateTime now = DateTime.Now;

            string hour = now.Hour.ToString("D2");
            string minute = now.Minute.ToString("D2");
            string second = now.Second.ToString("D2");

            Console.WriteLine("BINARY CLOCK");
            Console.WriteLine("============");
            PrintBinary("Ora", hour);
            PrintBinary("Minute", minute);
            PrintBinary("Secunde", second);

            Thread.Sleep(1000);
        }
    }

    static void PrintBinary(string label, string value)
    {
        Console.Write(label + ": ");

        foreach (char c in value)
        {
            int digit = c - '0';
            string binary = Convert.ToString(digit, 2).PadLeft(4, '0');
            Console.Write(binary + " ");
        }

        Console.WriteLine();
    }
}