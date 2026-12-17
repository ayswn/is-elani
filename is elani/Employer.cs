using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace is_elani
{
    class Employer:Person
    {
        
            public List<Vacancy> Vacancies { get; set; } = new List<Vacancy>();

        public void Show()
        {
            Console.WriteLine("________________________________");
            Console.WriteLine("         EMPLOYER INFO");
            Console.WriteLine("________________________________");

            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Name: {Name} {Surname}");
            Console.WriteLine($"Age: {Age}");
            Console.WriteLine($"City: {City}");
            Console.WriteLine($"Phone: {Phone}");

            Console.WriteLine("\n-------- VACANCIES --------");

            foreach (var vacancy in Vacancies)
            {
                Console.WriteLine($"Position: {vacancy.Position}");
                Console.WriteLine($"Description: {vacancy.Description}");
                Console.WriteLine($"City: {vacancy.City}");
                Console.WriteLine($"Salary: {vacancy.Salary} AZN");
            }

            Console.WriteLine("____________________________________");
        }
    }

    
}
