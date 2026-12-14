using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace UniversityIS
{
    public static class Program
    {
        private static readonly DateTime Today = new DateTime(2026, 12, 14);

        public static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            if (Console.IsInputRedirected) Console.InputEncoding = Encoding.UTF8;
            University uni = SeedData();

            if (args.Length > 0 && args[0] == "--report")
            {
                Console.Write(BuildReport(uni));
                return 0;
            }

            Console.WriteLine("Университетская информационная система — " + uni.Name);
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("1 Структура университета   2 Сотрудники   3 Проекты   4 Курсы");
                Console.WriteLine("5 Добавить сотрудника   6 Участие в проекте   7 Назначить декана");
                Console.WriteLine("8 Назначить преподавателя на курс   9 Сохранить отчёт в файл   0 Выход");
                string choice = Ask("Выбор");
                if (choice == null || choice == "0") { Console.WriteLine("Работа завершена."); return 0; }
                try
                {
                    switch (choice)
                    {
                        case "1": PrintStructure(uni, Console.Out); break;
                        case "2": PrintEmployees(uni, Console.Out); break;
                        case "3": PrintProjects(uni, Console.Out); break;
                        case "4": PrintCourses(uni, Console.Out); break;
                        case "5": AddEmployee(uni); break;
                        case "6": RegisterParticipation(uni); break;
                        case "7": AppointDean(uni); break;
                        case "8": AssignCourse(uni); break;
                        case "9":
                            string file = Ask("Имя файла") ?? "report.txt";
                            File.WriteAllText(file, BuildReport(uni), Encoding.UTF8);
                            Console.WriteLine("Отчёт сохранён в файл " + file);
                            break;
                        default: Console.WriteLine("Нет такого пункта меню."); break;
                    }
                }
                catch (Exception ex)
                {
                    if (!(ex is ArgumentException || ex is InvalidOperationException || ex is FormatException || ex is IOException)) throw;
                    Console.WriteLine("Ошибка: " + ex.Message);
                }
            }
        }

        // ---------- ввод ----------
        private static string Ask(string prompt)
        {
            Console.Write(prompt + ": ");
            string s = Console.ReadLine();
            if (s != null && Console.IsInputRedirected) Console.WriteLine(s);   // эхо при вводе из файла
            return s == null ? null : s.Trim();
        }

        private static int AskInt(string prompt)
        {
            int v;
            string s = Ask(prompt);
            if (!int.TryParse(s, out v)) throw new FormatException("ожидалось целое число, введено «" + s + "»");
            return v;
        }

        private static void AddEmployee(University uni)
        {
            string kind = Ask("Тип (1 — научный сотрудник, 2 — преподаватель, 3 — административный)");
            int ssNo = AskInt("Номер соцстрахования");
            if (uni.FindEmployee(ssNo) != null) throw new InvalidOperationException("сотрудник с номером " + ssNo + " уже зарегистрирован");
            string name = Ask("ФИО");
            string email = Ask("E-mail");
            Employee e;
            if (kind == "3") e = new AdministrativeEmployee(ssNo, name, email);
            else
            {
                string field = Ask("Область исследований");
                e = kind == "2" ? new Lecturer(ssNo, name, email, field) : new ResearchAssociate(ssNo, name, email, field);
                Institute inst = uni.FindInstitute(Ask("Институт"));
                if (inst == null) throw new ArgumentException("институт не найден");
                ((ResearchAssociate)e).JoinInstitute(inst);
            }
            uni.RegisterEmployee(e);
            Console.WriteLine("Добавлен: " + e.GetInfo() + ". Всего сотрудников создано: " + Employee.GetCounter());
        }

        private static void RegisterParticipation(University uni)
        {
            ResearchAssociate ra = uni.FindEmployee(AskInt("Номер соцстрахования сотрудника")) as ResearchAssociate;
            if (ra == null) throw new ArgumentException("научный сотрудник не найден");
            Project p = uni.FindProject(Ask("Проект"));
            if (p == null) throw new ArgumentException("проект не найден");
            Participation part = ra.Participate(p, AskInt("Часы"));
            Console.WriteLine(string.Format("{0} участвует в проекте «{1}»: {2} ч (итого по проекту {3} ч)",
                ra.Name, p.Name, part.Hours, p.GetTotalHours()));
        }

        private static void AppointDean(University uni)
        {
            Faculty f = uni.FindFaculty(Ask("Факультет"));
            if (f == null) throw new ArgumentException("факультет не найден");
            Employee e = uni.FindEmployee(AskInt("Номер соцстрахования нового декана"));
            if (e == null) throw new ArgumentException("сотрудник не найден");
            f.SetDean(e);
            Console.WriteLine("Новый декан факультета «" + f.Name + "»: " + e.Name);
        }

        /// <summary>Проверка полномочий: пользователь должен быть деканом какого-либо факультета.</summary>
        private static Faculty CheckDeanRights(University uni)
        {
            Employee e = uni.FindEmployee(AskInt("Номер соцстрахования декана"));
            if (e == null) throw new ArgumentException("сотрудник не найден");
            Faculty f = uni.FindFacultyHeadedBy(e);
            if (f == null) throw new InvalidOperationException(e.Name + " не является деканом");
            Console.WriteLine("Декан " + e.Name + ", факультет «" + f.Name + "»");
            return f;
        }

        private static void AssignCourse(University uni)
        {
            CheckDeanRights(uni);
            Lecturer l = uni.FindEmployee(AskInt("Номер соцстрахования преподавателя")) as Lecturer;
            if (l == null) throw new ArgumentException("преподаватель не найден");
            Course c = uni.FindCourse(AskInt("Id курса"));
            if (c == null) throw new ArgumentException("курс не найден");
            l.Teach(c);
            Console.WriteLine(string.Format("{0} ведёт курс «{1}». Нагрузка: {2} ч", l.Name, c.Name, l.GetTeachingHours()));
        }

        // ---------- вывод ----------
        private static void PrintStructure(University uni, TextWriter w)
        {
            w.WriteLine("== " + uni.Name + " ==");
            foreach (Faculty f in uni.Faculties)
            {
                w.WriteLine(string.Format("Факультет «{0}», декан: {1}, сотрудников: {2}",
                    f.Name, f.Dean == null ? "не назначен" : f.Dean.Name, f.GetStaffCount()));
                foreach (Institute i in f.Institutes)
                    w.WriteLine(string.Format("   Институт «{0}» ({1}): {2}", i.Name, i.Address,
                        string.Join(", ", i.Members.Select(m => m.Name).ToArray())));
            }
        }

        private static void PrintEmployees(University uni, TextWriter w)
        {
            w.WriteLine("Сотрудники (создано объектов Employee: " + Employee.GetCounter() + "):");
            foreach (Employee e in uni.Employees) w.WriteLine("   " + e.GetInfo());
        }

        private static void PrintProjects(University uni, TextWriter w)
        {
            foreach (Project p in uni.Projects)
            {
                w.WriteLine(string.Format("Проект «{0}» {1:dd.MM.yyyy}–{2:dd.MM.yyyy} ({3} дн.), состояние: {4}, всего {5} ч",
                    p.Name, p.Start, p.End, p.GetDurationDays(), StatusText(p.GetStatus(Today)), p.GetTotalHours()));
                foreach (Participation pa in p.Participations)
                    w.WriteLine(string.Format("   {0,-28} {1,5} ч", pa.Employee.Name, pa.Hours));
            }
        }

        private static void PrintCourses(University uni, TextWriter w)
        {
            foreach (Course c in uni.Courses)
                w.WriteLine(string.Format(CultureInfo.InvariantCulture, "Курс #{0} «{1}», {2} ч: {3}", c.Id, c.Name, c.Hours,
                    string.Join(", ", c.Lecturers.Select(l => l.Name).ToArray())));
            foreach (Lecturer l in uni.Employees.OfType<Lecturer>())
                w.WriteLine(string.Format(CultureInfo.InvariantCulture, "   Нагрузка {0}: {1} ч", l.Name, l.GetTeachingHours()));
        }

        private static string StatusText(ProjectStatus s)
        {
            switch (s)
            {
                case ProjectStatus.Planned: return "запланирован";
                case ProjectStatus.Active: return "выполняется";
                default: return "завершён";
            }
        }

        public static string BuildReport(University uni)
        {
            StringWriter w = new StringWriter();
            PrintStructure(uni, w); w.WriteLine();
            PrintEmployees(uni, w); w.WriteLine();
            PrintProjects(uni, w); w.WriteLine();
            PrintCourses(uni, w);
            return w.ToString();
        }

        // ---------- исходные данные ----------
        public static University SeedData()
        {
            University uni = new University("Воронежский государственный университет");
            Faculty fcs = uni.AddFaculty("Компьютерных наук");
            Institute is1 = fcs.AddInstitute("Кафедра информационных систем", "Университетская пл., 1, ауд. 290");
            Institute pmi = fcs.AddInstitute("Кафедра программирования и ИТ", "Университетская пл., 1, ауд. 380");
            Faculty math = uni.AddFaculty("Математический");
            Institute alg = math.AddInstitute("Кафедра алгебры", "Университетская пл., 1, ауд. 320");

            Lecturer ivanov = new Lecturer(1001, "Иванов Пётр Сергеевич", "ivanov@cs.vsu.ru", "базы данных");
            Lecturer petrova = new Lecturer(1002, "Петрова Анна Игоревна", "petrova@cs.vsu.ru", "моделирование систем");
            ResearchAssociate sidorov = new ResearchAssociate(1003, "Сидоров Олег Николаевич", "sidorov@cs.vsu.ru", "машинное обучение");
            Lecturer orlov = new Lecturer(1004, "Орлов Денис Викторович", "orlov@math.vsu.ru", "алгебра");
            AdministrativeEmployee kuz = new AdministrativeEmployee(2001, "Кузнецова Мария Олеговна", "kuznetsova@vsu.ru");
            foreach (Employee e in new Employee[] { ivanov, petrova, sidorov, orlov, kuz }) uni.RegisterEmployee(e);

            ivanov.JoinInstitute(is1);
            petrova.JoinInstitute(is1);
            petrova.JoinInstitute(pmi);
            sidorov.JoinInstitute(pmi);
            orlov.JoinInstitute(alg);
            fcs.SetDean(ivanov);
            math.SetDean(orlov);

            Project p1 = uni.AddProject("Цифровой университет", new DateTime(2026, 2, 1), new DateTime(2027, 6, 30));
            Project p2 = uni.AddProject("Анализ успеваемости", new DateTime(2025, 9, 1), new DateTime(2026, 5, 31));
            Project p3 = uni.AddProject("Квантовые алгоритмы", new DateTime(2027, 3, 1), new DateTime(2028, 2, 28));
            ivanov.Participate(p1, 120);
            petrova.Participate(p1, 80);
            sidorov.Participate(p1, 200);
            sidorov.Participate(p2, 60);
            orlov.Participate(p3, 40);

            Course db = uni.AddCourse("Базы данных", 101, 72f);
            Course mis = uni.AddCourse("Методы и средства проектирования ИС", 102, 54f);
            Course la = uni.AddCourse("Линейная алгебра", 201, 90f);
            ivanov.Teach(db);
            petrova.Teach(mis);
            ivanov.Teach(mis);
            orlov.Teach(la);
            return uni;
        }
    }
}
