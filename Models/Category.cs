using System.ComponentModel.DataAnnotations;

namespace ef_core.Model
{
    //[Table("categories")]
    public class Category
    {
        [Key]
        public int Id {get; set;}
        [Required]
        public string Name {get; set;} = string.Empty;
        public ICollection<Course> Courses {get; set;} = new List<Course>();
    }
}