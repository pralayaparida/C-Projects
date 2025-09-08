using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
public partial class Rgistration : System.Web.UI.Page
{
    Regst_Bal rb = new Regst_Bal(gconnect.constr);
    public static object idd;
    void auto_no()
    {
        object id = rb.autogenereted_id("User_MastAutono");
        if (id.ToString() == "")
        {
            idd=1;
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
    protected void Button1_Click(object sender, EventArgs e)
    {
        DataTable dtab = rb.search_Email("User_Email",txtemail.Text);
        if (dtab.Rows.Count > 0)
        {
            lblmsg.Text = "Email alredy exist";
        }
        else
        {
            string gnd = "";
            if (rdofemale.Checked == true)
            {
                gnd = "Female";
            }
            else
            {
                gnd = "Male";
            }
            regist_Entity re = new regist_Entity
            {
                UID=idd,
                Fname=txtfname.Text,
                Lname=txtlname.Text,
                mobile=txtmobile.Text,
                Gender=gnd,
                Address=txtadd.Text,
                City=txtcity.Text,
                Pincode=txtpincode.Text,
                Email=txtemail.Text,
                Password=txtpass.Text,
            };
            rb.insert("User_Insert",re);
            lblmsg.Text="Registration Successfully";
            if (lblmsg.Text == "Registration Successfully")
            {
                txtfname.Text = "";
                txtlname.Text = "";
                txtmobile.Text = "";
                txtadd.Text = "";
                txtcity.Text = "";
                txtpincode.Text = "";
                txtemail.Text = "";
                txtpass.Text = "";
                txtconfirmpass.Text = "";
            }
            auto_no();
        }
    }
    protected void TextBox5_TextChanged(object sender, EventArgs e)
    {

    }
    protected void txtconfirmpass_TextChanged(object sender, EventArgs e)
    {

    }
    protected void txtfname_TextChanged(object sender, EventArgs e)
    {

    }
}