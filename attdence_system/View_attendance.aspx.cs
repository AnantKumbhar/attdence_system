using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace attdence_system
{
	public partial class View_attendance : System.Web.UI.Page
	{
        //string subject = Sub.SelectedValue;
        protected void Page_Load(object sender, EventArgs e)
        {
            string subject = Sub.SelectedValue;
            ChartDataJson.Text = "[]";
        }

        private void LoadColumnNames()
        {
            string subject = Sub.SelectedValue;
            string connectionString = ConfigurationManager.ConnectionStrings["AttendanceDB"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                DataTable schema = conn.GetSchema("Columns", new string[] { null, null, subject, null });

                // Filter: Skip first two columns
                DataTable filteredSchema = schema.Clone(); // Clone structure only
                for (int i = 2; i < schema.Rows.Count; i++) // Start from 3rd column (index 2)
                {
                    filteredSchema.ImportRow(schema.Rows[i]);
                }

                ddlFromStatus.DataSource = filteredSchema;
                ddlFromStatus.DataTextField = "COLUMN_NAME";
                ddlFromStatus.DataValueField = "COLUMN_NAME";
                ddlFromStatus.DataBind();

                ddlToStatus.DataSource = filteredSchema;
                ddlToStatus.DataTextField = "COLUMN_NAME";
                ddlToStatus.DataValueField = "COLUMN_NAME";
                ddlToStatus.DataBind();
            }
        }


        public class AttendanceGraphData
        {
            public string DateLabel { get; set; }
            public int PresentCount { get; set; }
            public int AbsentCount { get; set; }
        }

        [WebMethod]
        public  List<AttendanceGraphData> GetAttendanceChartData()
        {
            string subject = Sub.SelectedValue;
            var result = new List<AttendanceGraphData>();
            string connStr = ConfigurationManager.ConnectionStrings["AttendanceDB"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();

                var columns = new List<string>();
                using (SqlCommand cmd = new SqlCommand($"SELECT TOP 100 * FROM {subject}", con))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    var schema = reader.GetSchemaTable();
                    foreach (DataRow row in schema.Rows)
                    {
                        string colName = row["ColumnName"].ToString();
                        if (colName != "RollNo" && colName != "Name")
                            columns.Add(colName);
                    }
                }

                foreach (var col in columns)
                {
                    string query = $@"
                        SELECT 
                            SUM(CASE WHEN CAST([{col}] AS VARCHAR) = 'Present' THEN 1 ELSE 0 END) AS PresentCount,
                            SUM(CASE WHEN CAST([{col}] AS VARCHAR) = 'Absent' THEN 1 ELSE 0 END) AS AbsentCount
                        FROM {subject}";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            result.Add(new AttendanceGraphData
                            {
                                DateLabel = col.Replace("A_", "").Replace("_", ":").Replace("T", " "),
                                PresentCount = Convert.ToInt32(reader["PresentCount"]),
                                AbsentCount = Convert.ToInt32(reader["AbsentCount"])
                            });
                        }
                    }
                }
            }

            return result;
        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            string subject = Sub.SelectedValue;
            string connStr = ConfigurationManager.ConnectionStrings["AttendanceDB"].ConnectionString;
            var result = new List<AttendanceGraphData>();

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();

                // Step 1: Get all attendance columns (those that start with "A_")
                var columns = new List<string>();
                using (SqlCommand cmd = new SqlCommand($"SELECT TOP 100 * FROM {subject}", con))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        var schema = reader.GetSchemaTable();
                        foreach (DataRow row in schema.Rows)
                        {
                            string colName = row["ColumnName"].ToString();
                            if (colName.StartsWith("A_"))
                                columns.Add(colName);
                        }
                    }
                }

                // Step 2: Find range between selected dropdowns
                int fromIndex = columns.IndexOf(ddlFromStatus.SelectedValue);
                int toIndex = columns.IndexOf(ddlToStatus.SelectedValue);

                if (fromIndex > toIndex)
                {
                    int temp = fromIndex;
                    fromIndex = toIndex;
                    toIndex = temp;
                }

                var selectedColumns = columns.GetRange(fromIndex, toIndex - fromIndex + 1);

                // Step 3: Query Present and Absent for each selected column
                foreach (string col in selectedColumns)
                {
                    string query = $@"
                SELECT 
                    SUM(CASE WHEN [{col}] = 'Present' THEN 1 ELSE 0 END) AS PresentCount,
                    SUM(CASE WHEN [{col}] = 'Absent' THEN 1 ELSE 0 END) AS AbsentCount
                FROM {subject}";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                result.Add(new AttendanceGraphData
                                {
                                    DateLabel = col.Substring(2).Replace("_", ":").Replace("T", " "),
                                    PresentCount = Convert.ToInt32(reader["PresentCount"]),
                                    AbsentCount = Convert.ToInt32(reader["AbsentCount"])
                                });
                            }
                        }
                    }
                }
            }

            JavaScriptSerializer js = new JavaScriptSerializer();
            ChartDataJson.Text = js.Serialize(result);
        }

        protected void sub_btn_Click(object sender, EventArgs e)
        {
            
            
                LoadColumnNames();
            

        }
    }
}