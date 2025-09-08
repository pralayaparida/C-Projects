using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
public partial class ADMIN_NewOrder : System.Web.UI.Page
{

    Orders_Bal ob = new Orders_Bal(gconnect.constr);
    public static int status = 1;
    void disp()
    {
        DataTable dt = ob.search_through_status("Order_Mast_searching_through_status", status);
        GridView1.DataSource=dt;
        GridView1.DataBind();
        lbll.Text = GridView1.Rows.Count.ToString();

    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Page.IsPostBack == false)
        {
            if (Page.IsPostBack != true)
            {
                disp();
            }
            
        }
    }
    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int oid = Convert.ToInt32(e.CommandArgument.ToString());
        Order_Entity oee = new Order_Entity
        {
            Oid=oid,
            Status=status
        };
        ob.Update_Status2("Order_Mast_update",oee);
        disp();
    }
    protected void lnkclear_Click(object sender, EventArgs e)
    {

    }
}