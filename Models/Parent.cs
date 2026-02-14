namespace CampusManager.Models
{
    public class Parent
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        
        public ICollection<Student>? students { get; set; }
    }


}
