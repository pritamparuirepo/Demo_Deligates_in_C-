using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Deligates_in_C_
{
    public delegate void GreetUser(string name);// Step 1: Define a delegate type
    internal class Program
    {

        static void Main(string[] args)
        {
            // A delegate is type that had reference to a method with a specific signature.method(int,char)
            // A delgate allows methods to be passed as parameters and invoked dynamically (at runtime)
            // Delegates are ideal for implementing event handling and callback machanishms . ex. button click events,
            // Steps for Implementing delgates in C#
            //step 1: define a delegate type ex syntax : delegate returntype DelegateName(parameteeType parameterName);
            //step 2: create an instance of the delegate and assign it a method that matches its signature
            //step 3: invoke the delegate using the instance created in step 2
            Greetings greetings = new Greetings();// create and instance of the Greetings class
            Console.WriteLine("Demonstrating Delegates in C#");
            Console.WriteLine("===================================");
            Console.WriteLine("Step 1: directly calling the method ");
            greetings.SayHello("John"); // Directly calling the method for demonstration
            GreetUser greetUser;
            greetUser = greetings.SayHello; // Step 2: Create an instance of the delegate and assign it a method
            Console.WriteLine("Step 2: Using a delegate to call the method");
            greetUser("John"); // Step 3: Invoke the delegate with a name


            Console.WriteLine("here is args sbased on multicasing degate");
            // Step 4: Multicast Delegates
            Notifier notifier = new Notifier();
            NotifyUser notifyUser_del = notifier.SendEmail; // Assigning the SendEmail method to the delegate
            notifyUser_del += notifier.SendSMS; // Adding another method to the delegate (multicasting)
            Console.WriteLine("Step 4: Multicast Delegates");
            notifyUser_del("This is a test message!"); // Invoking the multicast delegate, which calls both methods

        }
    }
    public class Greetings
    {
        // Step 2: Create a method that matches the delegate signature
        public void SayHello(string name)
        {
            Console.WriteLine($"Hello, {name}!");
        }
    }        
    
   
}
