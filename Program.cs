using StudentTracker.Services;
using StudnetTracker.Models;
using StudentTracker.Data;

using StudentTrackerContext db = new StudentTrackerContext();

AssignmentService assignmentService = new AssignmentService(db);
bool running = true;

while (running)
{
    ShowMenu();

    string choice = Console.ReadLine() ?? "";

    switch (choice)
    {
        case "1":
            AddAssignment();
            break;

        case "2":
            ViewAssignments();
            break;

        case "3":
            MarkAssignmentComplete();
            break;

        case "4":
            DeleteAssignment();
            break;

        case "5":
            ViewOverdueAssignments();
            break;

        case "6":
            running = false;
            Console.WriteLine("Goodbye!");
            break;

        default:
            Console.WriteLine("Invalid option.");
            break;
    }
}

void ShowMenu()
{
    Console.WriteLine();
    Console.WriteLine("===== STUDENT ASSIGNMENT TRACKER =====");
    Console.WriteLine("1. Add assignment");
    Console.WriteLine("2. View assignments");
    Console.WriteLine("3. Mark assignment complete");
    Console.WriteLine("4. Delete assignment");
    Console.WriteLine("5. View overdue assignments");
    Console.WriteLine("6. Exit");
    Console.Write("Choose an option: ");
}

void AddAssignment()
{
    Console.Write("Enter assignment title: ");
    string title = Console.ReadLine() ?? "";

    Console.Write("Enter course name: ");
    string course = Console.ReadLine() ?? "";

    Console.Write("Enter due date: ");
    string dueDateInput = Console.ReadLine() ?? "";

    if (!DateTime.TryParse(dueDateInput, out DateTime dueDate))
    {
        Console.WriteLine("Invalid date.");
        return;
    }

    Assignment assignment =
        assignmentService.AddAssignment(
            title,
            course,
            dueDate
        );

    Console.WriteLine(
        $"Assignment #{assignment.Id} added successfully."
    );
}

void ViewAssignments()
{
    List<Assignment> assignments =
        assignmentService.GetAllAssignments();

    DisplayAssignments(assignments);
}

void MarkAssignmentComplete()
{
    Console.Write("Enter assignment ID: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Invalid ID.");
        return;
    }

    bool success =
        assignmentService.MarkComplete(id);

    Console.WriteLine(
        success
            ? "Assignment marked complete."
            : "Assignment not found."
    );
}

void DeleteAssignment()
{
    Console.Write("Enter assignment ID: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Invalid ID.");
        return;
    }

    bool success =
        assignmentService.DeleteAssignment(id);

    Console.WriteLine(
        success
            ? "Assignment deleted."
            : "Assignment not found."
    );
}

void ViewOverdueAssignments()
{
    List<Assignment> assignments =
        assignmentService.GetOverdueAssignments();

    DisplayAssignments(assignments);
}

void DisplayAssignments(List<Assignment> assignments)
{
    if (assignments.Count == 0)
    {
        Console.WriteLine("No assignments found.");
        return;
    }

    foreach (Assignment assignment in assignments)
    {
        string status = assignment.isCompleted
            ? "Completed"
            : "Pending";

        Console.WriteLine(
            $"ID: {assignment.Id} | " +
            $"{assignment.Title} | " +
            $"{assignment.Course} | " +
            $"Due: {assignment.DueDate:d} | " +
            $"{status}"
        );
    }
}