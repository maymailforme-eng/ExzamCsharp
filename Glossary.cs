using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using static System.Reflection.Metadata.BlobBuilder;

namespace Exzamen
{

    internal class Glossary
    {
        //поля.................................................................................................................................
        public string Name { get; private set; }

        public Dictionary<string, List<string>> Gloss { get; set; }

        //конструкторы..........................................................................................................................

        public Glossary()
        {
            Gloss = new Dictionary<string, List<string>>();
            Name = "";
        }

        public Glossary(string name)
        {
            Name = name;
            Gloss = new Dictionary<string, List<string>>();
        }


        //вспомогательные функции.........................................................................................................
        private void MesClear(string line) { Console.Clear(); Console.WriteLine(line); }
        private void Message(string line) { Console.WriteLine(line); }


        private bool Find(string key) 
        {
            if (Gloss.ContainsKey(key)) return true;
            return false;
        }

        private bool ChekInputKeyExist(out string key, string mess = "")// Ключ должен быть в словаре и быть корректным, можно вывести заголовок
        {
            Console.Write(mess);
            if (!Input.IsAllLetter(out key)) return false;
            if (!Find(key)) { Message("\nСлово не найдено!\n"); return false; }
            return true;
        }
        private bool ChekInputKeyUnic(out string key, string mess = "")//Ключа не должно быть в словаре и быть корректным, можно вывести заголовок
        {
            Console.Write(mess);
            if (!Input.IsAllLetter(out key)) return false;
            if (Find(key)) { Message("\nДанное слво уже существует в словаре!\n"); return false; }
            return true;
        }

        public bool Add(string inputKey, string inputVal) //функция добавления в словарь
        {
            string key = inputKey.ToLower();
            string val = inputVal.ToLower();

            if (Gloss.ContainsKey(key))
            {
                foreach (var item in Gloss[key])
                {
                    if (item == val) return false;
                }
                Gloss[key].Add(val);
                return true;
            }
            else
            {

                Gloss.Add(key, new List<string> { val });
                return true;
            }
        }



        //Методы меню .....................................................................................................................
        public void AddTranslate()//добавление перевода в существующее слово
        {
            if (!ChekInputKeyExist(out string key, "Введите слово: ")) return;

            Console.Write("Введите его дополнительный перевод: ");
            if (!Input.IsAllLetter(out string translate)) return;
            Gloss[key].Add(translate);
            Message($"\nДополнительный перевод слова {key} успешно добавлен в словарь!");
        }



        public void ChangeKey() //замена слова
        {
            if(!ChekInputKeyExist(out string key, "Введите слово, которое нужно заменить: ")) return;
            if(!ChekInputKeyUnic(out string newKey, "Введите слово для замены: ")) return;
            Gloss.Add(newKey, Gloss[key]);
            Gloss.Remove(key);
        }


        public void ChangeTranslate() //замена перевода существующего слова
        {
            if (!ChekInputKeyExist(out string key, "Введите слово, перевод которого нужно изменить: ")) return;
            int cntr = 1;
            Message("\n");
            foreach (var item in Gloss[key])
            {
                Message($"{cntr++}. {item}");
            }

            Console.Write("\nВыбирите перевод который нужно заменить: ");
            ConsoleKeyInfo keyInfo = Console.ReadKey();
            char input = keyInfo.KeyChar;
            int index = Convert.ToInt32(input) - 49;
            if (index >= 0 && index < Gloss[key].Count)
            {
                Console.Write("\nВведите новый перевод слова: ");
                if (!Input.IsAllLetter(out string translate)) return;

                Gloss[key][index] = translate;
                Message("\nПеревод успешно заменен!");
            }
            else { MesClear("Некорректный ввод!"); }


        }

        public void Remove()//удаление слова
        {
            if (!ChekInputKeyExist(out string key, "Введите слово, которое нужно удалить: ")) return;
            Gloss.Remove(key);
            Message($"\nСлово {key} успешно удалено!");
        }

        public void RemoveTranslate()//удаление перевода слова
        {
            if (!ChekInputKeyExist(out string key, "Введите слово, перевод которого нужно удалить: ")) return;
            if (Gloss[key].Count <= 1) { MesClear($"У слова \"{key}\" остался единственный перевод, его нельзя удалить!"); return; }

            int cntr = 1;
            Message("\n");
            foreach (var item in Gloss[key])
            {
                Message($"{cntr++}. {item}");
            }

            Console.Write("\nВыбирите перевод который нужно удалить: ");
            ConsoleKeyInfo keyInfo = Console.ReadKey();
            char input = keyInfo.KeyChar;
            int index = Convert.ToInt32(input) - 49;
            if (index >= 0 && index < Gloss[key].Count)
            {
                Gloss[key].RemoveAt(index);
                Message($"\nПеревод слова {key} успешно удален!");
            }
            else { MesClear("Некорректный ввод!"); }

        }




        public void FindInMenu() //поиск слова с возможностью выгрузки
        {
            if (!ChekInputKeyExist(out string key, "Введите слово, которое нужно найти: ")) return;

            Console.Write("Выгрузить результат в файл? Y/N: ");
            ConsoleKeyInfo keyInfo = Console.ReadKey();
            char input = keyInfo.KeyChar;

            if (input == 'Y' || input == 'y')
            {
                string fileName = "Output.txt";
                try
                {
                    using (StreamWriter writer = new StreamWriter(fileName, false))//перезаписываем все изменения внесенные в ходе выполнения программы
                    {
                        string translate = string.Join(", ", Gloss[key]);
                        string output = key + " - " + translate;
                        writer.WriteLine(output);
                    }
                    Message($"\n\nПеревод выгружен в файл \"{fileName}\"!");
                }
                catch (Exception ex) { Console.WriteLine($"Ошибка: {ex.Message}"); }


            }
            Message("");
        }





        public void AddInMenu() //добовление слова 
        {
            Console.Write("Введите инстронное слово: ");
            if (!Input.IsAllLetter(out string key)) return;

            Console.Write("Введите его перевод: ");
            if (!Input.IsAllLetter(out string translate)) return;

            if (!Add(key, translate)) { MesClear("Указанное слово уже существует в словаря, или уже имеет такой перевод!"); return; }
            Message($"\nСлово {key.ToLower()} успешно добавлено в словарь!");

        }


       
        public void Show() // отображение всех слов словаря
        {
            int cntr = 1;
            foreach (KeyValuePair<string, List<string>> pair in Gloss) //запись слов и переводов
            {

                string key = pair.Key;
                string translate = string.Join(", ", pair.Value);

                string output =cntr.ToString() + ". " + key + " - " + translate;
                cntr++;
                Console.WriteLine(output);
            }
        }



    }
}
