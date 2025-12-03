using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace attdence_system
{
	public partial class Login : System.Web.UI.Page
	{
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ShowPanel("student"); // Default
            }
        }

        private void ShowPanel(string role)
        {
            pnlStudent.Visible = role == "student";
            pnlTeacher.Visible = role == "teacher";
            pnlAdmin.Visible = role == "admin";
        }

        protected void btnStudent_Click(object sender, EventArgs e)
        {
            ShowPanel("student");
        }

        protected void btnTeacher_Click(object sender, EventArgs e)
        {
            ShowPanel("teacher");
        }

        protected void btnAdmin_Click(object sender, EventArgs e)
        {
            ShowPanel("admin");
        }

        protected void btnRegisterStudent_Click(object sender, EventArgs e)
        {
            string divtable = Divbtn.SelectedValue;
            // Save student to database
            string cs = ConfigurationManager.ConnectionStrings["AttendanceDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = $"SELECT COUNT(*) FROM {divtable} WHERE Name=@Name AND Password=@Password";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", txtstudentName.Text);
                cmd.Parameters.AddWithValue("@Password", txtStudentPassword.Text);
                con.Open();
                int count = (int)cmd.ExecuteScalar();

                if (count == 1)
                    Response.Redirect("Student_main.aspx?name="+ txtstudentName.Text);
                
                else
                    lblMessage.Text = "Invalid Email or Password.";
            }
        }

        protected void btnRegisterTeacher_Click(object sender, EventArgs e)
        {
            // Save teacher to database
            string cs = ConfigurationManager.ConnectionStrings["AttendanceDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT COUNT(*) FROM teacher WHERE Email=@Email AND Password=@Password";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Email", txtTeacherEmail.Text);
                cmd.Parameters.AddWithValue("@Password", txtTeacherPassword.Text);
                con.Open();
                int count = (int)cmd.ExecuteScalar();

                if (count == 1)
                    Response.Redirect("teacher_main.aspx");
                else
                    lblMessage.Text = "Invalid Email or Password.";
            }
        }

        protected void btnRegisterAdmin_Click(object sender, EventArgs e)
        {
            // Save admin to database
            string cs = ConfigurationManager.ConnectionStrings["AttendanceDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT COUNT(*) FROM admin WHERE Email=@Email AND Password=@Password";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Email", txtAdminEmail.Text);
                cmd.Parameters.AddWithValue("@Password", txtAdminPassword.Text);
                con.Open();
                int count = (int)cmd.ExecuteScalar();

                if (count == 1)
                    Response.Redirect("Admin_main.aspx");
                else
                    lblMessage.Text = "Invalid Email or Password.";
            }
        }
    }
}