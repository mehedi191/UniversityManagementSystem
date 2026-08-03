namespace ums.Models;

public class Student
{
    public int StudentId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public int Age { get; set; }

    public decimal Cgpa { get; set; }

    public DateTime DateOfBirth { get; set; }

    public bool IsActive { get; set; }
}