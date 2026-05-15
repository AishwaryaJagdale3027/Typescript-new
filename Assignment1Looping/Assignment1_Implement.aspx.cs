using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Assignment1_Implement : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }


    /// <summary> Peforming Basic Calculation /// </summary>

    public int GetInput()
    {
        int num1 = Convert.ToInt32(TxtNum1.Text);
        return num1;
    }
    public int GetInput2()
    {
        int num2 = Convert.ToInt32(TxtNum2.Text);
        return num2;
    }
    public int GetInput3()
    {
        int num3 = Convert.ToInt32(TxtNum3.Text);
        return num3;
    }
    public int GetInput4()
    {
        int num4 = Convert.ToInt32(TxtNum4.Text);
        return num4;
    }
    protected void Calculate_Click(object sender, EventArgs e)
    {
        try
        {   //performing basic calculation
            LblC1.Text += -1 + 4 * 6;
            LblC2.Text += (35 + 5) % 7;
            LblC3.Text += 14 + -4 * 6 / 11;
            LblC4.Text += 2 + 15 / 6 * 1 - 7 % 2;
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
    }

    protected void SwapTwoNo_Click(object sender, EventArgs e)
    {
        //Swapping two numbers
        try
        {
            //int num1 = Convert.ToInt32(TxtNum1.Text);
            //int num2 = Convert.ToInt32(TxtNum2.Text);
            int no1 = GetInput();
            int no2 = GetInput2();
            //Logic of swap two numbers.
            int temp = no1;
            no1= no2;
            no2 = temp;
            Response.Write("After Swapping");
            LbSwap.Text += "num 1:" + no1 + " | num 2: " +no2;
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
    }


    protected void Avg_Click(object sender, EventArgs e)
    {
        try
        {
            int Add = GetInput() + GetInput2() + GetInput3() + GetInput4();
            int Result = Add / 4;
            LblAvg.Text += Result.ToString();
        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
        
    }


    protected void RectangleShape_Click(object sender, EventArgs e)
    {
        try
        {
            //getting input from GetInput() Method
            int num = GetInput();
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (i == 0 || i == 5 - 1)
                    {
                        LblRectangle.Text += num + " ";
                    }

                    else
                    {
                        if ( j == 0 || j == 3 - 1)
                        {
                            LblRectangle.Text += num + " ";
                        }
                        else
                        {
                            LblRectangle.Text += "&nbsp;&nbsp;"; // space for hollow part }
                        }
                        
                    }
                }
                LblRectangle.Text += "<br />"; //new line for each row
            }
        }
        catch(Exception ex)
        {
            Response.Write(ex.Message);
        }
    }


    protected void Positive_Negative_checked(object sender, EventArgs e)
    {
        //heck two given integers and return true if one is negative and one is positive.

        LblCheck.Text += ((GetInput() > 0 && GetInput2() < 0) || (GetInput2() > 0 && GetInput() < 0)) ? true : false;

    }

    //for(int i = 0; i <=3;i++)
    //    {
    //    for(int j = 0; j<=i;j++)
    //    {
    //        LblResut.text += "*";
    //    }
    //    LblResult.Text += "<br/>";
    //    }

}
