using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Xml.Linq;
using System.Data;
using System.Globalization;
using System.Xml;
using QRCoder;
using System.Drawing;
using System.Drawing.Imaging;
using RestSharp;
using System.Net;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Windows;
using MessageBox = System.Windows.Forms.MessageBox;
using MessageBoxButtons = System.Windows.Forms.MessageBoxButtons;
using MessageBoxIcon = System.Windows.Forms.MessageBoxIcon;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace sales_buy
{
    public static class UBLXmlGenerator
    {


        //public class InvoiceLine
        //{
        //    public string Description { get; set; }
        //    public string Name { get; set; }
        //    public decimal Quantity { get; set; }
        //    public decimal UnitPrice { get; set; }
        //    public decimal PriceWithTax { get; set; }
        //    public decimal TaxRate { get; set; }
        //    public decimal DiscountAmount { get; set; }

        //    // نسمح بالحساب والإسناد معاً
        //    public decimal TotalBeforeTax { get; set; }
        //    public decimal TaxAmount { get; set; }
        //    public decimal TotalWithTax { get; set; }
        //}
        public class InvoiceLine
        {
            public int LineId { get; set; }
            public int ProId { get; set; }
            public decimal Quantity { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal TaxPerUnit { get; set; }
            public decimal TaxAmount { get; set; }
            public decimal TotalBeforeTax { get; set; }
            public decimal TotalWithTax { get; set; }
            public decimal DiscountAmount { get; set; }
            public decimal PriceWithTax { get; set; }
            public string Description { get; set; }
            public string Name { get; set; }
            public decimal TaxRate { get; set; }
            public decimal LineExtensionAmount { get; set; }
            public string UnitCode { get; set; } = "PCE"; // Default UN/ECE code
            public string ItemName { get; set; }
        }

        public class TaxSubtotal
        {
            public decimal TaxRate { get; set; }
            public string TaxCategoryCode { get; set; }
            public decimal TaxableAmount { get; set; }
            public decimal TaxAmount { get; set; }
        }

        public static async Task<string> PostTaxInvocieAsync(string invoiceReference,
           DateTime invoiceDate,
           string uuid,
           string supplierName,
           string supplierTaxNumber,
           string streetName,
           string cityName,
           string countrySubentity,
           string postalCode,
           string buyerName,
           string buyerTaxNumber,
           string paymentMeansCode,
           string incomeSource,
           int invoiceId,
           List<InvoiceLine> items,
           decimal totalDiscount = 0
           )
        {

            database db = new database();
            XNamespace cbc = "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2";
            XNamespace cac = "urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2";
            XNamespace ext = "urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2";
            XNamespace inv = "urn:oasis:names:specification:ubl:schema:xsd:Invoice-2"; // Invoice namespace

            decimal totalInclusive = items.Sum(i => i.TotalWithTax);
            decimal totalExclusive = items.Sum(i => i.TotalBeforeTax);
            decimal totalTax = totalInclusive - totalExclusive;
            decimal totalDiscountAmount = items.Sum(i => i.DiscountAmount); // إجمالي الخصم

            DataTable headerData = db.readData($"SELECT * FROM Sales WHERE Order_ID = {invoiceId}", "");
            if (headerData.Rows.Count == 0) throw new Exception("⚠️ الفاتورة غير موجودة.");

            DataRow header = headerData.Rows[0];

            int customerId = Convert.ToInt32(header["Cust_ID"]);
            // جلب بيانات المشتري
            DataTable customerData = db.readData($"SELECT Kol_Name, buyertaxNumber FROM Kolhom WHERE Kol_ID = {customerId}", "");


            XDocument xmlDocument = new XDocument(
                new XDeclaration("1.0", "UTF-8", null), // XML declaration
                new XElement(inv + "Invoice",
                    new XAttribute(XNamespace.Xmlns + "cbc", cbc.NamespaceName),
                    new XAttribute(XNamespace.Xmlns + "cac", cac.NamespaceName),
                    new XAttribute(XNamespace.Xmlns + "ext", ext.NamespaceName),
                    new XElement(cbc + "ProfileID", "reporting:1.0"), // Invoice ID


                    // Root-level elements in accordance with UBL 2.1
                    new XElement(cbc + "ID", header["InvoiceReference"].ToString()), // Invoice ID
                    new XElement(cbc + "UUID", uuid), // Invoice UUID
                    new XElement(cbc + "IssueDate", invoiceDate.Date.ToString("yyyy-MM-dd")), // Issue date
                    new XElement(cbc + "InvoiceTypeCode", new XAttribute("name", "012"), "388"), // Invoice type
                    new XElement(cbc + "Note", ""), // Notes
                    new XElement(cbc + "DocumentCurrencyCode", "JOD"), // Document currency code
                    new XElement(cbc + "TaxCurrencyCode", "JOD"), // Tax currency code
                                                                  //new XElement(cac + "BillingReference",
                                                                  //    new XElement(cac + "InvoiceDocumentReference",
                                                                  //                new XElement(cbc + "ID", header["InvoiceReference"].ToString()),
                                                                  //                new XElement(cbc + "UUID", uuid),
                                                                  //                new XElement(cbc + "DocumentDescription", "0.000")


                    //    )
                    //),
                    // Additional Document Reference
                    new XElement(cac + "AdditionalDocumentReference",
                        new XElement(cbc + "ID", "ICV"),
                        new XElement(cbc + "UUID", invoiceReference)
                    ),



                    // Accounting Supplier Party (Seller)
                    new XElement(cac + "AccountingSupplierParty",
                        new XElement(cac + "Party",
                            new XElement(cac + "PostalAddress",
                                new XElement(cac + "Country",
                                    new XElement(cbc + "IdentificationCode", "JO") // Country code
                                )
                            ),
                            new XElement(cac + "PartyTaxScheme",
                                new XElement(cbc + "CompanyID", "1160788"), // Supplier ID
                                new XElement(cac + "TaxScheme",
                                    new XElement(cbc + "ID", "VAT") // Tax type
                                )
                            ),
                            new XElement(cac + "PartyLegalEntity",
                                new XElement(cbc + "RegistrationName", "مؤسسة يزن للمواد الكيميائية") // Supplier name
                            )
                        )
                    ),

                    // Accounting Customer Party (Buyer)
                    new XElement(cac + "AccountingCustomerParty",
                        new XElement(cac + "Party",
                            new XElement(cac + "PartyIdentification",
                                new XElement(cbc + "ID", new XAttribute("schemeID", "TN"), "0000000") // Customer ID
                            ),
                            new XElement(cac + "PostalAddress",
                                new XElement(cbc + "PostalZone", "13713"),
                                new XElement(cbc + "CountrySubentityCode", "JO-AM"),
                                new XElement(cac + "Country",
                                    new XElement(cbc + "IdentificationCode", "JO") // Country code
                                )
                            ),
                            new XElement(cac + "PartyTaxScheme",
                                new XElement(cbc + "CompanyID", "1"), // Customer ID
                                new XElement(cac + "TaxScheme",
                                    new XElement(cbc + "ID", "VAT") // Tax type
                                )
                            ),
                            new XElement(cac + "PartyLegalEntity",
                                new XElement(cbc + "RegistrationName", customerData.Rows[0]["Kol_Name"].ToString()) // Customer name
                            )
                        ),
                        new XElement(cac + "AccountingContact",
                            new XElement(cbc + "Telephone", "") // Customer telephone
                        )
                    ),

                    // Seller Supplier Party (Additional Supplier info)
                    new XElement(cac + "SellerSupplierParty",
                        new XElement(cac + "Party",
                            new XElement(cac + "PartyIdentification",
                                new XElement(cbc + "ID", "275570") // Seller ID
                            )
                        )
                    ),

                    // Allowance or Charge (e.g., Discount)
                    new XElement(cac + "AllowanceCharge",
                        new XElement(cbc + "ChargeIndicator", "false"), // False for discount
                        new XElement(cbc + "AllowanceChargeReason", "discount"), // Reason for allowance
                        new XElement(cbc + "Amount", new XAttribute("currencyID", "JO"), totalDiscountAmount) // Discount amount
                    ),

                    // Tax Total
                    new XElement(cac + "TaxTotal",
                        new XElement(cbc + "TaxAmount", new XAttribute("currencyID", "JO"), Math.Round(totalTax, 2)) // Tax amount    هنا كانت 2 خولتها 5
                    ),

                    // Legal Monetary Total (Gross total)
                    new XElement(cac + "LegalMonetaryTotal",
                        new XElement(cbc + "TaxExclusiveAmount", new XAttribute("currencyID", "JO"), Math.Round(totalExclusive, 2)), // Total before tax 
                        new XElement(cbc + "TaxInclusiveAmount", new XAttribute("currencyID", "JO"), Math.Round(totalInclusive, 2)), // Total after tax
                        new XElement(cbc + "AllowanceTotalAmount", new XAttribute("currencyID", "JO"), Math.Round(totalDiscountAmount, 2)), // Total allowances (discount)
                        new XElement(cbc + "PayableAmount", new XAttribute("currencyID", "JO"), Math.Round(totalInclusive, 2)) // Final payable amount
                    )
                )
            );
            // Tax Total (محدث)



            // Add multiple InvoiceLine elements using a for loop
            for (int i = 0; i < items.Count; i++) // Adjust the number of lines as needed                                     هنا كانت 3 حولتها 4
            {
                XElement invoiceLine = new XElement(cac + "InvoiceLine",
                    new XElement(cbc + "ID", (i + 1).ToString()), // Line ID
                    new XElement(cbc + "InvoicedQuantity", new XAttribute("unitCode", "PCE"), Math.Round(items[i].Quantity, 3)), // Quantity
                    new XElement(cbc + "LineExtensionAmount", new XAttribute("currencyID", "JO"), Math.Round(items[i].TotalBeforeTax, 3)), // Line total


                    // Tax information for the line
                    new XElement(cac + "TaxTotal",
                        new XElement(cbc + "TaxAmount", new XAttribute("currencyID", "JO"), Math.Round(items[i].TaxAmount, 3)), // Tax per line
                        new XElement(cbc + "RoundingAmount", new XAttribute("currencyID", "JO"), Math.Round(items[i].PriceWithTax, 3) * items[i].Quantity), // Rounded tax amount
                        new XElement(cac + "TaxSubtotal",
                        new XElement(cbc + "TaxAmount", new XAttribute("currencyID", "JO"), Math.Round(items[i].TaxAmount, 3)), // Tax per line
                            new XElement(cac + "TaxCategory",
                                new XElement(cbc + "ID", new XAttribute("schemeAgencyID", "6"), new XAttribute("schemeID", "UN/ECE 5305"), "S"),
                                new XElement(cbc + "Percent", items[i].TaxRate * 100),
                                new XElement(cac + "TaxScheme",
                                    new XElement(cbc + "ID", new XAttribute("schemeAgencyID", "6"), new XAttribute("schemeID", "UN/ECE 5153"), "VAT")
                                )
                            )
                        )
                    ),
                    new XElement(cac + "Item",
                        new XElement(cbc + "Name", items[i].Name) // Item name
                    ),
                    new XElement(cac + "Price",
                        new XElement(cbc + "PriceAmount", new XAttribute("currencyID", "JO"), items[i].UnitPrice), // Price
                        new XElement(cac + "AllowanceCharge",
                            new XElement(cbc + "ChargeIndicator", "false"), // No charge
                            new XElement(cbc + "AllowanceChargeReason", "DISCOUNT"), // Discount reason
                            new XElement(cbc + "Amount", new XAttribute("currencyID", "JO"), "0.00") // No charge amount
                        )
                    )
                );


                xmlDocument.Root.Add(invoiceLine); // Add line to root element
            }



            // Save the XML to a file
            xmlDocument.Save("output_with_invoice_lines.xml");

            // Print the XML to the console
            Console.WriteLine(xmlDocument);


            //await ERTApiClient.SendXmlToERTAsync(xmlDocument.ToString());
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11;
            var client = new RestClient("https://backend.jofotara.gov.jo/core/invoices/");
            client.Timeout = -1;


            var request = new RestRequest(Method.POST);
            request.AddHeader("Client-Id", "9313875e-59ca-446b-9dad-fb84db6a9d03");
            request.AddHeader("Secret-Key", "Gj5nS9wyYHRadaVffz5VKB4v4wlVWyPhcJvrTD4NHtNC6UPzvQct7ipnaMX1vztop+sXgaqfI+uKPyP5dJo2V8bjOTF+9ckviSzmAAyX0G7Pw6l11mn+ar8c/NTXRk5tBNgA0XPlsDFmaLS1IHgRyOP4T605hi+vFULXpW6ErwhYN70FbnxiKlvmhGN0iDZZdnS7e4MV4xEN3Z+ZWIwOsZ8gVKOQomYA2ZgYThZXWZwgb+Ag9dztrMcXYfsHbZZm2tBfMbRxTdO7M/s5Vq3S9w==");
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Cookie", "stickounet=4fdb7136e666916d0e373058e9e5c44e|7480c8b04ec7933ee164081a504881f");

            string base64EncodedXml = System.Convert.ToBase64String(Encoding.UTF8.GetBytes(xmlDocument.ToString()));

            // 🔹 إنشاء JSON مع XML المشفر
            var requestData = new
            {
                invoice = base64EncodedXml  // XML مشفر بـ Base64
            };

            // 🔹 تحويل الكائن إلى JSON باستخدام Newtonsoft.Json
            string jsonBody = JsonConvert.SerializeObject(requestData);



            request.AddParameter("application/json", jsonBody, RestSharp.ParameterType.RequestBody);
            IRestResponse response = client.Execute(request);
            Console.WriteLine(response.Content);
            JObject parsedJson = JObject.Parse(response.Content);
            if (parsedJson["EINV_RESULTS"]?["status"]?.ToString() == "PASS")
            {
                MessageBox.Show("تم ترحيل الفاتورة");
            }
            else
            {
                MessageBox.Show(parsedJson["EINV_RESULTS"].ToString());
            }

            return "";
        }
        public static async Task<string> PostTaxInvocieAsyncNew(
     string invoiceReference,
     DateTime invoiceDate,
     string uuid,
     string supplierName,
     string supplierTaxNumber,
     string streetName,
     string cityName,
     string countrySubentity,
     string postalCode,
     string buyerName,
     string buyerTaxNumber,
     string paymentMeansCode,
     string incomeSource,
     int invoiceId,
     List<InvoiceLine> items,
     decimal totalDiscount = 0
 )
        {
            database db = new database();

            XNamespace cbc = "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2";
            XNamespace cac = "urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2";
            XNamespace ext = "urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2";
            XNamespace inv = "urn:oasis:names:specification:ubl:schema:xsd:Invoice-2";

            // =========================
            // 1) Header + Customer
            // =========================
            DataTable headerData = db.readData($"SELECT * FROM Sales WHERE Order_ID = {invoiceId}", "");
            if (headerData.Rows.Count == 0) throw new Exception("⚠️ الفاتورة غير موجودة.");

            DataRow header = headerData.Rows[0];
            int customerId = Convert.ToInt32(header["Cust_ID"]);

            DataTable customerData = db.readData(
                $"SELECT Kol_Name, buyertaxNumber FROM Kolhom WHERE Kol_ID = {customerId}", ""
            );

            string customerName = (customerData.Rows.Count > 0) ? customerData.Rows[0]["Kol_Name"].ToString() : "عميل نقدي";
            string customerTaxNo = (customerData.Rows.Count > 0) ? customerData.Rows[0]["buyertaxNumber"].ToString() : "000000000";

            // =========================
            // 2) Load items in ONE query (price, qty, discount/unit, tax)
            // =========================
            DataTable dt_Items = db.readData(@"
SELECT
    sd.Pro_ID,
    p.Pro_Name,
    CONVERT(decimal(18,5), sd.Qty)      AS Qty,
    CONVERT(decimal(18,5), sd.Price)    AS Price,
    CONVERT(decimal(18,5), ISNULL(sd.Discount,0)) AS DiscountPerUnit,
    CONVERT(decimal(18,5), ISNULL(sd.TaxNo,0))    AS TaxNo
FROM Sales_Detalies sd
LEFT JOIN Products p ON p.Pro_ID = sd.Pro_ID
WHERE sd.Order_ID = " + invoiceId, "");

            if (dt_Items.Rows.Count == 0) throw new Exception("⚠️ لا يوجد أصناف داخل الفاتورة.");

            // =========================
            // 3) Totals EXACTLY per Jordan guide
            //    TaxExclusive = Σ(price*qty) (before discount)
            //    DiscountTotal = Σ(discountPerUnit*qty)
            //    TaxTotal = Σ( (price*qty - discount)*tax% )
            //    Payable = before - discount + tax
            // =========================
            decimal totalBeforeDiscount = 0m;
            decimal totalDiscountAmount = 0m;
            decimal totalTax = 0m;

            foreach (DataRow r in dt_Items.Rows)
            {
                decimal qty = Convert.ToDecimal(r["Qty"]);
                decimal price = Convert.ToDecimal(r["Price"]);
                decimal discPerUnit = Convert.ToDecimal(r["DiscountPerUnit"]);
                decimal taxNo = Convert.ToDecimal(r["TaxNo"]); // e.g. 16, 4, 0

                decimal lineBefore = price * qty;                  // price*qty
                decimal lineDiscount = discPerUnit * qty;          // discount*qty
                decimal lineNet = lineBefore - lineDiscount;       // after discount
                decimal lineTax = lineNet * (taxNo / 100m);        // tax on NET (per guide)

                totalBeforeDiscount += lineBefore;
                totalDiscountAmount += lineDiscount;
                totalTax += lineTax;
            }

            totalBeforeDiscount = Math.Round(totalBeforeDiscount, 5);
            totalDiscountAmount = Math.Round(totalDiscountAmount, 5);
            totalTax = Math.Round(totalTax, 5);

            decimal totalInvoice = Math.Round(totalBeforeDiscount - totalDiscountAmount + totalTax, 5);

            // =========================
            // 4) Build XML (Header)
            // =========================
            XDocument xmlDocument = new XDocument(
                new XDeclaration("1.0", "UTF-8", null),
                new XElement(inv + "Invoice",
                    new XAttribute(XNamespace.Xmlns + "cbc", cbc.NamespaceName),
                    new XAttribute(XNamespace.Xmlns + "cac", cac.NamespaceName),
                    new XAttribute(XNamespace.Xmlns + "ext", ext.NamespaceName),

                    new XElement(cbc + "ProfileID", "reporting:1.0"),
                    new XElement(cbc + "ID", header["InvoiceReference"].ToString()),
                    new XElement(cbc + "UUID", uuid),
                    new XElement(cbc + "IssueDate", invoiceDate.Date.ToString("yyyy-MM-dd")),
                    new XElement(cbc + "InvoiceTypeCode", new XAttribute("name", "012"), "388"),
                    new XElement(cbc + "Note", ""),
                    new XElement(cbc + "DocumentCurrencyCode", "JOD"),
                    new XElement(cbc + "TaxCurrencyCode", "JOD"),

                    new XElement(cac + "AdditionalDocumentReference",
                        new XElement(cbc + "ID", "ICV"),
                        new XElement(cbc + "UUID", invoiceReference)
                    ),

                    // Supplier
                    new XElement(cac + "AccountingSupplierParty",
                        new XElement(cac + "Party",
                            new XElement(cac + "PostalAddress",
                                new XElement(cac + "Country",
                                    new XElement(cbc + "IdentificationCode", "JO")
                                )
                            ),
                            new XElement(cac + "PartyTaxScheme",
                                new XElement(cbc + "CompanyID", "1160788"),
                                new XElement(cac + "TaxScheme",
                                    new XElement(cbc + "ID", "VAT")
                                )
                            ),
                            new XElement(cac + "PartyLegalEntity",
                                new XElement(cbc + "RegistrationName", "مؤسسة يزن للتجهيزات العلمية")
                            )
                        )
                    ),

                    // Customer
                    new XElement(cac + "AccountingCustomerParty",
                        new XElement(cac + "Party",
                            new XElement(cac + "PartyIdentification",
                                new XElement(cbc + "ID", new XAttribute("schemeID", "TN"), "0000000")
                            ),
                            new XElement(cac + "PostalAddress",
                                new XElement(cbc + "PostalZone", "13713"),
                                new XElement(cbc + "CountrySubentityCode", "JO-AM"),
                                new XElement(cac + "Country",
                                    new XElement(cbc + "IdentificationCode", "JO")
                                )
                            ),
                            new XElement(cac + "PartyTaxScheme",
                                new XElement(cbc + "CompanyID", "1"),
                                new XElement(cac + "TaxScheme",
                                    new XElement(cbc + "ID", "VAT")
                                )
                            ),
                            new XElement(cac + "PartyLegalEntity",
                                new XElement(cbc + "RegistrationName", customerName)
                            )
                        ),
                        new XElement(cac + "AccountingContact",
                            new XElement(cbc + "Telephone", "")
                        )
                    ),

                    new XElement(cac + "SellerSupplierParty",
                        new XElement(cac + "Party",
                            new XElement(cac + "PartyIdentification",
                                new XElement(cbc + "ID", "275570")
                            )
                        )
                    ),

                    // ✅ حسب الدليل: AllowanceCharge بقيمة مجموع الخصم
                    new XElement(cac + "AllowanceCharge",
                        new XElement(cbc + "ChargeIndicator", "false"),
                        new XElement(cbc + "AllowanceChargeReason", "discount"),
                        new XElement(cbc + "Amount", new XAttribute("currencyID", "JO"), totalDiscountAmount.ToString("0.00000"))
                    ),

                    // ✅ TaxTotal في رأس الفاتورة: TaxAmount فقط (بدون hardcode 16%)
                    new XElement(cac + "TaxTotal",
                        new XElement(cbc + "TaxAmount", new XAttribute("currencyID", "JO"), totalTax.ToString("0.00000"))
                    ),

                    // ✅ LegalMonetaryTotal حسب الدليل
                    new XElement(cac + "LegalMonetaryTotal",
                        new XElement(cbc + "TaxExclusiveAmount", new XAttribute("currencyID", "JO"), totalBeforeDiscount.ToString("0.00000")),
                        new XElement(cbc + "TaxInclusiveAmount", new XAttribute("currencyID", "JO"), totalInvoice.ToString("0.00000")),
                        new XElement(cbc + "AllowanceTotalAmount", new XAttribute("currencyID", "JO"), totalDiscountAmount.ToString("0.00000")),
                        new XElement(cbc + "PayableAmount", new XAttribute("currencyID", "JO"), totalInvoice.ToString("0.00000"))
                    )
                )
            );

            // =========================
            // 5) Invoice Lines (ALWAYS include line discount in Price/AllowanceCharge)
            // =========================
            for (int i = 0; i < dt_Items.Rows.Count; i++)
            {
                decimal qty = Convert.ToDecimal(dt_Items.Rows[i]["Qty"]);
                decimal price = Convert.ToDecimal(dt_Items.Rows[i]["Price"]);
                decimal discPerUnit = Convert.ToDecimal(dt_Items.Rows[i]["DiscountPerUnit"]);
                decimal taxNo = Convert.ToDecimal(dt_Items.Rows[i]["TaxNo"]);

                decimal lineBefore = price * qty;
                decimal lineDiscount = discPerUnit * qty;
                decimal lineNet = lineBefore - lineDiscount;
                decimal lineTax = lineNet * (taxNo / 100m);
                decimal lineGross = lineNet + lineTax;

                string itemName = dt_Items.Rows[i]["Pro_Name"]?.ToString() ?? "Item";

                // Category ID:
                // S => taxable > 0
                // O => zero-rated (0)
                string catId = (taxNo == 0m) ? "O" : "S";

                XElement invoiceLine = new XElement(cac + "InvoiceLine",
                    new XElement(cbc + "ID", (i + 1).ToString()),
                    new XElement(cbc + "InvoicedQuantity", new XAttribute("unitCode", "PCE"), Math.Round(qty, 5).ToString("0.00000")),

                    // ✅ حسب الدليل: LineExtensionAmount = (Price*Qty - LineDiscount)
                    new XElement(cbc + "LineExtensionAmount", new XAttribute("currencyID", "JO"), Math.Round(lineNet, 5).ToString("0.00000")),

                    new XElement(cac + "TaxTotal",
                        new XElement(cbc + "TaxAmount", new XAttribute("currencyID", "JO"), Math.Round(lineTax, 5).ToString("0.00000")),
                        new XElement(cbc + "RoundingAmount", new XAttribute("currencyID", "JO"), Math.Round(lineGross, 5).ToString("0.00000")),
                        new XElement(cac + "TaxSubtotal",
                            new XElement(cbc + "TaxAmount", new XAttribute("currencyID", "JO"), Math.Round(lineTax, 5).ToString("0.00000")),
                            new XElement(cac + "TaxCategory",
                                new XElement(cbc + "ID",
                                    new XAttribute("schemeAgencyID", "6"),
                                    new XAttribute("schemeID", "UN/ECE 5305"),
                                    catId
                                ),
                                new XElement(cbc + "Percent", Math.Round(taxNo, 2).ToString("0.00")),
                                new XElement(cac + "TaxScheme",
                                    new XElement(cbc + "ID",
                                        new XAttribute("schemeAgencyID", "6"),
                                        new XAttribute("schemeID", "UN/ECE 5153"),
                                        "VAT"
                                    )
                                )
                            )
                        )
                    ),

                    new XElement(cac + "Item",
                        new XElement(cbc + "Name", itemName)
                    ),

                    // ✅ الخصم لازم يكون هنا دائماً (حتى لو 0)
                    new XElement(cac + "Price",
                        new XElement(cbc + "PriceAmount", new XAttribute("currencyID", "JO"), Math.Round(price, 5).ToString("0.00000")),
                        new XElement(cac + "AllowanceCharge",
                            new XElement(cbc + "ChargeIndicator", "false"),
                            new XElement(cbc + "AllowanceChargeReason", "DISCOUNT"),
                            new XElement(cbc + "Amount", new XAttribute("currencyID", "JO"), Math.Round(lineDiscount, 5).ToString("0.00000"))
                        )
                    )
                );

                xmlDocument.Root.Add(invoiceLine);
            }

            // =========================
            // 6) Send (same as your old working send)
            // =========================
            xmlDocument.Save("output_with_invoice_lines.xml");
            Console.WriteLine(xmlDocument);

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11;

            var client = new RestClient("https://backend.jofotara.gov.jo/core/invoices/");
            client.Timeout = -1;

            var request = new RestRequest(Method.POST);
            request.AddHeader("Client-Id", "9313875e-59ca-446b-9dad-fb84db6a9d03");
            request.AddHeader("Secret-Key", "Gj5nS9wyYHRadaVffz5VKB4v4wlVWyPhcJvrTD4NHtNC6UPzvQct7ipnaMX1vztop+sXgaqfI+uKPyP5dJo2V8bjOTF+9ckviSzmAAyX0G7Pw6l11mn+ar8c/NTXRk5tBNgA0XPlsDFmaLS1IHgRyOP4T605hi+vFULXpW6ErwhYN70FbnxiKlvmhGN0iDZZdnS7e4MV4xEN3Z+ZWIwOsZ8gVKOQomYA2ZgYThZXWZwgb+Ag9dztrMcXYfsHbZZm2tBfMbRxTdO7M/s5Vq3S9w==");
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Cookie", "stickounet=4fdb7136e666916d0e373058e9e5c44e|7480c8b04ec7933ee164081a504881f");

            string base64EncodedXml = Convert.ToBase64String(Encoding.UTF8.GetBytes(xmlDocument.ToString()));

            var requestData = new { invoice = base64EncodedXml };
            string jsonBody = JsonConvert.SerializeObject(requestData);

            request.AddParameter("application/json", jsonBody, RestSharp.ParameterType.RequestBody);

            IRestResponse response = client.Execute(request);
            Console.WriteLine(response.Content);

            JObject parsedJson = JObject.Parse(response.Content);

            if (parsedJson["EINV_RESULTS"]?["status"]?.ToString() == "PASS")
            {
                MessageBox.Show("تم ترحيل الفاتورة");

                string QrCode = parsedJson["EINV_QR"]?.ToString();
                if (!string.IsNullOrWhiteSpace(QrCode))
                {
                    db.excutData("Update Sales set QrCode='" + QrCode + "' where Order_ID =" + invoiceId, "");
                }

                return response.Content;
            }
            else
            {
                MessageBox.Show(parsedJson["EINV_RESULTS"]?.ToString() ?? response.Content);
                return response.Content;
            }
        }



        public static string GenerateUBLXmlFromDatabase(int invoiceId, string paymentMeansCode = "10")
        {
            database db = new database();

            //جلب بيانات رأس الفاتورة
            DataTable headerData = db.readData($"SELECT * FROM Sales WHERE Order_ID = {invoiceId}", "");
            if (headerData.Rows.Count == 0) throw new Exception("⚠️ الفاتورة غير موجودة.");

            DataRow header = headerData.Rows[0];
            string invoiceReference = header["InvoiceReference"].ToString();
            DateTime invoiceDate = Convert.ToDateTime(header["Date"]);
            int customerId = Convert.ToInt32(header["Cust_ID"]);


            //جلب بيانات المشتري
            DataTable customerData = db.readData($"SELECT Kol_Name, buyertaxNumber FROM Kolhom WHERE Kol_ID = {customerId}", "");
            string buyerName = customerData.Rows.Count > 0 ? customerData.Rows[0]["Kol_Name"].ToString() : "عميل غير معروف";
            string buyerTaxNumber = customerData.Rows.Count > 0 ? customerData.Rows[0]["buyertaxNumber"].ToString() : "000000000";

            //إعداد بيانات البائع من الإعدادات
            string supplierName = Properties.Settings.Default.SellerName;
            string supplierTaxNumber = Properties.Settings.Default.SellerTaxNumber;
            string streetName = Properties.Settings.Default.StreetName;
            string cityName = Properties.Settings.Default.CityName;
            string countrySubentity = Properties.Settings.Default.CountrySubentity;
            string postalCode = Properties.Settings.Default.postalCode;
            string incomeSource = Properties.Settings.Default.incomeSource;
            string uuid = Guid.NewGuid().ToString();

            db.excutData("Update Sales set UUID='" + uuid + "' where Order_ID =" + invoiceId, "");

            //جلب تفاصيل الفاتورة
            DataTable details = db.readData($"SELECT * FROM Sales_Detalies WHERE Order_ID = {invoiceId}", "");
            decimal totalDiscount = details.AsEnumerable().Sum(row =>
            {
                //معالجة القيم الفارغة إن وجدت
                return row["Discount"] != DBNull.Value ? Convert.ToDecimal(row["Discount"]) * Convert.ToDecimal(row["qty"]) : 0m;
            });

            List<InvoiceLine> items = new List<InvoiceLine>();
            //unitPrice * qty * (1 + Convert.ToDecimal(row["TaxNo"]) / 100 );//
            foreach (DataRow row in details.Rows)
            {
                int proId = Convert.ToInt32(row["Pro_ID"]);
                decimal qty = Convert.ToDecimal(row["Qty"]);
                decimal unitPrice = Convert.ToDecimal(row["Price"]);
                decimal priceTax = Convert.ToDecimal(row["Price_Tax"]);
                decimal taxRate = Convert.ToDecimal(row["TaxNo"]) / 100m;
                decimal itemDiscount = row["Discount"] != DBNull.Value ? Convert.ToDecimal(row["Discount"]) : 0m;

                string name = db.readData($"SELECT Pro_Name FROM Products WHERE Pro_ID = {proId}", "")
                              .Rows[0]?["Pro_Name"]?.ToString() ?? "صنف غير معروف";

                items.Add(new InvoiceLine
                {
                    Description = name,
                    Name = name,
                    Quantity = qty,
                    PriceWithTax = priceTax,

                    TaxRate = taxRate,
                    DiscountAmount = itemDiscount,
                    UnitPrice = unitPrice

                });
            }

            PostTaxInvocieAsyncNew(
               invoiceReference,
               invoiceDate,
               uuid,
               supplierName,
               supplierTaxNumber,
               streetName,
               cityName,
               countrySubentity,
               postalCode,
               buyerName,
               buyerTaxNumber,
               paymentMeansCode,
               incomeSource,
               invoiceId,
               items,
               totalDiscount
           );




            return "";
        }





        // ✅ دالة تحويل الوحدة إلى UN Code (تأكد أنها موجودة عندك كما هي أو مشابهة)
        private static string ConvertUnitToUN(string unit)
        {
            if (string.IsNullOrWhiteSpace(unit))
                return "C62"; // Piece

            unit = unit.Trim().ToLower();

            switch (unit)
            {
                case "kg":
                case "كغم":
                case "كيلو":
                    return "KGM";

                case "g":
                case "غم":
                    return "GRM";

                case "l":
                case "lt":
                case "لتر":
                    return "LTR";

                case "ml":
                    return "MLT";

                case "pcs":
                case "pce":
                case "قطعة":
                case "حبة":
                    return "C62";

                default:
                    return "C62";
            }
        }

        private static decimal NormalizeTaxPercent(decimal taxValueRaw)
        {
            if (taxValueRaw > 0m && taxValueRaw < 1m)
                return taxValueRaw * 100m;

            if (taxValueRaw >= 1m && taxValueRaw <= 100m)
                return taxValueRaw;

            return 0m;
        }

        public static XDocument GenerateReturnInvoiceXML(
    int invoiceId,
    string paymentMeansCode,
    Dictionary<int, decimal> returnQuantities
)
        {
            database db = new database();
            CultureInfo ci = CultureInfo.InvariantCulture;

            // ================== 1) جلب رقم الفاتورة الأصلية ==================
            DataTable dtOrig = db.readData($@"
        SELECT OrginalOrderID
        FROM Sales
        WHERE Order_ID = {invoiceId}
    ", "");

            if (dtOrig.Rows.Count == 0 || dtOrig.Rows[0]["OrginalOrderID"] == DBNull.Value)
                throw new Exception("❌ لم يتم العثور على رقم الفاتورة الأصلية");

            int originalOrderId = Convert.ToInt32(dtOrig.Rows[0]["OrginalOrderID"]);

            // ================== 2) جلب بيانات الفاتورة الأصلية (InvoiceReference + UUID) ==================
            DataTable dtSales = db.readData($@"
        SELECT InvoiceReference, UUID
        FROM Sales
        WHERE Order_ID = {originalOrderId}
    ", "");

            if (dtSales.Rows.Count == 0)
                throw new Exception("❌ الفاتورة الأصلية غير موجودة");

            string originalInvoiceNo = dtSales.Rows[0]["InvoiceReference"].ToString();
            string originalUUID = dtSales.Rows[0]["UUID"].ToString();

            if (string.IsNullOrWhiteSpace(originalUUID))
                throw new Exception("❌ UUID الفاتورة الأصلية فارغ");
            DataTable dtCustomer = db.readData($@"
SELECT k.Kol_Name, k.buyertaxNumber
FROM Sales s
JOIN Kolhom k ON k.Kol_ID = s.Cust_ID
WHERE s.Order_ID = {originalOrderId}
", "");

            // ================== 3) إجمالي الفاتورة الأصلية (Payable) حسب الدليل ==================
            // الأصل = Σ((Price - Discount) * Qty) + Σ(Tax_Value * Qty)
            // (لأن Tax_Value عندك غالباً محسوبة على الصافي بعد الخصم)
            DataTable dtOriginalTotals = db.readData($@"
        SELECT
            ROUND(ISNULL(SUM((CONVERT(decimal(18,5), Price) - CONVERT(decimal(18,5), Discount)) * CONVERT(decimal(18,5), Qty)),0),5) AS NetAfterDiscount,
            ROUND(ISNULL(SUM(CONVERT(decimal(18,5), Tax_Value) * CONVERT(decimal(18,5), Qty)),0),5) AS TaxAmount,
            ROUND(
                ISNULL(SUM((CONVERT(decimal(18,5), Price) - CONVERT(decimal(18,5), Discount)) * CONVERT(decimal(18,5), Qty)),0)
              + ISNULL(SUM(CONVERT(decimal(18,5), Tax_Value) * CONVERT(decimal(18,5), Qty)),0)
            ,5) AS Payable
        FROM Sales_Detalies
        WHERE Order_ID = {originalOrderId}
    ", "");

            decimal originalInvoicePayable =
                dtOriginalTotals.Rows.Count > 0 ? Convert.ToDecimal(dtOriginalTotals.Rows[0]["Payable"]) : 0m;

            // ================== 4) تحديد نوع الفاتورة (012/022) للاسم فقط ==================
            DataTable dtType = db.readData($@"
        SELECT InvoiceType
        FROM Sales
        WHERE Order_ID = {invoiceId}
    ", "");

            string invoiceTypeName =
                (dtType.Rows.Count > 0 && dtType.Rows[0]["InvoiceType"].ToString() == "CASH")
                    ? "012"
                    : "022";

            // ================== Namespaces ==================
            XNamespace inv = "urn:oasis:names:specification:ubl:schema:xsd:Invoice-2";
            XNamespace cac = "urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2";
            XNamespace cbc = "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2";
            XNamespace ext = "urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2";

            // تنسيق 5 منازل ثابت
            string F(decimal v) => Math.Round(v, 5, MidpointRounding.AwayFromZero).ToString("0.00000", ci);

            // ================== 5) جلب تفاصيل الأصل (مع الخصم + الضريبة + TaxNo) ==================
            // ملاحظة: returnQuantities keyed by Pro_ID لذلك نجمع الكميات الأصلية حسب Pro_ID
            DataTable dtDetails = db.readData($@"
        SELECT
            sd.Pro_ID,
            ISNULL(p.Pro_Name, N'') AS Pro_Name,
            CONVERT(decimal(18,5), sd.Qty) AS Qty,
            CONVERT(decimal(18,5), sd.Price) AS Price,
            CONVERT(decimal(18,5), ISNULL(sd.Discount,0)) AS Discount,
            CONVERT(decimal(18,5), ISNULL(sd.TaxNo,0)) AS TaxNo,
            CONVERT(decimal(18,5), ISNULL(sd.Tax_Value,0)) AS Tax_Value
        FROM Sales_Detalies sd
        LEFT JOIN Products p ON p.Pro_ID = sd.Pro_ID
        WHERE sd.Order_ID = {originalOrderId}
    ", "");

            if (dtDetails.Rows.Count == 0)
                throw new Exception("❌ تفاصيل الفاتورة الأصلية غير موجودة");

            // ================== 6) بناء خريطة الكميات الأصلية لكل صنف ==================
            Dictionary<int, decimal> originalQtyMap = new Dictionary<int, decimal>();
            foreach (DataRow r in dtDetails.Rows)
            {
                int pid = Convert.ToInt32(r["Pro_ID"]);
                decimal q = Convert.ToDecimal(r["Qty"]);
                if (!originalQtyMap.ContainsKey(pid)) originalQtyMap[pid] = 0m;
                originalQtyMap[pid] += q;
            }

            // ================== 7) تجهيز خطوط المرتجع + المجاميع حسب الدليل ==================
            // حسب الدليل:
            // TaxExclusiveAmount = Σ(Price * Qty) قبل الخصم
            // AllowanceTotalAmount = Σ(Discount * Qty)
            // TaxAmount = Σ(Tax_Value * Qty) (ضريبة عامة)
            // Payable/TaxInclusive = (قبل الخصم - الخصم + الضريبة)
            decimal totalBeforeDiscount = 0m;
            decimal totalDiscount = 0m;
            decimal totalTax = 0m;

            List<XElement> invoiceLines = new List<XElement>();
            HashSet<int> addedProducts = new HashSet<int>();
            int lineId = 1;

            foreach (DataRow r in dtDetails.Rows)
            {
                int proId = Convert.ToInt32(r["Pro_ID"]);

                // إذا الصنف غير موجود في المطلوب إرجاعه → تجاهل
                if (!returnQuantities.ContainsKey(proId))
                    continue;

                // منع التكرار (لو الصنف مكرر في الجدول)
                if (addedProducts.Contains(proId))
                    continue;

                addedProducts.Add(proId);

                decimal returnQty = returnQuantities[proId];
                decimal originalQty = originalQtyMap.ContainsKey(proId) ? originalQtyMap[proId] : 0m;

                if (returnQty <= 0)
                    continue;

                if (returnQty > originalQty)
                    throw new Exception($"❌ كمية الإرجاع ({returnQty}) أكبر من الكمية الأصلية ({originalQty}) للصنف رقم {proId}");

                decimal unitPrice = Convert.ToDecimal(r["Price"]);
                decimal discountPerUnit = Convert.ToDecimal(r["Discount"]);
                decimal taxPerUnit = Convert.ToDecimal(r["Tax_Value"]);
                decimal taxNo = Convert.ToDecimal(r["TaxNo"]); // مثال: 16 أو 0

                // الحسابات للكمية المرجعة فقط
                decimal lineBeforeDiscount = unitPrice * returnQty;
                decimal lineDiscount = discountPerUnit * returnQty;
                decimal lineNet = lineBeforeDiscount - lineDiscount; // LineExtensionAmount حسب الدليل
                decimal lineTax = taxPerUnit * returnQty;
                decimal lineGross = lineNet + lineTax;

                totalBeforeDiscount += lineBeforeDiscount;
                totalDiscount += lineDiscount;
                totalTax += lineTax;

                // تصنيف الضريبة حسب الدليل (تقريباً):
                // S للضريبة غير الصفر، O لنسبة صفر
                string taxCategoryId = (taxNo == 0m) ? "O" : "S";

                // اسم الصنف (أفضل من Returned Item)
                string itemName = r["Pro_Name"]?.ToString();
                if (string.IsNullOrWhiteSpace(itemName)) itemName = "Returned Item";

                invoiceLines.Add(
                    new XElement(cac + "InvoiceLine",
                        new XElement(cbc + "ID", lineId++),
                        new XElement(cbc + "InvoicedQuantity",
                            new XAttribute("unitCode", "PCE"),
                            F(returnQty)
                        ),
                        new XElement(cbc + "LineExtensionAmount",
                            new XAttribute("currencyID", "JO"),
                            F(lineNet)
                        ),

                        new XElement(cac + "TaxTotal",
                            new XElement(cbc + "TaxAmount",
                                new XAttribute("currencyID", "JO"),
                                F(lineTax)
                            ),
                            new XElement(cbc + "RoundingAmount",
                                new XAttribute("currencyID", "JO"),
                                F(lineGross)
                            ),
                            new XElement(cac + "TaxSubtotal",
                                new XElement(cbc + "TaxAmount",
                                    new XAttribute("currencyID", "JO"),
                                    F(lineTax)
                                ),
                                new XElement(cac + "TaxCategory",
                                    new XElement(cbc + "ID",
                                        new XAttribute("schemeAgencyID", "6"),
                                        new XAttribute("schemeID", "UN/ECE 5305"),
                                        taxCategoryId
                                    ),
                                    new XElement(cbc + "Percent", taxNo.ToString("0.00", ci)),
                                    new XElement(cac + "TaxScheme",
                                        new XElement(cbc + "ID",
                                            new XAttribute("schemeAgencyID", "6"),
                                            new XAttribute("schemeID", "UN/ECE 5153"),
                                            "VAT"
                                        )
                                    )
                                )
                            )
                        ),

                        new XElement(cac + "Item",
                            new XElement(cbc + "Name", itemName)
                        ),

                        new XElement(cac + "Price",
                            new XElement(cbc + "PriceAmount",
                                new XAttribute("currencyID", "JO"),
                                F(unitPrice)
                            ),
                            new XElement(cac + "AllowanceCharge",
                                new XElement(cbc + "ChargeIndicator", "false"),
                                new XElement(cbc + "AllowanceChargeReason", "DISCOUNT"),
                                new XElement(cbc + "Amount",
                                    new XAttribute("currencyID", "JO"),
                                    F(lineDiscount) // ✅ خصم السطر (مجموع)
                                )
                            )
                        )
                    )
                );
            }

            if (invoiceLines.Count == 0)
                throw new Exception("❌ لم يتم إنشاء أي سطور للمرتجع (تحقق من returnQuantities).");

            decimal totalInvoice = (totalBeforeDiscount - totalDiscount) + totalTax;

            // ================== 8) بناء XML النهائي ==================
            XDocument doc = new XDocument(
                new XDeclaration("1.0", "UTF-8", null),
                new XElement(inv + "Invoice",
                    new XAttribute(XNamespace.Xmlns + "cbc", cbc),
                    new XAttribute(XNamespace.Xmlns + "cac", cac),
                    new XAttribute(XNamespace.Xmlns + "ext", ext),

                    new XElement(cbc + "ProfileID", "reporting:1.0"),
                    new XElement(cbc + "ID", $"EIN-RET-{invoiceId}"),
                    new XElement(cbc + "UUID", Guid.NewGuid().ToString()),
                    new XElement(cbc + "IssueDate", DateTime.Today.ToString("yyyy-MM-dd")),
                    new XElement(cbc + "InvoiceTypeCode",
                        new XAttribute("name", invoiceTypeName),
                        "381"
                    ),
                    new XElement(cbc + "DocumentCurrencyCode", "JOD"),
                    new XElement(cbc + "TaxCurrencyCode", "JOD"),

                    // ✅ ربط بالأصل (الأهم)
                    new XElement(cac + "BillingReference",
                        new XElement(cac + "InvoiceDocumentReference",
                            new XElement(cbc + "ID", originalInvoiceNo),
                            new XElement(cbc + "UUID", originalUUID),
                            new XElement(cbc + "DocumentDescription", F(originalInvoicePayable)) // ✅ الصحيح
                        )
                    ),

                    new XElement(cac + "AdditionalDocumentReference",
                        new XElement(cbc + "ID", "ICV"),
                        new XElement(cbc + "UUID", invoiceId.ToString())
                    ),

                    new XElement(cac + "AccountingSupplierParty",
                        new XElement(cac + "Party",
                            new XElement(cac + "PartyTaxScheme",
                                new XElement(cbc + "CompanyID", "1160788"),
                                new XElement(cac + "TaxScheme",
                                    new XElement(cbc + "ID", "VAT")
                                )
                            ),
                            new XElement(cac + "PartyLegalEntity",
                                new XElement(cbc + "RegistrationName", "مؤسسة يزن للتجهيزات العلمية")
                            )
                        )
                    ),

                    //new XElement(cac + "AccountingCustomerParty",
                    //    new XElement(cac + "Party",
                    //        new XElement(cac + "PartyLegalEntity",
                    //            new XElement(cbc + "RegistrationName", "عميل نقدي")

                    new XElement(cac + "AccountingCustomerParty",
    new XElement(cac + "Party",
        new XElement(cac + "PartyLegalEntity",
            new XElement(cbc + "RegistrationName",
                dtCustomer.Rows.Count > 0
                    ? dtCustomer.Rows[0]["Kol_Name"].ToString()
                    : "عميل نقدي"
                            )
                            )
                        )
                    ),

                    new XElement(cac + "SellerSupplierParty",
                        new XElement(cac + "Party",
                            new XElement(cac + "PartyIdentification",
                                new XElement(cbc + "ID", "275570")
                            )
                        )
                    ),

                    new XElement(cac + "PaymentMeans",
                        new XElement(cbc + "PaymentMeansCode",
                            new XAttribute("listID", "UN/ECE 4461"),
                            paymentMeansCode
                        ),
                        new XElement(cbc + "InstructionNote", "مرتجع مبيعات")
                    ),

                    // ✅ الخصم على مستوى الفاتورة (مجموع خصومات الأسطر)
                    new XElement(cac + "AllowanceCharge",
                        new XElement(cbc + "ChargeIndicator", "false"),
                        new XElement(cbc + "AllowanceChargeReason", "discount"),
                        new XElement(cbc + "Amount",
                            new XAttribute("currencyID", "JO"),
                            F(totalDiscount)
                        )
                    ),

                    // ✅ TaxTotal في الرأس (حسب الدليل)
                    new XElement(cac + "TaxTotal",
                        new XElement(cbc + "TaxAmount",
                            new XAttribute("currencyID", "JO"),
                            F(totalTax)
                        )
                    ),

                    // ✅ LegalMonetaryTotal حسب الدليل
                    new XElement(cac + "LegalMonetaryTotal",
                        new XElement(cbc + "TaxExclusiveAmount",
                            new XAttribute("currencyID", "JO"),
                            F(totalBeforeDiscount)
                        ),
                        new XElement(cbc + "TaxInclusiveAmount",
                            new XAttribute("currencyID", "JO"),
                            F(totalInvoice)
                        ),
                        new XElement(cbc + "AllowanceTotalAmount",
                            new XAttribute("currencyID", "JO"),
                            F(totalDiscount)
                        ),
                        new XElement(cbc + "PayableAmount",
                            new XAttribute("currencyID", "JO"),
                            F(totalInvoice)
                        )
                    ),

                    invoiceLines
                )
            );

            return doc;
        }


        // =========================
        // Helpers
        // =========================
        //private static decimal ToDec(object v)
        //    {
        //        if (v == null || v == DBNull.Value) return 0m;
        //        decimal.TryParse(v.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out var d);
        //        return d;
        //    }

        //    // Tax_Value قد تكون 16 أو 0.16 — نحولها دائمًا إلى percent مثل 16
        //    private static decimal NormalizeTaxPercent(decimal taxValue)
        //    {
        //        if (taxValue <= 0m) return 0m;
        //        if (taxValue <= 1m) return Math.Round(taxValue * 100m, 2); // 0.16 → 16
        //        return Math.Round(taxValue, 2);                             // 16 → 16
        //    }

        //    private static string ToMoney(decimal v, CultureInfo ci) => v.ToString("0.00", ci);
        //    private static string ToQty(decimal v, CultureInfo ci) => v.ToString("0.00", ci);












        //    private static XDocument GenerateReturnInvoiceXML(
        //  string returnInvoiceNo,
        //  string originalInvoiceNo,
        //  string originalUUID,
        //  decimal originalInvoiceTotal,
        //  DateTime issueDate,
        //  int icvCounter,
        //  string buyerName,
        //  List<InvoiceLine> lineItems,
        //  Dictionary<int, decimal> returnQuantities,
        //  string paymentMeansCode
        //)
        //    {
        //        XNamespace ns = "urn:oasis:names:specification:ubl:schema:xsd:Invoice-2";
        //        XNamespace cbc = "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2";
        //        XNamespace cac = "urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2";

        //        CultureInfo ci = CultureInfo.InvariantCulture;

        //        XElement root = new XElement(ns + "Invoice",
        //            new XElement(cbc + "ProfileID", "reporting:1.0"),
        //            new XElement(cbc + "ID", returnInvoiceNo),
        //            new XElement(cbc + "UUID", Guid.NewGuid().ToString()),
        //            new XElement(cbc + "IssueDate", issueDate.ToString("yyyy-MM-dd")),
        //            new XElement(cbc + "InvoiceTypeCode",
        //                new XAttribute("name", paymentMeansCode),
        //                "381"
        //            ),
        //            new XElement(cbc + "DocumentCurrencyCode", "JOD"),
        //            new XElement(cbc + "TaxCurrencyCode", "JOD"),

        //            // 🔹 Reference to original invoice
        //            new XElement(cac + "BillingReference",
        //                new XElement(cac + "InvoiceDocumentReference",
        //                    new XElement(cbc + "ID", originalInvoiceNo),
        //                    new XElement(cbc + "UUID", originalUUID),
        //                    new XElement(cbc + "DocumentDescription",
        //                        originalInvoiceTotal.ToString("0.00", ci))
        //                )
        //            ),

        //            new XElement(cac + "AdditionalDocumentReference",
        //                new XElement(cbc + "ID", "ICV"),
        //                new XElement(cbc + "UUID", icvCounter.ToString())
        //            )
        //        );

        //        decimal totalNet = 0m;
        //        decimal totalTax = 0m;
        //        decimal totalDiscount = 0m;

        //        Dictionary<decimal, (decimal taxable, decimal tax)> taxGroups =
        //            new Dictionary<decimal, (decimal, decimal)>();

        //        int lineId = 1;

        //        foreach (var line in originalInvoiceLines)
        //        {
        //            decimal returnedQty = returnQuantities.ContainsKey(line.Pro_ID)
        //                ? returnQuantities[line.Pro_ID]
        //                : 0m;

        //            if (returnedQty <= 0)
        //                continue;

        //            if (returnedQty > line.Quantity)
        //                throw new Exception("❌ كمية المرتجع أكبر من المباعة");

        //            decimal lineNet = returnedQty * line.UnitPrice - line.DiscountAmount;
        //            decimal lineTax = Math.Round(lineNet * line.TaxRate / 100m, 2);

        //            totalNet += lineNet;
        //            totalTax += lineTax;
        //            totalDiscount += line.DiscountAmount;

        //            if (!taxGroups.ContainsKey(line.TaxRate))
        //                taxGroups[line.TaxRate] = (0, 0);

        //            taxGroups[line.TaxRate] = (
        //                taxGroups[line.TaxRate].taxable + lineNet,
        //                taxGroups[line.TaxRate].tax + lineTax
        //            );

        //            root.Add(
        //                new XElement(cac + "InvoiceLine",
        //                    new XElement(cbc + "ID", lineId++),
        //                    new XElement(cbc + "InvoicedQuantity",
        //                        new XAttribute("unitCode", "PCE"),
        //                        returnedQty.ToString("0.00", ci)
        //                    ),
        //                    new XElement(cbc + "LineExtensionAmount",
        //                        new XAttribute("currencyID", "JO"),
        //                        lineNet.ToString("0.00", ci)
        //                    ),
        //                    new XElement(cac + "TaxTotal",
        //                        new XElement(cbc + "TaxAmount",
        //                            new XAttribute("currencyID", "JO"),
        //                            lineTax.ToString("0.00", ci)
        //                        ),
        //                        new XElement(cac + "TaxSubtotal",
        //                            new XElement(cbc + "TaxableAmount",
        //                                new XAttribute("currencyID", "JO"),
        //                                lineNet.ToString("0.00", ci)
        //                            ),
        //                            new XElement(cbc + "TaxAmount",
        //                                new XAttribute("currencyID", "JO"),
        //                                lineTax.ToString("0.00", ci)
        //                            ),
        //                            new XElement(cac + "TaxCategory",
        //                                new XElement(cbc + "ID", "S"),
        //                                new XElement(cbc + "Percent",
        //                                    line.TaxRate.ToString("0.00", ci)),
        //                                new XElement(cac + "TaxScheme",
        //                                    new XElement(cbc + "ID", "VAT")
        //                                )
        //                            )
        //                        )
        //                    ),
        //                    new XElement(cac + "Item",
        //                        new XElement(cbc + "Name", line.Name)
        //                    ),
        //                    new XElement(cac + "Price",
        //                        new XElement(cbc + "PriceAmount",
        //                            new XAttribute("currencyID", "JO"),
        //                            line.UnitPrice.ToString("0.00", ci)
        //                        ),
        //                        new XElement(cbc + "BaseQuantity",
        //                            new XAttribute("unitCode", "C62"),
        //                            "1"
        //                        ),
        //                        new XElement(cac + "AllowanceCharge",
        //                            new XElement(cbc + "ChargeIndicator", "false"),
        //                            new XElement(cbc + "AllowanceChargeReason", "DISCOUNT"),
        //                            new XElement(cbc + "Amount",
        //                                new XAttribute("currencyID", "JO"),
        //                                line.DiscountAmount.ToString("0.00", ci)
        //                            )
        //                        )
        //                    )
        //                )
        //            );
        //        }

        //        // 🔹 TaxTotal
        //        XElement taxTotal = new XElement(cac + "TaxTotal",
        //            new XElement(cbc + "TaxAmount",
        //                new XAttribute("currencyID", "JO"),
        //                totalTax.ToString("0.00", ci)
        //            )
        //        );

        //        foreach (var g in taxGroups)
        //        {
        //            taxTotal.Add(
        //                new XElement(cac + "TaxSubtotal",
        //                    new XElement(cbc + "TaxableAmount",
        //                        new XAttribute("currencyID", "JO"),
        //                        g.Value.taxable.ToString("0.00", ci)
        //                    ),
        //                    new XElement(cbc + "TaxAmount",
        //                        new XAttribute("currencyID", "JO"),
        //                        g.Value.tax.ToString("0.00", ci)
        //                    ),
        //                    new XElement(cac + "TaxCategory",
        //                        new XElement(cbc + "ID", "S"),
        //                        new XElement(cbc + "Percent",
        //                            g.Key.ToString("0.00", ci)),
        //                        new XElement(cac + "TaxScheme",
        //                            new XElement(cbc + "ID", "VAT")
        //                        )
        //                    )
        //                )
        //            );
        //        }

        //        root.Add(taxTotal);

        //        // 🔹 Totals
        //        root.Add(
        //            new XElement(cac + "LegalMonetaryTotal",
        //                new XElement(cbc + "TaxExclusiveAmount",
        //                    new XAttribute("currencyID", "JO"),
        //                    totalNet.ToString("0.00", ci)
        //                ),
        //                new XElement(cbc + "TaxInclusiveAmount",
        //                    new XAttribute("currencyID", "JO"),
        //                    (totalNet + totalTax).ToString("0.00", ci)
        //                ),
        //                new XElement(cbc + "AllowanceTotalAmount",
        //                    new XAttribute("currencyID", "JO"),
        //                    totalDiscount.ToString("0.00", ci)
        //                ),
        //                new XElement(cbc + "PayableAmount",
        //                    new XAttribute("currencyID", "JO"),
        //                    (totalNet + totalTax).ToString("0.00", ci)
        //                )
        //            )
        //        );

        //        return new XDocument(new XDeclaration("1.0", "UTF-8", "yes"), root);
        //    }



        private static string GetTaxCategoryCode(decimal taxRate)
        {
            return "S"; // الأردن يستخدم S فقط
        }







        //=========================================================================================
        private static decimal DetermineTaxRate(decimal calculatedRate, string isTax)
        {
            calculatedRate = Math.Round(calculatedRate, 2);

            if (calculatedRate == 16.00m || calculatedRate == 4.00m || calculatedRate == 0.00m)
                return calculatedRate;

            if (!string.IsNullOrEmpty(isTax))
            {
                isTax = isTax.ToUpper();
                if (isTax.Contains("16") || isTax.Contains("S") || isTax.Contains("STANDARD"))
                    return 16.00m;
                if (isTax.Contains("4") || isTax.Contains("Z") || isTax.Contains("REDUCED"))
                    return 4.00m;
                if (isTax.Contains("0") || isTax.Contains("O") || isTax.Contains("ZERO") || isTax.Contains("EXEMPT"))
                    return 0.00m;
            }

            return calculatedRate;
        }

    }

}

   




   
 

  
       





        //        public static async Task<string> PostTaxInvocieAsyncReturnNew(string invoiceReference,
        //      DateTime invoiceDate,
        //      string uuid,
        //      string supplierName,
        //      string supplierTaxNumber,
        //      string streetName,
        //      string cityName,
        //      string countrySubentity,
        //      string postalCode,
        //      string buyerName,
        //      string buyerTaxNumber,
        //      string paymentMeansCode,
        //      string incomeSource,
        //      int invoiceId,

            //      List<InvoiceLine> items,

            //      decimal totalDiscount = 0, string OrginalUUID = "", decimal OrginalTotalAmount = 0, string OrginalInvoiceReference = ""
            //      )
            //        {

            //            database db = new database();
            //            XNamespace cbc = "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2";
            //            XNamespace cac = "urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2";
            //            XNamespace ext = "urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2";
            //            XNamespace inv = "urn:oasis:names:specification:ubl:schema:xsd:Invoice-2"; // Invoice namespace
            //                                                                                       // تأكيد أن كل Item فيه القيم المحسوبة
            //            foreach (var it in items)
            //            {
            //                if (it.TotalBeforeTax == 0 && it.Quantity > 0)
            //                {
            //                    var gross = Math.Round(it.UnitPrice * it.Quantity, 3);
            //                    var disc = Math.Round(it.DiscountAmount, 3);
            //                    if (disc > gross) disc = gross;
            //                    it.TotalBeforeTax = Math.Round(gross - disc, 3);
            //                }

            //                if (it.TaxAmount == 0)
            //                {
            //                    it.TaxAmount = Math.Round(it.TotalBeforeTax * it.TaxRate, 3);
            //                }

            //                if (it.TotalWithTax == 0)
            //                {
            //                    it.TotalWithTax = it.TotalBeforeTax + it.TaxAmount;
            //                }

            //                if (it.PriceWithTax == 0 && it.Quantity > 0)
            //                {
            //                    it.PriceWithTax = Math.Round(it.TotalWithTax / it.Quantity, 5);
            //                }
            //            }

            //            decimal totalExclusive = items.Sum(i => i.TotalBeforeTax);
            //            decimal totalTax = items.Sum(i => i.TaxAmount);
            //            decimal totalInclusive = totalExclusive + totalTax;
            //            decimal totalDiscountAmount = items.Sum(i => i.DiscountAmount);

            //            DataTable headerData = db.readData($"SELECT * FROM Sales WHERE Order_ID = {invoiceId}", "");
            //            if (headerData.Rows.Count == 0) throw new Exception("⚠️ الفاتورة غير موجودة.");

            //            DataRow header = headerData.Rows[0];

            //            int customerId = Convert.ToInt32(header["Cust_ID"]);
            //            // جلب بيانات المشتري
            //            DataTable customerData = db.readData($"SELECT Kol_Name, buyertaxNumber FROM Kolhom WHERE Kol_ID = {customerId}", "");

            //            string OrginalOrderID = headerData.Rows[0]["OrginalOrderID"].ToString();

            //            string TaxCategory = "S";

            //            if (paymentMeansCode == "20")
            //                TaxCategory = "O";





            //            List<XElement> taxSubtotalElements = new List<XElement>();

            //            // نجمع حسب نسبة الضريبة
            //            var groups = items.GroupBy(i => i.TaxRate);

            //            foreach (var g in groups)
            //            {
            //                decimal rate = g.Key; // 0, 0.16, 0.04 ...
            //                decimal taxable = g.Sum(i => i.TotalBeforeTax);
            //                decimal tax = g.Sum(i => i.TaxAmount);

            //                string taxCategory = rate == 0 ? "O" : "S";

            //                XElement subtotal = new XElement(cac + "TaxSubtotal",
            //                    new XElement(cbc + "TaxableAmount",
            //                        new XAttribute("currencyID", "JO"),
            //                        taxable.ToString("0.000", CultureInfo.InvariantCulture)
            //                    ),
            //                    new XElement(cbc + "TaxAmount",
            //                        new XAttribute("currencyID", "JO"),
            //                        tax.ToString("0.000", CultureInfo.InvariantCulture)
            //                    ),
            //                    new XElement(cac + "TaxCategory",
            //                        new XElement(cbc + "ID",
            //                            new XAttribute("schemeID", "UN/ECE 5305"),
            //                            new XAttribute("schemeAgencyID", "6"),
            //                            taxCategory
            //                        ),
            //                        new XElement(cbc + "Percent", (rate * 100m).ToString("0.00", CultureInfo.InvariantCulture)),
            //                        new XElement(cac + "TaxScheme",
            //                            new XElement(cbc + "ID", "VAT")
            //                        )
            //                    )
            //                );

            //                taxSubtotalElements.Add(subtotal);
            //            }




            //            XElement E_taxTotal = new XElement(cac + "TaxTotal",
            //    new XElement(cbc + "TaxAmount", new XAttribute("currencyID", "JO"), Math.Round(totalTax, 5)),
            //    taxSubtotalElements
            //);





            //            XDocument xmlDocument = new XDocument(
            //                new XDeclaration("1.0", "UTF-8", null), // XML declaration
            //                new XElement(inv + "Invoice",
            //                    new XAttribute(XNamespace.Xmlns + "cbc", cbc.NamespaceName),
            //                    new XAttribute(XNamespace.Xmlns + "cac", cac.NamespaceName),
            //                    new XAttribute(XNamespace.Xmlns + "ext", ext.NamespaceName),
            //                    new XElement(cbc + "ProfileID", "reporting:1.0"), // Invoice ID


            //                    // Root-level elements in accordance with UBL 2.1
            //                    new XElement(cbc + "ID", header["InvoiceReference"].ToString()), // Invoice ID
            //                    new XElement(cbc + "UUID", uuid), // Invoice UUID
            //                    new XElement(cbc + "IssueDate", invoiceDate.Date.ToString("yyyy-MM-dd")), // Issue date
            //                    new XElement(cbc + "InvoiceTypeCode", new XAttribute("name", "012"), "381"), // Invoice type
            //                                                                                                 //new XElement(cbc + "Note", ""), // Notes
            //                    new XElement(cbc + "DocumentCurrencyCode", "JOD"), // Document currency code
            //                    new XElement(cbc + "TaxCurrencyCode", "JOD"), // Tax currency code
            //                                                                  //new XElement(cac + "BillingReference",
            //                                                                  //    new XElement(cac + "InvoiceDocumentReference",
            //                                                                  //                new XElement(cbc + "ID", header["InvoiceReference"].ToString()),
            //                                                                  //                new XElement(cbc + "UUID", uuid),
            //                                                                  //                new XElement(cbc + "DocumentDescription", "0.000")

            //                  new XElement(cac + "BillingReference",
            //                        new XElement(cac + "InvoiceDocumentReference",
            //                         new XElement(cbc + "ID", OrginalInvoiceReference), // {4}
            //                         new XElement(cbc + "UUID", OrginalUUID), // {5}
            //                         new XElement(cbc + "DocumentDescription", Math.Round(OrginalTotalAmount, 5)) // {6}


            //                        )
            //                    ),



            //                    new XElement(cac + "AdditionalDocumentReference",
            //                        new XElement(cbc + "ID", "ICV"),
            //                        new XElement(cbc + "UUID", invoiceReference)
            //                    ),



            //                    // Accounting Supplier Party (Seller)
            //                    new XElement(cac + "AccountingSupplierParty",
            //                        new XElement(cac + "Party",
            //                            new XElement(cac + "PostalAddress",
            //                                new XElement(cac + "Country",
            //                                    new XElement(cbc + "IdentificationCode", "JO") // Country code
            //                                )
            //                            ),
            //                            new XElement(cac + "PartyTaxScheme",
            //                                new XElement(cbc + "CompanyID", "1160788"), // Supplier ID
            //                                new XElement(cac + "TaxScheme",
            //                                    new XElement(cbc + "ID", "VAT") // Tax type
            //                                )
            //                            ),
            //                            new XElement(cac + "PartyLegalEntity",
            //                               new XElement(cbc + "RegistrationName", "مؤسسة يزن للتجهيزات العلمية") // Supplier name
            //                            )
            //                        )
            //                    ),

            //                    // Accounting Customer Party (Buyer)
            //                    new XElement(cac + "AccountingCustomerParty",
            //                        new XElement(cac + "Party",
            //                            new XElement(cac + "PartyIdentification",
            //                                new XElement(cbc + "ID", new XAttribute("schemeID", "TN"), "0000000") // Customer ID
            //                            ),
            //                            new XElement(cac + "PostalAddress",
            //                                new XElement(cbc + "PostalZone", "13713"),
            //                                new XElement(cbc + "CountrySubentityCode", "JO-AM"),
            //                                new XElement(cac + "Country",
            //                                    new XElement(cbc + "IdentificationCode", "JO") // Country code
            //                                )
            //                            ),
            //                            new XElement(cac + "PartyTaxScheme",
            //                                new XElement(cbc + "CompanyID", "1"), // Customer ID
            //                                new XElement(cac + "TaxScheme",
            //                                    new XElement(cbc + "ID", "VAT") // Tax type
            //                                )
            //                            ),
            //                            new XElement(cac + "PartyLegalEntity",
            //                                new XElement(cbc + "RegistrationName", customerData.Rows[0]["Kol_Name"].ToString()) // Customer name
            //                            )
            //                        ),
            //                        new XElement(cac + "AccountingContact",
            //                            new XElement(cbc + "Telephone", "") // Customer telephone
            //                        )
            //                    ),

            //                    // Seller Supplier Party (Additional Supplier info)
            //                    new XElement(cac + "SellerSupplierParty",
            //                        new XElement(cac + "Party",
            //                            new XElement(cac + "PartyIdentification",
            //                                new XElement(cbc + "ID", "275570") // Seller ID
            //                            )
            //                        )
            //                    ),

            //                    new XElement(cac + "PaymentMeans",
            //    new XElement(cbc + "PaymentMeansCode",
            //        new XAttribute("listID", "UN/ECE 4461"), "10"
            //    ),
            //    new XElement(cbc + "InstructionNote", "عدم مطابقة")
            //),



            //                    // Allowance or Charge (e.g., Discount)
            //                    new XElement(cac + "AllowanceCharge",
            //                        new XElement(cbc + "ChargeIndicator", "false"), // False for discount
            //                        new XElement(cbc + "AllowanceChargeReason", "discount"), // Reason for allowance
            //                        new XElement(cbc + "Amount", new XAttribute("currencyID", "JO"), totalDiscountAmount) // Discount amount
            //                    ),



            //                   new XElement(cac + "TaxTotal",
            //    new XElement(cbc + "TaxAmount",
            //        new XAttribute("currencyID", "JO"),
            //        Math.Round(totalTax, 5)
            //    ),
            //    taxSubtotalElements
            //),


            //            // Legal Monetary Total (Gross total)
            //                 new XElement(cac + "LegalMonetaryTotal",
            //    new XElement(cbc + "TaxExclusiveAmount", new XAttribute("currencyID", "JO"), Math.Round(totalExclusive, 5)),
            //    new XElement(cbc + "TaxInclusiveAmount", new XAttribute("currencyID", "JO"), Math.Round(totalInclusive, 5)),
            //    new XElement(cbc + "AllowanceTotalAmount", new XAttribute("currencyID", "JO"), Math.Round(totalDiscountAmount, 5)),
            //    new XElement(cbc + "PayableAmount", new XAttribute("currencyID", "JO"), Math.Round(totalInclusive - totalDiscountAmount, 5))


            //                        )
            //                )
            //            );

            //            if (paymentMeansCode == "20")
            //            {

            //                // Add multiple InvoiceLine elements using a for loop
            //                for (int i = 0; i < items.Count; i++) // Adjust the number of lines as needed
            //                {

            //                    XElement invoiceLine = new XElement(cac + "InvoiceLine",
            //                        new XElement(cbc + "ID", (i + 1).ToString()), // Line ID
            //                        new XElement(cbc + "InvoicedQuantity", new XAttribute("unitCode", "PCE"), Math.Round(items[i].Quantity, 5)), // Quantity
            //                        new XElement(cbc + "LineExtensionAmount", new XAttribute("currencyID", "JO"), Math.Round(items[i].TotalBeforeTax, 5)), // Line total


            //                        // Tax information for the line
            //                        new XElement(cac + "TaxTotal",
            //                            new XElement(cbc + "TaxAmount", new XAttribute("currencyID", "JO"), Math.Round(items[i].TaxAmount, 5)), // Tax per line
            //                            new XElement(cbc + "RoundingAmount", new XAttribute("currencyID", "JO"), Math.Round(items[i].PriceWithTax, 5) * items[i].Quantity), // Rounded tax amount
            //                            new XElement(cac + "TaxSubtotal",
            //                            new XElement(cbc + "TaxAmount", new XAttribute("currencyID", "JO"), Math.Round(items[i].TaxAmount, 5)), // Tax per line
            //                                new XElement(cac + "TaxCategory",
            //                                    new XElement(cbc + "ID", new XAttribute("schemeAgencyID", "6"), new XAttribute("schemeID", "UN/ECE 5305"), "O"),
            //                                    new XElement(cbc + "Percent", items[i].TaxRate * 100),
            //                                    new XElement(cac + "TaxScheme",
            //                                        new XElement(cbc + "ID", new XAttribute("schemeAgencyID", "6"), new XAttribute("schemeID", "UN/ECE 5153"), "VAT")
            //                                    )
            //                                )
            //                            )
            //                        ),
            //                        new XElement(cac + "Item",
            //                            new XElement(cbc + "Name", items[i].Name) // Item name
            //                        ),
            //                        new XElement(cac + "Price",
            //                            new XElement(cbc + "PriceAmount", new XAttribute("currencyID", "JO"), items[i].UnitPrice), // Price
            //                            new XElement(cac + "AllowanceCharge",
            //                                new XElement(cbc + "ChargeIndicator", "false"), // No charge
            //                                new XElement(cbc + "AllowanceChargeReason", "DISCOUNT"), // Discount reason
            //                                new XElement(cbc + "Amount", new XAttribute("currencyID", "JO"), "0.00") // No charge amount
            //                            )
            //                        )
            //                    );

            //                    xmlDocument.Root.Add(invoiceLine); // Add line to root element
            //                }
            //            }
            //            else
            //            {

            //                // Add multiple InvoiceLine elements using a for loop
            //                for (int i = 0; i < items.Count; i++) // Adjust the number of lines as needed
            //                {
            //                    if (items[i].TaxRate == 0)
            //                    {
            //                        XElement invoiceLine = new XElement(cac + "InvoiceLine",
            //                       new XElement(cbc + "ID", (i + 1).ToString()), // Line ID
            //                       new XElement(cbc + "InvoicedQuantity", new XAttribute("unitCode", "PCE"), Math.Round(items[i].Quantity, 5)), // Quantity
            //                       new XElement(cbc + "LineExtensionAmount", new XAttribute("currencyID", "JO"), Math.Round(items[i].TotalBeforeTax, 5)), // Line total


            //                       // Tax information for the line
            //                       new XElement(cac + "TaxTotal",
            //                           new XElement(cbc + "TaxAmount", new XAttribute("currencyID", "JO"), Math.Round(items[i].TaxAmount, 5)), // Tax per line
            //                           new XElement(cbc + "RoundingAmount", new XAttribute("currencyID", "JO"), Math.Round(items[i].PriceWithTax, 5) * items[i].Quantity), // Rounded tax amount
            //                           new XElement(cac + "TaxSubtotal",
            //                           new XElement(cbc + "TaxAmount", new XAttribute("currencyID", "JO"), Math.Round(items[i].TaxAmount, 5)), // Tax per line
            //                               new XElement(cac + "TaxCategory",
            //                                   new XElement(cbc + "ID", new XAttribute("schemeAgencyID", "6"), new XAttribute("schemeID", "UN/ECE 5305"), "O"),
            //                                   new XElement(cbc + "Percent", items[i].TaxRate * 100),
            //                                   new XElement(cac + "TaxScheme",
            //                                       new XElement(cbc + "ID", new XAttribute("schemeAgencyID", "6"), new XAttribute("schemeID", "UN/ECE 5153"), "VAT")
            //                                   )
            //                               )
            //                           )
            //                       ),

            //                       new XElement(cac + "Item",
            //                           new XElement(cbc + "Name", items[i].Name) // Item name
            //                       ),
            //                       new XElement(cac + "Price",
            //                           new XElement(cbc + "PriceAmount", new XAttribute("currencyID", "JO"), items[i].UnitPrice), // Price
            //                           new XElement(cac + "AllowanceCharge",
            //                               new XElement(cbc + "ChargeIndicator", "false"), // No charge
            //                               new XElement(cbc + "AllowanceChargeReason", "DISCOUNT"), // Discount reason
            //                               new XElement(cbc + "Amount", new XAttribute("currencyID", "JO"), "0.00") // No charge amount
            //                           )
            //                       )
            //                   );

            //                        xmlDocument.Root.Add(invoiceLine); // Add line to root element
            //                    }
            //                    else
            //                    {
            //                        XElement invoiceLine = new XElement(cac + "InvoiceLine",
            //                       new XElement(cbc + "ID", (i + 1).ToString()), // Line ID
            //                       new XElement(cbc + "InvoicedQuantity", new XAttribute("unitCode", "PCE"), Math.Round(items[i].Quantity, 5)), // Quantity
            //                       new XElement(cbc + "LineExtensionAmount", new XAttribute("currencyID", "JO"), Math.Round(items[i].TotalBeforeTax, 5)), // Line total


            //                       // Tax information for the line
            //                       new XElement(cac + "TaxTotal",
            //                           new XElement(cbc + "TaxAmount", new XAttribute("currencyID", "JO"), Math.Round(items[i].TaxAmount, 5)), // Tax per line
            //                           new XElement(cbc + "RoundingAmount", new XAttribute("currencyID", "JO"), Math.Round(items[i].PriceWithTax, 5) * items[i].Quantity), // Rounded tax amount
            //                           new XElement(cac + "TaxSubtotal",
            //                           new XElement(cbc + "TaxAmount", new XAttribute("currencyID", "JO"), Math.Round(items[i].TaxAmount, 5)), // Tax per line
            //                               new XElement(cac + "TaxCategory",
            //                                   new XElement(cbc + "ID", new XAttribute("schemeAgencyID", "6"), new XAttribute("schemeID", "UN/ECE 5305"), "S"),
            //                                   new XElement(cbc + "Percent", items[i].TaxRate * 100),
            //                                   new XElement(cac + "TaxScheme",
            //                                       new XElement(cbc + "ID", new XAttribute("schemeAgencyID", "6"), new XAttribute("schemeID", "UN/ECE 5153"), "VAT")
            //                                   )
            //                               )
            //                           )
            //                       ),
            //                       new XElement(cac + "Item",
            //                           new XElement(cbc + "Name", items[i].Name) // Item name
            //                       ),
            //                       new XElement(cac + "Price",
            //                           new XElement(cbc + "PriceAmount", new XAttribute("currencyID", "JO"), items[i].UnitPrice), // Price
            //                           new XElement(cac + "AllowanceCharge",
            //                               new XElement(cbc + "ChargeIndicator", "false"), // No charge
            //                               new XElement(cbc + "AllowanceChargeReason", "DISCOUNT"), // Discount reason
            //                               new XElement(cbc + "Amount", new XAttribute("currencyID", "JO"), "0.00") // No charge amount
            //                           )
            //                       )
            //                   );

            //                        xmlDocument.Root.Add(invoiceLine); // Add line to root element
            //                    }

            //                }

            //            }



            //            // Save the XML to a file
            //            xmlDocument.Save("output_with_invoice_lines.xml");

            //            // Print the XML to the console
            //            Console.WriteLine(xmlDocument);


            //            //await ERTApiClient.SendXmlToERTAsync(xmlDocument.ToString());
            //            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11;
            //            var client = new RestClient("https://backend.jofotara.gov.jo/core/invoices/");
            //            client.Timeout = -1;


            //            var request = new RestRequest(Method.POST);
            //            request.AddHeader("Client-Id", "9313875e-59ca-446b-9dad-fb84db6a9d03");
            //            request.AddHeader("Secret-Key", "Gj5nS9wyYHRadaVffz5VKB4v4wlVWyPhcJvrTD4NHtNC6UPzvQct7ipnaMX1vztop+sXgaqfI+uKPyP5dJo2V8bjOTF+9ckviSzmAAyX0G7Pw6l11mn+ar8c/NTXRk5tBNgA0XPlsDFmaLS1IHgRyOP4T605hi+vFULXpW6ErwhYN70FbnxiKlvmhGN0iDZZdnS7e4MV4xEN3Z+ZWIwOsZ8gVKOQomYA2ZgYThZXWZwgb+Ag9dztrMcXYfsHbZZm2tBfMbRxTdO7M/s5Vq3S9w==");
            //            request.AddHeader("Content-Type", "application/json");
            //            request.AddHeader("Cookie", "stickounet=4fdb7136e666916d0e373058e9e5c44e|7480c8b04ec7933ee164081a504881f");

            //            string base64EncodedXml = System.Convert.ToBase64String(Encoding.UTF8.GetBytes(xmlDocument.ToString()));

            //            // 🔹 إنشاء JSON مع XML المشفر
            //            var requestData = new
            //            {
            //                invoice = base64EncodedXml  // XML مشفر بـ Base64
            //            };

            //            // 🔹 تحويل الكائن إلى JSON باستخدام Newtonsoft.Json
            //            string jsonBody = JsonConvert.SerializeObject(requestData);



            //            request.AddParameter("application/json", jsonBody, RestSharp.ParameterType.RequestBody);
            //            IRestResponse response = client.Execute(request);
            //            Console.WriteLine(response.Content);
            //            JObject parsedJson = JObject.Parse(response.Content);
            //            if (parsedJson["EINV_RESULTS"]?["status"]?.ToString() == "PASS")
            //            {
            //                MessageBox.Show("تم ترحيل الفاتورة");

            //                string QrCode = parsedJson["EINV_RESULTS"]?["EINV_QR"]?.ToString();

            //                db.excutData("Update Sales set QrCode='" + QrCode + "' where Order_ID =" + invoiceId, "");

            //            }
            //            else
            //            {
            //                MessageBox.Show(parsedJson["EINV_RESULTS"].ToString());
            //            }

            //            return "";
            //        }



        //public static class UBLInvoiceGenerator
        //{
//            public class InvoiceLine
//            {
//                public string Id { get; set; }
//                public string Description { get; set; }
//                public string Name { get; set; }
//                public decimal Quantity { get; set; }
//                public decimal PriceWithTax { get; set; }
//                public decimal TaxRate { get; set; }
//                public decimal DiscountAmount { get; set; }
//                public string TaxCategory { get; set; } // "S" or "Z"

//                public decimal TotalBeforeTax => Math.Round(PriceWithTax * Quantity / (1 + TaxRate), 3);
//                public decimal TaxAmount => Math.Round(TotalBeforeTax * TaxRate, 3);
//                public decimal TotalWithTax => TotalBeforeTax + TaxAmount;
//                public decimal LineExtensionAmount => Math.Round(TotalBeforeTax - DiscountAmount, 3);
//                public decimal UnitPrice => Quantity != 0 ? Math.Round(TotalBeforeTax / Quantity, 3) : 0;
//            }

//            public static string GenerateValidUBLInvoice(int invoiceId, string paymentMethod = "10")
//            {
//                // 1. جلب البيانات من قاعدة البيانات
//                database db = new database();

//                // بيانات رأس الفاتورة
//                DataTable headerData = db.readData($"SELECT * FROM Sales WHERE Order_ID = {invoiceId}", "");
//                if (headerData.Rows.Count == 0) throw new Exception("الفاتورة غير موجودة");

//                DataRow header = headerData.Rows[0];
//                string invoiceNumber = header["InvoiceReference"].ToString();
//                DateTime invoiceDate = Convert.ToDateTime(header["Date"]);
//                int customerId = Convert.ToInt32(header["Cust_ID"]);

//                // جلب بيانات العميل
//                DataTable customerData = db.readData($"SELECT Kol_Name, buyertaxNumber, IDType FROM Kolhom WHERE Kol_ID = {customerId}", "");
//                string buyerName = customerData.Rows[0]["Kol_Name"].ToString();
//                string buyerTaxNumber = customerData.Rows[0]["buyertaxNumber"]?.ToString() ?? "000000000";

//                // 🟨 إدراج نوع الهوية مع معالجة القيمة الافتراضية
//                string buyerIdType;
//                if (customerData.Columns.Contains("IDType") && !string.IsNullOrWhiteSpace(customerData.Rows[0]["IDType"]?.ToString()))
//                {
//                    buyerIdType = customerData.Rows[0]["IDType"].ToString();
//                }
//                else
//                {
//                    // إذا لم يوجد الحقل أو لا توجد قيمة، نضع TN افتراضياً
//                    buyerIdType = "TN";
//                }
//                // بيانات البائع من الإعدادات
//                string sellerName = Properties.Settings.Default.SellerName;
//                string sellerTaxNumber = Properties.Settings.Default.SellerTaxNumber;
//                string incomeSourceId = Properties.Settings.Default.incomeSource;
//                string provinceCode = Properties.Settings.Default.ProvinceCode; // مثل "JO-AM"

//                // 2. معالجة تفاصيل الفاتورة
//                DataTable details = db.readData($"SELECT * FROM Sales_Detalies WHERE Order_ID = {invoiceId}", "");

//                var invoiceLines = details.AsEnumerable().Select(row =>
//                {
//                    int proId = Convert.ToInt32(row["Pro_ID"]);

//                    // جلب اسم الصنف من جدول المنتجات
//                    string productName = "صنف غير معروف";
//                    DataTable prod = db.readData($"SELECT Pro_Name FROM Products WHERE Pro_ID = {proId}", "");
//                    if (prod.Rows.Count > 0)
//                        productName = prod.Rows[0]["Pro_Name"].ToString();

//                    decimal taxRate = Convert.ToDecimal(row["TaxNo"]) / 100m;

//                    return new InvoiceLine
//                    {
//                        Id = proId.ToString(),                                // رقم الصنف
//                        Description = productName,                            // وصف الصنف (من جدول المنتجات)
//                        Name = productName,                                   // الاسم أيضًا من جدول المنتجات
//                        Quantity = Convert.ToDecimal(row["Qty"]),
//                        PriceWithTax = Convert.ToDecimal(row["Price_Tax"]),
//                        TaxRate = taxRate,
//                        DiscountAmount = row["Discount"] != DBNull.Value ? Convert.ToDecimal(row["Discount"]) : 0m,
//                        TaxCategory = taxRate > 0 ? "S" : "Z"
//                    };
//                }).ToList();


//                // 3. إنشاء مستند XML متوافق مع الدليل الأردني
//                XNamespace cac = "urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2";
//                XNamespace cbc = "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2";
//                XNamespace ns = "urn:oasis:names:specification:ubl:schema:xsd:Invoice-2";

//                // الحسابات الإجمالية
//                decimal totalTax = invoiceLines.Sum(x => x.TaxAmount);
//                decimal totalBeforeTax = invoiceLines.Sum(x => x.TotalBeforeTax);
//                decimal totalWithTax = invoiceLines.Sum(x => x.TotalWithTax);
//                decimal totalDiscount = invoiceLines.Sum(x => x.DiscountAmount);

//                var invoice = new XElement(ns + "Invoice",
//                    new XAttribute(XNamespace.Xmlns + "cac", cac),
//                    new XAttribute(XNamespace.Xmlns + "cbc", cbc),

//                    // المعلومات الأساسية (القسم A - ص 11)
//                    new XElement(cbc + "UBLVersionID", "2.1"),
//                    new XElement(cbc + "CustomizationID", "urn:jordan:invoice"),
//                    new XElement(cbc + "ProfileID", "reporting"),
//                    new XElement(cbc + "ID", invoiceNumber),
//                    new XElement(cbc + "UUID", Guid.NewGuid().ToString()),
//                    new XElement(cbc + "IssueDate", invoiceDate.ToString("yyyy-MM-dd")),
//                    new XElement(cbc + "IssueTime", invoiceDate.ToString("HH:mm:ss")),
//                    new XElement(cbc + "InvoiceTypeCode",
//                        new XAttribute("name", paymentMethod == "10" ? "نقدي" : "ذمم"),
//                        "388"),
//                    new XElement(cbc + "Note", "فاتورة ضريبية"),
//                    new XElement(cbc + "DocumentCurrencyCode", "JOD"),
//                    new XElement(cbc + "TaxCurrencyCode", "JOD"),

//                    // العداد التسلسلي (ICV) (ص 11)
//                    new XElement(cac + "AdditionalDocumentReference",
//                        new XElement(cbc + "ID", "ICV"),
//                        new XElement(cbc + "UUID", db.GetNextInvoiceSequence()) // يجب تنفيذ هذه الوظيفة
//                    ),

//                    // بيانات البائع (القسم B - ص 13)
//                    new XElement(cac + "AccountingSupplierParty",
//                        new XElement(cac + "Party",
//                            new XElement(cac + "PostalAddress",
//                                new XElement(cbc + "StreetName", Properties.Settings.Default.StreetName),
//                                new XElement(cbc + "CityName", Properties.Settings.Default.CityName),
//                                new XElement(cbc + "PostalZone", Properties.Settings.Default.postalCode),
//                                new XElement(cbc + "CountrySubentityCode", provinceCode),
//                                new XElement(cac + "Country",
//                                    new XElement(cbc + "IdentificationCode", "JO")
//                                )
//                            ),
//                            new XElement(cac + "PartyTaxScheme",
//                                new XElement(cbc + "CompanyID", sellerTaxNumber),
//                                new XElement(cac + "TaxScheme",
//                                    new XElement(cbc + "ID", "VAT")
//                                )
//                            ),
//                            new XElement(cac + "PartyLegalEntity",
//                                new XElement(cbc + "RegistrationName", sellerName)
//                            )
//                        )
//                    ),

//                    // تسلسل مصدر الدخل (ص 16)
//                    new XElement(cac + "SellerSupplierParty",
//                        new XElement(cac + "Party",
//                            new XElement(cac + "PartyIdentification",
//                                new XElement(cbc + "ID", incomeSourceId)
//                            )
//                        )
//                    ),

//                    // بيانات المشتري (القسم C - ص 14-15)
//                    new XElement(cac + "AccountingCustomerParty",
//                        new XElement(cac + "Party",
//                            new XElement(cac + "PartyIdentification",
//                                new XElement(cbc + "ID",
//                                    new XAttribute("schemeID", buyerIdType),
//                                      //buyerTaxNumber)
//                                      string.IsNullOrWhiteSpace(buyerTaxNumber) ? "000000000" : buyerTaxNumber)
//                            ),
//                            new XElement(cac + "PostalAddress",
//                                new XElement(cbc + "PostalZone", Properties.Settings.Default.postalCode),
//                                new XElement(cbc + "CountrySubentityCode", provinceCode),
//                                new XElement(cac + "Country",
//                                    new XElement(cbc + "IdentificationCode", "JO")
//                                )
//                            ),
//                            new XElement(cac + "PartyTaxScheme",
//                                new XElement(cbc + "CompanyID", buyerTaxNumber),
//                                new XElement(cac + "TaxScheme",
//                                    new XElement(cbc + "ID", "VAT")
//                                )
//                            ),
//                            new XElement(cac + "PartyLegalEntity",
//                                new XElement(cbc + "RegistrationName", buyerName)
//                            )
//                        )
//                    ),

//                    // طريقة الدفع (ص 26)
//                    new XElement(cac + "PaymentMeans",
//                        new XElement(cbc + "PaymentMeansCode", paymentMethod),
//                        new XElement(cbc + "InstructionNote", paymentMethod == "10" ? "دفع نقدي" : "دفع آجل")
//                    ),

//                    // الخصومات (إن وجدت) (ص 17)
//                    totalDiscount > 0 ?
//                    new XElement(cac + "AllowanceCharge",
//                        new XElement(cbc + "ChargeIndicator", "false"),
//                        new XElement(cbc + "AllowanceChargeReason", "خصم"),
//                        new XElement(cbc + "Amount",
//                            new XAttribute("currencyID", "JOD"),
//                            Math.Round(totalDiscount, 3))
//                    ) : null,

//                    // الضرائب الإجمالية (ص 38)
//                    new XElement(cac + "TaxTotal",
//                        new XElement(cbc + "TaxAmount",
//                            new XAttribute("currencyID", "JOD"),
//                            Math.Round(totalTax, 3)),
//                        new XElement(cbc + "RoundingAmount",
//                            new XAttribute("currencyID", "JOD"),
//                            Math.Round(totalWithTax, 3)),
//                        invoiceLines.GroupBy(x => x.TaxRate).Select(g =>
//                            new XElement(cac + "TaxSubtotal",
//                                new XElement(cbc + "TaxableAmount",
//                                    new XAttribute("currencyID", "JOD"),
//                                    Math.Round(g.Sum(x => x.TotalBeforeTax), 3)),
//                                new XElement(cbc + "TaxAmount",
//                                    new XAttribute("currencyID", "JOD"),
//                                    Math.Round(g.Sum(x => x.TaxAmount), 3)),
//                                new XElement(cac + "TaxCategory",
//                                    new XElement(cbc + "ID", g.First().TaxCategory),
//                                    new XElement(cbc + "Percent",
//                                        Math.Round(g.Key * 100, 3)),
//                                    new XElement(cac + "TaxScheme",
//                                        new XElement(cbc + "ID", "VAT")
//                                    )
//                                )
//                            )
//                        )
//                    ),

//                    // الإجماليات النهائية (ص 38)
//                    new XElement(cac + "LegalMonetaryTotal",
//                        new XElement(cbc + "TaxExclusiveAmount",
//                            new XAttribute("currencyID", "JOD"),
//                            Math.Round(totalBeforeTax, 3)),
//                        new XElement(cbc + "TaxInclusiveAmount",
//                            new XAttribute("currencyID", "JOD"),
//                            Math.Round(totalWithTax, 3)),
//                        new XElement(cbc + "AllowanceTotalAmount",
//                            new XAttribute("currencyID", "JOD"),
//                            Math.Round(totalDiscount, 3)),
//                        new XElement(cbc + "PayableAmount",
//                            new XAttribute("currencyID", "JOD"),
//                            Math.Round(totalWithTax, 3))
//                    ),

//                    // تفاصيل الأصناف (ص 40)
//                    invoiceLines.Select(line =>
//                        new XElement(cac + "InvoiceLine",
//                            new XElement(cbc + "ID", line.Id),
//                            new XElement(cbc + "InvoicedQuantity",
//                                new XAttribute("unitCode", "PCE"),
//                                line.Quantity.ToString("F2", CultureInfo.InvariantCulture)),
//                            new XElement(cbc + "LineExtensionAmount",
//                                new XAttribute("currencyID", "JOD"),
//                                Math.Round(line.LineExtensionAmount, 3)),
//                            new XElement(cac + "Item",
//                                new XElement(cbc + "Description", line.Description),
//                                new XElement(cbc + "Name", line.Name)
//                            ),
//                            new XElement(cac + "Price",
//                                new XElement(cbc + "PriceAmount",
//                                    new XAttribute("currencyID", "JOD"),
//                                    Math.Round(line.UnitPrice, 3)),
//                                new XElement(cbc + "BaseQuantity",
//                                    new XAttribute("unitCode", "PCE"), "1"),
//                                line.DiscountAmount > 0 ?
//                                new XElement(cac + "AllowanceCharge",
//                                    new XElement(cbc + "ChargeIndicator", "false"),
//                                    new XElement(cbc + "AllowanceChargeReason", "DISCOUNT"),
//                                    new XElement(cbc + "Amount",
//                                        new XAttribute("currencyID", "JOD"),
//                                        Math.Round(line.DiscountAmount, 3))
//                                ) : null
//                            ),
//                            new XElement(cac + "TaxTotal",
//                                new XElement(cbc + "TaxAmount",
//                                    new XAttribute("currencyID", "JOD"),
//                                    Math.Round(line.TaxAmount, 3)),
//                                new XElement(cbc + "RoundingAmount",
//                                    new XAttribute("currencyID", "JOD"),
//                                    Math.Round(line.TotalWithTax, 3)),
//                                new XElement(cac + "TaxSubtotal",
//                                    new XElement(cbc + "TaxableAmount",
//                                        new XAttribute("currencyID", "JOD"),
//                                        Math.Round(line.TotalBeforeTax, 3)),
//                                    new XElement(cbc + "TaxAmount",
//                                        new XAttribute("currencyID", "JOD"),
//                                        Math.Round(line.TaxAmount, 3)),
//                                    new XElement(cac + "TaxCategory",
//                                        new XElement(cbc + "ID", line.TaxCategory),
//                                        new XElement(cbc + "Percent",
//                                            Math.Round(line.TaxRate * 100, 3)),
//                                        new XElement(cac + "TaxScheme",
//                                            new XElement(cbc + "ID", "VAT")


//                                        )
//                                    )
//                                )
//                            )
//                        )
//                    )
//                );

//                // 4. حفظ الملف
//                string xmlPath = Path.Combine("C:\\InvoicesXML", $"Invoice_{invoiceNumber}.xml");
//                Directory.CreateDirectory(Path.GetDirectoryName(xmlPath));
//                invoice.Save(xmlPath, SaveOptions.None);

//                return xmlPath;
//            }
//        }
//    }
//}
   

       

  










































