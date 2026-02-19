using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;
using HRMS.Models;

namespace HRMS.Controllers
{
    public class AdminController : Controller
    {
        private db_management db = new db_management();
        private string conStr = ConfigurationManager.ConnectionStrings["HRMSConnection"].ConnectionString;

        // ================= ADMIN DASHBOARD =================
        public ActionResult AdminDashboard()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();

                ViewBag.TotalUsers = ExecuteCount(con, "SELECT COUNT(*) FROM login");
                ViewBag.TotalAttendance = ExecuteCount(con, "SELECT COUNT(*) FROM Attendance");
                ViewBag.TotalLeaveRequests = ExecuteCount(con, "SELECT COUNT(*) FROM LeaveRequests");
                ViewBag.PendingLeaveRequests = ExecuteCount(con,
                    "SELECT COUNT(*) FROM LeaveRequests WHERE Status='Pending'");
            }

            ViewBag.TotalFeedback = db.EmployeeFeedbacks.Count();
            ViewBag.PendingFeedback = db.EmployeeFeedbacks
                .Count(f => f.AdminReply == null || f.AdminReply == "");

            ViewBag.TotalShiftRequests = db.ShiftChangeRequests.Count();
            ViewBag.PendingShiftRequests = db.ShiftChangeRequests
                .Count(x => x.Status == "Pending");

            return View();
        }

        // ================= LEAVE REQUESTS =================
        public ActionResult LeaveRequests()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            List<LeaveRequestViewModel> list = new List<LeaveRequestViewModel>();

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"SELECT lr.Id, ed.Name, lr.EmployeeEmail, lr.LeaveType,
                         lr.FromDate, lr.ToDate, lr.Reason, lr.Status, lr.AdminReply
                         FROM LeaveRequests lr
                         INNER JOIN Employee ed ON lr.EmployeeEmail = ed.Email
                         ORDER BY lr.Id DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new LeaveRequestViewModel
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        EmployeeName = dr["Name"].ToString(),
                        EmployeeEmail = dr["EmployeeEmail"].ToString(),
                        LeaveType = dr["LeaveType"].ToString(),
                        FromDate = Convert.ToDateTime(dr["FromDate"]),
                        ToDate = Convert.ToDateTime(dr["ToDate"]),
                        Reason = dr["Reason"].ToString(),
                        Status = dr["Status"].ToString(),
                        AdminReply = dr["AdminReply"] == DBNull.Value ? "" : dr["AdminReply"].ToString()
                    });
                }
            }

            return View(list);
        }


        // ================= UPDATE LEAVE STATUS =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateLeaveStatus(int id, string status, string reply)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"UPDATE LeaveRequests 
                         SET Status=@status, AdminReply=@reply
                         WHERE Id=@id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@reply", (object)reply ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            TempData["success"] = "Leave request updated successfully.";
            return RedirectToAction("LeaveRequests");
        }



        // ================= ATTENDANCE =================
        public ActionResult AttendanceRecords(DateTime? filterDate)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            List<Attendance> list = new List<Attendance>();

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = "SELECT Id, Email, AttendanceDate, Status FROM Attendance ";

                if (filterDate.HasValue)
                    query += "WHERE CAST(AttendanceDate AS DATE)=@date ";

                query += "ORDER BY AttendanceDate DESC";

                SqlCommand cmd = new SqlCommand(query, con);

                if (filterDate.HasValue)
                    cmd.Parameters.AddWithValue("@date", filterDate.Value.Date);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new Attendance
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        Email = dr["Email"].ToString(),
                        AttendanceDate = dr["AttendanceDate"] == DBNull.Value
                            ? (DateTime?)null
                            : Convert.ToDateTime(dr["AttendanceDate"]),
                        Status = dr["Status"].ToString()
                    });
                }
            }

            ViewBag.FilterDate = filterDate;
            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteAttendance(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Attendance WHERE Id=@id", con);
                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            TempData["Success"] = "Attendance record deleted.";
            return RedirectToAction("AttendanceRecords");
        }

// ================= FEEDBACK =================

// ================= LIST =================
public ActionResult FeedbackList()
{
    if (!IsAdmin())
        return RedirectToAction("Login", "Account");

    var feedbacks = db.EmployeeFeedbacks
                      .OrderByDescending(f => f.FeedbackId)
                      .ToList();

    return View(feedbacks);
}


// ================= GET: REPLY PAGE =================
[HttpGet]
public ActionResult ReplyFeedback(int id)
{
    if (!IsAdmin())
        return RedirectToAction("Login", "Account");

    var feedback = db.EmployeeFeedbacks
                     .FirstOrDefault(f => f.FeedbackId == id);

    if (feedback == null)
    {
        TempData["error"] = "Feedback not found.";
        return RedirectToAction("FeedbackList");
    }

    // Prevent replying again
    if (!string.IsNullOrWhiteSpace(feedback.AdminReply))
    {
        TempData["error"] = "Feedback already replied.";
        return RedirectToAction("FeedbackList");
    }

    return View(feedback);
}


        // ================= POST: SUBMIT REPLY =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ReplyFeedback(int id, string AdminReply)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            var feedback = db.EmployeeFeedbacks
                             .FirstOrDefault(f => f.FeedbackId == id);

            if (feedback == null)
            {
                TempData["error"] = "Feedback not found.";
                return RedirectToAction("FeedbackList");
            }

            if (!string.IsNullOrWhiteSpace(feedback.AdminReply))
            {
                TempData["error"] = "Feedback already replied.";
                return RedirectToAction("FeedbackList");
            }

            if (string.IsNullOrWhiteSpace(AdminReply))
            {
                TempData["error"] = "Reply cannot be empty.";
                return RedirectToAction("FeedbackList");
            }

            feedback.AdminReply = AdminReply.Trim();

            db.SaveChanges();

            TempData["success"] = "Reply sent successfully.";
            return RedirectToAction("FeedbackList");
        }




        // ================= SHIFT ASSIGNMENT =================
        public ActionResult ShiftAssignment()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            var employees = db.Employees.ToList();
            var shifts = db.EmployeeShifts.ToList();
            ViewBag.Shifts = shifts;

            return View(employees);
        }

        [HttpPost]
        public ActionResult AssignShift(string email, string shiftName)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            var existing = db.EmployeeShifts.FirstOrDefault(x => x.Email == email);

            TimeSpan start = TimeSpan.Zero;
            TimeSpan end = TimeSpan.Zero;

            if (shiftName == "Morning")
            {
                start = new TimeSpan(9, 0, 0);
                end = new TimeSpan(17, 0, 0);
            }
            else if (shiftName == "Evening")
            {
                start = new TimeSpan(17, 0, 0);
                end = new TimeSpan(1, 0, 0);
            }
            else
            {
                start = new TimeSpan(1, 0, 0);
                end = new TimeSpan(9, 0, 0);
            }

            if (existing == null)
            {
                db.EmployeeShifts.Add(new EmployeeShift
                {
                    Email = email,
                    ShiftName = shiftName,
                    ShiftStart = start,
                    ShiftEnd = end
                });
            }
            else
            {
                existing.ShiftName = shiftName;
                existing.ShiftStart = start;
                existing.ShiftEnd = end;
            }

            db.SaveChanges();
            return RedirectToAction("ShiftAssignment");
        }

        // ================= SHIFT APPROVAL =================
        public ActionResult ShiftApproval()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            var list = db.ShiftChangeRequests
                         .OrderByDescending(x => x.RequestedDate)
                         .ToList();

            return View(list);
        }

        public ActionResult ApproveShift(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            var req = db.ShiftChangeRequests.Find(id);
            req.Status = "Approved";

            var shift = db.EmployeeShifts.FirstOrDefault(x => x.Email == req.Email);

            if (shift != null)
            {
                shift.ShiftName = req.RequestedShift;

                if (req.RequestedShift == "Morning")
                {
                    shift.ShiftStart = new TimeSpan(9, 0, 0);
                    shift.ShiftEnd = new TimeSpan(17, 0, 0);
                }
                else if (req.RequestedShift == "Evening")
                {
                    shift.ShiftStart = new TimeSpan(17, 0, 0);
                    shift.ShiftEnd = new TimeSpan(1, 0, 0);
                }
                else
                {
                    shift.ShiftStart = new TimeSpan(1, 0, 0);
                    shift.ShiftEnd = new TimeSpan(9, 0, 0);
                }
            }

            db.SaveChanges();
            return RedirectToAction("ShiftApproval");
        }

        public ActionResult RejectShift(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            var req = db.ShiftChangeRequests.Find(id);
            req.Status = "Rejected";

            db.SaveChanges();
            return RedirectToAction("ShiftApproval");
        }


        // ================= REGISTERED USERS LIST =================
        public ActionResult RegisteredUsers()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            List<Login> users = new List<Login>();

            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT email, role FROM login ORDER BY email", con);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    users.Add(new Login
                    {
                        email = dr["email"].ToString(),
                        role = dr["role"].ToString()
                    });
                }
            }

            return View(users);
        }


        // ================= DELETE USER (POST) =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteUser(string email)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");

            if (string.IsNullOrEmpty(email))
            {
                TempData["error"] = "Invalid user.";
                return RedirectToAction("RegisteredUsers");
            }

            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();

                SqlCommand checkCmd = new SqlCommand(
                    "SELECT role FROM login WHERE email=@email", con);
                checkCmd.Parameters.AddWithValue("@email", email);

                var role = checkCmd.ExecuteScalar()?.ToString();

                if (role != null && role.ToLower() != "admin")
                {
                    SqlCommand deleteCmd = new SqlCommand(
                        "DELETE FROM login WHERE email=@email", con);
                    deleteCmd.Parameters.AddWithValue("@email", email);
                    deleteCmd.ExecuteNonQuery();

                    TempData["success"] = "User deleted successfully.";
                }
                else
                {
                    TempData["error"] = "Admin cannot be deleted.";
                }
            }

            return RedirectToAction("RegisteredUsers");
        }


        // ================= LOGOUT =================
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login", "Account");
        }

        // ================= COMMON METHODS =================
        private bool IsAdmin()
        {
            return Session["email"] != null &&
                   Session["role"] != null &&
                   Session["role"].ToString().ToLower() == "admin";
        }

        private int ExecuteCount(SqlConnection con, string query)
        {
            SqlCommand cmd = new SqlCommand(query, con);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }
}
