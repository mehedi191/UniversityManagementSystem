using ums.Models;

Student student = new Student
{
    StudentId = 1001,
    FullName = "Mehedi Hasan",
    Email = "mehedi@example.com",
    Age = 22,
    Cgpa = 3.85m,
    DateOfBirth = new DateTime(2004, 5, 15),
    IsActive = true
};

Console.WriteLine($"ID: {student.StudentId}");
Console.WriteLine($"Name: {student.FullName}");
Console.WriteLine($"Email: {student.Email}");
Console.WriteLine($"CGPA: {student.Cgpa}");