# TM.Prog — электронная система курсов и сертификации

WPF-приложение на **.NET 10** для управления электронными курсами: студенты, преподаватели, группы, аудитории, расписание и сертификаты.

Проект построен по **MVVM**: View — это `UserControl`, ViewModel не знает о конкретных окнах и страницах, все кнопки работают через `RelayCommand : ICommand`, а данные хранятся в **SQL Server** и доступны через **Entity Framework Core 10**.

![Build](https://github.com/tylikmr-prog/TylikCourse/actions/workflows/build.yml/badge.svg)

## Документация

- [Пояснительная записка (DOCX)](docs/Пояснительная_записка_TM.Prog.docx) — полное описание проекта, базы данных, реализации и вопросов для защиты;
- [Пояснительная записка (PDF)](docs/Пояснительная_записка_TM.Prog.pdf);
- [ER-диаграмма](docs/diagrams/erd.png);
- [Схема слоёв приложения](docs/diagrams/architecture.png).

## Скриншоты

<p align="center">
  <img src="docs/screenshots/login.png" width="49%" alt="Вход в систему" />
  <img src="docs/screenshots/admin-overview.png" width="49%" alt="Панель администратора" />
</p>
<p align="center">
  <img src="docs/screenshots/admin-schedule.png" width="49%" alt="Расписание" />
  <img src="docs/screenshots/student.png" width="49%" alt="Кабинет студента" />
</p>
<p align="center">
  <img src="docs/screenshots/student-new.png" width="49%" alt="Выбор группы новым студентом" />
  <img src="docs/screenshots/teacher.png" width="49%" alt="Кабинет преподавателя" />
</p>

## Стек

- **Windows Presentation Foundation**, `net10.0-windows`;
- **MVVM**: `INotifyPropertyChanged`, `DataBinding`, `UserControl`, `DataTemplate` для ViewModel-first навигации;
- **RelayCommand : ICommand** — все действия кнопок;
- **Entity Framework Core 10.0.16** + **SQL Server**;
- **Миграции EF Core** и автоматическое применение миграций при старте;
- **PBKDF2-SHA256** для паролей (в БД хранится только хэш);
- GitHub Actions CI.

## Быстрый запуск

Требования:

- Windows 10/11;
- .NET 10 SDK;
- запущенная служба SQL Server с локальным экземпляром `localhost` (в проекте проверено на SQL Server 2025 Developer);
- база `TilikCourse` (создаётся автоматически миграцией, если её нет).

```powershell
dotnet restore CoursesApp/CoursesApp.csproj
dotnet run --project CoursesApp/CoursesApp.csproj
```

При первом запуске `DbInitializer.Initialize()`:

1. применяет миграции (`context.Database.Migrate()`);
2. создаёт администратора `admin / 123`;
3. если база пустая, добавляет демонстрационные курсы, группы, преподавателей, студентов, аудитории, расписание и сертификат.

Строка подключения находится в `Data/AppDbContext.cs`:

```text
Server=localhost;Database=TilikCourse;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True;
```

Её можно переопределить переменной окружения `COURSESAPP_CONNECTION` — например, для другого экземпляра SQL Server или имени базы.

> В задании база названа `TilikCoure`; в проекте используется уже созданная база `TilikCourse` (имя из предыдущего шага). Это единственное место, где я трактовал написание как опечатку. При необходимости имя меняется в строке подключения.

## Учётные записи

| Роль | Логин | Пароль | Примечание |
|---|---|---|---|
| Администратор | `admin` | `123` | создаётся автоматически |
| Преподаватель | `teacher` | `123` | Петров Пётр Петрович |
| Преподаватель | `teacher2` | `123` | Сидорова Анна Сергеевна |
| Студент | `student` | `123` | Иванов Иван, группа C#-2026 |
| Студент | `student2` | `123` | Смирнова Мария, группа WPF-2026 |
| Студент | `student3` | `123` | Кузнецов Алексей, **без группы** — для демонстрации записи в группу |
| Студент | `student4` | `123` | Соколова Екатерина, группа SQL-2026 |
| Студент | `student5` | `123` | Орлов Никита, завершил C#-2025, есть сертификат |

### Демо-курсы

В стартовый набор входят девять IT-курсов:

- Основы C#;
- WPF и MVVM;
- Базы данных и SQL;
- Python: от основ к практике;
- Java-разработка;
- Веб-разработка: HTML, CSS, JavaScript;
- Алгоритмы и структуры данных;
- Кибербезопасность;
- DevOps: Git, Docker и CI/CD.

## Возможности

### Администратор

- обзор: количество студентов, преподавателей, групп, курсов, аудиторий, занятий и сертификатов;
- **группы**: просмотр, создание, удаление;
- **студенты**: просмотр, создание, удаление, распределение по группам, завершение/возобновление обучения;
- **преподаватели**: просмотр, создание, удаление, назначение и снятие курсов;
- **курсы**: просмотр, создание, удаление;
- **аудитории**: просмотр, создание, удаление;
- **расписание**: добавление и удаление занятий с проверкой:
  - пересечений по группе, преподавателю и аудитории;
  - вместимости аудитории;
  - того, что преподаватель назначен на курс группы;
- **сертификаты**: выдача, отзыв и восстановление сертификата.

### Студент

- новый студент (без группы) видит список доступных групп и записывается в выбранную;
- после зачисления видит расписание своей группы: день, время, курс, преподавателя, аудиторию;
- видит свои сертификаты.

### Преподаватель

- видит свои курсы и группы, куратором которых он назначен;
- видит расписание своих занятий с группами и аудиториями.

### Регистрация

Студент или преподаватель может создать аккаунт на экране регистрации. Администратор создаётся только автоматически при первом запуске.

## Архитектура

```text
CoursesApp/
├─ Behaviors/        PasswordBoxBehavior (привязка пароля без code-behind)
├─ Data/
│  ├─ AppDbContext.cs           DbContext, OnConfiguring, OnModelCreating
│  ├─ DbInitializer.cs          миграции и стартовые данные
│  └─ ScheduleQueryExtensions.cs сортировка расписания по дням недели
├─ Helpers/          BaseViewModel, RelayCommand, конвертеры
├─ Migrations/       миграции EF Core
├─ Models/           сущности предметной области
├─ Services/         навигация, фабрика ViewModel, хеширование паролей
├─ ViewModels/       ViewModel экранов и проекции строк таблиц
├─ Views/            UserControl-экраны
├─ Themes/Theme.xaml общая тема и стили
├─ App.xaml(.cs)     запуск, миграции, сборка графа зависимостей
└─ MainWindow.xaml   оболочка с ContentControl
```

### MVVM и жизненный цикл экрана

1. `App.OnStartup` создаёт `NavigationService`, `ViewModelFactory` и `MainViewModel`, затем показывает `MainWindow` и вызывает `NavigateToLogin()`.
2. `MainViewModel.CurrentViewModel` привязан к `ContentControl` в `MainWindow`.
3. `DataTemplate` из `App.xaml` сопоставляет тип ViewModel с `UserControl`; WPF сам создаёт View и устанавливает ей `DataContext`.
4. При переходе создаётся новый экземпляр ViewModel, старый освобождается. `AppDbContext` живёт только внутри операции (`using var context = new AppDbContext()`), поэтому ChangeTracker не накапливает объекты между экранами.
5. В code-behind экранов остался только `InitializeComponent()` — обработчиков `Click` нет. Пароль передаётся через attached-свойство `PasswordBoxBehavior.BoundPassword`.

### Шаблоны проектирования

- **Command** — `RelayCommand` реализует `ICommand`, `CanExecute` задаёт условие доступности действия;
- **Factory** — `ViewModelFactory` создаёт ViewModel и внедряет `INavigationService`;
- **Service / Facade** — `NavigationService` скрывает от ViewModel создание экранов и переключение `ContentControl`;
- **Observer** — `INotifyPropertyChanged` в `BaseViewModel` уведомляет Binding об изменении свойств;
- **MVVM** — разделение View, ViewModel и Model/Data.

### LINQ и EF Core

Во ViewModel используется подход «запрос → проекция → `ToList()`»:

```csharp
using var context = new AppDbContext();

var rows = context.Students
    .AsNoTracking()
    .OrderBy(s => s.FullName)
    .Select(s => new StudentRow
    {
        StudentId = s.StudentId,
        FullName = s.FullName,
        GroupName = s.Group != null ? s.Group.GroupName : "не назначена",
        CourseName = s.Group != null ? s.Group.Course.CourseName : "—"
    })
    .ToList();
```

Фильтрация, сортировка и выборка полей выполняются до `ToList()` и транслируются в SQL. `Include` не нужен, потому что навигационные свойства используются внутри проекции. Скалярные запросы (`Count()`, `Any()`) также выполняются на стороне БД.

## База данных

Имя базы: `TilikCourse`. Используется SQL Server 2025 Developer; проект совместим с SQL Server 2019+.

### ER-диаграмма

```mermaid
erDiagram
    admins ||--o{ certificates : "выдаёт"
    admins ||--o{ schedule : "составляет"
    teachers ||--o{ teacher_courses : "ведёт"
    courses ||--o{ teacher_courses : "изучается"
    teachers ||--o{ groups : "курирует"
    courses ||--o{ groups : "включает"
    groups ||--o{ students : "обучает"
    groups ||--o{ schedule : "имеет"
    teachers ||--o{ schedule : "проводит"
    classrooms ||--o{ schedule : "принимает"
    students ||--o{ certificates : "получает"
    courses ||--o{ certificates : "удостоверяет"
```

### Таблицы

| Таблица | Ключевые поля | Связи и ограничения |
|---|---|---|
| `admins` | `admin_id`, `full_name`, `login`, `password_hash`, `role` | `login` UNIQUE; `role IN ('admin','superadmin')` |
| `students` | `student_id`, `full_name`, `birth_year`, `enrollment_date`, `completion_date`, `group_id`, `login`, `password_hash` | `group_id → groups` (SET NULL при удалении группы); `login` UNIQUE; `birth_year` CHECK |
| `teachers` | `teacher_id`, `full_name`, `login`, `password_hash` | `login` UNIQUE |
| `courses` | `course_id`, `course_name`, `description`, `duration_hours` | `course_name` UNIQUE; `duration_hours > 0` |
| `classrooms` | `classroom_id`, `room_number`, `capacity`, `floor` | UNIQUE (`room_number`, `floor`); `capacity > 0` |
| `groups` | `group_id`, `group_name`, `course_id`, `teacher_id`, `start_date`, `end_date` | `course_id → courses`; `teacher_id → teachers`; `group_name` UNIQUE; `end_date >= start_date` |
| `teacher_courses` | `teacher_id`, `course_id` | составной PK; связь M:N |
| `schedule` | `schedule_id`, `group_id`, `teacher_id`, `classroom_id`, `day_of_week`, `start_time`, `end_time`, `created_by` | `group_id → groups` (CASCADE); `teacher_id → teachers`; `classroom_id → classrooms`; `created_by → admins`; CHECK по дню недели и времени |
| `certificates` | `certificate_id`, `certificate_number`, `student_id`, `course_id`, `issue_date`, `issued_by`, `status` | `certificate_number` UNIQUE; UNIQUE (`student_id`, `course_id`); `status IN ('выдан','отозван')`; `student_id → students`; `course_id → courses`; `issued_by → admins` |

### Третья нормальная форма

Относительно схемы из задания сделаны следующие изменения:

1. Убраны `students.course_id` и `schedule.course_id`: курс определяется через `group_id → groups.course_id`, поэтому хранение его ещё и в студенте/занятии создавало транзитивную зависимость.
2. Убраны `courses.teacher_id` и `teachers.course_id`: вместо двух встречных ссылок «курс — один преподаватель» добавлена таблица `teacher_courses` для связи M:N.
3. В `students` и `teachers` добавлены `login` и `password_hash`: без них студент и преподаватель не могли бы войти в свои кабинеты. Это атрибуты учётной записи, а не дублирование данных групп/курсов.
4. В `certificates` оставлен `course_id`: сертификат — исторический документ, и после перевода студента в другую группу курс в уже выданном сертификате меняться не должен.
5. В SQL Server нет типа `ENUM`, поэтому `role`, `status` и `day_of_week` реализованы строками с `CHECK`-ограничениями.
6. Уникальные индексы и внешние ключи описаны через Fluent API в `OnModelCreating`.

## Миграции

Миграции применяются автоматически при старте приложения. Ручные команды:

```powershell
dotnet tool install --global dotnet-ef --version 10.0.16
dotnet ef migrations add <Name> --project CoursesApp/CoursesApp.csproj
dotnet ef database update --project CoursesApp/CoursesApp.csproj
```

В Visual Studio те же действия доступны в Package Manager Console:

```powershell
Add-Migration <Name>
Update-Database
```

Проверка, что модель не разошлась с миграциями:

```powershell
dotnet ef migrations has-pending-model-changes --project CoursesApp/CoursesApp.csproj
```

## CI

Workflow `.github/workflows/build.yml` запускается на `push`/`pull_request` и:

1. восстанавливает пакеты;
2. собирает проект в конфигурации Release;
3. проверяет, что EF-модель синхронизирована с миграциями.

## Ограничения и принятые решения

- У студента одна текущая группа; перевод в другую группу — изменение `group_id`. История обучения и сертификаты сохраняются в соответствующих таблицах.
- Администратор создаёт курсы, группы, аудитории, расписание и распределяет студентов; студент может самостоятельно записаться в группу, только если ещё не распределён.
- Экран преподавателя и экран студента — «кабинетные»: преподаватель и студент не редактируют справочники.
- `TilikCourse` — имя базы в проекте; написание `TilikCoure` из задания не использовано, чтобы не создавать вторую базу-дубликат.
