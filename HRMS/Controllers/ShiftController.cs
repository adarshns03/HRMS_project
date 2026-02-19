using System;
using System.Linq;
using System.Web.Mvc;
using HRMS.Models;

public class ShiftController : Controller
{
    private db_management db = new db_management();

    // ================= MY SHIFT =================

    public ActionResult MyShift()
    {
        if (Session["email"] == null)
            return RedirectToAction("Index", "Home");

        string email = Session["email"].ToString();

        var shift = db.EmployeeShifts.FirstOrDefault(x => x.Email == email);
        var requests = db.ShiftChangeRequests
                        .Where(x => x.Email == email)
                        .OrderByDescending(x => x.RequestedDate)
                        .ToList();

        ViewBag.Shift = shift;
        return View(requests);
    }

    // ================= REQUEST SHIFT =================

    // GET
    public ActionResult RequestShift()
    {
        if (Session["email"] == null)
            return RedirectToAction("Index", "Home");

        string email = Session["email"].ToString();
        LoadCurrentShift(email);

        return View();
    }

    // POST
    [HttpPost]
    public ActionResult RequestShift(ShiftChangeRequest req)
    {
        if (Session["email"] == null)
            return RedirectToAction("Index", "Home");

        string email = Session["email"].ToString();

        // Save request
        req.Email = email;
        req.Status = "Pending";

        db.ShiftChangeRequests.Add(req);
        db.SaveChanges();

        TempData["Msg"] = "Shift change request sent successfully";

        return RedirectToAction("MyShift");
    }

    // ================= COMMON METHOD =================

    private void LoadCurrentShift(string email)
    {
        var shift = db.EmployeeShifts.FirstOrDefault(x => x.Email == email);

        if (shift != null)
        {
            ViewBag.ShiftName = shift.ShiftName;
            ViewBag.ShiftTime = shift.ShiftStart + " - " + shift.ShiftEnd;
        }
        else
        {
            ViewBag.ShiftName = "Not Assigned";
            ViewBag.ShiftTime = "";
        }
    }
}
