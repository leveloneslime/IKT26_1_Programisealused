using System.Runtime.InteropServices.Java;

namespace RectangleFor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("sisesta ristküliku külje ja mõõdud");
            Console.WriteLine("kõrgus");
            double height = double.Parse(Console.ReadLine());
            Console.WriteLine("laius");
            double width = double.Parse(Console.ReadLine());

            for (int row = 1; row <= height; row++)
            {
                for (int column = 1; column <= width; column++)
                {
                    string mark;
                    if (row == column || row + column <= +1)
                    {
                        mark = "*";
                    }
                    else
                    {
                        mark = "*";
                    }
                    Console.Write(mark);
                }
                Console.WriteLine();
            }
        }
    }
}
