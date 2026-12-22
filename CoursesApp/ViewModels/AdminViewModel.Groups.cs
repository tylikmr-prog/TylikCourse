using System.Collections.ObjectModel;
using CoursesApp.Data;
using CoursesApp.Helpers;
using CoursesApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CoursesApp.ViewModels;

public sealed partial class AdminViewModel
{
    private string _newGroupName = string.Empty;
    private GroupRow? _selectedGroup;
    private CourseRow? _selectedCourseForNewGroup;
    private TeacherRow? _selectedTeacherForNewGroup;
    private DateTime? _newGroupStartDate = DateTime.Today;
    private DateTime? _newGroupEndDate = DateTime.Today.AddMonths(4);

    public ObservableCollection<GroupRow> Groups { get; } = new();

    public GroupRow? SelectedGroup
    {
        get => _selectedGroup;
        set
        {
            if (SetProperty(ref _selectedGroup, value))
            {
                RefreshCommands();
            }
        }
    }

    public string NewGroupName
    {
        get => _newGroupName;
        set
        {
            if (SetProperty(ref _newGroupName, value))
            {
                RefreshCommands();
            }
        }
    }

    public CourseRow? SelectedCourseForNewGroup
    {
        get => _selectedCourseForNewGroup;
        set
        {
            if (SetProperty(ref _selectedCourseForNewGroup, value))
            {
                RefreshCommands();
            }
        }
    }

    public TeacherRow? SelectedTeacherForNewGroup
    {
        get => _selectedTeacherForNewGroup;
        set
        {
            if (SetProperty(ref _selectedTeacherForNewGroup, value))
            {
                RefreshCommands();
            }
        }
    }

    public DateTime? NewGroupStartDate
    {
        get => _newGroupStartDate;
        set
        {
            if (SetProperty(ref _newGroupStartDate, value))
            {
                RefreshCommands();
            }
        }
    }

    public DateTime? NewGroupEndDate
    {
        get => _newGroupEndDate;
        set
        {
            if (SetProperty(ref _newGroupEndDate, value))
            {
                RefreshCommands();
            }
        }
    }

    public RelayCommand CreateGroupCommand { get; private set; } = null!;
    public RelayCommand DeleteGroupCommand { get; private set; } = null!;

    private void InitializeGroupCommands()
    {
        CreateGroupCommand = new RelayCommand(_ => CreateGroup(), _ => CanCreateGroup());
        DeleteGroupCommand = new RelayCommand(_ => DeleteGroup(), _ => SelectedGroup is not null);
    }

    private void LoadGroups()
    {
        var selectedId = SelectedGroup?.GroupId;

        using var context = new AppDbContext();

        var rows = context.Groups
            .AsNoTracking()
            .OrderBy(g => g.GroupName)
            .Select(g => new GroupRow
            {
                GroupId = g.GroupId,
                GroupName = g.GroupName,
                CourseName = g.Course.CourseName,
                CuratorName = g.CuratorTeacher.FullName,
                StudentsCount = g.Students.Count,
                StartDate = g.StartDate,
                EndDate = g.EndDate
            })
            .ToList();

        Groups.Clear();
        foreach (var row in rows)
        {
            Groups.Add(row);
        }

        SelectedGroup = Groups.FirstOrDefault(g => g.GroupId == selectedId);
    }

    private bool CanCreateGroup() =>
        !string.IsNullOrWhiteSpace(NewGroupName) &&
        SelectedCourseForNewGroup is not null &&
        SelectedTeacherForNewGroup is not null &&
        NewGroupStartDate.HasValue &&
        NewGroupEndDate.HasValue &&
        NewGroupEndDate.Value >= NewGroupStartDate.Value;

    private void CreateGroup()
    {
        if (!CanCreateGroup())
        {
            SetStatus("Заполните название, курс, преподавателя и корректные даты группы.", true);
            return;
        }

        try
        {
            using var context = new AppDbContext();

            var name = NewGroupName.Trim();

            if (context.Groups.Any(g => g.GroupName == name))
            {
                SetStatus("Группа с таким названием уже существует.", true);
                return;
            }

            var teacherTeachesCourse = context.TeacherCourses.Any(tc =>
                tc.TeacherId == SelectedTeacherForNewGroup!.TeacherId &&
                tc.CourseId == SelectedCourseForNewGroup!.CourseId);

            if (!teacherTeachesCourse)
            {
                SetStatus("Преподаватель не назначен на выбранный курс. Сначала назначьте курс во вкладке «Преподаватели».", true);
                return;
            }

            var group = new Group
            {
                GroupName = name,
                CourseId = SelectedCourseForNewGroup!.CourseId,
                CuratorTeacherId = SelectedTeacherForNewGroup!.TeacherId,
                StartDate = NewGroupStartDate!.Value.Date,
                EndDate = NewGroupEndDate!.Value.Date
            };

            context.Groups.Add(group);
            context.SaveChanges();

            NewGroupName = string.Empty;
            SelectedCourseForNewGroup = null;
            SelectedTeacherForNewGroup = null;

            LoadGroups();
            SelectedGroup = Groups.FirstOrDefault(g => g.GroupId == group.GroupId);
            LoadOverview();

            SetStatus($"Группа «{group.GroupName}» создана.", false);
        }
        catch (Exception ex)
        {
            HandleException(ex, "создать группу");
        }
    }

    private void DeleteGroup()
    {
        if (SelectedGroup is null)
        {
            return;
        }

        if (!Confirm($"Удалить группу «{SelectedGroup.GroupName}»? Расписание группы будет удалено, а студенты останутся без группы."))
        {
            return;
        }

        try
        {
            using var context = new AppDbContext();

            var entity = context.Groups.FirstOrDefault(g => g.GroupId == SelectedGroup.GroupId);
            if (entity is null)
            {
                SetStatus("Группа уже удалена.", true);
                LoadGroups();
                return;
            }

            context.Groups.Remove(entity);
            context.SaveChanges();

            SelectedGroup = null;
            LoadGroups();
            LoadStudents();
            LoadSchedule();
            LoadOverview();

            SetStatus("Группа удалена.", false);
        }
        catch (Exception ex)
        {
            HandleException(ex, "удалить группу");
        }
    }
}
