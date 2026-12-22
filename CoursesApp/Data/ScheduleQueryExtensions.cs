using CoursesApp.Models;

namespace CoursesApp.Data;

public static class ScheduleQueryExtensions
{
    /// <summary>
    /// Сортировка по порядку дней недели (Пн → Сб), а внутри дня — по времени начала.
    /// Условие транслируется EF Core в CASE в SQL-запросе.
    /// </summary>
    public static IOrderedQueryable<Schedule> OrderForWeek(this IQueryable<Schedule> query) =>
        query
            .OrderBy(s =>
                s.DayOfWeek == Weekdays.Monday ? 1 :
                s.DayOfWeek == Weekdays.Tuesday ? 2 :
                s.DayOfWeek == Weekdays.Wednesday ? 3 :
                s.DayOfWeek == Weekdays.Thursday ? 4 :
                s.DayOfWeek == Weekdays.Friday ? 5 :
                s.DayOfWeek == Weekdays.Saturday ? 6 : 7)
            .ThenBy(s => s.StartTime);
}
