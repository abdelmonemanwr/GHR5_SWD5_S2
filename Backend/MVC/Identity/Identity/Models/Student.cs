using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Identity.Models
{
    public class Student : BaseEntity
    {
        //[Key]
        //public int Id { get; set; }
        
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string Email { get; set; } = string.Empty;
        
        [StringLength(15)]
        public string Phone { get; set; } = string.Empty;

        [StringLength(100)]
        public string? ImageUrl { get; set; }

        //public bool IsDeleted { get; set; }

        [ForeignKey("Dept")]
        public int? Did { get; set; }
        public Department? Dept { get; set; }

        public override string ToString()
        {
            return $"StId={Id}, StName={Name}, StEmail={Email}, IsDeleted={IsDeleted}";
        }
    }
}
