using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace is_elani
{
     class Worker:Person
    {
        public List<CV> CVs { get; set; } = new List<CV>();

        public void Show()
        {
            Console.WriteLine("\n________________________________");
            Console.WriteLine("          WORKER INFO");
            Console.WriteLine("________________________________");

            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Name: {Name} {Surname}");
            Console.WriteLine($"Age: {Age}");
            Console.WriteLine($"City: {City}");
            Console.WriteLine($"Phone: {Phone}");

            Console.WriteLine("\n---------- CV INFO ----------");

            if (CVs.Count == 0)
            {
                Console.WriteLine("Hele CV yaradilmiyib!");
            }
            else
            {
                foreach (var cv in CVs)
                {
                    cv.Show();
                }
            }

            Console.WriteLine("__________________________________");
        }

    }





}
