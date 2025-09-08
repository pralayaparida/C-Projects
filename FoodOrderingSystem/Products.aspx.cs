using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;
public partial class Member_Products : System.Web.UI.Page
{

    Product_Bal pb = new Product_Bal(gconnect.constr);
    protected void Page_Load(object sender, EventArgs e)
    {
         if (Page.IsPostBack == false)
        {
            string idd = Request.QueryString["id"].ToString();
            string cFood = Request.QueryString["CFood"].ToString();

            if (idd == "1" && cFood == "GUJARATI")
             {
                 SqlDataReader rr = pb.Cfood("CFood_disp", cFood);
                 DataList1.DataSource = rr;
                 DataList1.DataBind();
             }
            else if (idd == "2" && cFood == "CHINEES")
             {
                 SqlDataReader rr = pb.Cfood("CFood_disp",cFood);
                 DataList1.DataSource = rr;
                 DataList1.DataBind();
             }
            else if (idd == "3" && cFood == "SOUTH INDIAN")
             {

                 SqlDataReader rr = pb.Cfood("CFood_disp", cFood);
                 DataList1.DataSource = rr;
                 DataList1.DataBind();
             }
            else if (idd == "4" && cFood == "PUNJABI")
             {

                 SqlDataReader rr = pb.Cfood("CFood_disp", cFood);
                 DataList1.DataSource = rr;
                 DataList1.DataBind();
             }
            else if (idd == "5" && cFood == "KATHIYAWADI")
             {
                 SqlDataReader rr = pb.Cfood("CFood_disp",cFood);
                 DataList1.DataSource = rr;
                 DataList1.DataBind();
             }
            else if (idd == "6" && cFood =="SOFT DRINK")
             {

                 SqlDataReader rr = pb.Cfood("CFood_disp", cFood);
                 DataList1.DataSource = rr;
                 DataList1.DataBind();
             }
            else if (idd == "7" && cFood == "ICE CREAM")
             {

                 SqlDataReader rr = pb.Cfood("CFood_disp",cFood);
                 DataList1.DataSource = rr;
                 DataList1.DataBind();
             }
            else if (idd == "8" && cFood == "BRAK FAST")
             {
                 SqlDataReader rr = pb.Cfood("CFood_disp", cFood);
                 DataList1.DataSource = rr;
                 DataList1.DataBind();
             }
            else if (idd == "9" && cFood == "BRAK FAST")
             {
                 SqlDataReader rr = pb.Cfood("CFood_disp", cFood);
                 DataList1.DataSource = rr;
                 DataList1.DataBind();
             }
        }
    }
    protected void DataList1_ItemCommand(object source, DataListCommandEventArgs e)
    {

        Session["vid"] =e.CommandArgument.ToString();
        Response.Redirect("View.aspx");
    }
   
}