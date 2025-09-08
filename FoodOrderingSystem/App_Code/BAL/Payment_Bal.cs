using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
public class Payment_Bal
{
    dal dd;
    public Payment_Bal(string str)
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
    public int insert(string proc, Payment_Entity pe)
    {
        SqlCommand cmd = dd.create();
        if (cmd.Connection.State == ConnectionState.Open)
        {
            cmd.Connection.Close();
        }
        cmd.Connection.Open();
        cmd.CommandText = proc;
        cmd.Parameters.AddWithValue("@PID",pe.Pid);
        cmd.Parameters.AddWithValue("@Email",pe.Email);
        cmd.Parameters.AddWithValue("@Type",pe.Type);
        cmd.Parameters.AddWithValue("@BankName",pe.Bankname);
        cmd.Parameters.AddWithValue("@CardNo",pe.cardno);
        cmd.Parameters.AddWithValue("@CCV",pe.ccv);
        cmd.Parameters.AddWithValue("@Amount",pe.Amount);
        return dd.execute(cmd);
    }
    public object TotalAmount(string proc, String email)
    {
        SqlCommand cmd = dd.create();
        if (cmd.Connection.State == ConnectionState.Open)
        {
            cmd.Connection.Close();
        }
        cmd.Connection.Open();
        cmd.CommandText = proc;
        cmd.Parameters.AddWithValue("@Email",email);
        return dd.Sumno(cmd);
    }
    public SqlDataReader display_Email(string proc)
    {
        SqlCommand cmd = dd.create();
        if (cmd.Connection.State == ConnectionState.Open)
        {
            cmd.Connection.Close();
        }
        cmd.Connection.Open();
        cmd.CommandText = proc;
      return   dd.read1(cmd);

    }
    public SqlDataReader display_through_Email(string proc,string str)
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
}