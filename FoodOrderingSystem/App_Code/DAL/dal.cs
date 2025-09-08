using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

public class dal
{
    SqlConnection con;
    public dal(string str)
    {
        con = new SqlConnection(str);
    }
    public SqlCommand create()
    {
        SqlCommand cmd = new SqlCommand();
        cmd = con.CreateCommand();
        cmd.CommandType = CommandType.StoredProcedure;
        return cmd;
    }
    public int execute(SqlCommand cmd)
    {
        return cmd.ExecuteNonQuery();
    }
    public SqlDataReader  read1(SqlCommand cmd)
    {
        return cmd.ExecuteReader();
    }
    public object Autogen(SqlCommand cmd)
    {
        return cmd.ExecuteScalar();
    }
    public DataTable read2(string proced)
    {
        SqlDataAdapter adp = new SqlDataAdapter(proced,con);
        adp.SelectCommand.CommandType = CommandType.StoredProcedure;
        DataTable dt = new DataTable();
        adp.Fill(dt);
        return dt;
    }
    public DataTable read_Email_Pname(string proced,Order_Entity oee)
    {
        SqlDataAdapter adp = new SqlDataAdapter(proced,con);
        adp.SelectCommand.Parameters.AddWithValue("@Email",oee.Email);
        adp.SelectCommand.Parameters.AddWithValue("@PName",oee.PName);
        adp.SelectCommand.CommandType = CommandType.StoredProcedure;
        DataTable dt = new DataTable();
        adp.Fill(dt);
        return dt;
    }
    public DataTable search(string proc,string str)
    {
        SqlDataAdapter adp = new SqlDataAdapter(proc,con);
        adp.SelectCommand.Parameters.AddWithValue("@Email",str);
        adp.SelectCommand.CommandType = CommandType.StoredProcedure;
        DataTable dtt = new DataTable();
        adp.Fill(dtt);
        return dtt;
    }
    public object Sumno(SqlCommand cmd)
    {
        return cmd.ExecuteScalar();
    }
    public DataTable Read_through_Emailid(string proced,object email)
    {
        SqlDataAdapter adp = new SqlDataAdapter(proced, con);
        adp.SelectCommand.Parameters.AddWithValue("@Email",email);
        adp.SelectCommand.CommandType = CommandType.StoredProcedure;
        DataTable dt = new DataTable();
        adp.Fill(dt);
        return dt;
    }
    public DataTable Read_through_status(string proced, object status)
    {
        SqlDataAdapter adp = new SqlDataAdapter(proced, con);
        adp.SelectCommand.Parameters.AddWithValue("@Status",status);
        adp.SelectCommand.CommandType = CommandType.StoredProcedure;
        DataTable dt = new DataTable();
        adp.Fill(dt);
        return dt;
    }
   
}