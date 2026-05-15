using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderSystemLib
{
    public class OrderSystem
    {
        public int orderId;
        public string ProductName;
        public int productId;
        public int productPrice;

        public OrderSystem OrderDetails(int orderId, string ProductName,int productId,int productPrice)
        {
            OrderSystem os = new OrderSystem();
            os.orderId = orderId;
            os.ProductName = ProductName;
            os.productId = productId;
            os.productPrice = productPrice;
            return os;
        }

        public void CalculatePrice()
        {
            if (productPrice > 1000)
            {
                productPrice = productPrice - 100;
            }
        }
    }
}
