
using System.Text.Json;
using static System.Net.Mime.MediaTypeNames;

namespace is_elani
{
   

    internal class Program
    {

        public static void SerializeJson(AppData data)
        {
           
            JsonSerializerOptions options = new JsonSerializerOptions();
            options.WriteIndented = true;

            var json = JsonSerializer.Serialize(data, options);

            File.WriteAllText("data.json", json);
        }


        public static AppData DeserializeJson()
        {
            var json = File.ReadAllText("data.json");
            AppData data  = JsonSerializer.Deserialize<AppData>(json);
            return data;
        }


        public static void SerializeJsonLog(List<Log> logs)
        {

            JsonSerializerOptions options = new JsonSerializerOptions();
            options.WriteIndented = true;

            var json = JsonSerializer.Serialize(logs, options);

            File.WriteAllText("log.json", json);
        }


        public static List<Log>  DeserializeJsonLog()
        {
            var json = File.ReadAllText("log.json");
            List<Log>  logs = JsonSerializer.Deserialize< List < Log >> (json);
            return logs;
        }

        public static void AddLog(List<Log> logs, Guid userId, string action)
        {
            Log log = new Log();

            log.UserId = userId;
            log.Action = action;
            log.Date = DateTime.Now;

            logs.Add(log);

            SerializeJsonLog(logs);
        }

        static void Main(string[] args)
        {




            List<Worker> workers = new List<Worker>();
            List<Employer> employers = new List<Employer>();
            List<App> applications = new List<App>();
            List<Notfication> notifications = new List<Notfication>();
            List<Log> logs = new List<Log>();


            AppData data = new AppData
            {
                Workers = workers,
                Employers = employers,
                Applications = applications,
                Notifications = notifications
            };



            if (File.Exists("data.json"))
            {
                data = DeserializeJson();
                workers = data.Workers;
                employers = data.Employers;
                applications = data.Applications;
                notifications = data.Notifications;
            }

            //data = DeserializeJson();

            //Console.WriteLine(data);


            if (File.Exists("log.json"))
            {
                logs = DeserializeJsonLog();
            }


            Worker worker = new Worker();
            worker.Name = "Aysel";
            worker.Surname = "Memmedova";
            worker.Age = 30;
            worker.City = "Baku";
            worker.Phone = "0771234567";
            worker.Username = "worker";
            worker.Password = "12345";

            Employer employer = new Employer();
            employer.Name = "Gunel";
            employer.Surname = "Eliyeva";
            employer.Age = 38;
            employer.City = "Baku";
            employer.Phone = "0501234567";
            employer.Username = "employer";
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





            //workers.Add(worker);
            //employers.Add(employer);

            if (workers.Count == 0) workers.Add(worker);
            if (employers.Count == 0) employers.Add(employer);


            Admin admin = new Admin();
            //admin.ShowWorkers(workers);
            //admin.ShowEmployers(employers);
            //admin.ShowVacancies(employers);
            //admin.ShowApplications(applications);
            admin.Username = "admin";
            admin.Password = "12345";

            while (true)
            {

                Person user = Login(workers, employers, admin);

                if (user == null)
                {
                    Console.WriteLine("Username ve ya password yanlisdir!");
                }
                else if (user is Worker)
                {
                    // WORKER PANEL

                    Console.WriteLine("Worker olaraq daxil oldunuz!");
                    Worker worker1 = (Worker)user;
                    while (true)
                    {
                        Console.WriteLine("------ WORKER PANEL --------");
                        Console.WriteLine("1.Profili goster");
                        Console.WriteLine("2.Cv yarat");
                        Console.WriteLine("3.Cv-lerimi goster");
                        Console.WriteLine("4.Vakansiyalara bax");
                        Console.WriteLine("5.Vakansiyaya muraciet et");
                        Console.WriteLine("6.Bildirislerim");
                        Console.WriteLine("0. CIXIS ");

                        string choice = Console.ReadLine();

                        if (choice == "1")
                        {
                            worker.Show();
                        }

                        else if (choice == "2")
                        {
                            CV newCv = new CV();

                            Console.Write("Ixtisas: ");
                            newCv.Specialty = Console.ReadLine();

                            Console.Write("Tehsil aldigin mekteb: ");
                            newCv.School = Console.ReadLine();

                            Console.Write("Universitet qebul bali: ");
                            newCv.UniversityAdmissionScore = int.Parse(Console.ReadLine());

                            Console.Write("Fexri diplomun var? (true/false): ");
                            newCv.HasHonorsDiploma = bool.Parse(Console.ReadLine());

                            Console.Write("GitHub link: ");
                            newCv.GitHubLink = Console.ReadLine();

                            Console.Write("LinkedIn link: ");
                            newCv.LinkedInLink = Console.ReadLine();

                            while (true)
                            {
                                Console.Write("Skill adi (bitirmek ucun 0): ");
                                string skillName = Console.ReadLine();

                                if (skillName == "0")
                                    break;

                                Skill skill = new Skill();
                                skill.Name = skillName;

                                newCv.Skills.Add(skill);
                            }

                            while (true)
                            {
                                Console.Write("Sirket adi (bitirmek ucun 0): ");
                                string companyName = Console.ReadLine();

                                if (companyName == "0")
                                    break;

                                Company company = new Company();
                                company.Name = companyName;

                                Console.Write("Baslama tarixi (gun.ay.il): ");
                                company.StartDate = DateTime.Parse(Console.ReadLine());

                                Console.Write("Bitme tarixi (gun.ay.il, hele isleyirsinizse bos buraxin): ");
                                string endDate = Console.ReadLine();

                                if (endDate != "")
                                    company.EndDate = DateTime.Parse(endDate);

                                newCv.Companies.Add(company);
                            }

                            while (true)
                            {
                                Console.Write("Dil adi (bitirmek ucun 0): ");
                                string languageName = Console.ReadLine();

                                if (languageName == "0")
                                    break;

                                Language language = new Language();
                                language.Name = languageName;

                                Console.Write("Dil seviyesi (A1, A2, B1, B2, C1, C2): ");
                                language.Level = Console.ReadLine();

                                newCv.Languages.Add(language);
                            }

                            worker1.CVs.Add(newCv);
                            AddLog(logs, worker1.Id, "CV yaradildi");


                        }
                        else if (choice == "3")
                        {
                            if (worker1.CVs.Count == 0)
                            {
                                Console.WriteLine("Movcud CV yoxdur!");
                            }
                            else
                            {
                                foreach (CV item in worker1.CVs)
                                {
                                    item.Show();
                                }
                            }
                        }
                        else if (choice == "4")
                        {
                            bool found = false;

                            foreach (Employer currentEmployer in employers)
                            {
                                foreach (Vacancy currentVacancy in currentEmployer.Vacancies)
                                {
                                    if (currentVacancy.IsActive)
                                    {

                                        currentVacancy.Show();

                                        found = true;
                                    }
                                }
                            }

                            if (!found)
                            {
                                Console.WriteLine("Aktiv vakansiya yoxdur!");
                            }

                        }
                        else if (choice == "5")
                        {
                            if (worker1.CVs.Count == 0)
                            {
                                Console.WriteLine("Muraciet etmek ucun evvelce CV yaratmalisiniz!");
                            }
                            else
                            {
                                Console.Write("Vakansiya ID daxil edin: ");
                                Guid vacancyId = Guid.Parse(Console.ReadLine());

                                Vacancy selectedVacancy = null;
                                Employer selectedEmployer = null;

                                foreach (Employer currentEmployer in employers)
                                {
                                    foreach (Vacancy currentVacancy in currentEmployer.Vacancies)
                                    {
                                        if (currentVacancy.Id == vacancyId && currentVacancy.IsActive)
                                        {
                                            selectedVacancy = currentVacancy;
                                            selectedEmployer = currentEmployer;
                                            break;
                                        }
                                    }

                                    if (selectedVacancy != null)
                                    {
                                        break;
                                    }
                                }

                                if (selectedVacancy == null)
                                {
                                    Console.WriteLine("Vakansiya tapilmadi!");
                                }
                                else
                                {
                                    App application = new App();

                                    application.WorkerId = worker1.Id;
                                    application.VacancyId = selectedVacancy.Id;
                                    application.CVId = worker1.CVs[0].Id;
                                    application.AppDate = DateTime.Now;
                                    application.Status = "Pending";

                                    applications.Add(application);
                                    AddLog(logs, worker1.Id, "Vakansiyaya muraciet gonderildi");

                                    Notfication notification = new Notfication();

                                    notification.UserId = selectedEmployer.Id;
                                    notification.Title = "Yeni muraciet";
                                    notification.Message = $"{worker1.Name} {worker1.Surname} vakansiyaniza muraciet etdi!";
                                    notification.CreatedDate = DateTime.Now;

                                    notifications.Add(notification);

                                    Console.WriteLine("Muraciet ugurla gonderildi!");
                                }
                            }
                        }

                        else if (choice == "6")
                        {
                            bool found = false;

                            foreach (Notfication currentNotification in notifications)
                            {
                                if (currentNotification.UserId == worker1.Id)

                                {
                                    currentNotification.Show();
                                    found = true;

                                    Console.Write("Bildirişi oxundu kimi işarələmək istəyirsiniz? (1 - Beli / 0 - Xeyr): ");
                                    string answer = Console.ReadLine();

                                    if (answer == "1")
                                    {
                                        currentNotification.MarkAsRead();
                                    }
                                }
                            }

                            if (!found)
                            {
                                Console.WriteLine("Bildirisiniz yoxdur!");
                            }
                        }
                        else if (choice == "0")
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Yanlis secim!");
                        }

                        SerializeJson(data);
                    }
                }
                else if (user is Employer)
                {
                    Console.WriteLine("Employer olaraq daxil oldunuz!");
                    Employer employer1 = (Employer)user;
                    while (true)
                    {
                        Console.WriteLine("1.Profili goster");
                        Console.WriteLine("2.Vakansiya yarat");
                        Console.WriteLine("3.Vakansiyalarimi goster");
                        Console.WriteLine("4.Muracietlere bax");
                        Console.WriteLine("5.Muracietin statusunu deyis");
                        Console.WriteLine("6.Bildirislerim");
                        Console.WriteLine("0.CIXIS");

                        string choice = Console.ReadLine();

                        if (choice == "1")
                        {
                            employer1.Show();
                        }
                        else if (choice == "2")
                        {
                            Vacancy newVacancy = new Vacancy();

                            Console.WriteLine("Vezife: ");
                            newVacancy.Position = Console.ReadLine();

                            Console.WriteLine("Tesvir: ");
                            newVacancy.Description = Console.ReadLine();

                            Console.WriteLine("Telebler: ");
                            newVacancy.Requirements = Console.ReadLine();

                            Console.WriteLine("Maas: ");
                            newVacancy.Salary = double.Parse(Console.ReadLine());

                            Console.WriteLine("Sheher");
                            newVacancy.City = Console.ReadLine();

                            Console.Write("Is rejimi: ");
                            newVacancy.WorkType = Console.ReadLine();

                            Console.Write("Teleb olunan tecrube (il): ");
                            newVacancy.Experience = int.Parse(Console.ReadLine());

                            newVacancy.CreatedDate = DateTime.Now;
                            newVacancy.IsActive = true;

                            while (true)
                            {
                                Console.Write("Teleb olunan skill (bitirmek ucun 0): ");
                                string skillName = Console.ReadLine();

                                if (skillName == "0")
                                    break;

                                Skill skill = new Skill();
                                skill.Name = skillName;

                                newVacancy.Skills.Add(skill);
                            }

                            employer1.Vacancies.Add(newVacancy);
                            AddLog(logs, employer1.Id, "Vakansiya yaradildi");

                            Console.WriteLine("Vakansiya ugurla yaradildi!");

                        }
                        else if (choice == "3")
                        {
                            if (employer1.Vacancies.Count == 0)
                            {
                                Console.WriteLine("Movcud vakansiya yoxdur!");
                            }
                            else
                            {
                                foreach (Vacancy v in employer1.Vacancies)
                                {
                                   v.Show();
                                }
                            }
                        }
                        else if (choice == "4")
                        {
                            bool found = false;

                            foreach (App app in applications)
                            {
                                foreach (Vacancy v in employer1.Vacancies)
                                {
                                    if (app.VacancyId == v.Id)
                                    {
                                        Console.WriteLine("\n------ APPLICATION INFO ------");
                                        Console.WriteLine($"Muraciet ID: {app.Id}");
                                        Console.WriteLine($"Worker ID: {app.WorkerId}");
                                        Console.WriteLine($"Vakansiya: {v.Position}");
                                        Console.WriteLine($"CV ID: {app.CVId}");
                                        Console.WriteLine($"Muraciet tarixi: {app.AppDate}");
                                        Console.WriteLine($"Status: {app.Status}");

                                        found = true;
                                    }
                                }

                            }

                            if (!found)
                            {
                                Console.WriteLine("Hele muraciet daxil olmayib!");
                            }
                        }
                        else if (choice == "5")
                        {
                            Console.Write("Muraciet ID daxil edin: ");
                            Guid applicationId = Guid.Parse(Console.ReadLine());

                            App selectedApplication = null;

                            foreach (App currentApplication in applications)
                            {
                                foreach (Vacancy v in employer1.Vacancies)
                                {
                                    if (currentApplication.Id == applicationId &&
                                        currentApplication.VacancyId == v.Id)
                                    {
                                        selectedApplication = currentApplication;
                                        break;
                                    }
                                }

                                if (selectedApplication != null)
                                {
                                    break;
                                }
                            }

                            if (selectedApplication == null)
                            {
                                Console.WriteLine("Muraciet tapilmadi!");
                            }
                            else
                            {
                                Console.WriteLine("1. Qebul et");
                                Console.WriteLine("2. Redd et");
                                Console.Write("Seciminiz: ");

                                string statusChoice = Console.ReadLine();

                                if (statusChoice == "1")
                                {
                                    selectedApplication.UpdateStatus("Accepted");
                                    AddLog(logs, employer1.Id, "Muraciet qebul edildi");
                                    Notfication notification = new Notfication();

                                    notification.UserId = selectedApplication.WorkerId;
                                    notification.Title = "Muracietiniz qebul edildi";
                                    notification.Message = "Vakansiya muracietiniz qebul edildi!";
                                    notification.CreatedDate = DateTime.Now;

                                    notifications.Add(notification);
                                    Console.WriteLine("Muraciet qebul edildi!");
                                }
                                else if (statusChoice == "2")
                                {
                                    selectedApplication.UpdateStatus("Rejected");
                                    AddLog(logs, employer1.Id, "Muraciet redd edildi");
                                    Notfication notification = new Notfication();

                                    notification.UserId = selectedApplication.WorkerId;
                                    notification.Title = "Muracietiniz redd edildi";
                                    notification.Message = "Teessuf ki, vakansiya muracietiniz qebul edilmedi.";
                                    notification.CreatedDate = DateTime.Now;

                                    notifications.Add(notification);
                                    Console.WriteLine("Muraciet redd edildi!");
                                }
                                else
                                {
                                    Console.WriteLine("Yanlis secim!");
                                }
                            }
                        }
                        else if (choice == "6")
                        {
                            bool found = false;

                            foreach (Notfication currentNotification in notifications)
                            {
                                if (currentNotification.UserId == employer1.Id)
                                {
                                    currentNotification.Show();

                                    found = true;
                                }
                            }

                            if (!found)
                            {
                                Console.WriteLine("Bildirisiniz yoxdur!");
                            }
                        }
                        else if (choice == "0")
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Yanlis secim!");

                        }

                        SerializeJson(data);
                    }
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


