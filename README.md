# MergeDates

A .NET console application that demonstrates an algorithm for merging date-range entries in a task assignment scenario. The core logic resolves overlapping and contiguous date ranges while respecting different hourly rates per day.

A `TaskAssignment` contains a collection of `TaskAssignmentEntry` objects, each with a `StartDate`, `DueDate`, and `HoursPerDay`. When a new entry is added via `MergeEntries()`, the algorithm: (1) detects overlapping entries where date ranges intersect, (2) detects contiguous entries (adjacent dates with the same `HoursPerDay`), and (3) merges them into consolidated entries, summing hours per day where rates differ.

Six predefined scenarios demonstrate edge cases: gap insertion, overlapping with different hours, extending ranges, merging gaps of varying sizes, inserting into empty ranges, and full-subset overlaps. The output shows the resulting sorted, non-overlapping entries.

## Technologies / Libraries

- .NET 8
- Console Application (no external dependencies)

## Key Features / Components

- **`TaskAssignment`** — Aggregate root with a `MergeEntries()` method that handles overlap and contiguity logic.
- **`TaskAssignmentEntry`** — Represents a date range with a fixed hours-per-day value.
- **`TempDateHandler`** — Helper that expands a date range into individual days for hour aggregation.
- **`MergeEntriesHelper`** — Static utility for expanding date ranges and merging contiguous entries.
- **6 Test Scenarios** — Pre-defined cases that demonstrate the algorithm's behavior across different overlap patterns.

## How to Run

Run the project with `dotnet run`. The console will display the results of all 6 merge scenarios, showing the final sorted entries and their hours per day.
