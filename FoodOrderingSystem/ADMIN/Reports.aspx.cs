using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
public partial class ADMIN_Reports : System.Web.UI.Page
{
    Orders_Bal obb = new Orders_Bal(gconnect.constr);
    void disp()
    {
        drpemail.DataSource = obb.search_Emailid("Order_Mast_searching_Emailid");
        drpemail.DataTextField ="Email";
        drpemail.DataValueField ="Email";
        drpemail.DataBind();
        drpemail.Items.Insert(0, "SELECT");
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Page.IsPostBack != true)
        {
            disp();
        }
        lbl.Text = "";
    }
    protected void btnselect_Click(object sender, EventArgs e)
    {
        if (drpemail.SelectedIndex == 0)
        {
            //lbl.Text = "Select Email";
            Response.Write("<script>alert('Select Email');</script>");
        }
        else
        {
            DataTable dtt = obb.search_through_Email2("Order_Mast_Email",drpemail.SelectedItem.Text);
            GridView1.DataSource =dtt;
            GridView1.DataBind();
            lbl.Text = "Total Record = " + GridView1.Rows.Count.ToString();
        }
    }
}