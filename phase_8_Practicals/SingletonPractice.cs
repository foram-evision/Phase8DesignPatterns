using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace phase_8_Practicals
{
    public class SingletonPractice
    {
        private static SingletonPractice _instance;

        private SingletonPractice()
        {
        }

        public static SingletonPractice GetInstance()
        {
            if (_instance == null)
            {
                _instance = new SingletonPractice();
            }

            return _instance;
        }

        public static void Run()
        {
            var obj1 = GetInstance();
            var obj2 = GetInstance();

            Console.WriteLine(ReferenceEquals(obj1, obj2));
        }
    }
}
