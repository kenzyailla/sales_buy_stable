using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.IO;
using Newtonsoft.Json;
namespace sales_buy
{
   public class InvoiceJsonGenerator
    {
        public static string GenerateJsonFromInvoice(InvoiceData invoice)
        {
            if (invoice == null)
                throw new ArgumentNullException(nameof(invoice));

            var json = new
            {
                InvoiceId = invoice.InvoiceId,
                BuyerName = invoice.BuyerName,
                BuyerTaxNo = invoice.BuyerTaxNo,
                SellerName = invoice.SellerName,
                SellerTaxNo = invoice.SellerTaxNo,
                InvoiceDate = invoice.InvoiceDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                TotalAmount = invoice.TotalAmount,
                TotalTax = invoice.TotalTax,
                Lines = invoice.Lines.Select(line => new
                {
                    Description = line.Description,
                    Quantity = line.Quantity,
                    UnitPrice = line.UnitPrice,
                    TaxAmount = line.TaxAmount,
                    TaxRate = line.TaxRate,
                    LineTotal = line.Quantity * line.UnitPrice
                }).ToList()
            };

            return JsonConvert.SerializeObject(json, Formatting.Indented);
        }

        public static string GenerateJsonFromDatabase(int invoiceId)
        {
            var invoice = InvoiceBuilder.BuildFromDatabase(invoiceId);

            if (invoice == null)
                throw new Exception("Invoice data not found.");

            var json = new
            {
                InvoiceId = invoice.InvoiceId,
                BuyerName = invoice.BuyerName,
                BuyerTaxNo = invoice.BuyerTaxNo,
                SellerName = invoice.SellerName,
                SellerTaxNo = invoice.SellerTaxNo,
                InvoiceDate = invoice.InvoiceDate.ToString("yyyy-MM-ddTHH:mm:ss"),
                TotalAmount = invoice.TotalAmount,
                TotalTax = invoice.TotalTax,
                Lines = invoice.Lines.Select(line => new
                {
                    Description = line.Description,
                    Quantity = line.Quantity,
                    UnitPrice = line.UnitPrice,
                    TaxAmount = line.TaxAmount,
                    TaxRate = line.TaxRate,
                    LineTotal = line.Quantity * line.UnitPrice
                }).ToList()
            };

            return JsonConvert.SerializeObject(json, Formatting.Indented);
        }
    }
}
