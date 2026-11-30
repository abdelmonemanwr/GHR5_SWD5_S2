using System.ComponentModel.DataAnnotations;

namespace Identity.Models
{
    public class Department : BaseEntity
    {
        //[Key]
        //public int Id { get; set; }
        
        [StringLength(25)]
        public string Name { get; set; } = string.Empty;
        
        [StringLength(50)]
        public string Location { get; set; } = string.Empty;

        [StringLength(100)]
        public string? ImageUrl { get; set; }

        //public bool IsDeleted { get; set; }

        public ICollection<Student> Students { get; set; } = new List<Student>();

        public override string ToString()
        {
            return $"DeptId={Id}, DeptName={Name}, DeptLocation={Location}, IsDeleted={IsDeleted}";
        }
    }
}
