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
        public Guid UserId { get; set; } = Guid.NewGuid();
        public string Title { get; set; }
        public string Message { get; set; }
        public DateTime CreatedDate { get; set; }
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
            Console.WriteLine($"Oxundu / Oxunmadi: {IsRead}");

            if (IsRead)
                Console.WriteLine("Status: Oxundu");
            else
                Console.WriteLine("Status: Oxunmadi");

            Console.WriteLine("==================================");

        }

        public void MarkAsRead()
        {
            IsRead = true;
            Console.WriteLine("Oxunub!");
        }

    }
}
