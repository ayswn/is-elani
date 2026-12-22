using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace is_elani
{
    class AppData
    {
       

        public List<Worker> Workers { get; set; } = new List<Worker>();
        public List<Employer> Employers { get; set; } = new List<Employer>();
        public List<App> Applications { get; set; } = new List<App>();
        public List<Notfication> Notifications { get; set; } = new List<Notfication>();
    }
}
