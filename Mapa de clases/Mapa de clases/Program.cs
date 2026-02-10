using Mapa_de_clases.Entities;

class Program
{
    static void Main(string[] args)
    {
        University university = new University("Universidad bonita");

        Student student = new Student
        {
            FullName = "Maki Cruz",
            StudentId = "S1239",
            Major = "Ingenieria de software"
        };

        ExStudent exStudent = new ExStudent
        {
            FullName = "Martin Gil",
            Major = "Medicina",
            GraduationYear = 2020
        };


        Teacher teacher = new Teacher
        {
            FullName = "Pedrito Santana",
            Department = "Matematicas",
            Salary = 45000
        };


        AdministrativeStaff admin = new AdministrativeStaff
        {
            FullName = "Jackson Edwards",
            Office = "Admisiones",
            Salary = 30000
        };

        university.AddMember(student);
        university.AddMember(exStudent);
        university.AddMember(teacher);
        university.AddMember(admin);

        university.ShowMembers();

        Console.ReadLine();
    }
}
