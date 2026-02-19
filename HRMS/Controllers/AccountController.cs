using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web;
using System.Web.Mvc;
using HRMS.Models;

namespace HRMS.Controllers
{
    public class AccountController : Controller
    {
        // ================= LOGIN =================

        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Email and password are required.";
                return View();
            }

            string conStr = ConfigurationManager
                .ConnectionStrings["HRMSConnection"]
                .ConnectionString;

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = "SELECT role FROM login WHERE email = @email AND password = @password";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@password", password);

                con.Open();
                object role = cmd.ExecuteScalar();

                if (role != null)
                {
                    // ✅ Set session
                    Session["email"] = email;
                    Session["role"] = role.ToString();

                    // ✅ Admin redirect
                    if (role.ToString().ToLower() == "admin")
                        return RedirectToAction("AdminDashboard", "Admin");

                    // ✅ User redirect
                    return RedirectToAction("Dashboard", "Home");
                }
            }

            ViewBag.Error = "Invalid email or password";
            return View();
        }

        // ================= REGISTER =================

        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(Register model)
        {
            if (string.IsNullOrEmpty(model.email) ||
                string.IsNullOrEmpty(model.password))
            {
                ViewBag.Error = "All fields are required.";
                return View(model);
            }

            string conStr = ConfigurationManager
                .ConnectionStrings["HRMSConnection"]
                .ConnectionString;

            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();

                // Check duplicate email
                SqlCommand checkCmd = new SqlCommand(
                    "SELECT COUNT(*) FROM login WHERE email = @email", con);

                checkCmd.Parameters.AddWithValue("@email", model.email);

                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    ViewBag.Error = "Email already exists.";
                    return View(model);
                }

                // Insert user
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO login (email, password, role) VALUES (@email, @password, 'user')",
                    con);

                cmd.Parameters.AddWithValue("@email", model.email);
                cmd.Parameters.AddWithValue("@password", model.password);

                cmd.ExecuteNonQuery();
            }

            TempData["Message"] = "Registration successful. Please login.";
            return RedirectToAction("Login");
        }



        // ================= LOGOUT =================

        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();

            if (Request.Cookies["ASP.NET_SessionId"] != null)
            {
                var cookie = new HttpCookie("ASP.NET_SessionId");
                cookie.Expires = DateTime.Now.AddDays(-1);
                Response.Cookies.Add(cookie);
            }

            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1));
            Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);

            return RedirectToAction("Login", "Account");
        }
    }
}
