using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using EmployeeLib;
/// <summary>
/// Create an employee object passing hardcoded value.
/// Show Employee Details before promotion
/// Create an HRManager object 
/// Show Employee Details after promotion
/// </summary>
public partial class EmployeeDetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void Promotion_Click(object sender, EventArgs e)
    {
        try
        {

            // Create an employee object 
            Employee emp = new Employee("Aishwarya J", "Software Engineer", 50000);
            #region
            //Show Employee Details
            LblEmpName.Text += "Employee Name :" + emp.EmpName;
            LblEmpPos.Text += "Employee Position :" + emp.EmpPosition;
            // Show before salary
            LblBeforPromote.Text += "Befor Prmotion Salary"+ emp.EmpSalary;
            #endregion
            // Create an HRManager object 
            HRManager hr = new HRManager();
            hr.PromoteEmployee(emp);

            // Show before salary 
            LblSalPromo.Text += "After Prmotion Salary" + emp.EmpSalary;
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
    }
}