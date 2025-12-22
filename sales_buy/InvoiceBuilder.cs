using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
namespace sales_buy
{
    public static class InvoiceBuilder
    {
        public static InvoiceData BuildFromDatabase(int invoiceId)
        {
            database db = new database();

            // 🧾 1. جلب بيانات الفاتورة مع اسم العميل من جدول Kolhom
            DataTable header = db.readData($@"
            SELECT S.*, K.Kol_Name 
            FROM Sales S
            INNER JOIN Kolhom K ON S.Cust_ID = K.Kol_ID
            WHERE S.Order_ID = {invoiceId}
        ", "");

            if (header.Rows.Count == 0)
                throw new Exception("⚠️ الفاتورة غير موجودة");

            DataRow row = header.Rows[0];

            // 🧾 2. جلب تفاصيل الفاتورة من جدول Sales_Detalies
            DataTable details = db.readData($"SELECT * FROM Sales_Detalies WHERE Order_ID = {invoiceId}", "");

            // 🧮 3. حساب المجموع والضريبة من تفاصيل الفاتورة
            double totalAmount = details.AsEnumerable().Sum(r => Convert.ToDouble(r["Totalorder"]));
            double totalTax = details.AsEnumerable().Sum(r => Convert.ToDouble(r["Tax_Value"]));

            // 🧾 4. تعبئة بيانات الفاتورة
            var invoice = new InvoiceData
            {
                InvoiceId = invoiceId,
                InvoiceDate = Convert.ToDateTime(row["Date"]),
                SellerName = Properties.Settings.Default.SellerName,
                SellerTaxNo = Properties.Settings.Default.SellerTaxNumber,
                BuyerName = row["Kol_Name"].ToString(),
                BuyerTaxNo = "N/A", // غير مطلوب حاليًا
                Lines = new List<InvoiceLine>()
            };

            // 📄 تعبئة تفاصيل الفاتورة
            foreach (DataRow detailRow in details.Rows)
            {
                invoice.Lines.Add(new InvoiceLine
                {
                    Description = GetProductName(detailRow["Pro_ID"].ToString()),
                    Quantity = Convert.ToDecimal(detailRow["Qty"]),
                    UnitPrice = Convert.ToDecimal(detailRow["Price"]),
                    TaxRate = Convert.ToDecimal(detailRow["TaxNo"])
                    // ❌ لا تضف TaxAmount لأنه محسوب تلقائيًا
                });
            }


            return invoice;
        }

        // 🧠 دالة مساعدة لجلب اسم المنتج من جدول Products
        private static string GetProductName(string proId)
        {
            database db = new database();
            DataTable tbl = db.readData($"SELECT Pro_Name FROM Products WHERE Pro_ID = {proId}", "");
            return (tbl.Rows.Count > 0) ? tbl.Rows[0][0].ToString() : "منتج غير معروف";
        }
    }

}

