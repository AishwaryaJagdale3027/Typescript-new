using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using OrderLib;

public partial class OrderSystemUi : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        //OrderSystem os = OrderSystem.OrderDetails(101, "tv", 12, 50000);
        //LblOrdrDetails.Text = os.CalculatePrice.ToString;
        //LblOrdrDetails.Text = os.orderId.ToString;
        OrderSystem os = new OrderSystem();
        os = os.OrderDetails(101, "tv", 1001, 50000);
        LblOrdrDetails.Text = " Order id :" + os.orderId + "Total Price:" + os.productPrice;
    }
}