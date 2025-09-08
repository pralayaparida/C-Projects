using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

public class Product_Bal
{
    dal dd;
    public Product_Bal(string str)
    {
        dd = new dal(str);
    }
    public int insert(string proc_name, Product_Entity pe)
    {
       SqlCommand cmd=dd.create();

       if (cmd.Connection.State == ConnectionState.Open)
       {
           cmd.Connection.Close();
       }
       cmd.Connection.Open();
       cmd.CommandText = proc_name;
       cmd.Parameters.AddWithValue("@Pid",pe.Pid);
       cmd.Parameters.AddWithValue("@PName",pe.PName);
       cmd.Parameters.AddWithValue("@Details",pe.Details);
       cmd.Parameters.AddWithValue("@Price",pe.Price);
       cmd.Parameters.AddWithValue("@Image",pe.Image);
       cmd.Parameters.AddWithValue("@Cname",pe.Cname);
       return dd.execute(cmd);
    }
    public object autogenereted_id(string pro_name)
    {
        SqlCommand cmd = dd.create();
        if (cmd.Connection.State == ConnectionState.Open)
        {
            cmd.Connection.Close();
        }
        cmd.Connection.Open();
        cmd.CommandText = pro_name;
        return dd.Autogen(cmd);
    }
    public SqlDataReader disp(string pro_name)
    {
        SqlCommand cmd = dd.create();
        if (cmd.Connection.State == ConnectionState.Open)
        {
            cmd.Connection.Close();
        }
        cmd.Connection.Open();
        cmd.CommandText = pro_name;
        return dd.read1(cmd);
    }
    public SqlDataReader Cfood(string pro_name,string str)
    {
        SqlCommand cmd = dd.create();
        if (cmd.Connection.State == ConnectionState.Open)
        {
            cmd.Connection.Close();
        }
        cmd.Connection.Open();
        cmd.CommandText = pro_name;
        cmd.Parameters.AddWithValue("@Cname",str);
        return dd.read1(cmd);
    }
    public int Delete(string proc_name, int id)
    {
        SqlCommand cmd = dd.create();

        if (cmd.Connection.State == ConnectionState.Open)
        {
            cmd.Connection.Close();
        }
        cmd.Connection.Open();
        cmd.CommandText = proc_name;
        cmd.Parameters.AddWithValue("@Pid",id);
        return dd.execute(cmd);
    }
    public SqlDataReader search(string proc_name, object id)
    {
        SqlCommand cmd = dd.create();

        if (cmd.Connection.State == ConnectionState.Open)
        {
            cmd.Connection.Close();
        }
        cmd.Connection.Open();
        cmd.CommandText = proc_name;
        cmd.Parameters.AddWithValue("@Pid",id);
        return dd.read1(cmd);
    }
    public DataTable dispp(string proc)
    {
        return dd.read2(proc);
    }

}