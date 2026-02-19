using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using HRMS.Models;

namespace HRMS.Controllers
{
    public class HomeController : Controller
    {
        // ================= PUBLIC HOME =================
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        // ================= USER DASHBOARD =================
        [HttpGet]
        public ActionResult Dashboard()
        {
            if (Session["email"] == null)
                return RedirectToAction("Login", "Account");

            string email = Session["email"].ToString();

            using (db_management db = new db_management())
            {
                // ✅ SAFE attendance check (no EF Date crash, no null crash)
                bool markedToday = db.Attendances
                    .Where(a => a.Email == email)
                    .AsEnumerable()
                    .Any(a => a.AttendanceDate.HasValue &&
                              a.AttendanceDate.Value.Date == DateTime.Today);

                ViewBag.AttendanceMarked = markedToday;
            }

            return View();
        }

        // ================= ADMIN PANEL (OPTIONAL PAGE) =================
        [HttpGet]
        public ActionResult AdminPanel()
        {
            if (Session["email"] == null ||
                Session["role"] == null ||
                Session["role"].ToString().ToLower() != "admin")
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        // ================= LOGOUT =================
        [HttpGet]
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();

            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1));
            Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);

            return RedirectToAction("Index");
        }
    }
}
