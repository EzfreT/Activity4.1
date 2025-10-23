using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity4._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LinkedList<string> studName = new LinkedList<String>();

            bool tryAgain = true;

            while (tryAgain)
            {
                studName.AddFirst("Heila");
                studName.AddFirst("Marcus");
                studName.AddFirst("Vincent");
                studName.AddFirst("Kenneth");
                studName.AddFirst("Angela");

                //

                studName.AddLast("Ricky");
                studName.AddLast("Timothy");
                studName.AddLast("Francis");
                studName.AddLast("Andrei");

               Console.WriteLine(" Enter name to search");
                Console.WriteLine(" ");
                PrintNames(studName);

                var sname = Console.ReadLine();
                // Searching for a name in the linked list
                var pointer = studName.Find(sname);

                if (pointer != null)
                {
                    Console.WriteLine($"Found {sname} in the list");
                }
                else
                {
                    Console.WriteLine($"{sname} not found in the list");
                }

                Console.Write("\nWould you like to try again? (Y/N): ");
                string choice = Console.ReadLine().Trim().ToLower();

                if (choice != "y")
                {
                    tryAgain = false;
                    Console.WriteLine("\nThank you! Program will now exit.");
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();

            }
        }
        private static void PrintNames(LinkedList<string> names)
        {
            foreach (string name in names)
            {
                Console.WriteLine($"[{name}]");
            }
            Console.WriteLine("\n");
        }
    }
}
