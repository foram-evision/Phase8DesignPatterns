using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace phase_8_Practicals
{
    public interface INotification
    {
        void Send();
    }

    public class EmailNotification : INotification
    {
        public void Send()
        {
            Console.WriteLine("Email Sent");
        }
    }

    public class SmsNotification : INotification
    {
        public void Send()
        {
            Console.WriteLine("SMS Sent");
        }
    }

    public class NotificationFactory
    {
        public static INotification Create(string type)
        {
            if (type == "Email")
                return new EmailNotification();

            return new SmsNotification();
        }
    }

    public class FactoryPattern
    {
        public static void Run()
        {
            var notification =
                NotificationFactory.Create("Email");

            notification.Send();
        }
    }
}
