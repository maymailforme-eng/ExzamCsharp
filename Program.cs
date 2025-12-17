// See https://aka.ms/new-console-template for more information

using Exzamen;

class Program
{
    static void Main()
    {


        var context = new MenuContext();
        var mainMenu = MenuFactory.CreateMainMenu(context);
        var menuManager = new MenuManager(mainMenu);

        bool running = true;
        while (running)
        {
            menuManager.DisplayCurrentMenu(context.manager);
            string input = Console.ReadLine();
            running = menuManager.ProcessInput(input);
        }

        context.Save();

    }

}