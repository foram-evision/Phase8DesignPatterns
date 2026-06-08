using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace phase_8_Practicals
{
    public interface IChair
    {
        void Create();
    }

    public class IndianChair : IChair
    {
        public void Create()
        {
            Console.WriteLine("Indian Chair");
        }
    }

    public class ModernChair : IChair
    {
        public void Create()
        {
            Console.WriteLine("Modern Chair");
        }
    }

    public interface IFurnitureFactory
    {
        IChair GetChair();
    }

    public class IndianFactory : IFurnitureFactory
    {
        public IChair GetChair()
        {
            return new IndianChair();
        }
    }

    public class ModernFactory : IFurnitureFactory
    {
        public IChair GetChair()
        {
            return new ModernChair();
        }
    }

    public class AbstractFactoryPattern
    {
        public static void Run()
        {
            IFurnitureFactory factory =
                new IndianFactory();

            factory.GetChair().Create();
        }
    }
}
