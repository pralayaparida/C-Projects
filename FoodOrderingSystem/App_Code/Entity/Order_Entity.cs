using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


public class Order_Entity
{
    public object Oid { get; set; }
    public object Email { get; set; }
    public string PName { get; set; }
    public float Price { get; set; }
    public int Qnt { get; set; }
    public float TotalPrice { get; set; }
    public string Image { get; set; }
    public int Status { get; set; }
    public DateTime Edate { get; set; }

}