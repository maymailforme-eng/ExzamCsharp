using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exzamen
{
    public abstract class MenuComponent // для вызова через делегат всех потомков
    {
        public string Name { get; protected set; }
        public string Description { get; protected set; }

        public virtual void Add(MenuComponent component)
        {
            throw new NotImplementedException();
        }

        public virtual void Remove(MenuComponent component)
        {
            throw new NotImplementedException();
        }

        public virtual MenuComponent GetChild(int index)
        {
            throw new NotImplementedException();
        }

        public virtual void Display()
        {
            throw new NotImplementedException();
        }


        public virtual void Execute()
        {
            throw new NotImplementedException();
        }


    }
}
