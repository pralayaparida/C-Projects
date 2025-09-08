using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
public class gconnect
{
    public static string constr;
    static gconnect()
    {
        constr = ConfigurationManager.ConnectionStrings["con"].ToString();
    }
}