using System.Collections.ObjectModel;
using CoursesApp.Data;
using CoursesApp.Helpers;
using CoursesApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CoursesApp.ViewModels;

public sealed partial class AdminViewModel
{
    private ClassroomRow? _selectedClassroom;
    private string _newClassroomNumber = string.Empty;
    private string _newClassroomCapacity = "16";
    private string _newClassroomFloor = "1";

    public ObservableCollection<ClassroomRow> Classrooms { get; } = new();

    public ClassroomRow? SelectedClassroom
    {
        get => _selectedClassroom;
        set
        {
            if (SetProperty(ref _selectedClassroom, value))
            {
                RefreshCommands();
            }
        }
    }

    public string NewClassroomNumber
    {
        get => _newClassroomNumber;
        set
        {
            if (SetProperty(ref _newClassroomNumber, value))
            {
                RefreshCommands();
            }
        }
    }

    public string NewClassroomCapacity
    {
        get => _newClassroomCapacity;
        set
        {
            if (SetProperty(ref _newClassroomCapacity, value))
            {
                RefreshCommands();
            }
        }
    }

    public string NewClassroomFloor
    {
        get => _newClassroomFloor;
        set
        {
            if (SetProperty(ref _newClassroomFloor, value))
            {
                RefreshCommands();
            }
        }
    }

    public RelayCommand CreateClassroomCommand { get; private set; } = null!;
    public RelayCommand DeleteClassroomCommand { get; private set; } = null!;

    private void InitializeClassroomCommands()
    {
        CreateClassroomCommand = new RelayCommand(_ => CreateClassroom(), _ => CanCreateClassroom());
        DeleteClassroomCommand = new RelayCommand(_ => DeleteClassroom(), _ => SelectedClassroom is not null);
    }

    private void LoadClassrooms()
    {
        var selectedId = SelectedClassroom?.ClassroomId;

        using var context = new AppDbContext();

        var rows = context.Classrooms
            .AsNoTracking()
            .OrderBy(c => c.Floor)
            .ThenBy(c => c.RoomNumber)
            .Select(c => new ClassroomRow
            {
                ClassroomId = c.ClassroomId,
                RoomNumber = c.RoomNumber,
                Capacity = c.Capacity,
                Floor = c.Floor,
                LessonsCount = c.ScheduleEntries.Count
            })
            .ToList();

        Classrooms.Clear();
        foreach (var row in rows)
        {
            Classrooms.Add(row);
        }

        SelectedClassroom = Classrooms.FirstOrDefault(c => c.ClassroomId == selectedId);
    }

    private bool CanCreateClassroom() =>
        !string.IsNullOrWhiteSpace(NewClassroomNumber) &&
        int.TryParse(NewClassroomCapacity, out var capacity) &&
        capacity > 0 &&
        int.TryParse(NewClassroomFloor, out var floor) &&
        floor >= -2 &&
        floor <= 200;

    private void CreateClassroom()
    {
        if (!CanCreateClassroom())
        {
            SetStatus("Укажите номер аудитории, вместимость > 0 и корректный этаж.", true);
            return;
        }

        try
        {
            var roomNumber = NewClassroomNumber.Trim();
            var capacity = int.Parse(NewClassroomCapacity);
            var floor = int.Parse(NewClassroomFloor);

            using var context = new AppDbContext();

            if (context.Classrooms.Any(c => c.RoomNumber == roomNumber && c.Floor == floor))
            {
                SetStatus("Аудитория с таким номером на этом этаже уже существует.", true);
                return;
            }

            var classroom = new Classroom
            {
                RoomNumber = roomNumber,
                Capacity = capacity,
                Floor = floor
            };

            context.Classrooms.Add(classroom);
            context.SaveChanges();

            NewClassroomNumber = string.Empty;
            NewClassroomCapacity = "16";
            NewClassroomFloor = "1";

            LoadClassrooms();
            SelectedClassroom = Classrooms.FirstOrDefault(c => c.ClassroomId == classroom.ClassroomId);
            LoadOverview();

            SetStatus($"Аудитория {classroom.RoomNumber} добавлена.", false);
        }
        catch (Exception ex)
        {
            HandleException(ex, "добавить аудиторию");
        }
    }

    private void DeleteClassroom()
    {
        if (SelectedClassroom is null)
        {
            return;
        }

        if (!Confirm($"Удалить аудиторию {SelectedClassroom.RoomNumber}?"))
        {
            return;
        }

        try
        {
            using var context = new AppDbContext();

            var classroom = context.Classrooms.FirstOrDefault(c => c.ClassroomId == SelectedClassroom.ClassroomId);
            if (classroom is null)
            {
                SetStatus("Аудитория уже удалена.", true);
                LoadClassrooms();
                return;
            }

            context.Classrooms.Remove(classroom);
            context.SaveChanges();

            LoadClassrooms();
            LoadSchedule();
            LoadOverview();

            SetStatus("Аудитория удалена.", false);
        }
        catch (Exception ex)
        {
            HandleException(ex, "удалить аудиторию (возможно, в ней назначены занятия)");
        }
    }
}
