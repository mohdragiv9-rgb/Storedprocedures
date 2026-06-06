using Storedprocedures.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using System.Xml.Linq;

namespace Storedprocedures.Controllers
{
    public class HomeController : Controller
    {
        string con = ConfigurationManager.ConnectionStrings["con"].ConnectionString;
        public ActionResult Index()
        {
            List<Students> obj=new List<Students>();
            SqlConnection sc=new SqlConnection(con);
            SqlCommand cmd = new SqlCommand("sp_getAllStudent", sc);
            cmd.CommandType=CommandType.StoredProcedure;    
            sc.Open();
            SqlDataReader  dr=cmd.ExecuteReader();
            while (dr.Read())
            {
                obj.Add(new Students
                {
                    Id = Convert.ToInt32(dr["Id"]),
                    Name = (dr["Name"].ToString()),
                    Age = Convert.ToInt32(dr["Age"]),
                    Gender = (dr["Gender"].ToString()),
                    Standard= (dr["Standard"].ToString()),
                    College=(dr["College"].ToString()),
                });
            
            }
            sc.Close();
            return View(obj);
        }
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(Students S)
        {
            SqlConnection sc = new SqlConnection(con);
            SqlCommand cmd = new SqlCommand("sp_getInsertStudent", sc);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Name", S.Name);
            cmd.Parameters.AddWithValue("@Age", S.Age);
            cmd.Parameters.AddWithValue("@Gender", S.Gender);
            cmd.Parameters.AddWithValue("@Standard", S.Standard);
            cmd.Parameters.AddWithValue("@College", S.College);
            sc.Open();
            cmd.ExecuteNonQuery();
            sc.Close();
            return RedirectToAction("Index");
        }
        public ActionResult Details(int id)
        {
            Students emps= new Students();
            SqlConnection sc = new SqlConnection(con);
            SqlCommand cmd = new SqlCommand("sp_getByIdStudent", sc);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Id", id);
            sc.Open();
            SqlDataReader dr= cmd.ExecuteReader();
            while (dr.Read()) 
            {


                emps.Id = Convert.ToInt32(dr["Id"]);
                emps.Name = (dr["Name"].ToString());
                emps.Age = Convert.ToInt32(dr["Age"]);
                emps.Gender = (dr["Gender"].ToString());
                emps.Standard = (dr["Standard"].ToString());
                emps.College = (dr["College"].ToString());
            }
            sc.Close();

            return View(emps);  
        }
       public ActionResult Edit(int id)
        {
            Students emps = new Students();
            SqlConnection sc = new SqlConnection(con);
            SqlCommand cmd = new SqlCommand("sp_getByIdStudent", sc);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Id", id);
            sc.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {


                emps.Id = Convert.ToInt32(dr["Id"]);
                emps.Name = (dr["Name"].ToString());
                emps.Age = Convert.ToInt32(dr["Age"]);
                emps.Gender = (dr["Gender"].ToString());
                emps.Standard = (dr["Standard"].ToString());
                emps.College = (dr["College"].ToString());
            }
            sc.Close();

            return View(emps);
        }
        [HttpPost]
        public ActionResult Edit(Students E)
        {
            SqlConnection sc = new SqlConnection(con);
            SqlCommand cmd = new SqlCommand("sp_getUpdateStudent", sc);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Id", E.Id);
            cmd.Parameters.AddWithValue("@Name", E.Name);
            cmd.Parameters.AddWithValue("@Age", E.Age);
            cmd.Parameters.AddWithValue("@Gender", E.Gender);
            cmd.Parameters.AddWithValue("@Standard", E.Standard);
            cmd.Parameters.AddWithValue("@College", E.College);
            sc.Open();
            cmd.ExecuteNonQuery();
            sc.Close();
            return RedirectToAction("Index");
        }
        public ActionResult Delete(int id)
        {
            Students emps = new Students();
            SqlConnection sc = new SqlConnection(con);
            SqlCommand cmd = new SqlCommand("sp_getByIdStudent", sc);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Id", id);
            sc.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {


                emps.Id = Convert.ToInt32(dr["Id"]);
                emps.Name = (dr["Name"].ToString());
                emps.Age = Convert.ToInt32(dr["Age"]);
                emps.Gender = (dr["Gender"].ToString());
                emps.Standard = (dr["Standard"].ToString());
                emps.College = (dr["College"].ToString());
            }
            sc.Close();

            return View(emps);
        }
        [HttpPost]
        [ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            Students emps = new Students();
            SqlConnection sc = new SqlConnection(con);
            SqlCommand cmd = new SqlCommand("sp_DeleteStudent", sc);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Id", id);
            sc.Open();
            cmd.ExecuteNonQuery();
            sc.Close();
            return RedirectToAction("Index", "Home");
        }
    }
}