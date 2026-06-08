using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace phase_8_Practicals
{
    public class Mediator
    {
        public void SendMessage(string message)
        {
            Console.WriteLine("Mediator: " + message);
        }
    }

    public class MediatorPattern
    {
        public static void Run()
        {
            Mediator mediator = new Mediator();

            mediator.SendMessage(
                "Leave Request Approved");
        }
    }
}
