using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using static System.Collections.Specialized.BitVector32;

namespace Exzamen
{
    public class MenuItem : MenuComponent
    {
        //поля ........................................................................................................
        protected Action _action;

        //конструктор .............................................................................................................
        public MenuItem(string name, string description, Action action = null)
        {
            Name = name;
            Description = description;
            _action = action; 

        }

        //основные методы .........................................................................................................................

        public override void Display()
        {
            Console.Write($"{Name}: ");
            Color.print(Description, "grey");
        }

        public override void Execute()
        {
            Console.Clear();

            Color.PrintInLine($"Выполняется команда: {Name}", "yellow");
            Color.PrintInLine($" - {Description}\n", "grey");
            Color.print("для прерывания опреации введите 0...\n","grey");

            _action?.Invoke();
        }




    }
}
