using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exzamen
{
    internal class CursorController
    {
        public static void saveCursor(out int savedLeft, out int savedTop) //сохраннение позиции курсора
        {
            savedLeft = Console.CursorLeft;
            savedTop = Console.CursorTop;
        }


        public static void SetCursor(int savedLeft, int savedTop) //перемещение курсора в указанную позицию
        {
            Console.SetCursorPosition(savedLeft, savedTop);
        }


        public static void ClearFromCursorDown() //очистка от курсора до конца окна конслои;
        {
            saveCursor(out int originalLeft, out int originalTop);

            // Очищаем текущую строку от курсора до конца
            int charsToClear = Console.WindowWidth - originalLeft;
            Console.Write(new string(' ', charsToClear));

            // Очищаем все последующие строки
            for (int line = originalTop + 1; line < Console.WindowHeight; line++)
            {
                Console.SetCursorPosition(0, line);
                Console.Write(new string(' ', Console.WindowWidth));
            }

            SetCursor(originalLeft, originalTop);
        }


        public static void ClearFromCursorDown(int originalLeft, int originalTop) //очистка от сохраненной позиции до конца консоли;
        {

            // Очищаем текущую строку ПОЛНОСТЬЮ, а не только от курсора
            Console.SetCursorPosition(0, originalTop); // Начинаем с начала строки!
            Console.Write(new string(' ', Console.WindowWidth));

            // Очищаем все последующие строки
            for (int line = originalTop + 1; line < Console.WindowHeight; line++)
            {
                Console.SetCursorPosition(0, line);
                Console.Write(new string(' ', Console.WindowWidth));
            }

            SetCursor(originalLeft, originalTop);
        }



    }
}
