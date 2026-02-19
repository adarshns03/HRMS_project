using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRMS.Models
{
    [Table("EmployeeFeedbacks")]
    public class EmployeeFeedback
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FeedbackId { get; set; }

        [Required]
        [StringLength(100)]
        public string EmployeeEmail { get; set; }

        [Required]
        [StringLength(100)]
        public string EmployeeName { get; set; }

        [Required]
        [StringLength(1000)]
        public string FeedbackText { get; set; }

        [StringLength(1000)]
        public string AdminReply { get; set; }
    }
}
