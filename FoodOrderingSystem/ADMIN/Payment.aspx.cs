using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
public partial class ADMIN_Payment : System.Web.UI.Page
{
    Payment_Bal pb=new Payment_Bal(gconnect.constr);
    void disp()
    {
        SqlDataReader read=pb.display_Email("Payment_Mast_display_email");
            drpemail.DataSource =read;
            drpemail.DataTextField ="Email";
            drpemail.DataValueField ="Email";
            drpemail.DataBind();
            drpemail.Items.Insert(0,"SELECT");
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if(Page.IsPostBack!=true)
        {
            disp();
        }
        lbl.Text = "";
    }
    protected void btnselect_Click(object sender, EventArgs e)
    {
        if (drpemail.SelectedIndex == 0)
        {
            Response.Write("<script>alert('Select Email');<script>");
        }
        else
        {
            SqlDataReader rr = pb.display_through_Email("Payment_Mast_display_through_email",drpemail.SelectedItem.Text);
            gvgrid.DataSource =rr;
            gvgrid.DataBind();
            lbl.Text = "Total Record = " + gvgrid.Rows.Count.ToString();
        }
    }
    protected void gvgrid_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}