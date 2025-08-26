namespace lesson5;

public class Teachers
{
    public int Id {get;set;}
    public string Name {get;set;}
    public string Surname {get;set;}
    public double Salary {get;set;}
    public double Premium {get;set;}
    public int EmploymentDate{get;set;}
    public int DepartmentId{get;set;}
    public Departments Department{get;set;}
    public List<Groups> Groups { get; set; } = [];
}