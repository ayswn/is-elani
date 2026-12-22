using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace is_elani
{
    class App
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid WorkerId { get; set; }
        public Guid VacancyId { get; set; }
        public Guid CVId { get; set; } 
        public DateTime AppDate { get; set; }
        public string Status { get; set; }
        public string Message { get; set; }


        public void Show()
        {
            Console.WriteLine("\n==================================");
            Console.WriteLine("       APPLICATION DETAILS");
            Console.WriteLine("==================================");


            Console.WriteLine($"Muraciet ID: {Id}");
            Console.WriteLine($"Worker ID: {WorkerId}");
            Console.WriteLine($"Vacancy ID: {VacancyId}");
            Console.WriteLine($"CV ID: {CVId}");
            Console.WriteLine($"Muraciet tarixi: {AppDate}");
            Console.WriteLine($"Status: {Status}");
            Console.WriteLine($"Mesaj: {Message}");

            Console.WriteLine("_______________________________________");
        }

        public void UpdateStatus(string ST)
        {
            if (ST == "Accepted" || ST == "Rejected" || ST == "Pending")
            {
                Status = ST;
                Console.WriteLine("Status: " + Status);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Yanlis status!");
                Console.ResetColor();
            }
        }
    }
}
