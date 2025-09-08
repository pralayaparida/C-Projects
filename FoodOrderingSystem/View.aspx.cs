using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
public partial class Member_View : System.Web.UI.Page
{
    Product_Bal pb = new Product_Bal(gconnect.constr);
    Orders_Bal ob = new Orders_Bal(gconnect.constr);
    public static int Qunt=1;
    public static int status=0;
    public static object idd;
    void auto_no()
    {
        object id = pb.autogenereted_id("Order_MastAutono");
        if (id.ToString() == "")
        {
            idd = 1;

        }
        else
        {
            idd = id;
        }
    }
      void details()
      {
        SqlDataReader read = pb.search("product_search",Session["vid"]);
        if (read.Read() == true)
        {
            lblname.Text =read[1].ToString();
            lblprice.Text =read[3].ToString();
            lbldetail.Text =read[2].ToString();
            lblcate.Text = read[5].ToString();
            Image1.ImageUrl= read[4].ToString();
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Page.IsPostBack != true)
        {
            details();
            auto_no();
        }
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        Order_Entity oee = new Order_Entity
        {
            Email =Session["email"].ToString(),
            PName = lblname.Text
        };
        DataTable dt = ob.SearchEmail_PName("SeacrchEmail_PName",oee);
        if (dt.Rows.Count == 1)
        {
            Order_Entity oee1 = new Order_Entity
            {
                Oid = int.Parse(dt.Rows[0]["Oid"].ToString()),
                Qnt = Qunt,
                TotalPrice = float.Parse(lblprice.Text)
            };
            ob.Update("Update_Order_Mast",oee1);
            Response.Write("<script>alert('Added Successfully');</script>");
            Response.Redirect("MyCart.aspx");
        }
        else
        {
            Order_Entity oee2 = new Order_Entity
            {
                Oid=idd,
                Email = Session["email"].ToString(),
                PName = lblname.Text,
                Price = float.Parse(lblprice.Text),
                Qnt = Qunt,
                TotalPrice = float.Parse(lblprice.Text),
                Image=Image1.ImageUrl,
                Status = status
            };
            ob.insert("Order_MastInsert",oee2);
            Response.Write("<script>alert('Added Successfully');</script>");
            Response.Redirect("MyCart.aspx");
        }
       

        
        //ODT = OAdapter.SELECT_EMAIL_PNAME(Session["email"].ToString(),lblname.Text);
       
        //if (ODT.Rows.Count == 1)
        //{
        //    OAdapter.ORDERMST_UPDATE_CART(Convert.ToInt32(ODT.Rows[0]["oid"].ToString()), 1, Convert.ToDouble(lblprice.Text));
        //}
        //else
        //{
        //    OAdapter.Insert(Session["email"].ToString(), lblname.Text, Convert.ToDouble(lblprice.Text), 1, Convert.ToDouble(lblprice.Text), Image1.ImageUrl.ToString(), 0);
        //}
        //Response.Redirect("MyCart.aspx");
      
    }
}