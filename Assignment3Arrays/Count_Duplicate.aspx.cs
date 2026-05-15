using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Count_Duplicate : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void Count_Duplicate_Click(object sender, EventArgs e)
    {   //create duplicate array 
        //Initialize arr
        int[] Arr = new int[] { 1,1,2,3,4,4,5,6,6};
        //creating count var with holding 0 value
        int Count = 0;
        #region
        for (int i = 0; i <Arr.Length; i++)
        {
            for(int j = i+1; j<Arr.Length; j++)
            {
                if (Arr[i] == Arr[j]) 
                {
                    Count++; 
                }
            }

        }
        #endregion
        Response.Write(Count);
    }
}