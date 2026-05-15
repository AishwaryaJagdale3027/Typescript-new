using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CountEmployee : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
        
    public class Hr
    {
      
        public static int count = 0;
        public Hr()
        {
            count++;
        }
            

    }
   
    protected void EmpCount(object sender, EventArgs e)
    {
        Hr h = new Hr();
        LblEmpCount.Text = ""+ Hr.count;


    }
}