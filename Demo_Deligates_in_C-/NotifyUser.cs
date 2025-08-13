using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Deligates_in_C_
{
    public delegate void NotifyUser(string message);
    public class Notifier
    {
     public   void SendEmail(string message)
        {
            Console.WriteLine($"Email: {message}");
        }
     public  void SendSMS(string message)
        {
            Console.WriteLine($"SMS: {message}");
        }

    }
}
