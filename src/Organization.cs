using System;
using System.Collections.Generic;
using System.Linq;

namespace UniversityIS
{
    /// <summary>Университет: состоит из факультетов, ведёт реестр сотрудников, проектов и курсов.</summary>
    public class University
    {
        private readonly string name;
        private readonly List<Faculty> faculties = new List<Faculty>();
        private readonly List<Employee> employees = new List<Employee>();
        private readonly List<Project> projects = new List<Project>();
        private readonly List<Course> courses = new List<Course>();

        public University(string name) { this.name = name; }

        public string Name { get { return name; } }
        public IList<Faculty> Faculties { get { return faculties.AsReadOnly(); } }
        public IList<Employee> Employees { get { return employees.AsReadOnly(); } }
        public IList<Project> Projects { get { return projects.AsReadOnly(); } }
        public IList<Course> Courses { get { return courses.AsReadOnly(); } }

        public Faculty AddFaculty(string facultyName)
        {
            Faculty f = new Faculty(facultyName);
            faculties.Add(f);
            return f;
        }

        public void RegisterEmployee(Employee e)
        {
            if (FindEmployee(e.SsNo) != null)
                throw new InvalidOperationException("Сотрудник с номером " + e.SsNo + " уже зарегистрирован");
            employees.Add(e);
        }

        public Employee FindEmployee(int ssNo) { return employees.FirstOrDefault(e => e.SsNo == ssNo); }

        public Faculty FindFaculty(string facultyName)
        {
            return faculties.FirstOrDefault(f => string.Equals(f.Name, facultyName, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Факультет, которым руководит сотрудник, или null, если он не декан.</summary>
        public Faculty FindFacultyHeadedBy(Employee employee)
        {
            foreach (Faculty f in faculties)
                if (f.IsHeadedBy(employee)) return f;
            return null;
        }

        public Project AddProject(string projectName, DateTime start, DateTime end)
        {
            Project p = new Project(projectName, start, end);
            projects.Add(p);
            return p;
        }

        public Project FindProject(string projectName)
        {
            return projects.FirstOrDefault(p => string.Equals(p.Name, projectName, StringComparison.OrdinalIgnoreCase));
        }

        public Course AddCourse(string courseName, int id, float hours)
        {
            if (FindCourse(id) != null) throw new InvalidOperationException("Курс с id " + id + " уже существует");
            Course c = new Course(courseName, id, hours);
            courses.Add(c);
            return c;
        }

        public Course FindCourse(int id) { return courses.FirstOrDefault(c => c.Id == id); }

        public Institute FindInstitute(string instituteName)
        {
            return faculties.SelectMany(f => f.Institutes)
                .FirstOrDefault(i => string.Equals(i.Name, instituteName, StringComparison.OrdinalIgnoreCase));
        }
    }

    /// <summary>Факультет: состоит из институтов (композиция), руководится деканом.</summary>
    public class Faculty
    {
        private readonly string name;
        private Employee dean;                                   // 0..1 декан
        private readonly List<Institute> institutes = new List<Institute>();

        public Faculty(string name) { this.name = name; }

        public string Name { get { return name; } }
        public Employee Dean { get { return dean; } }
        public IList<Institute> Institutes { get { return institutes.AsReadOnly(); } }

        /// <summary>Институт создаётся только внутри факультета (композиция).</summary>
        public Institute AddInstitute(string instituteName, string address)
        {
            Institute i = new Institute(instituteName, address, this);
            institutes.Add(i);
            return i;
        }

        /// <summary>Назначить декана (сотрудник руководит факультетом).</summary>
        public void SetDean(Employee employee)
        {
            if (employee == null) throw new ArgumentNullException("employee");
            dean = employee;
        }

        /// <summary>Руководит ли сотрудник этим факультетом.</summary>
        public bool IsHeadedBy(Employee employee) { return dean != null && dean == employee; }

        public int GetStaffCount()
        {
            return institutes.SelectMany(i => i.Members).Distinct().Count();
        }
    }

    /// <summary>Институт (кафедра) факультета.</summary>
    public class Institute
    {
        private readonly string name;
        private readonly string address;
        private readonly Faculty faculty;
        private readonly List<ResearchAssociate> members = new List<ResearchAssociate>();

        internal Institute(string name, string address, Faculty faculty)
        {
            this.name = name;
            this.address = address;
            this.faculty = faculty;
        }

        public string Name { get { return name; } }
        public string Address { get { return address; } }
        public Faculty Faculty { get { return faculty; } }
        public IList<ResearchAssociate> Members { get { return members.AsReadOnly(); } }

        public void AddMember(ResearchAssociate ra)
        {
            if (members.Contains(ra)) return;
            members.Add(ra);
            ra.JoinInstitute(this);
        }
    }

    /// <summary>Научный проект.</summary>
    public class Project
    {
        private readonly string name;
        private readonly DateTime start;
        private readonly DateTime end;
        private readonly List<Participation> participations = new List<Participation>();

        public Project(string name, DateTime start, DateTime end)
        {
            if (end < start) throw new ArgumentException("Дата окончания проекта раньше даты начала");
            this.name = name;
            this.start = start;
            this.end = end;
        }

        public string Name { get { return name; } }
        public DateTime Start { get { return start; } }
        public DateTime End { get { return end; } }
        public IList<Participation> Participations { get { return participations.AsReadOnly(); } }

        public void AddParticipation(Participation p)
        {
            if (!participations.Contains(p)) participations.Add(p);
        }

        public int GetTotalHours() { return participations.Sum(p => p.Hours); }

        /// <summary>Состояние проекта на дату (см. диаграмму состояний).</summary>
        public ProjectStatus GetStatus(DateTime date)
        {
            if (date < start) return ProjectStatus.Planned;
            if (date > end) return ProjectStatus.Finished;
            return ProjectStatus.Active;
        }

        public int GetDurationDays() { return (int)(end - start).TotalDays + 1; }
    }

    public enum ProjectStatus { Planned, Active, Finished }

    /// <summary>Класс-ассоциация «Участие» между научным сотрудником и проектом.</summary>
    public class Participation
    {
        private readonly ResearchAssociate employee;
        private readonly Project project;
        private int hours;

        public Participation(ResearchAssociate employee, Project project, int hours)
        {
            if (hours < 0) throw new ArgumentException("Число часов не может быть отрицательным");
            this.employee = employee;
            this.project = project;
            this.hours = hours;
        }

        public ResearchAssociate Employee { get { return employee; } }
        public Project Project { get { return project; } }
        public int Hours { get { return hours; } }

        public void AddHours(int extra)
        {
            if (hours + extra < 0) throw new ArgumentException("Число часов не может быть отрицательным");
            hours += extra;
        }
    }

    /// <summary>Учебный курс.</summary>
    public class Course
    {
        private readonly string name;
        private readonly int id;
        private readonly float hours;
        private readonly List<Lecturer> lecturers = new List<Lecturer>();

        public Course(string name, int id, float hours)
        {
            if (hours <= 0) throw new ArgumentException("Объём курса должен быть положительным");
            this.name = name;
            this.id = id;
            this.hours = hours;
        }

        public string Name { get { return name; } }
        public int Id { get { return id; } }
        public float Hours { get { return hours; } }
        public IList<Lecturer> Lecturers { get { return lecturers.AsReadOnly(); } }

        public void AddLecturer(Lecturer l)
        {
            if (lecturers.Contains(l)) return;
            lecturers.Add(l);
            l.Teach(this);
        }
    }
}
