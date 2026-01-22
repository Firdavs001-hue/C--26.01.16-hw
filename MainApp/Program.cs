using Domain.Models;
using Infrastructure.Service;


// ====== About Students ======
var student1 = new Student
{
    Id = 1,
    FirstName = "Firdavs",
    LastName = "Khudoyorov",
    BithDay = "29.12.2000",
    Address = "Shohmansur"
};
var student2 = new Student
{
    Id = 2,
    FirstName = "Aziz",
    LastName = "Khudoyorov",
    BithDay = "29.12.2015",
    Address = "Shohmansur"
};

var studentService = new SudentService();

studentService.AddStudents(student1);
studentService.AddStudents(student2);

List<Student> students = studentService.GetStudents();

Console.WriteLine("====== About Students ======");
Console.WriteLine($"=== Information about students: ===");
foreach (var student in students)
{
    Console.WriteLine($"--{student.Id}. {student.LastName} {student.FirstName} was born {student.BithDay}, and student lives in {student.Address}.");
}
var student3 = new Student
{
    Id = 2,
    FirstName = "Umar",
    LastName = "Otaev",
    BithDay = "29.12.2013",
    Address = "Shohmansur"
};

studentService.UpdateStudent(student3);
Console.WriteLine($"=== Information about students after updating: ===");
foreach (var student in students)
{
    Console.WriteLine($"--{student.Id}. {student.LastName} {student.FirstName} was born {student.BithDay}, and student lives in {student.Address}.");
}

studentService.DeleteStudent(1);
Console.WriteLine($"=== Information about students after deleting: ===");
foreach (var student in students)
{
    Console.WriteLine($"--{student.Id}. {student.LastName} {student.FirstName} was born {student.BithDay}, and student lives in {student.Address}.");
}

//====== About Teacher ======
Console.WriteLine("====== About Teacher ======");
var teacherService = new TeacherService();

var teacher1 = new Teacher
{
    Id = 1,
    FirstName = "Soib",
    LastName = "Anoyatshoev",
    Position = "Math",
    ExperianceAmount = 8
};
var teacher2 = new Teacher
{
    Id = 2,
    FirstName = "Dovud",
    LastName = "Behruzov",
    Position = "Algebra",
    ExperianceAmount = 3
};
List<Teacher> teachers = teacherService.GetTeachers();
Console.WriteLine($"=== Information about teachers: ===");
teacherService.AddTeacher(teacher1);
teacherService.AddTeacher(teacher2);
foreach (var teacher in teachers)
{
    Console.WriteLine($"--{teacher.Id}.{teacher.LastName} {teacher.FirstName} teaches {teacher.Position} about {teacher.ExperianceAmount} years.");
}


//====== About Cource ======
Console.WriteLine("====== About Cource ======");
CourceService courceService = new CourceService();

var cource1 = new Cource
{
    Id = 1,
    Title = "Math",
    Description = "Solving examples",
    Fee = 200,
    HasDiscount = true
};
var cource2 = new Cource
{
    Id = 2,
    Title = "Phisick",
    Description = "Solving examples",
    Fee = 180,
    HasDiscount = false
};
courceService.AddCource(cource1);
courceService.AddCource(cource2);
List<Cource> cources = courceService.GetCources();
foreach (var cource in cources)
{
    Console.WriteLine($"--{cource.Id}. Students during {cource.Title} do {cource.Description}, its cost ${cource} and the discount is {cource.HasDiscount}.");
}