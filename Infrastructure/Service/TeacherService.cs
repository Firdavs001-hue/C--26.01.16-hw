using Domain.Models;

namespace Infrastructure.Service;

public class TeacherService
{
    List<Teacher> teachers = new List<Teacher>();

    public List<Teacher> GetTeachers()
    {
        return teachers;
    }

    public void AddTeacher(Teacher teacher)
    {
        teachers.Add(teacher);
    }

    public void UpdateTeacher(Teacher teacher)
    {
        var existing = teachers.Find(t=>t.Id == teacher.Id);
        if(existing != null)
        {
            existing.FirstName = teacher.FirstName;
            existing.LastName = teacher.LastName;
            existing.ExperianceAmount = teacher.ExperianceAmount;
            existing.Position = teacher.Position;
        }
    }

    public void DeleteTeacher(int id)
    {
        var existing = teachers.Find(t=>t.Id == id);
        if(existing != null)
        {
            teachers.Remove(existing);
        }
    }
}
