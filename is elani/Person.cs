using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace is_elani
{
    class Person
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string ?Name { get; set; }
        public string ?Surname { get; set; }
        public string ?City { get; set; }
        public string ?Phone { get; set; }
        public int Age { get; set; }
        public string ?Username { get; set; }
        public string ?Password { get; set; }
    }

}
