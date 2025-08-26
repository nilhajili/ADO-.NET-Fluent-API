namespace lesson5;

public class Groups
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Rating{get;set;}
    public int Year{get;set;}
   public List<Students> Students { get; set; } = [];
   public int TeacherId { get; set; }
   public Teachers Teacher { get; set; }
}