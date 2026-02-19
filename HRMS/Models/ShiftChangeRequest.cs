using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS.Models
{
    public class ShiftChangeRequest
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public DateTime RequestedDate { get; set; }
        public string RequestedShift { get; set; }
        public string Status { get; set; }
    }

}