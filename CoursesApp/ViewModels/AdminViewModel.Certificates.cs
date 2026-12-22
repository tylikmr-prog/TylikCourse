using System.Collections.ObjectModel;
using CoursesApp.Data;
using CoursesApp.Helpers;
using CoursesApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CoursesApp.ViewModels;

public sealed partial class AdminViewModel
{
    private CertificateRow? _selectedCertificate;
    private StudentRow? _selectedStudentForCertificate;

    public ObservableCollection<CertificateRow> Certificates { get; } = new();

    public CertificateRow? SelectedCertificate
    {
        get => _selectedCertificate;
        set
        {
            if (SetProperty(ref _selectedCertificate, value))
            {
                RefreshCommands();
            }
        }
    }

    public StudentRow? SelectedStudentForCertificate
    {
        get => _selectedStudentForCertificate;
        set
        {
            if (SetProperty(ref _selectedStudentForCertificate, value))
            {
                RefreshCommands();
            }
        }
    }

    public RelayCommand IssueCertificateCommand { get; private set; } = null!;
    public RelayCommand ToggleCertificateStatusCommand { get; private set; } = null!;

    private void InitializeCertificateCommands()
    {
        IssueCertificateCommand = new RelayCommand(
            _ => IssueCertificate(),
            _ => SelectedStudentForCertificate is not null);

        ToggleCertificateStatusCommand = new RelayCommand(
            _ => ToggleCertificateStatus(),
            _ => SelectedCertificate is not null);
    }

    private void LoadCertificates()
    {
        var selectedId = SelectedCertificate?.CertificateId;

        using var context = new AppDbContext();

        var rows = context.Certificates
            .AsNoTracking()
            .OrderByDescending(c => c.IssueDate)
            .ThenBy(c => c.CertificateNumber)
            .Select(c => new CertificateRow
            {
                CertificateId = c.CertificateId,
                CertificateNumber = c.CertificateNumber,
                StudentId = c.StudentId,
                StudentName = c.Student.FullName,
                CourseId = c.CourseId,
                CourseName = c.Course.CourseName,
                IssueDate = c.IssueDate,
                IssuedBy = c.IssuedByAdmin.FullName,
                Status = c.Status
            })
            .ToList();

        Certificates.Clear();
        foreach (var row in rows)
        {
            Certificates.Add(row);
        }

        SelectedCertificate = Certificates.FirstOrDefault(c => c.CertificateId == selectedId);
    }

    private void IssueCertificate()
    {
        if (SelectedStudentForCertificate is null)
        {
            return;
        }

        try
        {
            using var context = new AppDbContext();

            var student = context.Students
                .AsNoTracking()
                .Where(s => s.StudentId == SelectedStudentForCertificate.StudentId)
                .Select(s => new
                {
                    s.StudentId,
                    s.FullName,
                    CourseId = s.Group != null ? (int?)s.Group.CourseId : null,
                    CourseName = s.Group != null ? s.Group.Course.CourseName : null
                })
                .FirstOrDefault();

            if (student is null)
            {
                SetStatus("Студент не найден.", true);
                LoadStudents();
                return;
            }

            if (!student.CourseId.HasValue)
            {
                SetStatus("Сначала распределите студента в группу — курс определяется по группе.", true);
                return;
            }

            var alreadyExists = context.Certificates.Any(c =>
                c.StudentId == student.StudentId &&
                c.CourseId == student.CourseId.Value);

            if (alreadyExists)
            {
                SetStatus("Сертификат по этому курсу уже существует. Его можно отозвать или восстановить.", true);
                return;
            }

            var nextId = (context.Certificates.Any() ? context.Certificates.Max(c => c.CertificateId) : 0) + 1;
            var number = $"CERT-{DateTime.Today.Year}-{nextId:D4}";

            while (context.Certificates.Any(c => c.CertificateNumber == number))
            {
                nextId++;
                number = $"CERT-{DateTime.Today.Year}-{nextId:D4}";
            }

            var certificate = new Certificate
            {
                CertificateNumber = number,
                StudentId = student.StudentId,
                CourseId = student.CourseId.Value,
                IssueDate = DateTime.Today,
                IssuedByAdminId = _session.Id,
                Status = CertificateStatuses.Issued
            };

            context.Certificates.Add(certificate);
            context.SaveChanges();

            LoadCertificates();
            SelectedCertificate = Certificates.FirstOrDefault(c => c.CertificateId == certificate.CertificateId);
            LoadOverview();

            SetStatus($"Сертификат {number} выдан студенту «{student.FullName}» по курсу «{student.CourseName}».", false);
        }
        catch (Exception ex)
        {
            HandleException(ex, "выдать сертификат");
        }
    }

    private void ToggleCertificateStatus()
    {
        if (SelectedCertificate is null)
        {
            return;
        }

        try
        {
            using var context = new AppDbContext();

            var certificate = context.Certificates.FirstOrDefault(c => c.CertificateId == SelectedCertificate.CertificateId);
            if (certificate is null)
            {
                SetStatus("Сертификат не найден.", true);
                LoadCertificates();
                return;
            }

            certificate.Status = certificate.Status == CertificateStatuses.Issued
                ? CertificateStatuses.Revoked
                : CertificateStatuses.Issued;

            context.SaveChanges();

            LoadCertificates();
            SelectedCertificate = Certificates.FirstOrDefault(c => c.CertificateId == certificate.CertificateId);
            LoadOverview();

            SetStatus(
                certificate.Status == CertificateStatuses.Revoked
                    ? "Сертификат отозван."
                    : "Сертификат восстановлен.",
                false);
        }
        catch (Exception ex)
        {
            HandleException(ex, "изменить статус сертификата");
        }
    }
}
