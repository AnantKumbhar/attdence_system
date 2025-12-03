using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace attdence_system
{
	public partial class teacher_main : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{

		}

        

        protected void View_attendance_btn_Click(object sender, EventArgs e)
        {
            Response.Redirect("View_attendance.aspx");
        }

        protected void Attendence_btn_Click(object sender, EventArgs e)
        {
            Response.Redirect("Attendance_main.aspx");
        }
    }
}