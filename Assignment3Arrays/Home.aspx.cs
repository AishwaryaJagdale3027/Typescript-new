using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Home : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void Min_Max(object sender, EventArgs e)
    { //Finding Min And Max no from Arr
        try
        {
            //creating array
            int[] arr = { 25, 11, 7, 75, 56 };

            // Initialize min and max with the first element 
            int min = arr[0];
            int max = arr[0];
            //loop through array
            #region
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] < min)
                {
                    min = arr[i];
                }
                if (arr[i] > max)
                {
                    max = arr[i];
                }
            }
            #endregion
            //Displaying Result
            Response.Write("Array elements: " + string.Join(", ", arr));
            Response.Write("Minimum element:  " + min);
            Response.Write("Maximum element:  " + max);
        }
        catch(Exception ex)
        {
            Response.Write(ex.Message);
        }
        
    }

    protected void Odd_Even_Click(object sender, EventArgs e)
    {//Finding even and odd no from Array and stored in 2 diff array.
        try
        {
            //creating array
            int[] arr = { 25, 11, 7, 75, 56 };
            // creating two variable initially assign 0 value
            int evenCount = 0;
            int oddCount = 0;
            // Count the even no and add no first 
            #region
            foreach (int num in arr)
            {
                if (num % 2 == 0)
                    evenCount++;
                else
                    oddCount++;
            }
            #endregion
            //creating even and odd array and ssigning count or length for each array
            int[] evenArr = new int[evenCount];
            int[] oddArr = new int[oddCount];
            //initialize var at the start is 0
            int i = 0, j = 0;
            //Finding even and odd
            #region
            foreach (int num in arr)
            {
                if (num % 2 == 0)
                    evenArr[i++] = num;
                else
                    oddArr[j++] = num;
            }
            #endregion
            Response.Write("Even numbers:");
            foreach (int num in evenArr)
                Response.Write(num + " ");

            Response.Write("Odd numbers:");
            foreach (int num in oddArr)
                Response.Write(num + " ");
        }
        catch(Exception ex)
        {
            Response.Write(ex.Message);
        }
        
    }



    protected void Sort_Click(object sender, EventArgs e)
    {
        //Sorting array in Descending order
        try
        {
            //creating array
            int[] arr = { 25, 22, 11, 7, 75, 56 };
           
            //Sorting in assending
            Array.Sort(arr);
            //reverse means sort in descending
            Array.Reverse(arr);
            //Displaying Descending sArray
            #region
            Response.Write("Descending array is :");
            foreach (int el in arr)
            {
                Response.Write(el + " ");
            }
            #endregion
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
       
        
    }

    protected void Reverse_Click(object sender, EventArgs e)
    {   //reversed the original array
        try
        {
            //creating array
            int[] arr = new int[] { 1, 2, 3, 4, 5, 6 };
            // creating string variable result(empty) for storing result
            string Result = " ";
            #region
            for (int i = arr.Length - 1; i >= 0; i--)
            {
                Result += arr[i];
            }
            #endregion
            //displaying result
            //LblReverse.Text = "Reversed is " + Result;
            Response.Write("Reversed"+Result);
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
       
    }

    protected void Merged_Array_Click_Click(object sender, EventArgs e)
    {//Merged Two array 
        try
        {
            int[] arr = { 11, 12, 13, 14 };
            int[] arr2 = { 15, 16, 17, 18 };
            int[] Merged = new int[arr.Length + arr2.Length];
            #region
            for (int i = 0; i < arr.Length; i++)
            {
                Merged[i] = arr[i];
            }

            for (int i = 0; i < arr.Length; i++)
            {
                Merged[arr.Length + i] = arr2[i];
            }
            #endregion
            Array.Sort(Merged);
            Response.Write("First Array : " + string.Join(",", arr));
            Response.Write("Second Array : " + string.Join(",", arr2));
            Response.Write("Merged Arrray :");
            foreach (int el in Merged)
            {
                Response.Write(+el + " ");
            }
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
        
    }

    protected void Sum_Click(object sender, EventArgs e)
    {// Finding Sum of element of array
        try
        {
            //creating Array
            int[] arr = new int[] { 10, 20, 30, 40, 50 };
            //Creating sum variable and assign 0 value
            int sum = 0;
            #region
            for (int i = 0; i < arr.Length; i++)
            {
                sum += arr[i];
            }
            #endregion
            Response.Write("Sum of Array elements :" + sum);
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
       
    }

    protected void Array_copy(object sender, EventArgs e)
    {// Creating copy of array 
        try
        {
            //initialize array
            int[] Arr = new int[] { 10, 20, 30, 40, 50, 60 };
            int[] Arr_2 = new int[Arr.Length];
            //looping through Array
            #region
            for (int i = 0; i < Arr.Length; i++)
            {
                Arr_2[i] = Arr[i];
            }
            #endregion
            // Displaying original array
            #region
            Response.Write("Original Array is:");
            foreach (int num in Arr)
            {
                Response.Write(num + " ");
            }

            //Displaying Copied array
            Response.Write("Copied Array is:");
            foreach (int num in Arr_2)
            {
                Response.Write(num + " ");
            }
            #endregion
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
       
    }

  

    protected void second_minium_Click(object sender, EventArgs e)
    {
        try
        {
            #region
            int[] arr = { 22, 25, 45, 62, 12, 10, 5, 56 };
            Array.Sort(arr);
            #endregion
            Response.Write("Second smallest element : " + arr[1]);
        }
        catch(Exception ex)
        {
            Response.Write(ex.Message);
        }
    }
}