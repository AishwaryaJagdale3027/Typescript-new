using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Vending_lib
{
    public class Vending_machine

    {

        public string ProcessTransaction(string ProductName, int requestQty, int costPrice, int userPayed, ref int currentStock)
        {
            //Calculate Total cost price
            int totalCost = requestQty * costPrice;

            // Validate stock 
            if (requestQty > currentStock)
            {
                return "Not enough stock available.";
            }
            // if user put not sufffient payamount

            if (userPayed < totalCost)
            {
                return "Invalid amount.";

            }
            //Update stock
            currentStock -= requestQty;
            return "Thank u! For purchasing !";

            

        }
    }
}
