
using static System.Net.Mime.MediaTypeNames;

namespace is_elani
{



    internal class Program
    {
        static void Main(string[] args)
        {
            Worker worker = new Worker();
            worker.Name = "Aysel";
            worker.Surname = "Memmedova";
            worker.Age = 30;
            worker.City = "Baku";
            worker.Phone = "0771234567";
            worker.Username = "aysel";
            worker.Password = "12345";

            Employer employer = new Employer();
            employer.Name = "Gunel";
            employer.Surname = "Eliyeva";
            employer.Age = 38;
            employer.City = "Baku";
            employer.Phone = "0501234567";
            employer.Username = "gunel";
            employer.Password = "12345";

            CV cv = new CV();
            cv.Specialty = "C# Developer";
            cv.School = "Azerbaycan Dovlet Texniki Universteti";
            cv.UniversityAdmissionScore = 95;
            cv.HasHonorsDiploma = true;

            worker.CVs.Add(cv);

            Vacancy vacancy = new Vacancy();


            vacancy.Position = "C# Developer";
            vacancy.Description = "Junior C# Developer axtarılır";
            vacancy.City = "Baku";
            vacancy.Salary = 1000;

            employer.Vacancies.Add(vacancy);



            //worker.Show();
            //employer.Show();



            List<Worker> workers = new List<Worker>();
            List<Employer> employers = new List<Employer>();
            List<App> applications = new List<App>();

            workers.Add(worker);
            employers.Add(employer);

            Admin admin = new Admin();
            //admin.ShowWorkers(workers);
            //admin.ShowEmployers(employers);
            //admin.ShowVacancies(employers);
            //admin.ShowApplications(applications);
            admin.Username = "admin";
            admin.Password = "12345";


            Person user = Login(workers, employers, admin);

            if (user == null)
            {
                Console.WriteLine("Username ve ya password yanlisdir!");
            }
            else if (user is Worker)
            {
                Console.WriteLine("Worker olaraq daxil oldunuz!");
            }
            else if (user is Employer)
            {
                Console.WriteLine("Employer olaraq daxil oldunuz!");
            }
            else if (user is Admin)
            {
                Console.WriteLine("Admin olaraq daxil oldunuz!");

                while (true)
                {


                    Console.WriteLine("1.Workerleri goster");
                    Console.WriteLine("2.Employers goster");
                    Console.WriteLine("3.Vakansiyalari goster");
                    Console.WriteLine("4.Muracietleri goster");
                    Console.WriteLine("0.CIXIS");

                    string choice = Console.ReadLine();


                    if (choice == "1")
                    {

                        admin.ShowWorkers(workers);

                    }
                    else if (choice == "2")
                    {
                        admin.ShowEmployers(employers);
                    }
                    else if (choice == "3")
                    {
                        admin.ShowVacancies(employers);
                    }
                    else if (choice == "4")
                    {
                        admin.ShowApplications(applications);
                    }
                    else if (choice == "0")
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Yanlis secim!");

                    }
                }

            }











        }

        static Person Login(List<Worker> workers, List<Employer> employers, Admin admin)
        {
            Console.Write("Username: ");
            string username = Console.ReadLine();

            Console.Write("Password: ");
            string password = Console.ReadLine();

            foreach (Worker worker in workers) {

                if (worker.Username == username && worker.Password == password)
                {
                    return worker;
                }
            }
            foreach (Employer employer in employers)
            {
                if (employer.Username == username && employer.Password == password)
                {
                    return employer;
                }
            }

            if (admin.Username == username && admin.Password == password)
            {
                return admin;
            }


            return null;
        }



    }

}


