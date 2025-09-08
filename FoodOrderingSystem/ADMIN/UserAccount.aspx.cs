using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
public partial class ADMIN_UserAccount : System.Web.UI.Page
{
    Regst_Bal rb = new Regst_Bal(gconnect.constr);
    void disp()
    {
        SqlDataReader read = rb.search_User("User_Display");
        GridView2.DataSource =read;
        GridView2.DataBind();
        lbl.Text = GridView2.Rows.Count.ToString();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Page.IsPostBack != true)
        {
            disp();
        }
    }
    protected void GridView2_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}