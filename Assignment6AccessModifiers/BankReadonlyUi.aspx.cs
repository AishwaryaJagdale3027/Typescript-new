using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ReadonlyAcccnoLib;


public partial class BankReadonlyUi : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void AccountNo_Click(object sender, EventArgs e)
    {
        int accountN0 = Convert.ToInt32(TxtAccNo.Text);
        string accountName = TxtccName.Text;
        ReadonlyExample re = new ReadonlyExample(accountN0, accountName);
        LblAccNo.Text += accountN0;
        LblAccName.Text += accountName;
        //re.accountN0 = 123485855;


    }
}