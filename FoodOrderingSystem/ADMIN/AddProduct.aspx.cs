using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
public partial class ADMIN_AddProduct : System.Web.UI.Page
{

    Product_Bal pb = new Product_Bal(gconnect.constr);
    public static object idd;
    void auto_no()
    {
        object id = pb.autogenereted_id("Product_mastAutono");
        if (id.ToString() == "")
        {
            idd =1;
           
        }
        else
        {
            idd = id;
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Page.IsPostBack != true)
        {
            auto_no();
        }
    }
    protected void Button7_Click(object sender, EventArgs e)
    {
       
        if (FileUpload1.HasFile)
        {
            FileUpload1.SaveAs(Server.MapPath("~/product/" + FileUpload1.FileName));
            Product_Entity pe = new Product_Entity
            {
                Pid = idd,
                PName = txtname.Text,
                Price = float.Parse(txtprice.Text),
                Image = "~/product/" + FileUpload1.FileName,
                Details = txtdetail.Text,
                Cname = drpcate.SelectedItem.Text,
            };
            pb.insert("Product_Insert", pe);
            lblmsg.Text = "Product Insertd";
            txtprice.Text = "";
            txtname.Text = "";
            txtdetail.Text = "";
            drpcate.SelectedIndex = 0;
            auto_no();
        }
        else
        {

            Response.Write("<script>alert('please select photo');</script>");
        }
    }
}