using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace is_elani
{
     class Log
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid ?UserId { get; set; }
        public string ?Action { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
    }
}
