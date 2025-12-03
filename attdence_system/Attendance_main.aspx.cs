using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace attdence_system
{
	public partial class Attendance_main : System.Web.UI.Page
	{
		protected void Page_Load(object sender, EventArgs e)
		{

		}

        protected void Take_att_btn_Click(object sender, EventArgs e)
        {
            Response.Redirect("attendance_table.aspx?batch=" + DropDownList1.SelectedValue +
                 "&date=" + TextBox1.Text + "&sub=" + DropDownList2.SelectedValue);
        }
    }
}