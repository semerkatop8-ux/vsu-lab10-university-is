# Диаграмма классов, полученная обратным проектированием

Сгенерировано автоматически программой `tools/ReverseEngineer.cs` по сборке `bin/UniversityIS.exe` (System.Reflection).

```mermaid
classDiagram
  class AdministrativeEmployee {
    +GetRole() string
  }
  class Course {
    -name : string
    -id : int
    -hours : float
    +AddLecturer(l: Lecturer) void
  }
  class Employee {
    <<abstract>>
    -ssNo : int
    -name : string
    -email : string
    -counter : int$
    +GetCounter() int$
    +GetRole() string*
    +GetInfo() string
    +ToString() string
  }
  class Faculty {
    -name : string
    +AddInstitute(instituteName: string, address: string) Institute
    +SetDean(employee: Employee) void
    +IsHeadedBy(employee: Employee) bool
    +GetStaffCount() int
  }
  class Institute {
    -name : string
    -address : string
    +AddMember(ra: ResearchAssociate) void
  }
  class Lecturer {
    +Teach(course: Course) void
    +GetTeachingHours() float
    +GetRole() string
  }
  class Participation {
    -hours : int
    +AddHours(extra: int) void
  }
  class Project {
    -name : string
    -start : DateTime
    -end : DateTime
    +AddParticipation(p: Participation) void
    +GetTotalHours() int
    +GetStatus(date: DateTime) ProjectStatus
    +GetDurationDays() int
  }
  class ProjectStatus {
    <<enumeration>>
    Planned
    Active
    Finished
  }
  class ResearchAssociate {
    -fieldOfStudy : string
    +JoinInstitute(institute: Institute) void
    +Participate(project: Project, hours: int) Participation
    +GetTotalProjectHours() int
    +GetRole() string
  }
  class University {
    -name : string
    +AddFaculty(facultyName: string) Faculty
    +RegisterEmployee(e: Employee) void
    +FindEmployee(ssNo: int) Employee
    +FindFaculty(facultyName: string) Faculty
    +FindFacultyHeadedBy(employee: Employee) Faculty
    +AddProject(projectName: string, start: DateTime, end: DateTime) Project
    +FindProject(projectName: string) Project
    +AddCourse(courseName: string, id: int, hours: float) Course
    +FindCourse(id: int) Course
    +FindInstitute(instituteName: string) Institute
  }
  Course --> "*" Lecturer : lecturers
  Employee <|-- AdministrativeEmployee
  Employee <|-- ResearchAssociate
  Faculty --> "*" Institute : institutes
  Faculty --> "0..1" Employee : dean
  Institute --> "*" ResearchAssociate : members
  Institute --> "0..1" Faculty : faculty
  Lecturer --> "*" Course : courses
  Participation --> "0..1" Project : project
  Participation --> "0..1" ResearchAssociate : employee
  Project --> "*" Participation : participations
  ResearchAssociate <|-- Lecturer
  ResearchAssociate --> "*" Institute : institutes
  ResearchAssociate --> "*" Participation : participations
  University --> "*" Course : courses
  University --> "*" Employee : employees
  University --> "*" Faculty : faculties
  University --> "*" Project : projects
```
