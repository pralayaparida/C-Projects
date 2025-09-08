using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
public partial class ADMIN_ViewProduct : System.Web.UI.Page
{
    Product_Bal pb = new Product_Bal(gconnect.constr);
    void disp()
    {
       DataTable dt = pb.dispp("product_display");
       GridView1.DataSource = dt;
       GridView1.DataBind();
       lblcnt.Text = dt.Rows.Count.ToString();
    }
    static int id;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Page.IsPostBack != true)
        {
            disp();
        }
        
    }
    protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridView1.PageIndex = e.NewPageIndex;
        disp();

    }
    protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        id = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);
        pb.Delete("product_Delete",id);
        disp();
    }
    protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
    {
        GridView1.EditIndex = e.NewEditIndex;
        disp();
    }
    protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        GridView1.EditIndex = -1;
        disp();
    }
}