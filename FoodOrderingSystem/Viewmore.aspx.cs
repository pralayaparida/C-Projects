using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
public partial class Viewmore : System.Web.UI.Page
{

    Product_Bal pb = new Product_Bal(gconnect.constr);
    void details()
    {
        SqlDataReader read = pb.search("product_search", Session["vid"]);
        if (read.Read() == true)
        {
            lblname.Text = read[1].ToString();
            lblprice.Text = read[3].ToString();
            lbldetail.Text = read[2].ToString();
            lblcate.Text = read[5].ToString();
            Image1.ImageUrl = read[4].ToString();
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
         if (Page.IsPostBack != true)
        {
            details();
        }

    }

    protected void Button1_Click1(object sender, EventArgs e)
    {
        Response.Redirect("Login.aspx");
    }
}