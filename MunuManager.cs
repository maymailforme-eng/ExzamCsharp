using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exzamen
{

    public class MenuManager
    {
        //поля ............................................................................................................................
        private MenuComponent _rootMenu; //ссылка на главное меню
        private Stack<MenuComponent> _menuStack = new Stack<MenuComponent>(); // стэк служит для управления очередью меню


        //конструкторы ......................................................................................................................
        public MenuManager(MenuComponent rootMenu) //конструктор MenuManager;
        {
            _rootMenu = rootMenu;
            _menuStack.Push(rootMenu);
        }


        //Основные методы ............................................................................................................................
        public void DisplayCurrentMenu(GlossaryManager context) //отобразить меню
        {
            var currentMenu = _menuStack.Peek(); //обращаемся к верхнему в меню стеке
            Console.Clear();
            Color.PrintInLine($"{currentMenu.Name}: ", "yellow");
            Color.print($"{currentMenu.Description}", "grey");
            context.ShowMainGloss();

            if (currentMenu is Menu)
            {
                for (int i = 0; i < ((Menu)currentMenu).Count; ++i)
                {
                    Console.Write($"{i + 1}. ");
                    ((Menu)currentMenu).GetChild(i).Display();
                }

            }
            if (currentMenu.Name == "Главное меню") { Color.print($"\nq - выход\n", "grey"); }
            else { Color.print($"\n0 - назад, q - выход\n", "grey"); }


            Console.Write("Введите пункт меню: ");

        }


        public bool ProcessInput(string input) // браузер меню
        {
            if (input?.ToLower() == "q") return false; // если exit - завершаем руботу

            var currentMenu = _menuStack.Peek() as Menu; //обращаемся к верхнему в меню стеке
            if (currentMenu == null) return true; //если в стеке закончились выбранные меню, отправляем на второй заход

            if (input == "0") // Назад
            {
                if (_menuStack.Count > 1)
                    _menuStack.Pop();
                return true;
            }

            if (int.TryParse(input, out int choice) && choice > 0 && choice <= currentMenu.Count)
            {
                var selectedItem = currentMenu.GetChild(choice - 1);

                if (selectedItem is Menu menu) //если строка открывает подменю 
                {
                    _menuStack.Push(menu); // добовляем выбранное меню в стэк, перезапускается цикл и потом мы начнем с данного подменю
                }
                else if (selectedItem is MenuItem item) //если это строка выполняет действие 
                {
                    item.Execute();
                    Color.PrintInLine("Нажмите любую клавишу для продолжения...", "grey");
                    Console.ReadKey();
                }
            }
            else 
            {
                Console.Clear();
                Console.WriteLine("Некорректный ввод!");
                Color.PrintInLine("Нажмите любую клавишу для продолжения...", "grey");
      
                Console.ReadKey(); 
            }

                return true;
        }

    }
}
