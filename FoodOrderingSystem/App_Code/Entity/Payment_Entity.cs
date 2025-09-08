using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


public class Payment_Entity
{
    public object Pid { get; set; }
    public string Email { get; set; }
    public string Type { get; set; }
    public string Bankname { get; set; }
    public string cardno { get; set; }
    public int ccv { get; set; }
    public float Amount { get; set; }
}