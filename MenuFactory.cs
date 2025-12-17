using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exzamen
{
    public class MenuContext
    {
        internal GlossaryManager manager { get; set; }


        public MenuContext() 
        {
            manager = new GlossaryManager ();
            FileManeger.Start(manager);
        }

        public void Save()
        {
            FileManeger.End(manager);
            FileManeger.FreeMemory(manager);
        }
    }


    public static class MenuFactory
    {

      
        public static Menu CreateMainMenu(MenuContext context)
        {
            //главное меню
            var mainMenu = new Menu("Главное меню", "основные разделы");


            //подменю "работа со словарями"
            var glossMenu = new Menu("Работа со словарями", "создание, удаление словарей");
            glossMenu.Add(new MenuItem("Создание", "создать новый словарь", context.manager.AddFromUser));
            glossMenu.Add(new MenuItem("Показать все", "отобразить все доступные словари", context.manager.Show));
            glossMenu.Add(new MenuItem("Удаление", "удалить словарь", context.manager.Remove));



            //подменю "работа со словами"
            var wordMenu = new Menu("Работа со словарем", "внесение, изменение, удаление, поиск слов");

            wordMenu.Add(new MenuItem("Добавить слово", "внести новое слово в словарь", () => SafeExecute(context, g => g.AddInMenu())));
            wordMenu.Add(new MenuItem("Добавить перевод", "добавить еще один перевод к уже существующему слову", () => SafeExecute(context, g => g.AddTranslate())));
            wordMenu.Add(new MenuItem("Заменить слово", "изменить слово", () => SafeExecute(context, g => g.ChangeKey())));
            wordMenu.Add(new MenuItem("Заменить перевод", "изменить перевод слова", () => SafeExecute(context, g => g.ChangeTranslate())));
            wordMenu.Add(new MenuItem("Удалить слово", "удалить указанное слово", () => SafeExecute(context, g => g.Remove())));
            wordMenu.Add(new MenuItem("Удалить перевод", "удалить перевод у указанного слова", () => SafeExecute(context, g => g.RemoveTranslate())));
            wordMenu.Add(new MenuItem("Поиск", "поиск слова, выгрузка результата", () => SafeExecute(context, g => g.FindInMenu())));
            wordMenu.Add(new MenuItem("Отобразить все слова", "отобразит все содержание словаря", () => SafeExecute(context, g => g.Show())));




            // Добавляем всё в главное меню

            mainMenu.Add(glossMenu);
            mainMenu.Add(wordMenu);
            mainMenu.Add(new MenuItem("Выбор словаря", " установть словарь для работы", context.manager.SelectMainGloss));
            mainMenu.Add(new MenuItem("Справка", "сопроводительный текст к заданию", ShowHelp));


            return mainMenu;
        }

        private static void ShowHelp()
        {
            Console.WriteLine("Здесь должны быть размещена полезная информация, но ее нет.....\n");

        }


        private static void SafeExecute(MenuContext context, Action<Glossary> action)
        {
            if (GlossaryManager.IndexMainGloss == -1 ||
                context.manager.glossaries.Count <= GlossaryManager.IndexMainGloss)
            {
                Console.WriteLine("Не выбран рабочий словарь!");
                return;
            }

            action(context.manager.glossaries[GlossaryManager.IndexMainGloss]);
        }


    }
}
