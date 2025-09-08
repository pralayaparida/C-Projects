using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

public class Orders_Bal
{
    dal dd;
    public Orders_Bal(string str)
    {
        dd = new dal(str);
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
    public int insert(string proc, Order_Entity oe)
    {
        SqlCommand cmd = dd.create();
        if (cmd.Connection.State == ConnectionState.Open)
        {
            cmd.Connection.Close();
        }
        cmd.Connection.Open();
        cmd.CommandText = proc;
        cmd.Parameters.AddWithValue("@Oid",oe.Oid);
        cmd.Parameters.AddWithValue("@Email",oe.Email);
        cmd.Parameters.AddWithValue("@PName",oe.PName);
        cmd.Parameters.AddWithValue("@Price",oe.Price);
        cmd.Parameters.AddWithValue("@Qnt",oe.Qnt);
        cmd.Parameters.AddWithValue("@TotalPrice",oe.TotalPrice);
        cmd.Parameters.AddWithValue("@Image",oe.Image);
        cmd.Parameters.AddWithValue("@Status",oe.Status);
        return dd.execute(cmd);
    }
    public int Update_Status(string proc,Order_Entity oe)
    {
        SqlCommand cmd = dd.create();
        if (cmd.Connection.State == ConnectionState.Open)
        {
            cmd.Connection.Close();
        }
        cmd.Connection.Open();
        cmd.CommandText = proc;
        cmd.Parameters.AddWithValue("@Email",oe.Email);
        cmd.Parameters.AddWithValue("@Status",oe.Status);
        return dd.execute(cmd);
    }
    public int Update_Status2(string proc, Order_Entity oe)
    {
        SqlCommand cmd = dd.create();
        if (cmd.Connection.State == ConnectionState.Open)
        {
            cmd.Connection.Close();
        }
        cmd.Connection.Open();
        cmd.CommandText = proc;
        cmd.Parameters.AddWithValue("@Status",oe.Status);
        cmd.Parameters.AddWithValue("@Oid",oe.Oid);
        return dd.execute(cmd);
    }
    public int Delete(string proc,int oid)
    {
        SqlCommand cmd = dd.create();
        if (cmd.Connection.State == ConnectionState.Open)
        {
            cmd.Connection.Close();
        }
        cmd.Connection.Open();
        cmd.CommandText = proc;
        cmd.Parameters.AddWithValue("@Oid",oid);
        return dd.execute(cmd);
    }
    public int Update(string proc, Order_Entity oe)
    {
        SqlCommand cmd = dd.create();
        if (cmd.Connection.State == ConnectionState.Open)
        {
            cmd.Connection.Close();
        }
        cmd.Connection.Open();
        cmd.CommandText = proc;
        cmd.Parameters.AddWithValue("@Oid", oe.Oid);
        cmd.Parameters.AddWithValue("@Qnt", oe.Qnt);
        cmd.Parameters.AddWithValue("@TotalPrice", oe.TotalPrice);
        return dd.execute(cmd);
    }
    public SqlDataReader search(string proc, Order_Entity oe)
    {
        SqlCommand cmd = dd.create();
        if (cmd.Connection.State == ConnectionState.Open)
        {
            cmd.Connection.Close();
        }
        cmd.Connection.Open();
        cmd.CommandText = proc;
        cmd.Parameters.AddWithValue("@Email",oe.Email);
        cmd.Parameters.AddWithValue("@Status", oe.Status);
        return dd.read1(cmd);
    }
    public SqlDataReader search_Emailid(string proc)
    {
        SqlCommand cmd = dd.create();
        if (cmd.Connection.State == ConnectionState.Open)
        {
            cmd.Connection.Close();
        }
        cmd.Connection.Open();
        cmd.CommandText = proc;
        return dd.read1(cmd);
    }
    public SqlDataReader search_Email(string proc,string str)
    {
        SqlCommand cmd = dd.create();
        if (cmd.Connection.State == ConnectionState.Open)
        {
            cmd.Connection.Close();
        }
        cmd.Connection.Open();
        cmd.CommandText = proc;
        cmd.Parameters.AddWithValue("@Email",str);
        return dd.read1(cmd);
    }
    public DataTable SearchEmail_PName(string proc,Order_Entity oee)
    { 
        DataTable dt=dd.read_Email_Pname(proc,oee);
        return dt;
    }
    public DataTable search_through_Email(string proc, object email)
    {
        return dd.Read_through_Emailid(proc,email);
    }
    public DataTable search_through_Email2(string proc, string email)
    {
        return dd.search(proc,email);
    }
    public DataTable search_through_status(string proc, object Status)
    {
        return dd.Read_through_status(proc,Status);
    }
	
}