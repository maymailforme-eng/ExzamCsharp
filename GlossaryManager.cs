using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Exzamen
{
    public class GlossaryManager
    {
        //поля ...........................................................................................................................
        internal List<Glossary> glossaries { get; set; }
        public static int IndexMainGloss { get; private set; }


        //конструкторы .......................................................................................................................
        public GlossaryManager()
        {
            IndexMainGloss = -1;
            glossaries = new List<Glossary>();
        }


        //вспомогательные методы..................................................................................................................

        private void Message(string line)
        {
            Console.Clear();
            Console.WriteLine(line);
        }

        private bool IsEmpty()
        {
            return glossaries.Count == 0;
        }

        public void ShowMainGloss() //отображение рабочего словаря
        {
            if (IndexMainGloss == -1) { Color.print("Рабочий словарь не выбран...\n\n", "grey"); return; }
            Color.print($"Рабочий словарь: {glossaries[IndexMainGloss].Name}\n\n","grey");
        }


        //методы меню ...................................................................................................................................................
        public void SelectMainGloss() //выбор рабочего меню
        {
            Show();
            if (!IsEmpty())
            {
                Console.Write($"\nВведите номер: ");
                string input = Console.ReadLine();
                if (input == "0" || input == null) { Message("Операция прервана!"); return; }
                if (int.TryParse(input, out int num))
                {
                    if (num > 0 && num <= glossaries.Count)
                    {
                        IndexMainGloss = num - 1;
                        Console.WriteLine($"\n\nСловарь {glossaries[IndexMainGloss].Name} установлен рабочим");
                    }
                    else { Message("Некорректный ввод!"); }
                }
            }

        }

        public void AddFromUser() //создание нового словаря (с проверками ввода)
        {
            string input = Input.getNameGlossrary();
            if (input == "0") { Message("Операция прервана!"); return; }

            Glossary inputGloss = new Glossary(input);
            foreach (var item in glossaries)
            {
                if (item.Name.ToLower() == inputGloss.Name.ToLower()) { Message("Словарь с таким именем уже существует!"); return; }
            }
            glossaries.Add(inputGloss);
            Console.WriteLine("\n\nСловарь успешно создан!");
        }


        public void Remove() //удаление словаря
        {
            Console.Write("Введите имя удаляемого словаря: ");
            string input = Console.ReadLine();
            if (input == "0") { Message("Операция прервана!"); return; }

            for (int i = 0; i < glossaries.Count; ++i)
            {
                if (glossaries[i].Name == input) 
                {
                    if (IndexMainGloss == i) { IndexMainGloss = -1; }
                    glossaries.RemoveAt(i);
                    Message($"Словарь \"{input}\" успешно удален!");
                    return; 
                }
            }
            Message($"Словарь \"{input}\" не найден!");
        }


        public void Show() //отображение словарей
        {
            if (!IsEmpty())
            {
                int i = 1;
                foreach (var item in glossaries) { Console.WriteLine($"{i++}. {item.Name}"); }
            }
            else Message("Нет доступных словарей!");
        }


    }
}
