using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace sales_buy
{
  public  class InvoiceHelper
    {
        public static void DeleteInvoice(int invoiceId)
        {
            database db = new database();

            try
            {
                // حذف من التفاصيل أولاً
                db.excutData($"DELETE FROM Sales_Detalies WHERE Order_ID = {invoiceId}", "");

                // حذف من الفاتورة الرئيسية
                db.excutData($"DELETE FROM Sales WHERE Order_ID = {invoiceId}", "");

                // حذف من جدول الأقسام إن وُجد
                db.excutData($"DELETE FROM DEPARTMENT WHERE Order_ID = {invoiceId}", "");

                // حذف من جدول الضرائب
                db.excutData($"DELETE FROM Taxes_Report WHERE Order_Num = {invoiceId}", "");
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ فشل أثناء حذف الفاتورة: " + ex.Message);
            }
        }
    }
}
