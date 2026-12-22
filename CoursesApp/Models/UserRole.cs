namespace CoursesApp.Models;

public enum UserRole
{
    Admin,
    Student,
    Teacher
}

public sealed record UserSession(int Id, string Login, string FullName, UserRole Role);
