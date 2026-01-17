
using System;
class Program
{
    static void Main()
    {
        /*Console.Write("Введите a: ");
        int a = int.Parse(Console.ReadLine());
        Console.Write("Введите b: ");
        int b = int.Parse(Console.ReadLine());*/

        int v = 425;
        int h = 131;
        
            while (v > 0 && h > 0)
            {
                if (v >= h)
            {
                int c = v / h;
                Console.WriteLine($"Kvadrat {h}*{h}: {c} shtuk");
                v %= h;
            }
            else
            {
                int c = h / v;
                Console.WriteLine($"Kvadrat {v}*{v}: {c} shtuk");
                h %= v;
            }
        }
           
    }
}