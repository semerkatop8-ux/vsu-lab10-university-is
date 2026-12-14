using System;
using System.Collections.Generic;
using System.Linq;

namespace UniversityIS
{
    /// <summary>Сотрудник университета (абстрактный класс).</summary>
    public abstract class Employee
    {
        private static int counter = 0;           // статический счётчик созданных сотрудников

        private readonly int ssNo;
        private string name;
        private string email;

        protected Employee(int ssNo, string name, string email)
        {
            if (ssNo <= 0) throw new ArgumentException("Номер соцстрахования должен быть положительным");
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Имя не может быть пустым");
            this.ssNo = ssNo;
            this.name = name;
            this.email = email;
            counter++;
        }

        public int SsNo { get { return ssNo; } }
        public string Name { get { return name; } set { name = value; } }
        public string Email { get { return email; } set { email = value; } }

        /// <summary>Сколько сотрудников создано.</summary>
        public static int GetCounter() { return counter; }

        /// <summary>Роль сотрудника (реализуется в наследниках).</summary>
        public abstract string GetRole();

        public virtual string GetInfo()
        {
            return string.Format("[{0}] {1} <{2}> — {3}", ssNo, name, email, GetRole());
        }

        public override string ToString() { return GetInfo(); }
    }

    /// <summary>Административный сотрудник.</summary>
    public class AdministrativeEmployee : Employee
    {
        public AdministrativeEmployee(int ssNo, string name, string email) : base(ssNo, name, email) { }

        public override string GetRole() { return "административный сотрудник"; }
    }

    /// <summary>Научный сотрудник: работает в одном или нескольких институтах и участвует в проектах.</summary>
    public class ResearchAssociate : Employee
    {
        private string fieldOfStudy;
        private readonly List<Institute> institutes = new List<Institute>();
        private readonly List<Participation> participations = new List<Participation>();

        public ResearchAssociate(int ssNo, string name, string email, string fieldOfStudy)
            : base(ssNo, name, email)
        {
            this.fieldOfStudy = fieldOfStudy;
        }

        public string FieldOfStudy { get { return fieldOfStudy; } set { fieldOfStudy = value; } }
        public IList<Institute> Institutes { get { return institutes.AsReadOnly(); } }
        public IList<Participation> Participations { get { return participations.AsReadOnly(); } }

        /// <summary>Включить сотрудника в институт (агрегация 1..* — 1..*).</summary>
        public void JoinInstitute(Institute institute)
        {
            if (institute == null) throw new ArgumentNullException("institute");
            if (institutes.Contains(institute)) return;
            institutes.Add(institute);
            institute.AddMember(this);
        }

        /// <summary>Зарегистрировать участие в проекте с указанным числом часов.</summary>
        public Participation Participate(Project project, int hours)
        {
            if (project == null) throw new ArgumentNullException("project");
            Participation existing = participations.FirstOrDefault(p => p.Project == project);
            if (hours <= 0) throw new ArgumentException("число часов должно быть положительным");
            if (existing != null) { existing.AddHours(hours); return existing; }
            Participation participation = new Participation(this, project, hours);
            participations.Add(participation);
            project.AddParticipation(participation);
            return participation;
        }

        /// <summary>Суммарные часы во всех проектах.</summary>
        public int GetTotalProjectHours() { return participations.Sum(p => p.Hours); }

        public override string GetRole() { return "научный сотрудник (" + fieldOfStudy + ")"; }
    }

    /// <summary>Преподаватель — научный сотрудник, читающий курсы.</summary>
    public class Lecturer : ResearchAssociate
    {
        private readonly List<Course> courses = new List<Course>();

        public Lecturer(int ssNo, string name, string email, string fieldOfStudy)
            : base(ssNo, name, email, fieldOfStudy) { }

        public IList<Course> Courses { get { return courses.AsReadOnly(); } }

        /// <summary>Назначить преподавателя на курс.</summary>
        public void Teach(Course course)
        {
            if (course == null) throw new ArgumentNullException("course");
            if (courses.Contains(course)) return;
            courses.Add(course);
            course.AddLecturer(this);
        }

        /// <summary>Учебная нагрузка в часах.</summary>
        public float GetTeachingHours() { return courses.Sum(c => c.Hours); }

        public override string GetRole() { return "преподаватель (" + FieldOfStudy + ")"; }
    }
}
