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
	public partial class Register : System.Web.UI.Page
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
                //string query = $"INSERT INTO {divtable} (Name, RollNo,Div,Email, Password) VALUES (@FullName, @RollNO,@Div,@Email, @Password)";
                //string query1 = $"INSERT INTO {divtable} (Name, RollNo,Div,Email, Password) OUTPUT inserted.RollNo, inserted.Name INTO UI_Attendence1 VALUES (@FullName, @RollNO,@Div,@Email, @Password)";
                string query = $@"DECLARE @TempTable TABLE (RollNo INT, Name NVARCHAR(255));  
INSERT INTO {divtable} (Name, RollNo, Div, Email, Password) OUTPUT 
inserted.RollNo, inserted.Name INTO @TempTable VALUES (@FullName, @RollNO, @Div, @Email, @Password); 
INSERT INTO AWT_Attendence1 (RollNo, Name) SELECT RollNo, Name FROM @TempTable; 
INSERT INTO NLP_Attendence1 (RollNo, Name) SELECT RollNo, Name FROM @TempTable;
INSERT INTO RM_Attendence1 (RollNo, Name) SELECT RollNo, Name FROM @TempTable; 
INSERT INTO IS_Attendence1 (RollNo, Name) SELECT RollNo, Name FROM @TempTable;
INSERT INTO UI_Attendence1 (RollNo, Name) SELECT RollNo, Name FROM @TempTable; 
INSERT INTO AIML_Attendence1 (RollNo, Name) SELECT RollNo, Name FROM @TempTable; 
INSERT INTO SC_Attendence1 (RollNo, Name) SELECT RollNo, Name FROM @TempTable;";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@FullName", txtStudentName.Text);
                cmd.Parameters.AddWithValue("@RollNo", txtRollNumber.Text);
                cmd.Parameters.AddWithValue("@Div", Divbtn.SelectedValue);
                cmd.Parameters.AddWithValue("@Email", txtStudentEmail.Text);
                cmd.Parameters.AddWithValue("@Password", txtStudentPassword.Text);
                con.Open();
                cmd.ExecuteNonQuery();
                Response.Redirect("Student_main.aspx?name=" + txtStudentName.Text);
                //Response.Redirect("Student_main.aspx");
            }
        }

        protected void btnRegisterTeacher_Click(object sender, EventArgs e)
        {
            // Save teacher to database
            string cs = ConfigurationManager.ConnectionStrings["AttendanceDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "INSERT INTO teacher (FullName, Email, Password) VALUES (@FullName, @Email, @Password)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@FullName", txtTeacherName.Text);
                cmd.Parameters.AddWithValue("@Email", txtTeacherEmail.Text);
                cmd.Parameters.AddWithValue("@Password", txtTeacherPassword.Text);
                con.Open();
                cmd.ExecuteNonQuery();

                Response.Redirect("teacher_main.aspx");
            }
        }

        protected void btnRegisterAdmin_Click(object sender, EventArgs e)
        {
            // Save admin to database
            string cs = ConfigurationManager.ConnectionStrings["AttendanceDB"].ConnectionString;
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "INSERT INTO admin (FullName, Email, Password) VALUES (@FullName, @Email, @Password)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@FullName", txtAdminName.Text);
                cmd.Parameters.AddWithValue("@Email", txtAdminEmail.Text);
                cmd.Parameters.AddWithValue("@Password", txtAdminPassword.Text);
                con.Open();
                cmd.ExecuteNonQuery();
                Response.Redirect("Admin_main.aspx");
            }
        }
    }
}