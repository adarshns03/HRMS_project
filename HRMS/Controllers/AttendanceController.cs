using System;
using System.Linq;
using System.Web.Mvc;
using HRMS.Models;

namespace HRMS.Controllers
{
    public class AttendanceController : Controller
    {
        private db_management db = new db_management();

        // ================= ADD ATTENDANCE =================
        [HttpGet]
        public ActionResult Add()
        {
            if (Session["email"] == null)
                return RedirectToAction("Login", "Account");

            return View();
        }

        // ================= ADD ATTENDANCE (POST) =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add(FormCollection form)
        {
            if (Session["email"] == null)
                return RedirectToAction("Login", "Account");

            string email = Session["email"].ToString();
            DateTime today = DateTime.Today;

            bool alreadyMarked = db.Attendances
                .Where(a => a.Email == email)
                .AsEnumerable()
                .Any(a => a.AttendanceDate.HasValue &&
                          a.AttendanceDate.Value.Date == today);

            if (!alreadyMarked)
            {
                Attendance att = new Attendance
                {
                    Email = email,
                    AttendanceDate = today,
                    Status = "Present"
                };

                db.Attendances.Add(att);
                db.SaveChanges();
            }

            TempData["success"] = alreadyMarked
                ? "Attendance already marked for today."
                : "Attendance marked successfully!";

            return RedirectToAction("Dashboard", "Home");
        }

        // ================= MONTHLY REPORT =================
        public ActionResult MonthlyReport(int? month, int? year)
        {
            if (Session["email"] == null)
                return RedirectToAction("Login", "Account");

            string email = Session["email"].ToString();

            int selectedMonth = month ?? DateTime.Now.Month;
            int selectedYear = year ?? DateTime.Now.Year;

            var data = db.Attendances
                .Where(a => a.Email == email &&
                       a.AttendanceDate.HasValue &&
                       a.AttendanceDate.Value.Month == selectedMonth &&
                       a.AttendanceDate.Value.Year == selectedYear)
                .OrderBy(a => a.AttendanceDate)
                .ToList();

            ViewBag.Month = selectedMonth;
            ViewBag.Year = selectedYear;

            return View(data);
        }
    }
}
