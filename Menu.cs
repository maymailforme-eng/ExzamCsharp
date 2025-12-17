using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exzamen
{

    public class Menu : MenuComponent //меню для хранения подменю
    {
        //поля...........................................................................................................................
        private List<MenuComponent> _children = new List<MenuComponent>();

        //конструкторы ........................................................................................................................
        public Menu(string name, string description)
        {
            Name = name;
            Description = description;
        }

        //основные методы ........................................................................................................................
        public override void Add(MenuComponent component)
        {
            _children.Add(component);
        }

        public override void Remove(MenuComponent component)
        {
            _children.Remove(component);
        }

        public override MenuComponent GetChild(int index)
        {
            return _children[index];
        }

        public override void Display()
        {

            Console.Write($"{Name}: ");
            Color.print(Description, "grey");

        }

        public int Count => _children.Count;

    }
}
