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
        public Guid WorkerId { get; set; } = Guid.NewGuid();
        public Guid VacancyId { get; set; } = Guid.NewGuid();
        public Guid CVId { get; set; } = Guid.NewGuid();
        public DateTime AppDate { get; set; }
        public string Status { get; set; }
        public string Message { get; set; }


        public void Show()
        {
            Console.WriteLine("\n_________________________________");
            Console.WriteLine("          APPLICATION DETAILS");
            Console.WriteLine("____________________________________");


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
            Status = ST;
            Console.WriteLine(Status);
        }

    }
}
