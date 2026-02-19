using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Mvc;
using HRMS.Models;

namespace HRMS.Controllers
{
    public class LeaveController : Controller
    {
        // Request Leave Page
        public ActionResult RequestLeave()
        {
            return View();
        }

        [HttpPost]
        public ActionResult RequestLeave(LeaveRequest lr)
        {
            string conStr = ConfigurationManager
                .ConnectionStrings["HRMSConnection"]
                .ConnectionString;

            SqlConnection con = new SqlConnection(conStr);

            lr.EmployeeEmail = Session["email"].ToString();

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO LeaveRequests(EmployeeEmail,LeaveType,FromDate,ToDate,Reason,Status) VALUES(@e,@t,@f,@to,@r,'Pending')",
                con);

            cmd.Parameters.AddWithValue("@e", lr.EmployeeEmail);
            cmd.Parameters.AddWithValue("@t", lr.LeaveType);
            cmd.Parameters.AddWithValue("@f", lr.FromDate);
            cmd.Parameters.AddWithValue("@to", lr.ToDate);
            cmd.Parameters.AddWithValue("@r", lr.Reason);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            return RedirectToAction("MyLeaves");
        }

        // Employee My Leaves Page
        public ActionResult MyLeaves()
        {
            List<LeaveRequest> list = new List<LeaveRequest>();

            string conStr = ConfigurationManager
                .ConnectionStrings["HRMSConnection"]
                .ConnectionString;

            SqlConnection con = new SqlConnection(conStr);

            string email = Session["email"].ToString();

            SqlCommand cmd = new SqlCommand(
                "SELECT * FROM LeaveRequests WHERE EmployeeEmail=@e ORDER BY Id DESC", con);

            cmd.Parameters.AddWithValue("@e", email);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new LeaveRequest
                {
                    Id = Convert.ToInt32(dr["Id"]),
                    LeaveType = dr["LeaveType"].ToString(),
                    FromDate = Convert.ToDateTime(dr["FromDate"]),
                    ToDate = Convert.ToDateTime(dr["ToDate"]),
                    Reason = dr["Reason"].ToString(),
                    Status = dr["Status"].ToString(),
                    AdminReply = dr["AdminReply"].ToString()
                });
            }

            con.Close();

            return View(list);
        }
    }
}
