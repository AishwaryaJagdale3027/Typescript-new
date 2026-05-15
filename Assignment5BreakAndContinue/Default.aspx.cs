using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class _Default : System.Web.UI.Page
{
    /// <summary>
    /// The Scenario: The Inventory Scanner
    /// The Goal: Find the "Golden Ticket" item (ID: 7).
    //The Constraint: If a bin is "Under Maintenance" (ID: 3), skip it and move to the next.
    //The Efficiency Rule: Once the "Golden Ticket" is found, stop scanning immediately to save battery.
    /// </summary>

    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void Innventory_Scan(object sender, EventArgs e)
    {
        try
        {
            //Initialize arr
            int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            // declare empty string variable
            string Result = " ";
            //looping through array
            foreach (int el in arr)
            {
                #region
                if (el == 3)
                {
                    //if id =3 it will print under maintenance and skip 
                    Result += " Under Maintenance ..skipping this id 3<br/>";
                    continue;
                }
                if (el == 7)
                {
                    //if id = 7 it will print found and break
                    Result += "Golden Tickit Found at id 7 ";
                    break;
                }
                else
                {
                    //this part is execute ony if no id matched
                    Result += "Not Found Tickit <br/>";
                }
                #endregion
            }
            LblResut.Text += Result;
            
        }
        catch(Exception ex)
        {
            Response.Write(ex.Message);
        }
        
    }
}