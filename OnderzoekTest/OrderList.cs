using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnderzoekTest
{
    public class OrderList
    {
        public List<String> Orders { get; set; }

        public OrderList()
        {
            Orders = new List<string>();
        }

        public void AddOrder(string order)
        {
            Orders.Add(order);
        }   

        public String getFirstOrder()
        {
            return Orders.First();
        }
    }
}
