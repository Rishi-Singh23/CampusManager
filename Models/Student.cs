using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusManager.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int CourseStreamId { get; set; }
        public int ParentId { get; set; }

        public CourseStream? CourseStream { get; set; }
        public Parent? Parent { get; set; }
    }
}
