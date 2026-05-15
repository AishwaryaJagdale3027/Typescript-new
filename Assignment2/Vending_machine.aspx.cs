using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Vending_lib;
public partial class Vending_machine : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    /// <summary>
    ///  //creating object of dll class
    /// applying condition
    /// </summary>


    protected void BuyProduct_Click(object sender, EventArgs e)
    {
        try
        {
            //creating object of dll class
            Vending_lib.Vending_machine vm = new Vending_lib.Vending_machine();
            string productName = TxtProduct_name.Text;
            int Quantity = Convert.ToInt32(TxtQuantity.Text);
            //int Amount = Convert.ToInt32(TxtPrice.Text);
            #region

            int costPrice = 0;
            int currentStock = 0;
            Label stockLabel = null;

            if (productName == "CUP_CAKE")
            {
                costPrice = 30;
                stockLabel = LblCup_cake;
            }
               
            else if (productName == "SOFT_DRINKS")
            {
                costPrice = 20;
                stockLabel = lblsoft_drinks;
            }
               
            else if (productName == "CHIPS")
            {
                costPrice = 10;
                stockLabel = lblChips;

            }
                
            else if (productName == "ENERGY_BAR")
            {
                costPrice = 10;
                stockLabel = lblEnergy_bar;
            }
               
            else
            {
                LblResult.Text = "Invalid Product";
                return;
            }
            #endregion
            int totalCost = Quantity * costPrice;
            TxtPrice.Text = totalCost.ToString();
            //Read stock from lable
            currentStock = Convert.ToInt32(stockLabel.Text);
            #region
            //calling dll class here
            string result = vm.ProcessTransaction(productName, Quantity, costPrice,totalCost, ref currentStock);
            LblResult.Text = result;

            if (result.Contains("Thank"))
            {
                stockLabel.Text = currentStock.ToString();
            }
            #endregion


        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
    }
}