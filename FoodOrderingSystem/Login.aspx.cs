using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;

public partial class Login : System.Web.UI.Page
{
    Regst_Bal rb = new Regst_Bal(gconnect.constr);
    protected void Page_Load(object sender, EventArgs e)
    {
        lblmsg.Text = "";
    }
    protected void btnlogin_Click(object sender, EventArgs e)
    {
       SqlDataReader rr = rb.Login("User_Login",txtusername.Text.Trim());
      
      if (rr.Read()== true)
       {
           if (rr[9].ToString() == txtpassword.Text.Trim().ToString())
           {
               Session["email"] = rr[8].ToString();
               Session["name"] = rr[1].ToString() + " " + rr[2].ToString();
               Session["uid"] = rr[0].ToString();
               Response.Redirect("Home.aspx");
           }
           else
           {
               lblmsg.Text = "Invalid Password!!!";
           }
       }
       else
       {
           lblmsg.Text = "Invalid username!!!";
       }


        //UDT = UAdapter.select_login(txtusername.Text,txtpassword.Text);
        //if (UDT.Rows.Count > 0)
        //{
        //    Session["email"] = UDT.Rows[0]["email"].ToString();
        //    Session["name"] = UDT.Rows[0]["fname"].ToString()+" "+UDT.Rows[0]["lname"].ToString();
        //    Session["uid"] = UDT.Rows[0]["uid"].ToString();
        //    Response.Redirect("Home.aspx");
        //}
        //else
        //{
        //    lblmsg.Text = "Invalid username or password";
        //}
    }
    protected void txtpassword_TextChanged(object sender, EventArgs e)
    {

    }
}