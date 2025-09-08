using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
public partial class Fpassword : System.Web.UI.Page
{
    Regst_Bal rb = new Regst_Bal(gconnect.constr);
    protected void Page_Load(object sender, EventArgs e)
    {
        lblmsg.Text = "";
    }
    protected void btnlogin_Click(object sender, EventArgs e)
    {

        SqlDataReader read = rb.Login("User_Login",txtusername.Text.Trim());
        if (read.Read() == true)
        {
            if (read[3].ToString() ==txtmobile.Text.Trim().ToString())
            {
                lblmsg.Text = "Password =" + read[9].ToString();
            }
            else
            {
                lblmsg.Text="Invalid Mobileno!!!";
            }
        }
        else
        {
            lblmsg.Text = "Invalid username!!!";
        }


        //UDT = UAdapter.select_forgot_password(txtusername.Text, txtmobile.Text);
        //if (UDT.Rows.Count > 0)
        //{

        //    lblmsg.Text = "Password =" + UDT.Rows[0]["password"].ToString();


        //}
        //else
        //{

        //    lblmsg.Text = "Invalid name or mobile";
        //}
    }
}