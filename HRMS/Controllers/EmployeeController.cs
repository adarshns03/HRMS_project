using System.Linq;
using System.Web.Mvc;
using HRMS.Models;

namespace HRMS.Controllers
{
    public class EmployeeController : Controller
    {
        private db_management db = new db_management();

        // ================= EMPLOYEE DETAILS =================

        [HttpGet]
        public ActionResult Employee_Details()
        {
            if (Session["email"] == null)
                return RedirectToAction("Login", "Account");

            string email = Session["email"].ToString();
            var emp = db.Employees.FirstOrDefault(e => e.Email == email);

            return emp == null ? View(new Employee()) : View(emp);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Employee_Details(Employee employee)
        {
            if (Session["email"] == null)
                return RedirectToAction("Login", "Account");

            if (employee == null)
                return View(new Employee());

            string email = Session["email"].ToString();
            var existing = db.Employees.FirstOrDefault(e => e.Email == email);

            if (existing == null)
            {
                employee.Email = email;
                db.Employees.Add(employee);
            }
            else
            {
                existing.Name = employee.Name;
                existing.Address = employee.Address;
                existing.Phone = employee.Phone;
            }

            db.SaveChanges();
            TempData["success"] = "Details saved successfully.";
            return RedirectToAction("Employee_details");
        }

        // ================= PROFILE =================

        [HttpGet]
        public ActionResult EmployeeProfile()
        {
            if (Session["email"] == null)
                return RedirectToAction("Login", "Account");

            string email = Session["email"].ToString();
            var emp = db.Employees.FirstOrDefault(e => e.Email == email);

            return emp == null ? View(new Employee()) : View(emp);
        }

        // ================= FEEDBACK =================

        // GET: Show feedback page
        [HttpGet]
        public ActionResult Feedback()
        {
            if (Session["email"] == null)
                return RedirectToAction("Login", "Account");

            return View();
        }

        // POST: Submit feedback
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Feedback(string FeedbackText)
        {
            if (Session["email"] == null)
                return RedirectToAction("Login", "Account");

            if (string.IsNullOrWhiteSpace(FeedbackText))
            {
                TempData["success"] = "Feedback cannot be empty.";
                return RedirectToAction("Feedback");
            }

            string email = Session["email"].ToString();

            var emp = db.Employees.FirstOrDefault(e => e.Email == email);
            if (emp == null || string.IsNullOrWhiteSpace(emp.Name))
            {
                TempData["success"] = "Please complete your employee profile first.";
                return RedirectToAction("Employee_details");
            }

            // Safety trim (DB column limit)
            FeedbackText = FeedbackText.Trim();
            if (FeedbackText.Length > 1000)
                FeedbackText = FeedbackText.Substring(0, 1000);

            EmployeeFeedback feedback = new EmployeeFeedback
            {
                EmployeeEmail = emp.Email,
                EmployeeName = emp.Name,
                FeedbackText = FeedbackText,
                AdminReply = null
            };

            db.EmployeeFeedbacks.Add(feedback);
            db.SaveChanges();

            TempData["success"] = "Feedback submitted successfully.";
            return RedirectToAction("Feedback");
        }
    }
}
