using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace is_elani
{
    class Notfication
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; } 
        public string Title { get; set; }
        public string Message { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool IsRead { get; set; }

        public void Show()
        {
            Console.WriteLine("\n==================================");
            Console.WriteLine("          NOTIFICATION");
            Console.WriteLine("==================================");


            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"User ID: {UserId}");
            Console.WriteLine($"Bildiris basligi: {Title}");
            Console.WriteLine($"Bildiris metni: {Message}");
            Console.WriteLine($"Yaradilma tarixi: {CreatedDate}");

            if (IsRead)
                Console.WriteLine("Status: Oxundu");
            else
                Console.WriteLine("Status: Oxunmadi");

            Console.WriteLine("==================================");

        }

        public void MarkAsRead()
        {
            IsRead = true;
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Oxunub!");
            Console.ResetColor();
        }

    }
}
