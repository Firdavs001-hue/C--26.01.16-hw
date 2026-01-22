using Domain.Models;

namespace Infrastructure.Service;

public class SudentService
{
    List<Student> students = new List<Student>();
    public List<Student> GetStudents()
    {
        return students;
    }
    public void AddStudents(Student student)
    {
        students.Add(student);
    }

    public void UpdateStudent(Student student)
    {
        var existing = students.Find(s=>s.Id==student.Id);
        if(existing != null)
        {
            existing.Address = student.Address;
            existing.BithDay = student.BithDay;
            existing.FirstName = student.FirstName;
            existing.LastName = student.LastName;
        }
    }

    public void DeleteStudent(int id)
    {
        var existing = students.Find(s=>s.Id==id);
        if(existing != null)
        {
            students.Remove(existing);
        }
    }
}
