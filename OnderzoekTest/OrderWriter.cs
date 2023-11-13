using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnderzoekTest
{
    public class OrderWriter
    {
        public OrderList OrderList { get; set; }

        public OrderWriter(OrderList list)
        {
            this.OrderList = list;
        }


        public String getOrder()
        {
            return "The first order is: "  + OrderList.getFirstOrder();
        }
    }
}
