using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Copy_Of_array : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void Array_copy(object sender, EventArgs e)
    {
        //initialize array
        int[] Arr = new int[] { 10, 20, 30, 40, 50, 60 };
        int[] Arr_2 = new int[Arr.Length];
        //looping through Array
        for (int i = 0; i < Arr.Length; i++)
        {
            Arr_2[i] = Arr[i];
        }
        // Displaying original array
        LblOriginal.Text = "Original Array is:";
        foreach (int num in Arr)
        {
            LblOriginal.Text += num + " ";
        }
        //Displayiong Copied array
        Lblcopy.Text = "Copied Array is:";
        foreach (int num in Arr_2)
        {
            Lblcopy.Text  += num + " ";
        }
        

    }
}