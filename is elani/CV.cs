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
        public DateTime? EndDate { get; set; }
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


        public void Show()
        {
            Console.WriteLine($"CV ID: {Id}");
            Console.WriteLine($"Ixtisas: {Specialty}");
            Console.WriteLine($"Mekteb: {School}");
            Console.WriteLine($"Universitet qebul bali: {UniversityAdmissionScore}");
            Console.WriteLine($"Fexri diplom: {HasHonorsDiploma}");
            Console.WriteLine($"GitHub: {GitHubLink}");
            Console.WriteLine($"LinkedIn: {LinkedInLink}");

            Console.WriteLine("\n--- SKILLS ---");

            if (Skills.Count == 0)
            {
                Console.WriteLine("Skill elave edilmeyib.");
            }
            else
            {
                foreach (var skill in Skills)
                {
                    Console.WriteLine(skill.Name);
                }
            }

            Console.WriteLine("\n--- COMPANIES ---");
            foreach (var company in Companies)
            {
                Console.WriteLine($"Sirket: {company.Name}");
                Console.WriteLine($"Baslama tarixi: {company.StartDate}");
                Console.WriteLine($"Bitme tarixi: {company.EndDate}");
            }

            Console.WriteLine("\n--- LANGUAGES ---");
            foreach (var language in Languages)
            {
                Console.WriteLine($"Dil: {language.Name} - Seviyye: {language.Level}");
            }
        }


    }
}
