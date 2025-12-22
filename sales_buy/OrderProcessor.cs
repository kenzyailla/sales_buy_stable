using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Data;
using System.Xml;
using System.Xml.Linq;

namespace sales_buy
{

    public class OrderProcessor
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public int StoreId { get; set; }
        public string StoreName { get; set; }

        public DateTime OrderDate { get; set; }
        public decimal TotalOrder { get; set; }
        public string OrderType { get; set; } // نقدي أو آجل
        public List<OrderItem> Items { get; set; }

        public void SaveOrder()
        {
            database db = new database();
            string dateStr = OrderDate.ToString("yyyy/MM/dd");
            decimal debit = 0, credit = 0, balance = 0;
            if (OrderType == "نقدي")
            {
                credit = debit = TotalOrder;
            }
            else
            {
                credit = TotalOrder;
                debit = 0;
            }

            // حفظ الفاتورة
            db.excutData($"INSERT INTO Sales (Order_ID, Date, Cust_ID) VALUES ({OrderId}, N'{dateStr}', {CustomerId})", "");

            // حفظ الحركة المالية
            db.excutData($"INSERT INTO DEPARTMENT VALUES ({OrderId}, N'فاتورة مبيعات', 0, {CustomerId}, N'{dateStr}', {credit}, {debit}, {balance})", "");

            foreach (var item in Items)
            {
                decimal taxRate = Convert.ToDecimal(db.readData($"SELECT Tax_value FROM Products WHERE Pro_ID={item.Pro_ID}", "").Rows[0][0]);
                decimal priceBeforeTax = item.Price_Tax / (1 + taxRate / 100);
                decimal taxAmount = item.Price_Tax - priceBeforeTax;
                decimal totalTax = item.Qty * taxAmount;
                decimal totalBeforeTax = item.Qty * priceBeforeTax;

                // حفظ تفاصيل الفاتورة
                db.excutData($@"
                INSERT INTO Sales_Detalies 
                (Order_ID, Cust_ID, Pro_ID, Date, Qty, User_Name, price, discount, total, Totalorder, Unit, Tax_Value, Price_Tax, deorder, TaxNo) 
                VALUES 
                ({OrderId}, {CustomerId}, {item.Pro_ID}, N'{dateStr}', {item.Qty}, 'user', {priceBeforeTax}, {item.Discount}, {item.Total}, {TotalOrder}, N'{item.Unit}', {totalTax}, {item.Price_Tax}, 0, {taxRate})", "");

                // حساب الكمية الحقيقية (حسب الوحدة)
                DataTable tblUnit = db.readData($"SELECT * FROM Produts_Unit WHERE Pro_ID={item.Pro_ID} AND Unit_Name=N'{item.Unit}'", "");
                decimal qtyInMain = Convert.ToDecimal(tblUnit.Rows[0][3]);
                decimal realQty = item.Qty / qtyInMain;

                // تحديث مخزون المنتج
                db.excutData($"UPDATE Products SET Qty=Qty - {realQty} WHERE Pro_ID={item.Pro_ID}", "");

                // تحديث الكمية في المخزن
                DataTable tblQty = db.readData($"SELECT * FROM Product_Qty WHERE Pro_ID={item.Pro_ID} AND Store_ID={StoreId} AND Buy_Price={item.Price_Tax}", "");
                if (tblQty.Rows.Count >= 1)
                {
                    db.excutData($"UPDATE Product_Qty SET Qty = Qty - {realQty} WHERE Pro_ID={item.Pro_ID} AND Store_ID={StoreId} AND Buy_Price={item.Price_Tax}", "");
                }
                else
                {
                    decimal salePrice = Convert.ToDecimal(db.readData($"SELECT Sale_Price FROM Products WHERE Pro_ID={item.Pro_ID}", "").Rows[0][0]);
                    db.excutData($"INSERT INTO Product_Qty VALUES ({item.Pro_ID}, {StoreId}, N'{StoreName}', {realQty}, {item.Price_Tax}, {salePrice})", "");
                }

                // حفظ تقرير الضريبة
                string reportType = taxRate == 16 ? "فاتورة مبيعات" :
                                    taxRate == 4 ? "4% مبيعات" :
                                    "مبيعات صفرية";
                db.excutData($@"
                INSERT INTO Taxes_Report 
                (Order_Num, Order_Type, Order_Date, Cust_Name, Sup_Name, Total_Order, Total_Tax, Total_Aftertax, TaxNo)
                VALUES
                ({OrderId}, N'{reportType}', N'{dateStr}', {CustomerId}, N'لا يوجد', {totalBeforeTax}, {totalTax}, {item.Total}, {taxRate})", "");
            }
        }
        private database db = new database();



        // قراءة بيانات الفاتورة من جدول Sales

        public InvoiceData LoadInvoiceData(int invoiceId)
        {
            database db = new database();

            // 📌 1. جلب بيانات رأس الفاتورة
            DataTable dtHeader = db.readData($"SELECT * FROM Sales WHERE Order_ID = {invoiceId}", "");
            if (dtHeader.Rows.Count == 0)
                throw new Exception("⚠️ لم يتم العثور على الفاتورة.");

            DataRow row = dtHeader.Rows[0];

            // 📌 2. جلب بيانات تفاصيل الفاتورة
            DataTable dtDetails = db.readData($"SELECT D.*, P.Pro_Name FROM Sales_Detalies D JOIN Products P ON D.Pro_ID = P.Pro_ID WHERE D.Order_ID = {invoiceId}", "");
            if (dtDetails.Rows.Count == 0)
                throw new Exception("⚠️ لا توجد تفاصيل لهذه الفاتورة.");

            // 📌 3. جلب بيانات العميل
            int custId = Convert.ToInt32(row["Cust_ID"]);
            DataTable dtCustomer = db.readData($"SELECT * FROM Kolhom WHERE Kol_ID = {custId}", "");
            DataRow custRow = dtCustomer.Rows.Count > 0 ? dtCustomer.Rows[0] : null;

            // 📌 4. تعبئة الكائن الرئيسي
            var invoice = new InvoiceData
            {
                InvoiceId = invoiceId,
                InvoiceReference = row["InvoiceReference"].ToString(),
                InvoiceDate = Convert.ToDateTime(row["Date"]),
                SellerName = Properties.Settings.Default.SellerName,
                SellerTaxNo = Properties.Settings.Default.SellerTaxNumber,
                SellerStreet = Properties.Settings.Default.StreetName,
                SellerCity = Properties.Settings.Default.CityName,
                SellerPostalCode = Properties.Settings.Default.postalCode,
                SellerIncomeSourceSequence = Properties.Settings.Default.incomeSource,

                BuyerName = custRow?["Kol_Name"]?.ToString() ?? "عميل غير معروف",
                BuyerTaxNo = custRow?["buyertaxNumber"]?.ToString() ?? "000000000",
                BuyerStreet = "غير محدد",
                BuyerCity = "غير محدد",
                BuyerPostalCode = "00000",

                Lines = new List<InvoiceLine>()
            };

            // 📌 5. تعبئة تفاصيل الفاتورة
            foreach (DataRow line in dtDetails.Rows)
            {
                invoice.Lines.Add(new InvoiceLine
                {
                    Description = line["Pro_Name"].ToString(),
                    Name = line["Pro_Name"].ToString(),
                    Quantity = Convert.ToDecimal(line["Qty"]),
                    UnitPrice = Convert.ToDecimal(line["Price"]), // السعر قبل الضريبة
                    TaxRate = Convert.ToDecimal(line["TaxNo"]) / 100m,
                    DiscountAmount = line["Discount"] != DBNull.Value ? Convert.ToDecimal(line["Discount"]) : 0
                });
            }

            // ✅ تم - أرجع الفاتورة
            return invoice;
        }


    }
}
   

