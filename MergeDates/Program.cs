// scenario 1
#region Scenario 1
var scenario1 = new TaskAssignment
{
    Id = 1,
    TaskId = 1,
    UserId = 1,
    TaskAssignmentEntries =
    [
        new TaskAssignmentEntry
        {
            Id = 1,
            StartDate = DateTimeOffset.Parse("2025-02-06"),
            DueDate = DateTimeOffset.Parse("2025-02-07"),
            HoursPerDay = 4
        },
        new TaskAssignmentEntry
        {
            Id = 2,
            StartDate = DateTimeOffset.Parse("2025-02-03"),
            DueDate = DateTimeOffset.Parse("2025-02-03"),
            HoursPerDay = 2
        }
    ]
};

scenario1.MergeEntries(new TaskAssignmentEntry
{
    StartDate = DateTimeOffset.Parse("2025-02-04"),
    DueDate = DateTimeOffset.Parse("2025-02-06"),
    HoursPerDay = 2
});

PrintResult("Scenario 1", scenario1);
#endregion

// scenario 2
#region Scenario 2
var scenario2 = new TaskAssignment
{
    Id = 1,
    TaskId = 1,
    UserId = 1,
    TaskAssignmentEntries =
    [
        new TaskAssignmentEntry
        {
            Id = 2,
            StartDate = DateTimeOffset.Parse("2025-02-03"),
            DueDate = DateTimeOffset.Parse("2025-02-04"),
            HoursPerDay = 2
        },
        new TaskAssignmentEntry
        {
            Id = 1,
            StartDate = DateTimeOffset.Parse("2025-02-06"),
            DueDate = DateTimeOffset.Parse("2025-02-07"),
            HoursPerDay = 4
        }
    ]
};

scenario2.MergeEntries(new TaskAssignmentEntry
{
    StartDate = DateTimeOffset.Parse("2025-02-04"),
    DueDate = DateTimeOffset.Parse("2025-02-06"),
    HoursPerDay = 3
});

PrintResult("Scenario 2", scenario2);
#endregion

// scenario 3
#region Scenario 3
var scenario3 = new TaskAssignment
{
    Id = 1,
    TaskId = 1,
    UserId = 1,
    TaskAssignmentEntries =
    [
        new TaskAssignmentEntry
        {
            Id = 2,
            StartDate = DateTimeOffset.Parse("2025-02-03"),
            DueDate = DateTimeOffset.Parse("2025-02-04"),
            HoursPerDay = 2
        }

    ]
};

scenario3.MergeEntries(new TaskAssignmentEntry
{
    StartDate = DateTimeOffset.Parse("2025-02-04"),
    DueDate = DateTimeOffset.Parse("2025-02-07"),
    HoursPerDay = 3
});

PrintResult("Scenario 3", scenario3);
#endregion

// scenario 4
#region Scenario 4
var scenario4 = new TaskAssignment
{
    Id = 1,
    TaskId = 1,
    UserId = 1,
    TaskAssignmentEntries =
    [
        new TaskAssignmentEntry
        {
            Id = 2,
            StartDate = DateTimeOffset.Parse("2025-02-03"),
            DueDate = DateTimeOffset.Parse("2025-02-03"),
            HoursPerDay = 2
        },
        new TaskAssignmentEntry
        {
            Id = 1,
            StartDate = DateTimeOffset.Parse("2025-02-07"),
            DueDate = DateTimeOffset.Parse("2025-02-07"),
            HoursPerDay = 2
        }
    ]
};

scenario4.MergeEntries(new TaskAssignmentEntry
{
    StartDate = DateTimeOffset.Parse("2025-02-04"),
    DueDate = DateTimeOffset.Parse("2025-02-06"),
    HoursPerDay = 2
});

PrintResult("Scenario 4", scenario4);
#endregion

// scenario 5
#region Scenario 5
var scenario5 = new TaskAssignment
{
    Id = 1,
    TaskId = 1,
    UserId = 1,
    TaskAssignmentEntries =
    [
        new TaskAssignmentEntry
        {
            Id = 2,
            StartDate = DateTimeOffset.Parse("2025-02-03"),
            DueDate = DateTimeOffset.Parse("2025-02-03"),
            HoursPerDay = 2
        },
        new TaskAssignmentEntry
        {
            Id = 1,
            StartDate = DateTimeOffset.Parse("2025-02-07"),
            DueDate = DateTimeOffset.Parse("2025-02-07"),
            HoursPerDay = 2
        }
    ]
};

scenario5.MergeEntries(new TaskAssignmentEntry
{
    StartDate = DateTimeOffset.Parse("2025-02-05"),
    DueDate = DateTimeOffset.Parse("2025-02-05"),
    HoursPerDay = 2
});

PrintResult("Scenario 5", scenario5);
#endregion

// scenario 6
#region Scenario 6
var scenario6 = new TaskAssignment
{
    Id = 1,
    TaskId = 1,
    UserId = 1,
    TaskAssignmentEntries =
    [
        new TaskAssignmentEntry
        {
            Id = 1,
            StartDate = DateTimeOffset.Parse("2025-03-03"),
            DueDate = DateTimeOffset.Parse("2025-03-07"),
            HoursPerDay = 5
        }
    ]
};

scenario6.MergeEntries(new TaskAssignmentEntry
{
    StartDate = DateTimeOffset.Parse("2025-03-04"),
    DueDate = DateTimeOffset.Parse("2025-03-06"),
    HoursPerDay = 3
});

PrintResult("Scenario 6", scenario6);
#endregion

Console.ReadKey();

static void PrintResult(string scenario, TaskAssignment task)
{
    Console.WriteLine(scenario);
    Console.WriteLine("--------------------------------------------------------------------------------------------------------");

    foreach (var item in task.TaskAssignmentEntries)
    {
        Console.WriteLine($"StartDate: {item.StartDate:yyyy-MM-dd} - DueDate: {item.DueDate:yyyy-MM-dd} - Hours: {item.HoursPerDay}");
    }

    Console.WriteLine(string.Empty);
}

public class TaskAssignment
{
    public int Id { get; set; }
    public int TaskId { get; set; }
    public int UserId { get; set; }
    public List<TaskAssignmentEntry> TaskAssignmentEntries { get; set; } = [];

    public void MergeEntries(TaskAssignmentEntry entry)
    {
        TaskAssignmentEntries = [.. TaskAssignmentEntries.OrderBy(x => x.StartDate)];

        // get contiguous entries
        var contiguousEntries = TaskAssignmentEntries
            .Where(x => x.HoursPerDay == entry.HoursPerDay &&
                        (x.DueDate == entry.StartDate.AddDays(-1) || x.StartDate == entry.DueDate.AddDays(1)))
            .ToList();

        // get overlapped entries
        var overlappedEntries = TaskAssignmentEntries.
            Where(x => x.StartDate <= entry.DueDate && x.DueDate >= entry.StartDate)
            .ToList();

        if (overlappedEntries.Count == 0 && contiguousEntries.Count == 0)
        {
            TaskAssignmentEntries.Add(entry);
            return;
        }

        if (contiguousEntries.Count > 0)
        {
            var mergedEntry = MergeEntriesHelper.MergeContiguosEntries(contiguousEntries, entry);

            // If there are overlapped entries, we need to update entry record to do merge action with these ones
            if (overlappedEntries.Count > 0)
            {
                entry.StartDate = mergedEntry.StartDate;
                entry.DueDate = mergedEntry.DueDate;
            }
            else
            {
                TaskAssignmentEntries.Add(mergedEntry);
            }
        }

        if (overlappedEntries.Count > 0)
        {
            List<TempDateHandler> tempDates = [];
            tempDates.AddRange(MergeEntriesHelper.GetDateByEntry(entry));

            foreach (var overlapEntry in overlappedEntries)
            {
                tempDates.AddRange(MergeEntriesHelper.GetDateByEntry(overlapEntry));
            }

            // sum hours grouping by date
            var groupedDates = tempDates
                .GroupBy(x => x.Date)
                .Select(x => new TempDateHandler
                {
                    Date = x.Key,
                    Hours = x.Sum(y => y.Hours)
                })
                .OrderBy(x => x.Date)
                .ToList();
            
            List<TaskAssignmentEntry> newEntries = [];
            var currentGroup = new List<TempDateHandler>();
            foreach (var date in groupedDates)
            {
                if (currentGroup.Count == 0 || date.Hours == currentGroup[0].Hours)
                {
                    currentGroup.Add(date);
                }
                else
                {
                    // Hours changed, create entry for previous group
                    newEntries.Add(new TaskAssignmentEntry
                    {
                        StartDate = currentGroup.First().Date,
                        DueDate = currentGroup.Last().Date,
                        HoursPerDay = currentGroup[0].Hours
                    });

                    currentGroup.Clear();
                    currentGroup.Add(date);
                }
            }

            if (currentGroup.Count != 0)
            {
                // Add the last group
                newEntries.Add(new TaskAssignmentEntry
                {
                    StartDate = currentGroup.First().Date,
                    DueDate = currentGroup.Last().Date,
                    HoursPerDay = currentGroup[0].Hours
                });
            }

            TaskAssignmentEntries.AddRange(newEntries);
        }

        // Remove old records
        TaskAssignmentEntries.RemoveAll(x => contiguousEntries.Contains(x));
        TaskAssignmentEntries.RemoveAll(x => overlappedEntries.Contains(x));
    }
}

public class TaskAssignmentEntry
{
    public int Id { get; set; }
    public DateTimeOffset StartDate { get; set; }
    public DateTimeOffset DueDate { get; set; }
    public double HoursPerDay { get; set; }
}

public class TempDateHandler
{
    public DateTimeOffset Date { get; set; }
    public double Hours { get; set; }
}

public static class MergeEntriesHelper
{
    public static List<TempDateHandler> GetDateByEntry(TaskAssignmentEntry entry)
    {
        List<TempDateHandler> dates = new List<TempDateHandler>();
        for (DateTimeOffset date = entry.StartDate; date <= entry.DueDate; date = date.AddDays(1))
        {
            dates.Add(new TempDateHandler
            {
                Date = date,
                Hours = entry.HoursPerDay
            });
        }
        return dates;
    }

    public static TaskAssignmentEntry MergeContiguosEntries(
        List<TaskAssignmentEntry> contiguousEntries,
        TaskAssignmentEntry entry)
    {
        DateTimeOffset minStartDate = contiguousEntries.Min(x => x.StartDate);
        DateTimeOffset maxDueDate = contiguousEntries.Max(x => x.DueDate);
        minStartDate = entry.StartDate < minStartDate ? entry.StartDate : minStartDate;
        maxDueDate = entry.DueDate > maxDueDate ? entry.DueDate : maxDueDate;

        return new TaskAssignmentEntry
        {
            StartDate = minStartDate,
            DueDate = maxDueDate,
            HoursPerDay = entry.HoursPerDay
        };
    }
}