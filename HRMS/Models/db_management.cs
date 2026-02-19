using System.Data.Entity;

namespace HRMS.Models
{
    public class db_management : DbContext
    {
        public db_management() : base("name=HRMSConnection")
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Login> Logins { get; set; }
        public DbSet<EmployeeFeedback> EmployeeFeedbacks { get; set; }
        public DbSet<EmployeeShift> EmployeeShifts { get; set; }
        public DbSet<ShiftChangeRequest> ShiftChangeRequests { get; set; }

    }
}
