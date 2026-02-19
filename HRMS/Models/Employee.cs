using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRMS.Models
{
    [Table("Employee")]
    public class Employee
    {
        [Key]
        public int Id { get; set; }   // numbering

        [Required]
        public string Name { get; set; }

        public string Address { get; set; }

        [Required]
        public string Email { get; set; }   // FK + index

        public string Phone { get; set; }
    }
}
