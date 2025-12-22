using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sales_buy
{
    //public class InvoiceData
    // {
    //     public int InvoiceId { get; set; }
    //     public string BuyerName { get; set; }
    //     public decimal DiscountAmount { get; set; }
    //     public string BuyerTaxNo { get; set; }
    //     public string SellerStreet { get; set; }

    //     public string SellerCity { get; set; }
    //     public string SellerPhone { get; set; }
    //     public string SellerPostalCode { get; set; }
    //     public string SellerEmail { get; set; }
    //     public string PaymentMethod { get; set; }
    //     public string SellerCommercialNo { get; set; }
    //     public string SellerGovernorateCode { get; set; }
    //     public string BuyerCommercialNo { get; set; }
    //     public string BuyerStreet { get; set; }


    //     public string BuyerCity { get; set; }


    //     public string BuyerPhone { get; set; }


    //     public string BuyerEmail { get; set; }
    //     public string SellerAddress { get; set; }
    //     public string SellerName { get; set; }
    //     public string BuyerGovernorateCode { get; set; }
    //     public string BuyerPostalCode { get; set; }
    //     public string SellerTaxNo { get; set; }
    //     public string SellerIncomeSourceSequence { get; set; }
    //     public DateTime InvoiceDate { get; set; }
    //     public decimal TotalAmount { get; set; }
    //     public decimal TotalTax { get; set; }
    //     public List<InvoiceLine> Lines { get; set; } = new List<InvoiceLine>();
    // }
    // public class InvoiceLine
    // {
    //     public string Description { get; set; }
    //     public string Name { get; set; }
    //     public double Quantity { get; set; }
    //     public double UnitPrice { get; set; }
    //     public double TaxAmount { get; set; }
    //     public double TaxRate { get; set; }

    // }
    public class InvoiceData
    {
        public int InvoiceId { get; set; }
        public string InvoiceReference { get; set; }

        public string SellerName { get; set; }
        public string SellerTaxNo { get; set; }
        public string SellerStreet { get; set; }
        public string SellerCity { get; set; }
        public string SellerPhone { get; set; }
        public string SellerPostalCode { get; set; }
        public string SellerEmail { get; set; }
        public string SellerIncomeSourceSequence { get; set; }
        public string SellerCommercialNo { get; set; }
        public string SellerGovernorateCode { get; set; }

        public string BuyerName { get; set; }
        public string BuyerTaxNo { get; set; }
        public string BuyerStreet { get; set; }
        public string BuyerCity { get; set; }
        public string BuyerPostalCode { get; set; }
        public string BuyerPhone { get; set; }
        public string BuyerEmail { get; set; }
        public string BuyerGovernorateCode { get; set; }
        public string BuyerCommercialNo { get; set; }

        public string PaymentMethod { get; set; }
        public DateTime InvoiceDate { get; set; }

        public decimal TotalAmount => Lines.Sum(x => x.TotalWithTax);       // المجموع شامل الضريبة
        public decimal TotalTax => Lines.Sum(x => x.TaxAmount);             // إجمالي الضريبة
        public decimal TotalBeforeTax => Lines.Sum(x => x.TotalBeforeTax);  // الإجمالي قبل الضريبة
        public decimal DiscountAmount => Lines.Sum(x => x.DiscountAmount);  // الخصومات

        public List<InvoiceLine> Lines { get; set; } = new List<InvoiceLine>();
    }
    public class InvoiceLine
    {
        public string Name { get; set; }
        public string Description { get; set; }
    

        public decimal Quantity { get; set; }         // الكمية
        public decimal UnitPrice { get; set; }        // السعر قبل الضريبة
        public decimal TaxRate { get; set; }          // النسبة مثل 0.16
        public decimal DiscountAmount { get; set; }   // الخصم على السطر

        public decimal TotalBeforeTax => UnitPrice * Quantity;
        public decimal TaxAmount => Math.Round(TotalBeforeTax * TaxRate, 3);
        public decimal TotalWithTax => TotalBeforeTax + TaxAmount;
    }

}
