using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace attdence_system
{
	public partial class attendance_table : System.Web.UI.Page
	{
        string conStr = ConfigurationManager.ConnectionStrings["AttendanceDB"].ConnectionString;


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
            }

        }
        private void BindGrid()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {

                string tableName = Request.QueryString["batch"];

                string query = $"SELECT RollNo, Name FROM {tableName}";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvAttendance.DataSource = dt;
                gvAttendance.DataBind();
            }
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {

            string Sub_att = Request.QueryString["sub"];
            string dateColumn = "A_" + Request.QueryString["date"].Replace(":", "_").Replace("-", "_").Replace(" ", "_");
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string addColumnQuery = $"ALTER TABLE {Sub_att} ADD {dateColumn} VARCHAR(10)";
                SqlCommand alterCmd = new SqlCommand(addColumnQuery, con);
                con.Open();
                alterCmd.ExecuteNonQuery();
            }
            foreach (GridViewRow row in gvAttendance.Rows)
            {
                string rollNo = row.Cells[0].Text;
                string name = row.Cells[1].Text;

                RadioButton rdoPresent = (RadioButton)row.FindControl("rdoPresent");
                RadioButton rdoAbsent = (RadioButton)row.FindControl("rdoAbsent");

                string status = rdoPresent.Checked ? "Present" : rdoAbsent.Checked ? "Absent" : "NotMarked";

                if (status != "NotMarked")
                {
                    SaveAttendance(rollNo, name, status);
                }
            }
            Response.Redirect("teacher_main.aspx");

        }
        private void SaveAttendance(string rollNo, string name, string status)
        {

            string Sub_att = Request.QueryString["sub"];
            string dateColumn = "A_" + Request.QueryString["date"].Replace(":", "_").Replace("-", "_").Replace(" ", "_");
            using (SqlConnection con = new SqlConnection(conStr))
            {

                string updateQuery = $"UPDATE {Sub_att} SET {dateColumn} = @Status WHERE RollNo = @RollNo";
                SqlCommand cmd = new SqlCommand(updateQuery, con);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@RollNo", rollNo);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        protected void gvAttendance_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // You can perform logic for each row here if needed
                // Example: accessing data bound items like
                string rollNo = DataBinder.Eval(e.Row.DataItem, "RollNo").ToString();
            }
        }

    }
}