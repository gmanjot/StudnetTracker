namespace StudnetTracker.Models;

public class Assignment
{
    public int Id {get; set;}
    public string Title {get; set;}
    public string Course {get; set;}

    public DateTime DueDate {get; set;}
    public bool isCompleted {get; set;}
}