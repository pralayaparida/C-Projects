using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

public class Regst_Bal
{
    dal dd;
    public Regst_Bal(string str)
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
    public int insert(string proc,regist_Entity re)
    {
        SqlCommand cmd = dd.create();
        if (cmd.Connection.State == ConnectionState.Open)
        {
            cmd.Connection.Close();
        }
        cmd.Connection.Open();
        cmd.CommandText = proc;
        cmd.Parameters.AddWithValue("@UID",re.UID);
        cmd.Parameters.AddWithValue("@Fname",re.Fname);
        cmd.Parameters.AddWithValue("@Lname",re.Lname);
        cmd.Parameters.AddWithValue("@Mobile",re.mobile);
        cmd.Parameters.AddWithValue("@Gender",re.Gender);
        cmd.Parameters.AddWithValue("@Address",re.Address);
        cmd.Parameters.AddWithValue("@City",re.City);
        cmd.Parameters.AddWithValue("@Pincode",re.Pincode);
        cmd.Parameters.AddWithValue("@Email", re.Email);
        cmd.Parameters.AddWithValue("@Password",re.Password);
        return dd.execute(cmd);
    }
    public int Update(string proc,regist_Entity re)
    {
        SqlCommand cmd = dd.create();
        if (cmd.Connection.State == ConnectionState.Open)
        {
            cmd.Connection.Close();
        }
        cmd.Connection.Open();
        cmd.CommandText = proc;
        cmd.Parameters.AddWithValue("@UID", re.UID);
        cmd.Parameters.AddWithValue("@Password", re.Password);
        return dd.execute(cmd);
    }
    public DataTable search_Email(string proc,string str)
    {
        return dd.search(proc, str);
    }
    public SqlDataReader Login(string prc,string str)
    {
        SqlCommand cmd = dd.create();
        if (cmd.Connection.State == ConnectionState.Open)
        {
            cmd.Connection.Close();
        }
        cmd.Connection.Open();
        cmd.CommandText=prc;
        cmd.Parameters.AddWithValue("@Email",str);
        return dd.read1(cmd);
    }
    public SqlDataReader search_paswd(string prc,object uid)
    {
        SqlCommand cmd = dd.create();
        if (cmd.Connection.State == ConnectionState.Open)
        {
            cmd.Connection.Close();
        }
        cmd.Connection.Open();
        cmd.CommandText = prc;
        cmd.Parameters.AddWithValue("@UID",uid);
        return dd.read1(cmd);
    }
    public SqlDataReader search_User(string prc)
    {
        SqlCommand cmd = dd.create();
        if (cmd.Connection.State == ConnectionState.Open)
        {
            cmd.Connection.Close();
        }
        cmd.Connection.Open();
        cmd.CommandText = prc;

        return dd.read1(cmd);
    }
}