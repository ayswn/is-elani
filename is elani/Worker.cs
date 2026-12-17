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
            Console.WriteLine("________________________________");
            Console.WriteLine("          WORKER INFO");
            Console.WriteLine("________________________________");

            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Name: {Name} {Surname}");
            Console.WriteLine($"Age: {Age}");
            Console.WriteLine($"City: {City}");
            Console.WriteLine($"Phone: {Phone}");

            Console.WriteLine("\n---------- CV INFO ----------");

            foreach (var cv in CVs)
            {
                Console.WriteLine($"Specialty: {cv.Specialty}");
                Console.WriteLine($"School: {cv.School}");
                Console.WriteLine($"Admission Score: {cv.UniversityAdmissionScore}");
            }

            Console.WriteLine("__________________________________");
        }

    }




}
