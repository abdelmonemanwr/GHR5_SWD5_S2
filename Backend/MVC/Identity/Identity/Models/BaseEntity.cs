using System.ComponentModel.DataAnnotations;

namespace Identity.Models
{
    public abstract class BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public bool IsDeleted { get; set; }
        //public DateTime CreatedAt { get; set; }
    }
}
