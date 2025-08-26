namespace lesson5;

public class Faculties
{
    public int Id { get; set; }
    public string Name { get; set; }
    public List<Students> Students { get; set; } = [];
}