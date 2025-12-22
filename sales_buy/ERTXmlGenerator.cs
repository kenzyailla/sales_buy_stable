using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.IO;
using System.Xml;
using System.Xml.Linq;
namespace sales_buy
{
    class ERTXmlGenerator
    {
        //public static string GenerateUBLXmlFromDatabase(string invoiceId)
        //{
        //    database db = new database();

        //    // 🧾 قراءة بيانات الفاتورة الرئيسية
        //    DataTable invoiceHeader = db.readData($"SELECT * FROM Sales WHERE orderId = {invoiceId}", "");
        //    if (invoiceHeader.Rows.Count == 0)
        //        throw new Exception("الفاتورة غير موجودة");

        //    // 🧾 قراءة تفاصيل الفاتورة
        //    DataTable invoiceLines = db.readData($"SELECT * FROM Sales_Detalies WHERE orderId = {invoiceId}", "");

        //    // 📁 مسار حفظ XML
        //    string xmlDir = @"C:\InvoicesXml";
        //    Directory.CreateDirectory(xmlDir);
        //    string xmlPath = Path.Combine(xmlDir, $"invoice_{invoiceId}.xml");

        //    // ✍️ توليد XML
        //    XNamespace cac = "urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2";
        //    XNamespace cbc = "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2";
        //    XNamespace ext = "urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2";
        //    XNamespace xsi = "http://www.w3.org/2001/XMLSchema-instance";

        //    XElement invoice = new XElement("Invoice",
        //        new XAttribute(XNamespace.Xmlns + "cac", cac),
        //        new XAttribute(XNamespace.Xmlns + "cbc", cbc),
        //        new XAttribute(XNamespace.Xmlns + "ext", ext),
        //        new XAttribute(XNamespace.Xmlns + "xsi", xsi),

        //        // 📄 Header
        //        new XElement(cbc + "ID", invoiceId),
        //        new XElement(cbc + "IssueDate", Convert.ToDateTime(invoiceHeader.Rows[0]["Date"]).ToString("yyyy-MM-dd")),
        //        new XElement(cbc + "InvoiceTypeCode", "380"),

        //        // 👨‍💼 Seller (ثابت هنا كمثال)
        //        new XElement(cac + "AccountingSupplierParty",
        //            new XElement(cac + "Party",
        //                new XElement(cac + "PartyName",
        //                     //new XElement(cbc + "Name", "اسم الشركة")
        //                     new XElement(cbc + "Name", Properties.Settings.Default.SellerName)
        //                ),
        //                new XElement(cac + "PostalAddress",
        //                    new XElement(cbc + "StreetName", Properties.Settings.Default.StreetName),
        //                    new XElement(cbc + "CityName", Properties.Settings.Default.CityName),
        //                    new XElement(cbc + "CountrySubentity", "الأردن")
        //                ),
        //                new XElement(cac + "PartyTaxScheme",
        //                    new XElement(cbc + "CompanyID", Properties.Settings.Default.SellerTaxNumber)
        //                )
        //            )
        //        ),

        //        // 👨‍💼 Buyer
        //        new XElement(cac + "AccountingCustomerParty",
        //            new XElement(cac + "Party",
        //                new XElement(cac + "PartyName",
        //                    new XElement(cbc + "Name", invoiceHeader.Rows[0]["Customer_Name"])
        //                ),
        //                new XElement(cac + "PartyTaxScheme",
        //                    new XElement(cbc + "CompanyID", invoiceHeader.Rows[0]["TaxNo"].ToString())
        //                )
        //            )
        //        ),

        //        // 📦 Invoice Lines
        //        new XElement(cac + "InvoiceLine",
        //            from DataRow row in invoiceLines.Rows
        //            select new XElement(cac + "InvoiceLine",
        //                new XElement(cbc + "ID", row["Pro_ID"]),
        //                new XElement(cbc + "InvoicedQuantity", row["QTY"]),
        //                new XElement(cbc + "LineExtensionAmount", row["Total"]),
        //                new XElement(cac + "Item",
        //                    new XElement(cbc + "Name", row["Pro_Name"])
        //                ),
        //                new XElement(cac + "Price",
        //                    new XElement(cbc + "PriceAmount", row["Price"])
        //                )
        //            )
        //        ),

        //        // 💵 Total
        //        new XElement(cac + "LegalMonetaryTotal",
        //            new XElement(cbc + "PayableAmount", invoiceHeader.Rows[0]["Totalorder"])
        //        )
        //    );

        //    // 💾 حفظ الملف
        //    XDocument doc = new XDocument(new XDeclaration("1.0", "UTF-8", "yes"), invoice);
        //    doc.Save(xmlPath);

        //    return xmlPath;
        //}

        public static string GenerateUBLXmlFromDatabase(string invoiceId)
        {
            try
            {
                database db = new database();

                // 🧾 قراءة بيانات الفاتورة الرئيسية
                DataTable invoiceHeader = db.readData($"SELECT * FROM Sales WHERE orderId = {invoiceId}", "");
                if (invoiceHeader.Rows.Count == 0)
                    throw new Exception("الفاتورة غير موجودة");

                // 🧾 قراءة تفاصيل الفاتورة
                DataTable invoiceLines = db.readData($"SELECT * FROM Sales_Detalies WHERE orderId = {invoiceId}", "");

                // 📁 مسار حفظ XML
                string xmlDir = @"C:\InvoicesXml";
                Directory.CreateDirectory(xmlDir);
                string xmlPath = Path.Combine(xmlDir, $"invoice_{invoiceId}.xml");

                // ✍️ توليد XML
                XNamespace cac = "urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2";
                XNamespace cbc = "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2";
                XNamespace ext = "urn:oasis:names:specification:ubl:schema:xsd:CommonExtensionComponents-2";
                XNamespace xsi = "http://www.w3.org/2001/XMLSchema-instance";
                XNamespace ns = "urn:oasis:names:specification:ubl:schema:xsd:Invoice-2";

                // التحقق من القيم الأساسية
                string customerName = invoiceHeader.Rows[0]["Customer_Name"]?.ToString() ?? "مستهلك نهائي";
                string customerTaxNo = invoiceHeader.Rows[0]["TaxNo"]?.ToString() ?? "N/A";
                decimal payableAmount = Convert.ToDecimal(invoiceHeader.Rows[0]["Totalorder"]);
                decimal taxAmount = invoiceHeader.Rows[0]["VATAmount"] != DBNull.Value ?
                                  Convert.ToDecimal(invoiceHeader.Rows[0]["VATAmount"]) : 0;
                decimal taxableAmount = payableAmount - taxAmount;

                XElement invoice = new XElement(ns + "Invoice",
                    new XAttribute(XNamespace.Xmlns + "cac", cac),
                    new XAttribute(XNamespace.Xmlns + "cbc", cbc),
                    new XAttribute(XNamespace.Xmlns + "ext", ext),
                    new XAttribute(XNamespace.Xmlns + "xsi", xsi),
                    new XAttribute("xmlns", ns.NamespaceName),

                    // 📄 Header
                    new XElement(cbc + "UBLVersionID", "2.1"),
                    new XElement(cbc + "CustomizationID", "urn:jordan:invoice"),
                    new XElement(cbc + "ProfileID", "reporting"),
                    new XElement(cbc + "ID", invoiceId),
                    new XElement(cbc + "IssueDate", Convert.ToDateTime(invoiceHeader.Rows[0]["Date"]).ToString("yyyy-MM-dd")),
                    new XElement(cbc + "InvoiceTypeCode", "380"),
                    new XElement(cbc + "DocumentCurrencyCode", "JOD"),

                    // 👨‍💼 Seller (البائع)
                    new XElement(cac + "AccountingSupplierParty",
                        new XElement(cac + "Party",
                            new XElement(cac + "PartyLegalEntity",
                                new XElement(cbc + "RegistrationName", Properties.Settings.Default.SellerName)
                            ),
                            new XElement(cac + "PostalAddress",
                                new XElement(cbc + "StreetName", Properties.Settings.Default.StreetName),
                                new XElement(cbc + "CityName", Properties.Settings.Default.CityName),
                                new XElement(cbc + "CountrySubentity", "الأردن")
                            ),
                            new XElement(cac + "PartyTaxScheme",
                                new XElement(cbc + "CompanyID", Properties.Settings.Default.SellerTaxNumber),
                                new XElement(cac + "TaxScheme",
                                    new XElement(cbc + "ID", "VAT")
                                )
                            )
                        )
                    ),

                    // 👨‍💼 Buyer (العميل)
                    new XElement(cac + "AccountingCustomerParty",
                        new XElement(cac + "Party",
                            new XElement(cac + "PartyLegalEntity",
                                new XElement(cbc + "RegistrationName", customerName)
                            ),
                            new XElement(cac + "PartyTaxScheme",
                                new XElement(cbc + "CompanyID", customerTaxNo),
                                new XElement(cac + "TaxScheme",
                                    new XElement(cbc + "ID", "VAT")
                                )
                            )
                        )
                    ),

                    // 💰 Tax Information
                    new XElement(cac + "TaxTotal",
                        new XElement(cbc + "TaxAmount", taxAmount),
                        new XElement(cac + "TaxSubtotal",
                            new XElement(cbc + "TaxableAmount", taxableAmount),
                            new XElement(cbc + "TaxAmount", taxAmount),
                            new XElement(cac + "TaxCategory",
                                new XElement(cbc + "ID", "S"),
                                new XElement(cbc + "Percent", "16"),
                                new XElement(cac + "TaxScheme",
                                    new XElement(cbc + "ID", "VAT")
                                )
                            )
                        )
                    ),

                    // 💵 المبلغ الإجمالي
                    new XElement(cac + "LegalMonetaryTotal",
                        new XElement(cbc + "TaxExclusiveAmount", taxableAmount),
                        new XElement(cbc + "TaxInclusiveAmount", payableAmount),
                        new XElement(cbc + "PayableAmount", payableAmount)
                    ),

                    // 📦 Invoice Lines
                    new XElement(cac + "InvoiceLine",
                        from DataRow row in invoiceLines.Rows
                        select new XElement(cac + "InvoiceLine",
                            new XElement(cbc + "ID", row["Pro_ID"]),
                            new XElement(cbc + "InvoicedQuantity",
                                new XAttribute("unitCode", "EA"),
                                row["QTY"]),
                            new XElement(cbc + "LineExtensionAmount", row["Total"]),
                            new XElement(cac + "Item",
                                new XElement(cbc + "Description", row["Pro_Name"]),
                                new XElement(cbc + "Name", row["Pro_Name"])
                            ),
                            new XElement(cac + "Price",
                                new XElement(cbc + "PriceAmount", row["Price"])
                            )
                        )
                    )
                );

                // 💾 حفظ الملف
                XDocument doc = new XDocument(
                    new XDeclaration("1.0", "UTF-8", "yes"),
                    invoice
                );

                doc.Save(xmlPath);
                return xmlPath;
            }
            catch (Exception ex)
            {
                // تسجيل الخطأ في ملف log
                string errorLogPath = Path.Combine(@"C:\InvoicesXml", $"error_{DateTime.Now:yyyyMMddHHmmss}.txt");
                File.WriteAllText(errorLogPath, $"خطأ في إنشاء الفاتورة {invoiceId}: {ex.Message}\n{ex.StackTrace}");
                throw new Exception($"فشل إنشاء الفاتورة: {ex.Message}");
            }
        }
    }
}

