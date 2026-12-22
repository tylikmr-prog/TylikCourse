using CoursesApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CoursesApp.Data;

/// <summary>
/// Контекст данных приложения. Один экземпляр создаётся на одну операцию
/// (короткоживущий using-контекст), поэтому DbChangeTracker не растёт.
/// </summary>
public sealed class AppDbContext : DbContext
{
    /// <summary>
    /// Строка подключения по умолчанию. Имя базы — TilikCourse.
    /// Для локального SQL Server с самоподписанным сертификатом включён TrustServerCertificate.
    /// </summary>
    public const string DefaultConnectionString =
        "Server=localhost;Database=TilikCourse;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True;";

    public static string ConnectionString =>
        Environment.GetEnvironmentVariable("COURSESAPP_CONNECTION") is { Length: > 0 } custom
            ? custom
            : DefaultConnectionString;

    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Admin> Admins => Set<Admin>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Classroom> Classrooms => Set<Classroom>();
    public DbSet<Group> Groups => Set<Group>();
    public DbSet<Schedule> Schedule => Set<Schedule>();
    public DbSet<Certificate> Certificates => Set<Certificate>();
    public DbSet<TeacherCourse> TeacherCourses => Set<TeacherCourse>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(ConnectionString);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureAdmin(modelBuilder);
        ConfigureStudent(modelBuilder);
        ConfigureTeacher(modelBuilder);
        ConfigureCourse(modelBuilder);
        ConfigureClassroom(modelBuilder);
        ConfigureGroup(modelBuilder);
        ConfigureSchedule(modelBuilder);
        ConfigureCertificate(modelBuilder);
        ConfigureTeacherCourse(modelBuilder);
    }

    private static void ConfigureAdmin(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Admin>(entity =>
        {
            entity.ToTable("admins", table =>
                table.HasCheckConstraint("CK_admins_role", "[role] IN (N'admin', N'superadmin')"));

            entity.HasKey(e => e.AdminId);
            entity.Property(e => e.AdminId).HasColumnName("admin_id");
            entity.Property(e => e.FullName).HasColumnName("full_name").HasMaxLength(150).IsRequired();
            entity.Property(e => e.Login).HasColumnName("login").HasMaxLength(50).IsRequired();
            entity.Property(e => e.PasswordHash).HasColumnName("password_hash").HasMaxLength(255).IsRequired();
            entity.Property(e => e.Role).HasColumnName("role").HasMaxLength(20).IsRequired();

            entity.HasIndex(e => e.Login).IsUnique();
        });
    }

    private static void ConfigureStudent(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Student>(entity =>
        {
            entity.ToTable("students", table =>
            {
                table.HasCheckConstraint("CK_students_birth_year", "[birth_year] BETWEEN 1900 AND 2100");
            });

            entity.HasKey(e => e.StudentId);
            entity.Property(e => e.StudentId).HasColumnName("student_id");
            entity.Property(e => e.FullName).HasColumnName("full_name").HasMaxLength(150).IsRequired();
            entity.Property(e => e.BirthYear).HasColumnName("birth_year");
            entity.Property(e => e.EnrollmentDate).HasColumnName("enrollment_date").HasColumnType("date");
            entity.Property(e => e.CompletionDate).HasColumnName("completion_date").HasColumnType("date");
            entity.Property(e => e.GroupId).HasColumnName("group_id");
            entity.Property(e => e.Login).HasColumnName("login").HasMaxLength(50).IsRequired();
            entity.Property(e => e.PasswordHash).HasColumnName("password_hash").HasMaxLength(255).IsRequired();

            entity.HasIndex(e => e.Login).IsUnique();

            // Студент может быть ещё не распределён в группу.
            entity.HasOne(e => e.Group)
                .WithMany(g => g.Students)
                .HasForeignKey(e => e.GroupId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }

    private static void ConfigureTeacher(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.ToTable("teachers");

            entity.HasKey(e => e.TeacherId);
            entity.Property(e => e.TeacherId).HasColumnName("teacher_id");
            entity.Property(e => e.FullName).HasColumnName("full_name").HasMaxLength(150).IsRequired();
            entity.Property(e => e.Login).HasColumnName("login").HasMaxLength(50).IsRequired();
            entity.Property(e => e.PasswordHash).HasColumnName("password_hash").HasMaxLength(255).IsRequired();

            entity.HasIndex(e => e.Login).IsUnique();
        });
    }

    private static void ConfigureCourse(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Course>(entity =>
        {
            entity.ToTable("courses", table =>
                table.HasCheckConstraint("CK_courses_duration", "[duration_hours] > 0"));

            entity.HasKey(e => e.CourseId);
            entity.Property(e => e.CourseId).HasColumnName("course_id");
            entity.Property(e => e.CourseName).HasColumnName("course_name").HasMaxLength(200).IsRequired();
            entity.Property(e => e.Description).HasColumnName("description").HasColumnType("nvarchar(max)").IsRequired();
            entity.Property(e => e.DurationHours).HasColumnName("duration_hours");

            entity.HasIndex(e => e.CourseName).IsUnique();
        });
    }

    private static void ConfigureClassroom(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Classroom>(entity =>
        {
            entity.ToTable("classrooms", table =>
                table.HasCheckConstraint("CK_classrooms_capacity", "[capacity] > 0"));

            entity.HasKey(e => e.ClassroomId);
            entity.Property(e => e.ClassroomId).HasColumnName("classroom_id");
            entity.Property(e => e.RoomNumber).HasColumnName("room_number").HasMaxLength(20).IsRequired();
            entity.Property(e => e.Capacity).HasColumnName("capacity");
            entity.Property(e => e.Floor).HasColumnName("floor");

            entity.HasIndex(e => new { e.RoomNumber, e.Floor }).IsUnique();
        });
    }

    private static void ConfigureGroup(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Group>(entity =>
        {
            entity.ToTable("groups", table =>
                table.HasCheckConstraint("CK_groups_dates", "[end_date] >= [start_date]"));

            entity.HasKey(e => e.GroupId);
            entity.Property(e => e.GroupId).HasColumnName("group_id");
            entity.Property(e => e.GroupName).HasColumnName("group_name").HasMaxLength(100).IsRequired();
            entity.Property(e => e.CourseId).HasColumnName("course_id");
            entity.Property(e => e.CuratorTeacherId).HasColumnName("teacher_id");
            entity.Property(e => e.StartDate).HasColumnName("start_date").HasColumnType("date");
            entity.Property(e => e.EndDate).HasColumnName("end_date").HasColumnType("date");

            entity.HasIndex(e => e.GroupName).IsUnique();

            entity.HasOne(e => e.Course)
                .WithMany(c => c.Groups)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.CuratorTeacher)
                .WithMany(t => t.CuratedGroups)
                .HasForeignKey(e => e.CuratorTeacherId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureSchedule(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Schedule>(entity =>
        {
            entity.ToTable("schedule", table =>
            {
                table.HasCheckConstraint(
                    "CK_schedule_day",
                    "[day_of_week] IN (N'Пн', N'Вт', N'Ср', N'Чт', N'Пт', N'Сб')");
                table.HasCheckConstraint("CK_schedule_time", "[end_time] > [start_time]");
            });

            entity.HasKey(e => e.ScheduleId);
            entity.Property(e => e.ScheduleId).HasColumnName("schedule_id");
            entity.Property(e => e.GroupId).HasColumnName("group_id");
            entity.Property(e => e.TeacherId).HasColumnName("teacher_id");
            entity.Property(e => e.ClassroomId).HasColumnName("classroom_id");
            entity.Property(e => e.DayOfWeek).HasColumnName("day_of_week").HasMaxLength(2).IsRequired();
            entity.Property(e => e.StartTime).HasColumnName("start_time").HasColumnType("time(0)");
            entity.Property(e => e.EndTime).HasColumnName("end_time").HasColumnType("time(0)");
            entity.Property(e => e.CreatedByAdminId).HasColumnName("created_by");

            entity.HasOne(e => e.Group)
                .WithMany(g => g.ScheduleEntries)
                .HasForeignKey(e => e.GroupId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Teacher)
                .WithMany(t => t.ScheduleEntries)
                .HasForeignKey(e => e.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Classroom)
                .WithMany(c => c.ScheduleEntries)
                .HasForeignKey(e => e.ClassroomId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.CreatedByAdmin)
                .WithMany(a => a.CreatedScheduleEntries)
                .HasForeignKey(e => e.CreatedByAdminId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureCertificate(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Certificate>(entity =>
        {
            entity.ToTable("certificates", table =>
                table.HasCheckConstraint("CK_certificates_status", "[status] IN (N'выдан', N'отозван')"));

            entity.HasKey(e => e.CertificateId);
            entity.Property(e => e.CertificateId).HasColumnName("certificate_id");
            entity.Property(e => e.CertificateNumber).HasColumnName("certificate_number").HasMaxLength(50).IsRequired();
            entity.Property(e => e.StudentId).HasColumnName("student_id");
            entity.Property(e => e.CourseId).HasColumnName("course_id");
            entity.Property(e => e.IssueDate).HasColumnName("issue_date").HasColumnType("date");
            entity.Property(e => e.IssuedByAdminId).HasColumnName("issued_by");
            entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(20).IsRequired();

            entity.HasIndex(e => e.CertificateNumber).IsUnique();
            entity.HasIndex(e => new { e.StudentId, e.CourseId }).IsUnique();

            entity.HasOne(e => e.Student)
                .WithMany(s => s.Certificates)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Course)
                .WithMany(c => c.Certificates)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.IssuedByAdmin)
                .WithMany(a => a.IssuedCertificates)
                .HasForeignKey(e => e.IssuedByAdminId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureTeacherCourse(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TeacherCourse>(entity =>
        {
            entity.ToTable("teacher_courses");

            entity.HasKey(e => new { e.TeacherId, e.CourseId });
            entity.Property(e => e.TeacherId).HasColumnName("teacher_id");
            entity.Property(e => e.CourseId).HasColumnName("course_id");

            entity.HasOne(e => e.Teacher)
                .WithMany(t => t.TeacherCourses)
                .HasForeignKey(e => e.TeacherId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Course)
                .WithMany(c => c.TeacherCourses)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
