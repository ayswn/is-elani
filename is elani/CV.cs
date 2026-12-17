using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace is_elani
{
    public class Skill
    {
        public string Name { get; set; }
    }

    public class Company
    {
        public string Name { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime ?EndDate { get; set; }
    }

    public class Language
    {
        public string Name { get; set; }
        public string Level { get; set; }
    }


    class CV
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Specialty { get; set; }
        public string School { get; set; }
        public double UniversityAdmissionScore { get; set; }

        public List<Skill> Skills { get; set; } = new List<Skill>();
        public List<Company> Companies { get; set; } = new List<Company>();
        public List<Language> Languages { get; set; } = new List<Language>();

        public bool HasHonorsDiploma { get; set; }

        public string GitHubLink { get; set; }
        public string LinkedInLink { get; set; }



    }
}
