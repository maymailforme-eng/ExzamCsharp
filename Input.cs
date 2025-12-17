using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Exzamen
{
    internal class Input //работа с пользовательским вводом
    {
        //вспомогательные методы ........................................................................................
        private static void Message(string line)
        {
            Console.WriteLine(line);
            Color.print("Для продолжения нажмити любую клавишу...", "grey");
            Console.ReadKey();
        }


        //основные методы .......................................................................................................................
        public static bool IsAllLetter(out string input)//разрешает вводить только буквы и пробелы, при вводе 0 вернет false
        {
            input = Console.ReadLine();
            if (input == "0") { Console.WriteLine("\nОперация прервана!"); return false; }
            foreach (char item in input)
            {
                if (!char.IsLetter(item)&& !char.IsWhiteSpace(item)) { Console.WriteLine("Некорректный ввод! Операция прервана!"); return false; }
            }
            return true;
        }



        public static string getNameGlossrary()//заставит ввести корректное название словаря
        {
            string input = "";
            bool isCorrect = false;
            CursorController.saveCursor(out int savedLeft, out int savedTop);

            while (!isCorrect)
            {
                CursorController.ClearFromCursorDown(savedLeft, savedTop);
                isCorrect = true;
                Console.Write("Введите наименование словаря: ");

                input = Console.ReadLine();
                if (input == "0") return input;
                foreach (char item in input)
                {
                    if (char.IsDigit(item)) 
                    { 
                        isCorrect = false;
                        Message("Некорректное название, запрещено использовать цифры!");
                        break; 
                    }
                }
                if (input == "") { Message("Вы не ввели название!"); isCorrect = false; }


            }
            return input;
        }
    }
}
