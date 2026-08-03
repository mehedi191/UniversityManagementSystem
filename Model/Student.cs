namespace UniversityManagementSystem.Models;

public class Student
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public DateTime DateOfBirth { get; set; }

    public decimal TuitionFee { get; set; }

    public bool IsActive { get; set; }
}