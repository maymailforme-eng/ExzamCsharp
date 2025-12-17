using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exzamen
{
    internal class Color
    {
        static public void print(string line, string color)
        {

            if (color == "red") Console.WriteLine($"\u001b[31m{line}\u001b[0m");
            else if (color == "green") Console.WriteLine($"\u001b[32m{line}\u001b[0m");
            else if (color == "yellow") Console.WriteLine($"\u001b[33m{line}\u001b[0m");
            else if (color == "blue") Console.WriteLine($"\u001b[34m{line}\u001b[0m");
            else if (color == "grey") Console.WriteLine($"\u001b[90m{line}\u001b[0m");
            else { Console.WriteLine(line); }
        }

        static public void PrintInLine(string line, string color)
        {

            if (color == "red") Console.Write($"\u001b[31m{line}\u001b[0m");
            else if (color == "green") Console.Write($"\u001b[32m{line}\u001b[0m");
            else if (color == "yellow") Console.Write($"\u001b[33m{line}\u001b[0m");
            else if (color == "blue") Console.Write($"\u001b[34m{line}\u001b[0m");
            else if (color == "grey") Console.Write($"\u001b[90m{line}\u001b[0m");
            else { Console.Write(line); }
        }
    }
}
