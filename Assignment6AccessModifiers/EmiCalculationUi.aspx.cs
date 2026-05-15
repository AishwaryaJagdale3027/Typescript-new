using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using EmiCalculateLib;

public partial class EmiCalculationUi : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void Emi_Calculate(object sender, EventArgs e)
    {
        double priceAmt = Convert.ToDouble(TxtAmount.Text);
        double rateAmt = Convert.ToDouble(TxtRate.Text);
        double tenureYr = Convert.ToDouble(Txttenure.Text);

        double emi = EmiCal.EmiCalculate(priceAmt, rateAmt, tenureYr);
        LblEmiCal.Text = "Emi Calculation" + emi.ToString();


    }
}