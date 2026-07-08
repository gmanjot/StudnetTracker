using StudnetTracker.Models;
using Microsoft.EntityFrameworkCore;
using StudentTracker.Data;

namespace StudentTracker.Services;

public class AssignmentService
{

    private readonly StudentTrackerContext _db;

    public AssignmentService(StudentTrackerContext db)
    {
        _db = db;
    }

    public Assignment AddAssignment(
        string title,
        string course,
        DateTime dueDate)
    {
        Assignment assignment = new Assignment
        {
            Title = title,
            Course = course,
            DueDate = dueDate,
            isCompleted = false
        };

        _db.Assignments.Add(assignment);
        _db.SaveChanges();
        return assignment;
    }

    public List<Assignment> GetAllAssignments()
    {
        return _db.Assignments
            .AsNoTracking()
            .OrderBy(a => a.DueDate)
            .ToList();
    }

    public bool MarkComplete(int id)
    {
        Assignment? assignment =
            _db.Assignments.Find(id);

        if (assignment == null)
        {
            return false;
        }

        assignment.isCompleted = true;

        _db.SaveChanges();

        return true;
    }

    public bool DeleteAssignment(int id)
    {
        Assignment? assignment =
            _db.Assignments.Find(id);

        if (assignment == null)
        {
            return false;
        }

        _db.Assignments.Remove(assignment);

        _db.SaveChanges();

        return true;
    }

    public List<Assignment> GetOverdueAssignments()
    {
        DateTime today = DateTime.Today;
        return _db.Assignments
            .AsNoTracking()
            .Where(a =>
                !a.isCompleted &&
                a.DueDate < today
            )
            .OrderBy(a => a.DueDate)
            .ToList();
    }

}
