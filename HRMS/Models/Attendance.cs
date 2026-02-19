using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS.Models
{
    [Table("Attendance")]   // force EF to use singular table
    public class Attendance
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public DateTime? AttendanceDate { get; set; }
        public string Status { get; set; }
    }
}