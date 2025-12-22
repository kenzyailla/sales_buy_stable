using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sales_buy
{
   public class OrderItem
    {
        public int Pro_ID { get; set; }
        public string Pro_Name { get; set; }
        public string Unit { get; set; }
        public decimal Qty { get; set; }
        public decimal Discount { get; set; }
        public decimal Price_Tax { get; set; }
        public decimal Total { get; set; }
    }
}
