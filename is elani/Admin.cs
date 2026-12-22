using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace is_elani
{
     class Admin:Person
    {
        public void ShowWorkers(List<Worker> workers)
        {
            if (workers.Count == 0)
            {
                Console.WriteLine("Sistemde isci yoxdur!");
                return;
            }

            foreach (var worker in workers)
            {
                worker.Show();
            }
        }

        public void ShowEmployers(List<Employer> employers) //butun ise goturen
        {
            foreach (var employer in employers) 
            {
                employer.Show();
            
            }
        }

        public void ShowVacancies(List<Employer> employers) // butun vakansiya
        {
            foreach (var employer in employers)
            {
                foreach (var vacancy in employer.Vacancies)
                {
                    Console.WriteLine($"Position: {vacancy.Position}");
                    Console.WriteLine($"Description: {vacancy.Description}");
                    Console.WriteLine($"City: {vacancy.City}");
                    Console.WriteLine($"Salary: {vacancy.Salary} AZN");
                }
            }
            }
        
        public void ShowApplications(List<App> applications) // muracietleri gostersin
        {
            foreach (var application in applications)
            {
                application.Show();
            }
        }

      
    }
}
