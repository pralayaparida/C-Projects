using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
public partial class Member_Payment : System.Web.UI.Page
{
    Payment_Bal pbb = new Payment_Bal(gconnect.constr);
    Orders_Bal ob = new Orders_Bal(gconnect.constr);
   public static object totalamt;
   public static object idd;
   public static int status = 1; 
   void auto_no()
   {
       object id = pbb.autogenereted_id("Payment_MastAutono");
       if (id.ToString() == "")
       {
           idd = 1;

       }
       else
       {
           idd = id;
       }
   }
    void disp_Amount()
    {
      object totalamt=pbb.TotalAmount("Total_Amount",Session["email"].ToString());
      
          lblamt.Text = totalamt.ToString();
          lblamtt.Text = totalamt.ToString();
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Page.IsPostBack != true)
        {
            disp_Amount();
            auto_no();
        }
    }
    protected void rdoonine_CheckedChanged(object sender, EventArgs e)
    {
        MultiView1.ActiveViewIndex = 0;
    }
    protected void rdooffline_CheckedChanged(object sender, EventArgs e)
    {
      
        MultiView1.ActiveViewIndex = 1;
    }
    protected void btnpayonline_Click(object sender, EventArgs e)
    {
        Payment_Entity pee = new Payment_Entity
        {
            Pid=idd,
            Email = Session["email"].ToString(),
            Type = "Online",
            Bankname = drpbankname.SelectedItem.Text,
            cardno = txtcard.Text,
            ccv =Convert.ToInt32(txtcvv.Text),
            Amount = float.Parse(lblamt.Text),
        };
        pbb.insert("Payment_Mast_Insert",pee);
        Response.Write("<script>alert('Payment Successfully');</script>");
        Order_Entity oe = new Order_Entity
        {
            Email = Session["email"].ToString(),
            Status = status,
        };
        ob.Update_Status("Order_Mast_Update_Status",oe);
        Response.Redirect("Thanks.aspx");
    }
    protected void btnpayoffline_Click(object sender, EventArgs e)
    {
        Payment_Entity pee = new Payment_Entity
        {
            Pid = idd,
            Email = Session["email"].ToString(),
            Type ="Offline",
            Bankname ="-",
            cardno="-",
            ccv =0,
            Amount = float.Parse(lblamt.Text),
        };
        pbb.insert("Payment_Mast_Insert", pee);
        Response.Write("<script>alert('Payment Successfully');</script>");
        Order_Entity oe = new Order_Entity
        {
            Email = Session["email"].ToString(),
            Status = status,
        };
        ob.Update_Status("Order_Mast_Update_Status",oe);
        Response.Redirect("Thanks.aspx");
    }
}