using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sales_buy
{
   public class InvoiceResponse
    {
        public string status { get; set; }
        public string message { get; set; }
        public string invoiceReference { get; set; }
        public string uuid { get; set; }
        public string submissionTime { get; set; }
        public List<ValidationMessage> validationMessages { get; set; }
    }
    public class ValidationMessage
    {
        public string field { get; set; }
        public string message { get; set; }
    }
}
