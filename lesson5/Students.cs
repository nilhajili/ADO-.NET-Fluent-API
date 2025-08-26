namespace lesson5;

public class Students
{
    public int Id {get;set;}
    
    public string? Name {get;set;}
    
    public string? Surname {get;set;}
    public int GroupId { get; set; } 
    public virtual Groups Group { get; set; } 
    public int FacultyId { get; set; }
    public virtual Faculties Faculty { get; set; }
}