using lesson5;
using AcademyApp.Data;

class Program
{
    static void Main()
    {
        using AcademyContext db = new AcademyContext();
        
        var student = new Students
        {
            Name = "Nil",
            Surname = "Hacili"
        };
        db.Students.Add(student);


        var group = new Groups
        {
            Name = "Group 603.23"
        };
        db.Groups.Add(group);
        
        Console.WriteLine("Telebe ve group elave olundu");
    }
}


