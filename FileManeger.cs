using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using static System.Reflection.Metadata.BlobBuilder;

namespace Exzamen
{
    internal class FileManeger
    {
        //поля .........................................................................................................................
        public const string _nameFile = "gloss_";// имя для генерации имен файлов выгрузки содержимого словарей


        //основные методы ..................................................................................................................
        static public bool ChekFile(string path) //проверит наличие и содержание(есть ли), если нет создаст пустой файл и вернет false
        {
            if (!File.Exists(path))   // Файла нет - создаем пустой и выходим
            {
                File.Create(path).Dispose();
                return false;
            }

            if (new FileInfo(path).Length == 0) { return false; } // Проверяем, есть ли вообще что читать
            return true;
        }


        static public void Start(GlossaryManager glossManger)//Обертка, считывает имена фалов из файла Title запускает метод GlossaryFilling
        {
            string fileName = "Title.txt";

            try
            {

                if (!ChekFile(fileName)) return;

                using (StreamReader reader = new StreamReader(fileName)) //закроет StreamReader по завершению блока 

                {
                    string? inputPath;
                    while ((inputPath = reader.ReadLine()) != null)
                    {
                        string currentPath = inputPath.Trim() + ".txt";
                        if (currentPath!= ".txt") GlossaryFilling(glossManger, currentPath);
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine($"Ошибка: {ex.Message}"); }

        }




        static public void GlossaryFilling(GlossaryManager glossManger, string path) //заполнение словарей
        {

            try
            {

                if (!ChekFile(path)) return;

                using (StreamReader reader = new StreamReader(path))
                {
                    string? line;
                    int flag = 0;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (string.IsNullOrEmpty(line)) continue;
                        if (flag == 0) //чтение имени словаря первая строка файла
                        {
                            line = line.Trim();
                            glossManger.glossaries.Add(new Glossary(line));
                            flag = 1;
                        }
                        else // тело словаря
                        {
                            string[] strings = line.Split("//");
                            string key = strings[0];

                            for (int i = 1; i < strings.Length; ++i)
                            {
                                glossManger.glossaries[glossManger.glossaries.Count - 1].Add(key, strings[i]);
                            }
                            



                        }
                    }
                }
                    
            }
            catch (Exception ex) { Console.WriteLine($"Ошибка: {ex.Message}"); }

        }



        static public void End(GlossaryManager glossManger) //обертка генерирует имена выгружаемых словаре, передает в метод  TxtFilling, записывает имена в Title.txt"
        {
            string fileName = "Title.txt";
            try
            {
                using (StreamWriter writer = new StreamWriter(fileName, false))//перезаписываем все изменения внесенные в ходе выполнения программы
                {
                    for (int i = 0; i < glossManger.glossaries.Count; ++i)
                    { 
                        string nameFile = _nameFile + i.ToString();
                        writer.WriteLine(nameFile);
                        TxtFilling(glossManger.glossaries[i], nameFile);
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine($"Ошибка: {ex.Message}"); }
        }


        static public void FreeMemory(GlossaryManager glossManger)//удаляет лишнии текстовые файлы
        {
            for (int i = glossManger.glossaries.Count; ; ++i)
            {
                string nameFile = _nameFile + i.ToString() + ".txt";
                if (File.Exists(nameFile))
                {
                    File.Delete(nameFile);
                }
                else { break; }
            }
        }




        static public void TxtFilling(Glossary gloss, string fileName) //получает имя словарь и имя фала в который нужно записать
        {
            string path = fileName + ".txt";
            try 
            {
                using (StreamWriter writer = new StreamWriter(path, false))
                {
                    writer.WriteLine(gloss.Name); //записали имя словаря в первую строку

                    foreach (KeyValuePair<string, List<string>> pair in gloss.Gloss) //запись слов и переводов
                    {

                        string key = pair.Key;
                        string translate = string.Join("//", pair.Value);

                        string output = key + "//" + translate;
                        writer.WriteLine(output);
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine($"Ошибка: {ex.Message}"); }

            
        }








    }
}
