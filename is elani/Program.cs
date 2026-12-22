
using System.Text.Json;


namespace is_elani
{
   

    internal class Program
    {
        public static void SerializeJson<T>(T data, string fileName)
        {
            try
            {
                JsonSerializerOptions options = new JsonSerializerOptions();
                options.WriteIndented = true;

                var json = JsonSerializer.Serialize(data, options);

                File.WriteAllText(fileName, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Data faylina yazilarken xeta: " + ex.Message);
            }
        }

        public static T DeserializeJson<T>(string fileName)
        {
            var json = File.ReadAllText(fileName);
            T data = JsonSerializer.Deserialize<T>(json);
            return data;
        }



        public static void AddLog(List<Log> logs, Guid userId, string action)
        {
            try
            {
                Log log = new Log();
                log.UserId = userId;
                log.Action = action;
                log.Date = DateTime.Now;

                logs.Add(log);
                SerializeJson(logs, "log.json");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Log elave edilende xeta: " + ex.Message);
            }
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
                try
                {
                    data = DeserializeJson<AppData>("data.json");

                    if (data == null)
                    {
                        data = new AppData();
                    }

                    if (data.Workers == null)
                        data.Workers = new List<Worker>();

                    if (data.Employers == null)
                        data.Employers = new List<Employer>();

                    if (data.Applications == null)
                        data.Applications = new List<App>();

                    if (data.Notifications == null)
                        data.Notifications = new List<Notfication>();

                    workers = data.Workers;
                    employers = data.Employers;
                    applications = data.Applications;
                    notifications = data.Notifications;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Data fayli oxunarken xeta: " + ex.Message);
                }
            }
            

            if (File.Exists("log.json"))
            {
                try
                {
                    logs = DeserializeJson<List<Log>>("log.json");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Log fayli oxunarken xeta: " + ex.Message);
                }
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


            vacancy.EmployerID = employer.Id;

            vacancy.Position = "C# Developer";
            vacancy.Description = "Junior C# Developer axtarılır";
            vacancy.City = "Baku";
            vacancy.Salary = 1000;

            employer.Vacancies.Add(vacancy);

            if (workers.Count == 0) workers.Add(worker);
            if (employers.Count == 0) employers.Add(employer);


            Admin admin = new Admin();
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
                        Console.WriteLine("7.Vakansiya axtar");
                        Console.WriteLine("0. CIXIS ");

                        string choice = Console.ReadLine();

                        if (choice == "1")
                        {
                            worker1.Show();
                        }

                        else if (choice == "2")
                        {
                            CV newCv = new CV();

                            Console.Write("Ixtisas: ");
                            newCv.Specialty = Console.ReadLine();

                            Console.Write("Tehsil aldigin mekteb: ");
                            newCv.School = Console.ReadLine();

                            while (true)
                            {
                                Console.Write("Universitet qebul bali: ");
                                string score = Console.ReadLine();

                                if (int.TryParse(score, out int admissionScore) &&
                                admissionScore >= 0 && admissionScore <= 700)
                                {
                                    newCv.UniversityAdmissionScore = admissionScore;
                                    break;
                                }

                                Console.WriteLine("Bal 0-700 araliginda olmalidir!");
                            }

                            while (true)
                            {
                                Console.Write("Fexri diplomun var? (true/false): ");
                                string answer = Console.ReadLine();

                                if (bool.TryParse(answer, out bool hasDiploma))
                                {
                                    newCv.HasHonorsDiploma = hasDiploma;
                                    break;
                                }

                                Console.WriteLine("Yalniz true ve ya false daxil et!");
                            }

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

                                while (true)
                                {
                                    Console.Write("Baslama tarixi (gun/ay/il): ");
                                    string date = Console.ReadLine();

                                    try
                                    {
                                        company.StartDate = DateTime.Parse(date);
                                        break;
                                    }
                                    catch (FormatException)
                                    {
                                        Console.WriteLine("Tarixi duzgun formatda daxil et!");
                                    }
                                }

                                while (true)
                                {
                                    Console.Write("Bitme tarixi (gun/ay/il), hele de isleyirsense Enter bas: ");
                                    string date = Console.ReadLine();

                                    if (string.IsNullOrWhiteSpace(date))
                                    {
                                        company.EndDate = null;
                                        break;
                                    }

                                    try
                                    {
                                        company.EndDate = DateTime.Parse(date);
                                        break;
                                    }
                                    catch (FormatException)
                                    {
                                        Console.WriteLine("Tarixi duzgun formatda daxil et!");
                                    }
                                }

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

                                while (true)
                                {
                                    Console.Write("Dil seviyesi (A1, A2, B1, B2, C1, C2): ");
                                    string level = Console.ReadLine().ToUpper();

                                    if (level == "A1" || level == "A2" ||
                                        level == "B1" || level == "B2" ||
                                        level == "C1" || level == "C2")
                                    {
                                        language.Level = level;
                                        break;
                                    }

                                    Console.WriteLine("Duzgun dil seviyesi daxil et!");
                                }

                                newCv.Languages.Add(language);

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
                                Guid vacancyId;

                                while (true)
                                {
                                    Console.Write("Vakansiya ID daxil edin: ");
                                    string id = Console.ReadLine();

                                    if (Guid.TryParse(id, out vacancyId))
                                        break;

                                    Console.WriteLine("Duzgun ID daxil edin!");
                                }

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

                                    Console.WriteLine("CV-lerinizi secin:");

                                    for (int i = 0; i < worker1.CVs.Count; i++)
                                    {
                                        Console.WriteLine($"{i + 1}. {worker1.CVs[i].Specialty}");
                                    }

                                    int cvChoice;

                                    while (true)
                                    {
                                        Console.Write("CV nomresini daxil edin: ");
                                        string choiceCv = Console.ReadLine();

                                        if (int.TryParse(choiceCv, out cvChoice) &&
                                            cvChoice >= 1 && cvChoice <= worker1.CVs.Count)
                                        {
                                            break;
                                        }

                                        Console.WriteLine("Duzgun CV nomresi daxil edin!");
                                    }

                                    application.CVId = worker1.CVs[cvChoice - 1].Id;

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

                                    Console.Write("Bildirisi oxundu kimi isarelemek isteyirsiniz? (1 - Beli / 0 - Xeyr): ");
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
                        else if (choice == "7")
                        {
                            Console.Write("Axtarilan vezife: ");
                            string search = Console.ReadLine();

                            bool found = false;

                            foreach (Employer currentEmployer in employers)
                            {
                                foreach (Vacancy currentVacancy in currentEmployer.Vacancies)
                                {
                                    if (currentVacancy.IsActive &&
                                        currentVacancy.Position.Contains(search, StringComparison.OrdinalIgnoreCase))
                                    {
                                        currentVacancy.Show();
                                        found = true;
                                    }
                                }
                            }

                            if (!found)
                            {
                                Console.WriteLine("Uyğun vakansiya tapilmadi!");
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

                        SerializeJson(data,"data.json");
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
                        Console.WriteLine("7.Namized axtar");
                        Console.WriteLine("0.CIXIS");

                        string choice = Console.ReadLine();

                        if (choice == "1")
                        {
                            employer1.Show();
                        }
                        else if (choice == "2")
                        {
                            Vacancy newVacancy = new Vacancy();
                            newVacancy.EmployerID = employer1.Id;

                            Console.WriteLine("Vezife: ");
                            newVacancy.Position = Console.ReadLine();

                            Console.WriteLine("Tesvir: ");
                            newVacancy.Description = Console.ReadLine();

                            Console.WriteLine("Telebler: ");
                            newVacancy.Requirements = Console.ReadLine();
                            while (true)
                            {
                                Console.Write("Maas: ");
                                string salary = Console.ReadLine();

                                if (double.TryParse(salary, out double salaryValue) && salaryValue > 0)
                                {
                                    newVacancy.Salary = salaryValue;
                                    break;
                                }

                                Console.WriteLine("Duzgun maas daxil et!");
                            }

                            Console.WriteLine("Sheher");
                            newVacancy.City = Console.ReadLine();

                            Console.Write("Is rejimi: ");
                            newVacancy.WorkType = Console.ReadLine();

                            Console.Write("Teleb olunan tecrube (il): ");
                            while (true)
                            {
                                Console.Write("Teleb olunan tecrube (il): ");
                                string experience = Console.ReadLine();

                                if (int.TryParse(experience, out int experienceValue) && experienceValue >= 0)
                                {
                                    newVacancy.Experience = experienceValue;
                                    break;
                                }

                                Console.WriteLine("Duzgun tecrube ili daxil et!");
                            }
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
                            Guid applicationId;

                            while (true)
                            {
                                Console.Write("Muraciet ID daxil edin: ");
                                string id = Console.ReadLine();

                                if (Guid.TryParse(id, out applicationId))
                                    break;

                                Console.WriteLine("Duzgun ID daxil et!");
                            }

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
                            else if (selectedApplication.Status != "Pending")
                            {
                                Console.WriteLine("Bu muracietin statusu artiq deyisdirilib!");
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

                                    Console.Write("Bildirisi oxunmus kimi isarelemek isteyirsiniz? (1 - Beli / 0 - Xeyr): ");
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
                        else if (choice == "7")
                        {
                            Console.Write("Axtaris sozunu daxil edin: ");
                            string search = Console.ReadLine().ToLower();

                            bool found = false;

                            foreach (Vacancy v in employer1.Vacancies)
                            {
                                foreach (App app in applications)
                                {
                                    if (app.VacancyId == v.Id)
                                    {
                                        foreach (Worker currentWorker in workers)
                                        {
                                            if (currentWorker.Id == app.WorkerId)
                                            {
                                                foreach (CV currentCv in currentWorker.CVs)
                                                {
                                                    if (currentCv.Id == app.CVId)
                                                    {
                                                        bool match = false;

                                                        if (currentWorker.Name.ToLower().Contains(search) ||
                                                            currentWorker.Surname.ToLower().Contains(search) ||
                                                            currentWorker.City.ToLower().Contains(search) ||
                                                            currentCv.Specialty.ToLower().Contains(search))
                                                        {
                                                            match = true;
                                                        }

                                                        if (!match)
                                                        {
                                                            foreach (Skill skill in currentCv.Skills)
                                                            {
                                                                if (skill.Name.ToLower().Contains(search))
                                                                {
                                                                    match = true;
                                                                    break;
                                                                }
                                                            }
                                                        }

                                                        if (match)
                                                        {
                                                            Console.WriteLine("Namized tapildi!");
                                                            currentWorker.Show();
                                                            currentCv.Show();
                                                            found = true;
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }

                            if (!found)
                            {
                                Console.WriteLine("Axtarisa uygun namized tapilmadi!");
                            }

                            AddLog(logs, employer1.Id, "Namized axtarildi: " + search);
                        }
                        else if (choice == "0")
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Yanlis secim!");

                        }

                        SerializeJson(data, "data.json");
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
            try
            {



                Console.Write("Username: ");
                string username = Console.ReadLine();

                Console.Write("Password: ");
                string password = Console.ReadLine();

                foreach (Worker worker in workers)
                {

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

            catch (Exception ex)
            {
                Console.WriteLine("Login zamani Xeta: " + ex.Message);
                return null;
            }
        }
        }

}


