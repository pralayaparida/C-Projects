using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
public partial class Member_Password : System.Web.UI.Page
{
    Regst_Bal rb = new Regst_Bal(gconnect.constr);
    protected void Page_Load(object sender, EventArgs e)
    {
        lbl.Text = "";
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
       
                regist_Entity re = new regist_Entity
                {
                    UID = Session["uid"].ToString(),
                    Password = txtnewpass.Text
                };
                rb.Update("User_Changepassword",re);
                Response.Write("<script>alert('Changed Password successfully');</script>");
                txtcpass.Text = "";
                txtnewpass.Text = "";
            }
       
    }
