using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace is_elani
{
    class Vacancy
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Position { get; set; }
        public string Description { get; set; }
        public string Requirements { get; set; }
        public double Salary { get; set; }
        public string City { get; set; }
        public List<Skill> Skills { get; set; } = new List<Skill>();
        public string WorkType { get; set; }
        public int Experience { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
    }
}
