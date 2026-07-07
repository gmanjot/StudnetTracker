using StudnetTracker.Models;

namespace StudentTracker.Services;

public class AssignmentService
{
    private readonly List<Assignment> _assignments =
        new List<Assignment>();

    private int _nextId = 1;

    public Assignment AddAssignment(
        string title,
        string course,
        DateTime dueDate)
    {
        Assignment assignment = new Assignment
        {
            Id = _nextId,
            Title = title,
            Course = course,
            DueDate = dueDate,
            isCompleted = false
        };

        _nextId++;

        _assignments.Add(assignment);

        return assignment;
    }

    public List<Assignment> GetAllAssignments()
    {
        return _assignments
            .OrderBy(a => a.DueDate)
            .ToList();
    }

    public bool MarkComplete(int id)
    {
        Assignment? assignment =
            _assignments.FirstOrDefault(a => a.Id == id);

        if (assignment == null)
        {
            return false;
        }

        assignment.isCompleted = true;

        return true;
    }

    public bool DeleteAssignment(int id)
    {
        Assignment? assignment =
            _assignments.FirstOrDefault(a => a.Id == id);

        if (assignment == null)
        {
            return false;
        }

        _assignments.Remove(assignment);

        return true;
    }

    public List<Assignment> GetOverdueAssignments()
    {
        return _assignments
            .Where(a =>
                !a.isCompleted &&
                a.DueDate.Date < DateTime.Today
            )
            .OrderBy(a => a.DueDate)
            .ToList();
    }
}
