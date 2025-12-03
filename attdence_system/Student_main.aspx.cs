using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection.Emit;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace attdence_system
{
	public partial class Student_main : System.Web.UI.Page
	{

        protected void Page_Load(object sender, EventArgs e)
        {
            /*if (!IsPostBack)
            {
                LoadSubjects();
            }*/
            string studentName = 
            StudentName.Text = Request.QueryString["name"];
        }

        private void LoadSubjects()
        {
            // Sample subjects; ideally, fetch from DB
            ddlSubjects.Items.Clear();
            ddlSubjects.Items.Add("NLP_Attendence1");
            ddlSubjects.Items.Add("AWT_Attendence1");
            ddlSubjects.Items.Add("IS_Attendence1");
            ddlSubjects.Items.Add("RM_Attendence1");
            ddlSubjects.Items.Add("AIML_Attendence1");
            ddlSubjects.Items.Add("UI_Attendence1");
            ddlSubjects.Items.Add("SC_Attendence1");
        }

        private void GeneratePieChartWithPercentage(int present, int absent)
        {
            int total = present + absent;
            double presentPercent = total > 0 ? (present * 100.0) / total : 0;
            double absentPercent = total > 0 ? (absent * 100.0) / total : 0;

            string script = $@"
        <script>
            var ctx2 = document.getElementById('pieChart').getContext('2d');
            new Chart(ctx2, {{
                type: 'pie',
                data: {{
                    labels: ['Present ({presentPercent:F1}%)', 'Absent ({absentPercent:F1}%)'],
                    datasets: [{{
                        data: [{present}, {absent}],
                        backgroundColor: ['#5cb85c', '#d9534f']
                    }}]
                }},
                options: {{
                    responsive: true
                }}
            }});
        </script>";
            ClientScript.RegisterStartupScript(this.GetType(), "pieChartScript", script);
        }

        protected void ddlSubjects_SelectedIndexChanged(object sender, EventArgs e)
        {

            string selectedTable = ddlSubjects.SelectedValue;
            string studentName = Request.QueryString["name"];
            //string studentName = Session["StudentName"]?.ToString() ?? "Harsh"; // fallback
            LoadSubjectSummary(studentName);
            //LoadLastAbsences(selectedTable, studentName);
            GenerateMonthlyTrendChart(selectedTable, studentName);


            // Subject-wise chart (Bar Chart)
            var attendanceCols = GetAttendanceColumns(selectedTable);
            var attendanceData = GetStudentAttendance(selectedTable, studentName, attendanceCols);
            int subjectPresent = attendanceData.Count(v => v == "Present");
            int subjectAbsent = attendanceData.Count(v => v == "Absent");
            GenerateBarChart(subjectPresent, subjectAbsent, selectedTable);

            // Overall Attendance (Pie Chart)
            int totalPresent = 0;
            int totalAbsent = 0;

            foreach (ListItem item in ddlSubjects.Items)
            {
                string table = item.Value;
                var cols = GetAttendanceColumns(table);
                var data = GetStudentAttendance(table, studentName, cols);
                totalPresent += data.Count(v => v == "Present");
                totalAbsent += data.Count(v => v == "Absent");
            }

            GeneratePieChartWithPercentage(totalPresent, totalAbsent);
            int total = totalPresent + totalAbsent;
            CheckAttendanceWarning(totalPresent, total);

        }

        private List<string> GetAttendanceColumns(string tableName)
        {
            List<string> columns = new List<string>();
            string connStr = ConfigurationManager.ConnectionStrings["AttendanceDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = $"SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = '{tableName}' AND COLUMN_NAME LIKE 'A_%'";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    columns.Add(reader.GetString(0));
                }
            }
            return columns;
        }

        private List<string> GetStudentAttendance(string tableName, string studentName, List<string> columns)
        {
            List<string> values = new List<string>();
            string connStr = ConfigurationManager.ConnectionStrings["AttendanceDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = $"SELECT * FROM {tableName} WHERE Name = @Name";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", studentName);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    foreach (string col in columns)
                    {
                        values.Add(reader[col]?.ToString());
                    }
                }
            }
            return values;
        }

        private void GenerateBarChart(int present, int absent, string subject)
        {
            string script = $@"
                <script>
                    var ctx1 = document.getElementById('barChart').getContext('2d');
                    new Chart(ctx1, {{
                        type: 'bar',
                        data: {{
                            labels: ['Present', 'Absent'],
                            datasets: [{{
                                label: '{subject} Attendance',
                                data: [{present}, {absent}],
                                backgroundColor: ['#5bc0de', '#f0ad4e']
                            }}]
                        }},
                        options: {{
                            scales: {{
                                y: {{
                                    beginAtZero: true
                                }}
                            }}
                        }}
                    }});
                </script>";
            ClientScript.RegisterStartupScript(this.GetType(), "barChartScript", script);
        }
        private void CheckAttendanceWarning(int present, int total)
        {
            double percentage = total > 0 ? (present * 100.0) / total : 0;
            lblWarning.Visible = percentage < 75;
            lblWarning.Text = $"Warning: Your attendance is below 75%! ({percentage:F2}%)";
        }
        private void LoadSubjectSummary(string studentName)
        {
            List<string> subjects = new List<string> { "NLP_Attendence1", "AWT_Attendence1", "AIML_Attendence1", "UI_Attendence1", "IS_Attendence1", "RM_Attendence1", "SC_Attendence1" };
            DataTable dt = new DataTable();
            dt.Columns.Add("Subject");
            dt.Columns.Add("Present");
            dt.Columns.Add("Absent");
            dt.Columns.Add("Percentage");

            foreach (string subject in subjects)
            {
                var cols = GetAttendanceColumns(subject);
                var data = GetStudentAttendance(subject, studentName, cols);
                int present = data.Count(d => d == "Present");
                int absent = data.Count(d => d == "Absent");
                int total = present + absent;
                double percent = total > 0 ? (present * 100.0) / total : 0;

                dt.Rows.Add(subject.Replace("_Attendence1", ""), present, absent, $"{percent:F2}%");
            }

            gvSummary.DataSource = dt;
            gvSummary.DataBind();
        }
        private void GenerateMonthlyTrendChart(string tableName, string studentName)
        {
            var columns = GetAttendanceColumns(tableName);
            var attendanceData = GetStudentAttendance(tableName, studentName, columns);

            // Dictionary to count presents per month
            Dictionary<string, int> monthlyCounts = new Dictionary<string, int>();

            for (int i = 0; i < columns.Count; i++)
            {
                string datePart = columns[i].Substring(2); // remove "A_"
                if (DateTime.TryParseExact(datePart, "dd-MM-yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime date))
                {
                    string monthKey = date.ToString("MMM yyyy"); // Ex: Apr 2025
                    if (attendanceData[i] == "Present")
                    {
                        if (!monthlyCounts.ContainsKey(monthKey))
                            monthlyCounts[monthKey] = 0;

                        monthlyCounts[monthKey]++;
                    }
                }
            }

            // Sort by date
            var sortedMonths = monthlyCounts.OrderBy(kvp => DateTime.ParseExact(kvp.Key, "MMM yyyy", null));

            // Build JS arrays
            string labels = string.Join(", ", sortedMonths.Select(x => $"'{x.Key}'"));
            string data = string.Join(", ", sortedMonths.Select(x => x.Value));

            string script = $@"
        <script>
            var ctx = document.getElementById('monthlyTrendChart').getContext('2d');
            new Chart(ctx, {{
                type: 'line',
                data: {{
                    labels: [{labels}],
                    datasets: [{{
                        label: 'Monthly Present Days',
                        data: [{data}],
                        backgroundColor: '#4e73df'
                    }}]
                }},
                options: {{
                    scales: {{
                        y: {{
                            beginAtZero: true
                        }}
                    }}
                }}
            }});
        </script>";

            ClientScript.RegisterStartupScript(this.GetType(), "monthlyTrendChartScript", script);
        }

        /*private void LoadLastAbsences(string tableName, string studentName)
        {
            List<string> cols = GetAttendanceColumns(tableName);
            List<string> absences = new List<string>();

            string connStr = ConfigurationManager.ConnectionStrings["AttendanceDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = $"SELECT * FROM {tableName} WHERE Name = @Name";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", studentName);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    foreach (string col in cols)
                    {
                        if (reader[col]?.ToString() == "Absent")
                        {
                            string dateStr = col.Substring(2); // removing "A_"
                            absences.Add(dateStr);
                        }
                    }
                }
            }

            var last5 = absences.OrderByDescending(d => string.Parse(d)).Take(1)
                                .Select(d => new { Date = int.Parse(d).ToString("yyyy MM dd") });

            lvAbsences.DataSource = last5;
            lvAbsences.DataBind();
        }
*/

        /*private void GeneratePieChart(int present, int absent)
        {
            string script = $@"
                <script>
                    var ctx2 = document.getElementById('pieChart').getContext('2d');
                    new Chart(ctx2, {{
                        type: 'pie',
                        data: {{
                            labels: ['Present', 'Absent'],
                            datasets: [{{
                                data: [{present}, {absent}],
                                backgroundColor: ['#5cb85c', '#d9534f']
                            }}]
                        }},
                        options: {{
                            responsive: true
                        }}
                    }});
                </script>";
            ClientScript.RegisterStartupScript(this.GetType(), "pieChartScript", script);
        }*/
    }

}