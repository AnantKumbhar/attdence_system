using ClosedXML.Excel;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
namespace attdence_system
{
	public partial class Admin_main : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{

		}
        protected void btnExportExcel_Click(object sender, EventArgs e)
        {
            DataTable overallAttendance = GetDynamicAttendanceSummary(); // same method used for PDF

            using (XLWorkbook wb = new XLWorkbook())
            {
                wb.Worksheets.Add(overallAttendance, "OverallAttendance");

                Response.Clear();
                Response.Buffer = true;
                Response.Charset = "";
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment;filename=OverallAttendance.xlsx");

                using (MemoryStream ms = new MemoryStream())
                {
                    wb.SaveAs(ms);
                    ms.WriteTo(Response.OutputStream);
                    Response.Flush();
                    Response.End();
                }
            }
        }


        protected void btnExportPDF_Click(object sender, EventArgs e)
        {
            DataTable allData = GetDynamicAttendanceSummary();

            using (MemoryStream ms = new MemoryStream())
            {
                Document doc = new Document();
                PdfWriter.GetInstance(doc, ms);
                doc.Open();

                Paragraph title = new Paragraph("Overall Attendance Report", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16));
                title.Alignment = Element.ALIGN_CENTER;
                title.SpacingAfter = 20f;
                doc.Add(title);

                PdfPTable table = new PdfPTable(allData.Columns.Count);
                table.WidthPercentage = 100;

                // Add headers
                foreach (DataColumn col in allData.Columns)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(col.ColumnName));
                    cell.BackgroundColor = BaseColor.LIGHT_GRAY;
                    table.AddCell(cell);
                }

                // Add rows
                foreach (DataRow row in allData.Rows)
                {
                    foreach (var item in row.ItemArray)
                    {
                        table.AddCell(item.ToString());
                    }
                }

                doc.Add(table);
                doc.Close();

                Response.ContentType = "application/pdf";
                Response.AddHeader("Content-Disposition", "attachment; filename=OverallAttendance.pdf");
                Response.BinaryWrite(ms.ToArray());
                Response.End();
            }
        }
        private DataTable GetDynamicAttendanceSummary()
        {
            DataTable finalTable = new DataTable();
            finalTable.Columns.Add("RollNo");
            finalTable.Columns.Add("Name");

            string[] subjects = { "NLP_Attendence1", "AWT_Attendence1", "AIML_Attendence1", "UI_Attendence1", "IS_Attendence1", "RM_Attendence1", "SC_Attendence1" }; // Your table names
            string connStr = ConfigurationManager.ConnectionStrings["AttendanceDB"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                foreach (string subject in subjects)
                {
                    string getColsQuery = $"SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = '{subject}' AND COLUMN_NAME LIKE 'A_%'";
                    SqlCommand getColsCmd = new SqlCommand(getColsQuery, con);
                    SqlDataAdapter adapter = new SqlDataAdapter(getColsCmd);
                    DataTable colsTable = new DataTable();
                    adapter.Fill(colsTable);

                    List<string> attendanceCols = new List<string>();
                    foreach (DataRow col in colsTable.Rows)
                    {
                        attendanceCols.Add($"[{col["COLUMN_NAME"]}]");
                    }

                    if (attendanceCols.Count == 0) continue;

                    string sumQuery = $"SELECT RollNo, Name, " +
                        $"(SELECT COUNT(*) FROM (VALUES {string.Join(",", attendanceCols.Select(c => $"({c})"))}) AS Attendance(val) WHERE val = 'Present') AS PresentCount " +
                        $"FROM {subject}";

                    SqlDataAdapter da = new SqlDataAdapter(sumQuery, con);
                    DataTable subjectData = new DataTable();
                    da.Fill(subjectData);

                    if (!finalTable.Columns.Contains(subject + "_Present"))
                        finalTable.Columns.Add(subject + "_Present");

                    foreach (DataRow row in subjectData.Rows)
                    {
                        string roll = row["RollNo"].ToString();
                        DataRow existing = finalTable.Select($"RollNo = '{roll}'").FirstOrDefault();

                        if (existing == null)
                        {
                            DataRow newRow = finalTable.NewRow();
                            newRow["RollNo"] = roll;
                            newRow["Name"] = row["Name"];
                            newRow[subject + "_Present"] = row["PresentCount"];
                            finalTable.Rows.Add(newRow);
                        }
                        else
                        {
                            existing[subject + "_Present"] = row["PresentCount"];
                        }
                    }
                }
            }

            return finalTable;
        }
        private DataTable GetDefaulterList(double thresholdPercent = 75.0)
        {
            DataTable defaulters = new DataTable();
            defaulters.Columns.Add("RollNo");
            defaulters.Columns.Add("Name");
            defaulters.Columns.Add("TotalSessions", typeof(int));
            defaulters.Columns.Add("TotalPresents", typeof(int));
            defaulters.Columns.Add("Percentage", typeof(double));

            string[] subjectTables = { "NLP_Attendence1", "AWT_Attendence1", "AIML_Attendence1", "UI_Attendence1", "IS_Attendence1", "RM_Attendence1", "SC_Attendence1" }; // your subject table names
            string connStr = ConfigurationManager.ConnectionStrings["AttendanceDB"].ConnectionString;

            Dictionary<string, (string Name, int Presents, int Sessions)> studentMap = new Dictionary<string, (string, int, int)>();

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();

                foreach (string subject in subjectTables)
                {
                    // Get all dynamic attendance columns
                    string colQuery = $"SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = '{subject}' AND COLUMN_NAME LIKE 'A_%'";
                    SqlCommand cmd = new SqlCommand(colQuery, con);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable cols = new DataTable();
                    adapter.Fill(cols);

                    List<string> attendanceCols = cols.AsEnumerable().Select(r => $"[{r["COLUMN_NAME"]}]").ToList();
                    if (attendanceCols.Count == 0) continue;

                    // Build Present count for each student
                    string query = $"SELECT RollNo, Name, " +
                                   $"(SELECT COUNT(*) FROM (VALUES {string.Join(",", attendanceCols.Select(c => $"({c})"))}) AS Attendance(val) WHERE val = 'Present') AS PresentCount " +
                                   $"FROM {subject}";

                    SqlCommand countCmd = new SqlCommand(query, con);
                    SqlDataAdapter da = new SqlDataAdapter(countCmd);
                    DataTable subjectData = new DataTable();
                    da.Fill(subjectData);

                    foreach (DataRow row in subjectData.Rows)
                    {
                        string roll = row["RollNo"].ToString();
                        string name = row["Name"].ToString();
                        int presents = Convert.ToInt32(row["PresentCount"]);
                        int sessions = attendanceCols.Count;

                        if (studentMap.ContainsKey(roll))
                        {
                            var data = studentMap[roll];
                            studentMap[roll] = (name, data.Presents + presents, data.Sessions + sessions);
                        }
                        else
                        {
                            studentMap[roll] = (name, presents, sessions);
                        }
                    }
                }

                // Now filter for defaulters
                foreach (var student in studentMap)
                {
                    double percent = (student.Value.Sessions == 0) ? 0 : (student.Value.Presents * 100.0) / student.Value.Sessions;
                    if (percent < thresholdPercent)
                    {
                        defaulters.Rows.Add(student.Key, student.Value.Name, student.Value.Sessions, student.Value.Presents, Math.Round(percent, 2));
                    }
                }
            }

            return defaulters;
        }


        protected void btnExportDefaulters_Click(object sender, EventArgs e)
        {
            DataTable defaulters = GetDefaulterList(75); // threshold is 75%

            using (MemoryStream ms = new MemoryStream())
            {
                Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 10f, 10f);
                PdfWriter.GetInstance(pdfDoc, ms);
                pdfDoc.Open();

                // Add Title
                pdfDoc.Add(new Paragraph("Defaulter List"));
                pdfDoc.Add(new Paragraph(" "));

                // Add Table
                PdfPTable table = new PdfPTable(defaulters.Columns.Count);
                foreach (DataColumn column in defaulters.Columns)
                {
                    table.AddCell(new Phrase(column.ColumnName));
                }

                foreach (DataRow row in defaulters.Rows)
                {
                    foreach (var cell in row.ItemArray)
                    {
                        table.AddCell(new Phrase(cell.ToString()));
                    }
                }

                pdfDoc.Add(table);
                pdfDoc.Close();

                Response.ContentType = "application/pdf";
                Response.AddHeader("content-disposition", "attachment;filename=Defaulters.pdf");
                Response.BinaryWrite(ms.ToArray());
                Response.Flush();
                Response.End();
            }
        }

        protected void btnSubExport_Click(object sender, EventArgs e)
        {
            String selsub = sublist.SelectedValue;
            string connStr = ConfigurationManager.ConnectionStrings["AttendanceDB"].ConnectionString;
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connStr))
            {
                using (SqlCommand cmd = new SqlCommand($"SELECT * FROM {selsub}", con))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            using (XLWorkbook wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt, "Attendance");

                Response.Clear();
                Response.Buffer = true;
                Response.Charset = "";
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                Response.AddHeader("content-disposition", "attachment;filename=Attendance.xlsx");

                using (MemoryStream MyMemoryStream = new MemoryStream())
                {
                    wb.SaveAs(MyMemoryStream);
                    MyMemoryStream.WriteTo(Response.OutputStream);
                    Response.Flush();
                    Response.End();
                }
            }
        }

        protected void btnSubExportPdf_Click(object sender, EventArgs e)
        {
            string connStr = ConfigurationManager.ConnectionStrings["AttendanceDB"].ConnectionString;
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(connStr))
            {
                using (SqlCommand cmd = new SqlCommand($"SELECT * FROM {sublist.SelectedValue}", con))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            // Create PDF table
            PdfPTable pdfTable = new PdfPTable(dt.Columns.Count);
            pdfTable.WidthPercentage = 100;

            // Add column headers
            foreach (DataColumn column in dt.Columns)
            {
                PdfPCell cell = new PdfPCell(new Phrase(column.ColumnName));
                cell.BackgroundColor = BaseColor.LIGHT_GRAY;
                pdfTable.AddCell(cell);
            }

            // Add data rows
            foreach (DataRow row in dt.Rows)
            {
                foreach (object cellData in row.ItemArray)
                {
                    pdfTable.AddCell(cellData?.ToString() ?? "");
                }
            }

            // Export to PDF
            Document pdfDoc = new Document(PageSize.A4.Rotate(), 10f, 10f, 10f, 10f);
            MemoryStream memoryStream = new MemoryStream();

            PdfWriter.GetInstance(pdfDoc, memoryStream);
            pdfDoc.Open();
            pdfDoc.Add(pdfTable);
            pdfDoc.Close();

            byte[] bytes = memoryStream.ToArray();
            memoryStream.Close();

            // Download the PDF
            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader("content-disposition", "attachment;filename=Attendance.pdf");
            Response.Buffer = true;
            Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Response.BinaryWrite(bytes);
            Response.End();
        }
    }
}