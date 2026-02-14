namespace CampusManager.Models
{
    public class Professor
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int CourseStreamId { get; set; }
        public CourseStream? CourseStream { get; set; }
    }
}
