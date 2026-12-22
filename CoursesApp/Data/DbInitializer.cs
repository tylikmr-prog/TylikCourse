using CoursesApp.Models;
using CoursesApp.Services;
using Microsoft.EntityFrameworkCore;

namespace CoursesApp.Data;

/// <summary>
/// Автоматически применяет миграции и создаёт стартовые данные при первом запуске.
/// </summary>
public static class DbInitializer
{
    public static void Initialize()
    {
        using var context = new AppDbContext();
        context.Database.Migrate();

        if (!context.Admins.Any())
        {
            context.Admins.Add(new Admin
            {
                FullName = "Администратор",
                Login = "admin",
                PasswordHash = PasswordHasher.Hash("123"),
                Role = AdminRoles.SuperAdmin
            });
            context.SaveChanges();
        }

        // Демо-данные добавляются только в полностью пустую базу.
        if (context.Teachers.Any() ||
            context.Courses.Any() ||
            context.Students.Any() ||
            context.Groups.Any() ||
            context.Classrooms.Any())
        {
            return;
        }

        SeedDemoData(context);
    }

    private static void SeedDemoData(AppDbContext context)
    {
        var admin = context.Admins.Single(a => a.Login == "admin");

        var petrov = new Teacher
        {
            FullName = "Петров Пётр Петрович",
            Login = "teacher",
            PasswordHash = PasswordHasher.Hash("123")
        };

        var sidorova = new Teacher
        {
            FullName = "Сидорова Анна Сергеевна",
            Login = "teacher2",
            PasswordHash = PasswordHasher.Hash("123")
        };

        var csharpCourse = new Course
        {
            CourseName = "Основы C#",
            Description = "Синтаксис языка, ООП, коллекции и практические задания.",
            DurationHours = 72
        };

        var wpfCourse = new Course
        {
            CourseName = "WPF и MVVM",
            Description = "XAML, привязки, команды и архитектура WPF-приложений.",
            DurationHours = 60
        };

        var sqlCourse = new Course
        {
            CourseName = "Базы данных и SQL",
            Description = "Проектирование схем,SQL-запросы и Entity Framework Core.",
            DurationHours = 48
        };

        var pythonCourse = new Course
        {
            CourseName = "Python: от основ к практике",
            Description = "Синтаксис Python, коллекции, функции, ООП, работа с файлами и популярными библиотеками.",
            DurationHours = 64
        };

        var javaCourse = new Course
        {
            CourseName = "Java-разработка",
            Description = "ООП, коллекции, многопоточность, работа с базами данных и основы backend-разработки.",
            DurationHours = 72
        };

        var webCourse = new Course
        {
            CourseName = "Веб-разработка: HTML, CSS, JavaScript",
            Description = "Вёрстка страниц, адаптивный дизайн, DOM, события и интерактивность на JavaScript.",
            DurationHours = 60
        };

        var algorithmsCourse = new Course
        {
            CourseName = "Алгоритмы и структуры данных",
            Description = "Сложность алгоритмов, списки, деревья, графы, сортировки и поиск.",
            DurationHours = 54
        };

        var securityCourse = new Course
        {
            CourseName = "Кибербезопасность",
            Description = "Основы информационной безопасности, безопасность веб-приложений, OWASP и шифрование.",
            DurationHours = 40
        };

        var devOpsCourse = new Course
        {
            CourseName = "DevOps: Git, Docker и CI/CD",
            Description = "Git, контейнеризация, Docker Compose, основы CI/CD и автоматизации сборки.",
            DurationHours = 48
        };

        var room101 = new Classroom { RoomNumber = "101", Capacity = 24, Floor = 1 };
        var room203 = new Classroom { RoomNumber = "203", Capacity = 16, Floor = 2 };
        var room305 = new Classroom { RoomNumber = "305", Capacity = 12, Floor = 3 };

        var groupCsharp = new Group
        {
            GroupName = "C#-2026",
            Course = csharpCourse,
            CuratorTeacher = petrov,
            StartDate = new DateTime(2026, 9, 1),
            EndDate = new DateTime(2027, 1, 31)
        };

        var groupWpf = new Group
        {
            GroupName = "WPF-2026",
            Course = wpfCourse,
            CuratorTeacher = sidorova,
            StartDate = new DateTime(2026, 9, 15),
            EndDate = new DateTime(2027, 2, 15)
        };

        var groupSql = new Group
        {
            GroupName = "SQL-2026",
            Course = sqlCourse,
            CuratorTeacher = petrov,
            StartDate = new DateTime(2026, 10, 1),
            EndDate = new DateTime(2027, 2, 28)
        };

        var oldGroupCsharp = new Group
        {
            GroupName = "C#-2025",
            Course = csharpCourse,
            CuratorTeacher = petrov,
            StartDate = new DateTime(2025, 9, 1),
            EndDate = new DateTime(2026, 6, 30)
        };

        var ivanov = new Student
        {
            FullName = "Иванов Иван Иванович",
            BirthYear = 2005,
            EnrollmentDate = new DateTime(2026, 9, 1),
            Group = groupCsharp,
            Login = "student",
            PasswordHash = PasswordHasher.Hash("123")
        };

        var smirnova = new Student
        {
            FullName = "Смирнова Мария Алексеевна",
            BirthYear = 2004,
            EnrollmentDate = new DateTime(2026, 9, 15),
            Group = groupWpf,
            Login = "student2",
            PasswordHash = PasswordHasher.Hash("123")
        };

        var kuznetsov = new Student
        {
            FullName = "Кузнецов Алексей Дмитриевич",
            BirthYear = 2006,
            EnrollmentDate = new DateTime(2026, 12, 1),
            Login = "student3",
            PasswordHash = PasswordHasher.Hash("123")
        };

        var sokolova = new Student
        {
            FullName = "Соколова Екатерина Ильинична",
            BirthYear = 2005,
            EnrollmentDate = new DateTime(2026, 10, 1),
            Group = groupSql,
            Login = "student4",
            PasswordHash = PasswordHasher.Hash("123")
        };

        var orlov = new Student
        {
            FullName = "Орлов Никита Владимирович",
            BirthYear = 2003,
            EnrollmentDate = new DateTime(2025, 9, 1),
            CompletionDate = new DateTime(2026, 6, 30),
            Group = oldGroupCsharp,
            Login = "student5",
            PasswordHash = PasswordHasher.Hash("123")
        };

        context.Teachers.AddRange(petrov, sidorova);
        context.Courses.AddRange(
            csharpCourse,
            wpfCourse,
            sqlCourse,
            pythonCourse,
            javaCourse,
            webCourse,
            algorithmsCourse,
            securityCourse,
            devOpsCourse);
        context.Classrooms.AddRange(room101, room203, room305);
        context.Groups.AddRange(groupCsharp, groupWpf, groupSql, oldGroupCsharp);
        context.Students.AddRange(ivanov, smirnova, kuznetsov, sokolova, orlov);

        context.TeacherCourses.AddRange(
            new TeacherCourse { Teacher = petrov, Course = csharpCourse },
            new TeacherCourse { Teacher = petrov, Course = sqlCourse },
            new TeacherCourse { Teacher = sidorova, Course = wpfCourse });

        context.Schedule.AddRange(
            new Schedule
            {
                Group = groupCsharp,
                Teacher = petrov,
                Classroom = room101,
                DayOfWeek = Weekdays.Monday,
                StartTime = new TimeSpan(9, 0, 0),
                EndTime = new TimeSpan(10, 30, 0),
                CreatedByAdmin = admin
            },
            new Schedule
            {
                Group = groupCsharp,
                Teacher = petrov,
                Classroom = room203,
                DayOfWeek = Weekdays.Wednesday,
                StartTime = new TimeSpan(11, 0, 0),
                EndTime = new TimeSpan(12, 30, 0),
                CreatedByAdmin = admin
            },
            new Schedule
            {
                Group = groupWpf,
                Teacher = sidorova,
                Classroom = room203,
                DayOfWeek = Weekdays.Tuesday,
                StartTime = new TimeSpan(10, 0, 0),
                EndTime = new TimeSpan(11, 30, 0),
                CreatedByAdmin = admin
            },
            new Schedule
            {
                Group = groupWpf,
                Teacher = sidorova,
                Classroom = room305,
                DayOfWeek = Weekdays.Thursday,
                StartTime = new TimeSpan(14, 0, 0),
                EndTime = new TimeSpan(15, 30, 0),
                CreatedByAdmin = admin
            },
            new Schedule
            {
                Group = groupSql,
                Teacher = petrov,
                Classroom = room203,
                DayOfWeek = Weekdays.Friday,
                StartTime = new TimeSpan(9, 0, 0),
                EndTime = new TimeSpan(10, 30, 0),
                CreatedByAdmin = admin
            });

        context.Certificates.Add(new Certificate
        {
            CertificateNumber = "CERT-2026-0001",
            Student = orlov,
            Course = csharpCourse,
            IssueDate = new DateTime(2026, 7, 1),
            IssuedByAdmin = admin,
            Status = CertificateStatuses.Issued
        });

        context.SaveChanges();
    }
}
