using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Senario2Lib;

public partial class Senario2 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void StudentDetails(object sender, EventArgs e)
    {
        try
        {
            // creating student object
            Student s = Student.CreateStudent("Aishu", 102, "A");
            //Displaing details
            LblStuName.Text = s.Name;
            LblRollNo.Text = s.RollNumber.ToString();
            LblGrade.Text = s.Grade;
        }
        catch(Exception ex)
        {
            Response.Write(ex.Message);
        }
    }
}