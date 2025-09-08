using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
public partial class Member_MyOrder : System.Web.UI.Page
{
    Orders_Bal obb = new Orders_Bal(gconnect.constr);
    void disp()
    {
        DataTable dt;
        dt = obb.search_through_Email("Order_Mast_Email",Session["email"].ToString());
        GridView1.DataSource=dt;
        GridView1.DataBind();
        lbl.Text = GridView1.Rows.Count.ToString();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Page.IsPostBack != true)
        {
            disp();
        }
    }
}