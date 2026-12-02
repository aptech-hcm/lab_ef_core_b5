using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ef_core.Model
{
    public class Course
    {
        [Key]
        public int Id {get; set;}
        [Required]
        public string Name {get; set;} = string.Empty;
        [Required]
        public decimal Fee {get; set;}
        [Required]
        public int Duration {get; set;}
        public int CateId {get; set;}
        //CategoryId
        [ForeignKey(nameof(CateId))]
        public Category? Category {get; set;}

        
        // public void PrintInfo()
        // {
        //     Console.WriteLine($"{Id} - {Code} - {Name}");
        // }
    }
}