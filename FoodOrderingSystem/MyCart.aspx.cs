using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
public partial class Member_MyCart : System.Web.UI.Page
{
    Orders_Bal ob = new Orders_Bal(gconnect.constr);
    public static int statuss = 0;
    void grid_display()
    {
        Order_Entity oe = new Order_Entity
        {
            Email = Session["email"],
            Status = statuss,
        };
        SqlDataReader rr = ob.search("Order_Mast_Disp",oe);
        GridView1.DataSource = rr;
        GridView1.DataBind();
        lbl.Text = GridView1.Rows.Count.ToString();
        if (GridView1.Rows.Count == 0)
        {

            btnchckout.Visible = false;
            Button1.Visible = false;
        }
        else
        {
            btnchckout.Visible = true;
            Button1.Visible = true;

        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Page.IsPostBack != true)
        {
            grid_display();
        }
    }
    protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        int oidd = (int)GridView1.DataKeys[e.RowIndex].Value;
        TextBox txtt = GridView1.Rows[e.RowIndex].Cells[3].FindControl("txtq") as TextBox;
        string pricee = GridView1.Rows[e.RowIndex].Cells[2].Text;
        float  tpricee = Convert.ToInt32(pricee) * Convert.ToInt32(txtt.Text);

        Order_Entity oee1 = new Order_Entity
        {
            Oid = oidd,
            Qnt = Convert.ToInt32(txtt.Text),
            TotalPrice = tpricee
        };
        ob.Update("Update_Order_Mast",oee1);
        Response.Write("<script>alert('Updated Successfully');</script>");
        grid_display();

    }
    protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int oidd = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);
        ob.Delete("Delete_Order_Mast",oidd);
        Response.Write("<script>alert('Delete Successfully');</script>");
        grid_display();
        lbl.Text=GridView1.Rows.Count.ToString();
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        Response.Redirect("Home.aspx");
    }
    protected void btnchckout_Click(object sender, EventArgs e)
    {
        Response.Redirect("Payment.aspx");
    }
}