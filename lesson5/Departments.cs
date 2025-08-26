namespace lesson5;

public class Departments
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Financing{get;set;}
    public List<Teachers> Teachers { get; set; } = [];
}