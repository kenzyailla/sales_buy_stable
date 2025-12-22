using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using System.ComponentModel;
using System.Drawing;
using DevExpress.XtraEditors;
namespace sales_buy
{
   public class FinancialAnalyzer
    {

        private database db = new database();
        public DataTable GetMonthlyComparison(int year)
        {
            DataTable result = new DataTable();
            result.Columns.Add("النوع", typeof(string));
            result.Columns.Add("الحساب", typeof(string));
            result.Columns.Add("المبلغ", typeof(decimal));

            try
            {
                string fromDate = $"{year}/01/01";
                string toDate = $"{year}/12/31";

                // 1. صافي المبيعات (5002 - 311001) - بدون استخدام GetSingleValue
                string netSalesQuery = $@"
            SELECT 
                ISNULL(SUM(CASE WHEN A.Acc_No = 5002 THEN JDD.Acc_Credit ELSE 0 END), 0) -
                ISNULL(SUM(CASE WHEN A.Acc_No = 311001 THEN JDD.Acc_Debit ELSE 0 END), 0) as NetSales
            FROM Tbl_Account A
            INNER JOIN Tbl_Jornal_Detailes JDD ON A.Acc_No = JDD.Acc_No
            INNER JOIN Tbl_Jornal J ON JDD.J_No = J.J_No
            WHERE (A.Acc_No = 5002 OR A.Acc_No = 311001)
            AND J.J_Date BETWEEN '{fromDate}' AND '{toDate}'";

                DataTable netSalesData = db.readData(netSalesQuery, "");
                decimal netSales = 0;
                if (netSalesData.Rows.Count > 0 && netSalesData.Rows[0]["NetSales"] != DBNull.Value)
                {
                    netSales = Convert.ToDecimal(netSalesData.Rows[0]["NetSales"]);
                }

                if (netSales != 0)
                    result.Rows.Add("إيرادات", "صافي المبيعات", netSales);

                // 2. صافي المشتريات (5001 - 41104) - بدون استخدام GetSingleValue
                string netPurchasesQuery = $@"
            SELECT 
                ISNULL(SUM(CASE WHEN A.Acc_No = 5001 THEN JDD.Acc_Debit ELSE 0 END), 0) -
                ISNULL(SUM(CASE WHEN A.Acc_No = 41104 THEN JDD.Acc_Credit ELSE 0 END), 0) as NetPurchases
            FROM Tbl_Account A
            INNER JOIN Tbl_Jornal_Detailes JDD ON A.Acc_No = JDD.Acc_No
            INNER JOIN Tbl_Jornal J ON JDD.J_No = J.J_No
            WHERE (A.Acc_No = 5001 OR A.Acc_No = 41104)
            AND J.J_Date BETWEEN '{fromDate}' AND '{toDate}'";

                DataTable netPurchasesData = db.readData(netPurchasesQuery, "");
                decimal netPurchases = 0;
                if (netPurchasesData.Rows.Count > 0 && netPurchasesData.Rows[0]["NetPurchases"] != DBNull.Value)
                {
                    netPurchases = Convert.ToDecimal(netPurchasesData.Rows[0]["NetPurchases"]);
                }

                if (netPurchases != 0)
                    result.Rows.Add("مصروفات", "صافي المشتريات", netPurchases);

                // 3. الإيرادات الأخرى (4xxx باستثناء 41104)
                string otherRevenueQuery = $@"
            SELECT A.Acc_Aname, SUM(JDD.Acc_Credit) as Amount
            FROM Tbl_Account A
            INNER JOIN Tbl_Jornal_Detailes JDD ON A.Acc_No = JDD.Acc_No
            INNER JOIN Tbl_Jornal J ON JDD.J_No = J.J_No
            WHERE A.Acc_No LIKE '4%' 
            AND A.Acc_No != 41104
            AND J.J_Date BETWEEN '{fromDate}' AND '{toDate}'
            GROUP BY A.Acc_Aname
            HAVING SUM(JDD.Acc_Credit) > 0";

                DataTable otherRevenues = db.readData(otherRevenueQuery, "");
                foreach (DataRow row in otherRevenues.Rows)
                {
                    decimal amount = Convert.ToDecimal(row["Amount"]);
                    if (amount > 0)
                    {
                        result.Rows.Add("إيرادات", row["Acc_Aname"].ToString(), amount);
                    }
                }

                // 4. المصروفات التشغيلية (3xxx)
                string expensesQuery = $@"
            SELECT A.Acc_Aname, SUM(JDD.Acc_Debit) as Amount
            FROM Tbl_Account A
            INNER JOIN Tbl_Jornal_Detailes JDD ON A.Acc_No = JDD.Acc_No
            INNER JOIN Tbl_Jornal J ON JDD.J_No = J.J_No
            WHERE A.Acc_No LIKE '3%'
            AND J.J_Date BETWEEN '{fromDate}' AND '{toDate}'
            GROUP BY A.Acc_Aname
            HAVING SUM(JDD.Acc_Debit) > 0";

                DataTable expenses = db.readData(expensesQuery, "");
                foreach (DataRow row in expenses.Rows)
                {
                    decimal amount = Convert.ToDecimal(row["Amount"]);
                    if (amount > 0)
                    {
                        result.Rows.Add("مصروفات", row["Acc_Aname"].ToString(), amount);
                    }
                }

                // 5. ضريبة المبيعات المستحقة (الحساب 222)
                string salesTaxQuery = $@"
            SELECT 
                A.Acc_Aname,
                ISNULL(SUM(JDD.Acc_Credit), 0) - ISNULL(SUM(JDD.Acc_Debit), 0) as NetTax
            FROM Tbl_Account A
            INNER JOIN Tbl_Jornal_Detailes JDD ON A.Acc_No = JDD.Acc_No
            INNER JOIN Tbl_Jornal J ON JDD.J_No = J.J_No
            WHERE A.Acc_No = 222
            AND J.J_Date BETWEEN '{fromDate}' AND '{toDate}'
            GROUP BY A.Acc_Aname
            HAVING ISNULL(SUM(JDD.Acc_Credit), 0) - ISNULL(SUM(JDD.Acc_Debit), 0) <> 0";

                DataTable taxData = db.readData(salesTaxQuery, "");
                foreach (DataRow row in taxData.Rows)
                {
                    decimal netTax = Convert.ToDecimal(row["NetTax"]);
                    if (netTax != 0)
                    {
                        string type = netTax > 0 ? "التزامات" : "مصروفات";
                        string accountName = netTax > 0 ? "ضريبة مبيعات مستحقة" : "ضريبة مبيعات مدفوعة";
                        result.Rows.Add(type, accountName, Math.Abs(netTax));
                    }
                }

                // 6. حساب النتائج
                CalculateFinancialResults(result);

            }
            catch (Exception ex)
            {
                result.Rows.Add("خطأ", "خطأ في جلب البيانات: " + ex.Message, 0);
            }

            return result;
        }

        private void CalculateFinancialResults(DataTable result)
        {
            decimal totalRevenue = 0;
            decimal totalExpenses = 0;
            decimal totalLiabilities = 0;
            decimal costOfGoodsSold = 0;
            decimal otherExpenses = 0;

            foreach (DataRow row in result.Rows)
            {
                string type = row["النوع"].ToString();
                string account = row["الحساب"].ToString();
                decimal amount = Convert.ToDecimal(row["المبلغ"]);

                if (type == "إيرادات")
                    totalRevenue += amount;
                else if (type == "مصروفات")
                {
                    totalExpenses += amount;
                    if (account == "صافي المشتريات")
                        costOfGoodsSold = amount;
                    else
                        otherExpenses += amount;
                }
                else if (type == "التزامات")
                {
                    totalLiabilities += amount;
                }
            }

            // حساب إجمالي الربح
            decimal grossProfit = totalRevenue - costOfGoodsSold;

            // حساب صافي الدخل قبل الضرائب
            decimal netIncomeBeforeTax = grossProfit - otherExpenses;

            // إضافة النتائج
            result.Rows.Add("النتيجة", "إجمالي الربح الإجمالي", grossProfit);
            result.Rows.Add("النتيجة", "إجمالي المصروفات التشغيلية", otherExpenses);
            result.Rows.Add("النتيجة", "صافي الدخل قبل الضرائب", netIncomeBeforeTax);
            result.Rows.Add("الالتزامات", "إجمالي الالتزامات المستحقة", totalLiabilities);

            // إذا كانت هناك ضرائب مستحقة كبيرة، نضيف تحذير
            if (totalLiabilities > 1000) // حد تحذيري
            {
                result.Rows.Add("تحذير", "يوجد التزامات ضريبية مستحقة", totalLiabilities);
            }
        }
        private void CalculateProfitAndLoss(DataTable data)
        {
            try
            {
                decimal totalRevenue = 0;
                decimal totalExpenses = 0;

                // جمع الإيرادات والمصروفات
                foreach (DataRow row in data.Rows)
                {
                    string type = row["النوع"].ToString();
                    decimal amount = Convert.ToDecimal(row["المبلغ"]);

                    if (type == "إيرادات")
                        totalRevenue += amount;
                    else if (type == "مصروفات")
                        totalExpenses += amount;
                }

                // حساب إجمالي الربح
                decimal grossProfit = totalRevenue - totalExpenses;

                // إضافة صف إجمالي الربح/الخسارة
                data.Rows.Add("النتيجة", "إجمالي الربح/الخسارة", grossProfit);
            }
            catch (Exception ex)
            {
                data.Rows.Add("خطأ", "خطأ في حساب النتائج: " + ex.Message, 0);
            }
        }

        private void AddMissingEntries(DataTable result, string fromDate, string toDate)
        {
            try
            {
                // البحث عن سند الصرف 7308 إذا كان مفقوداً
                string missingPaymentQuery = $@"
            SELECT 
                SUM(CASE WHEN Acc_Name = N'المشتريات' AND Acc_Debit > 0 THEN Acc_Debit ELSE 0 END) as Purchases,
                SUM(CASE WHEN Acc_Name = N'بنك الاتحاد' AND Acc_Credit > 0 THEN Acc_Credit ELSE 0 END) as BankPayments
            FROM Tbl_Jornal_Detailes 
            WHERE J_No IN (SELECT J_No FROM Tbl_Jornal WHERE J_Date BETWEEN '{fromDate}' AND '{toDate}')
            AND (Acc_Name = N'المشتريات' OR Acc_Name = N'بنك الاتحاد')";

                DataTable missingData = db.readData(missingPaymentQuery, "");
                if (missingData.Rows.Count > 0)
                {
                    decimal purchases = Convert.ToDecimal(missingData.Rows[0]["Purchases"]);
                    decimal bankPayments = Convert.ToDecimal(missingData.Rows[0]["BankPayments"]);

                    // إضافة المشتريات إذا كانت مفقودة
                    if (purchases > 0 && !HasAccount(result, "المشتريات"))
                    {
                        result.Rows.Add("مصروفات", "المشتريات", purchases);
                    }

                    // يمكنك إضافة حسابات أخرى هنا إذا كانت مفقودة
                }
            }
            catch (Exception ex)
            {
                // تجاهل الخطأ - هذه مجرد إضافة احتياطية
            }
        }

        private bool HasAccount(DataTable data, string accountName)
        {
            foreach (DataRow row in data.Rows)
            {
                if (row["الحساب"].ToString() == accountName)
                    return true;
            }
            return false;
        }
        // الدوال الأخرى تبقى كما هي...
        public DataTable GetTopRevenueSources(DateTime fromDate, DateTime toDate)
        {
            DataTable result = new DataTable();
            result.Columns.Add("مصدر الإيراد", typeof(string));
            result.Columns.Add("المبلغ", typeof(decimal));

            try
            {
                string query = $@"
                    SELECT TOP 10
                        A.Acc_Aname as AccountName,
                        ISNULL(SUM(JDD.Acc_Credit), 0) as Amount
                    FROM Tbl_Account A
                    INNER JOIN Tbl_Jornal_Detailes JDD ON A.Acc_No = JDD.Acc_No
                    INNER JOIN Tbl_Jornal J ON JDD.J_No = J.J_No
                    WHERE A.Acc_No LIKE '4%'
                    AND J.J_Date BETWEEN '{fromDate:yyyy/MM/dd}' AND '{toDate:yyyy/MM/dd}'
                    GROUP BY A.Acc_Aname
                    HAVING ISNULL(SUM(JDD.Acc_Credit), 0) > 0
                    ORDER BY Amount DESC";

                DataTable data = db.readData(query, "");
                foreach (DataRow row in data.Rows)
                {
                    DataRow newRow = result.NewRow();
                    newRow["مصدر الإيراد"] = row["AccountName"].ToString();
                    newRow["المبلغ"] = Convert.ToDecimal(row["Amount"]);
                    result.Rows.Add(newRow);
                }

                if (result.Rows.Count == 0)
                {
                    DataRow row = result.NewRow();
                    row["مصدر الإيراد"] = "لا توجد إيرادات في هذه الفترة";
                    row["المبلغ"] = 0;
                    result.Rows.Add(row);
                }
            }
            catch (Exception ex)
            {
                DataRow row = result.NewRow();
                row["مصدر الإيراد"] = "خطأ في تحميل البيانات";
                row["المبلغ"] = 0;
                result.Rows.Add(row);
            }

            return result;
        }
        // دالة لفحص البيانات الفعلية في قاعدة البيانات
        public void DebugFinancialData(int year)
        {
            string fromDate = $"{year}/01/01";
            string toDate = $"{year}/12/31";

            string debugQuery = $@"
        SELECT 
            Acc_Name,
            SUM(Acc_Debit) as Total_Debit,
            SUM(Acc_Credit) as Total_Credit,
            COUNT(*) as Record_Count
        FROM Tbl_Jornal_Detailes 
        WHERE J_No IN (SELECT J_No FROM Tbl_Jornal WHERE J_Date BETWEEN '{fromDate}' AND '{toDate}')
        GROUP BY Acc_Name
        ORDER BY Acc_Name";

            DataTable debugData = db.readData(debugQuery, "");

            string message = "البيانات الفعلية في قاعدة البيانات:\n\n";
            foreach (DataRow row in debugData.Rows)
            {
                message += $"{row["Acc_Name"]}: مدين {row["Total_Debit"]} | دائن {row["Total_Credit"]} | {row["Record_Count"]} سجل\n";
            }

            System.Windows.Forms.MessageBox.Show(message, "تصحيح البيانات", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        public DataTable GetExpenseAnalysis(DateTime fromDate, DateTime toDate)
        {
            DataTable result = new DataTable();
            result.Columns.Add("نوع المصروف", typeof(string));
            result.Columns.Add("المبلغ", typeof(decimal));
            result.Columns.Add("النسبة المئوية", typeof(decimal));

            try
            {
                string query = $@"
                    SELECT 
                        A.Acc_Aname as AccountName,
                        ISNULL(SUM(JDD.Acc_Debit), 0) as Amount
                    FROM Tbl_Account A
                    INNER JOIN Tbl_Jornal_Detailes JDD ON A.Acc_No = JDD.Acc_No
                    INNER JOIN Tbl_Jornal J ON JDD.J_No = J.J_No
                    WHERE A.Acc_No LIKE '3%'
                    AND J.J_Date BETWEEN '{fromDate:yyyy/MM/dd}' AND '{toDate:yyyy/MM/dd}'
                    GROUP BY A.Acc_Aname
                    HAVING ISNULL(SUM(JDD.Acc_Debit), 0) > 0
                    ORDER BY Amount DESC";

                DataTable data = db.readData(query, "");
                decimal totalExpenses = data.AsEnumerable().Sum(row => Convert.ToDecimal(row["Amount"]));

                foreach (DataRow row in data.Rows)
                {
                    DataRow newRow = result.NewRow();
                    newRow["نوع المصروف"] = row["AccountName"].ToString();
                    decimal amount = Convert.ToDecimal(row["Amount"]);
                    newRow["المبلغ"] = amount;
                    newRow["النسبة المئوية"] = totalExpenses > 0 ? (amount / totalExpenses) * 100 : 0;
                    result.Rows.Add(newRow);
                }

                if (result.Rows.Count == 0)
                {
                    DataRow row = result.NewRow();
                    row["نوع المصروف"] = "لا توجد مصروفات في هذه الفترة";
                    row["المبلغ"] = 0;
                    row["النسبة المئوية"] = 0;
                    result.Rows.Add(row);
                }
            }
            catch (Exception ex)
            {
                DataRow row = result.NewRow();
                row["نوع المصروف"] = "خطأ في تحميل البيانات";
                row["المبلغ"] = 0;
                row["النسبة المئوية"] = 0;
                result.Rows.Add(row);
            }

            return result;
        }

        public DataTable GetProfitLossStatement(DateTime fromDate, DateTime toDate)
        {
            DataTable result = new DataTable();
            result.Columns.Add("البند", typeof(string));
            result.Columns.Add("المبلغ", typeof(decimal));
            result.Columns.Add("النسبة", typeof(string));

            try
            {
                // 1. صافي المبيعات
                string netSalesQuery = $@"
            SELECT ISNULL(SUM(
                CASE 
                    WHEN A.Acc_No = 5002 THEN JDD.Acc_Credit      -- المبيعات
                    WHEN A.Acc_No = 311001 THEN JDD.Acc_Debit     -- الحسم المسموح به (نطرحه)
                    ELSE 0 
                END), 0) as NetSales
            FROM Tbl_Jornal_Detailes JDD
            INNER JOIN Tbl_Jornal J ON JDD.J_No = J.J_No
            INNER JOIN Tbl_Account A ON JDD.Acc_No = A.Acc_No
            WHERE (A.Acc_No = 5002 OR A.Acc_No = 311001)
            AND J.J_Date BETWEEN '{fromDate:yyyy/MM/dd}' AND '{toDate:yyyy/MM/dd}'";

                DataTable netSalesData = db.readData(netSalesQuery, "");
                decimal netSales = netSalesData.Rows.Count > 0 ? Convert.ToDecimal(netSalesData.Rows[0]["NetSales"]) : 0;

                // 2. صافي المشتريات
                string netPurchasesQuery = $@"
            SELECT ISNULL(SUM(
                CASE 
                    WHEN A.Acc_No = 5001 THEN JDD.Acc_Debit       -- المشتريات
                    WHEN A.Acc_No = 41104 THEN JDD.Acc_Credit     -- الحسم المكتسب (نطرحه)
                    ELSE 0 
                END), 0) as NetPurchases
            FROM Tbl_Jornal_Detailes JDD
            INNER JOIN Tbl_Jornal J ON JDD.J_No = J.J_No
            INNER JOIN Tbl_Account A ON JDD.Acc_No = A.Acc_No
            WHERE (A.Acc_No = 5001 OR A.Acc_No = 41104)
            AND J.J_Date BETWEEN '{fromDate:yyyy/MM/dd}' AND '{toDate:yyyy/MM/dd}'";

                DataTable netPurchasesData = db.readData(netPurchasesQuery, "");
                decimal netPurchases = netPurchasesData.Rows.Count > 0 ? Convert.ToDecimal(netPurchasesData.Rows[0]["NetPurchases"]) : 0;

                // 3. إجمالي الربح
                decimal grossProfit = netSales - netPurchases;
                decimal grossProfitPercent = netSales > 0 ? (grossProfit / netSales) * 100 : 0;

                // 4. المصروفات التشغيلية
                string operatingExpensesQuery = $@"
            SELECT ISNULL(SUM(JDD.Acc_Debit), 0) as TotalExpenses
            FROM Tbl_Jornal_Detailes JDD
            INNER JOIN Tbl_Jornal J ON JDD.J_No = J.J_No
            INNER JOIN Tbl_Account A ON JDD.Acc_No = A.Acc_No
            WHERE A.Acc_No LIKE '3%'
            AND J.J_Date BETWEEN '{fromDate:yyyy/MM/dd}' AND '{toDate:yyyy/MM/dd}'";

                DataTable expensesData = db.readData(operatingExpensesQuery, "");
                decimal operatingExpenses = expensesData.Rows.Count > 0 ? Convert.ToDecimal(expensesData.Rows[0]["TotalExpenses"]) : 0;

                // 5. صافي الدخل
                decimal netIncome = grossProfit - operatingExpenses;
                decimal netIncomePercent = netSales > 0 ? (netIncome / netSales) * 100 : 0;

                // إضافة البيانات إلى النتيجة
                AddProfitLossRow(result, "صافي المبيعات", netSales, netSales > 0 ? "100%" : "0%");
                AddProfitLossRow(result, "(-) صافي المشتريات", netPurchases, netSales > 0 ? $"{(netPurchases / netSales) * 100:N1}%" : "0%");
                AddProfitLossRow(result, "إجمالي الربح", grossProfit, $"{grossProfitPercent:N1}%");
                AddProfitLossRow(result, "(-) المصروفات التشغيلية", operatingExpenses, netSales > 0 ? $"{(operatingExpenses / netSales) * 100:N1}%" : "0%");
                AddProfitLossRow(result, "صافي الدخل", netIncome, $"{netIncomePercent:N1}%");
            }
            catch (Exception ex)
            {
                AddProfitLossRow(result, "خطأ في الحساب", 0, "0%");
            }

            return result;
        }

        private void AddProfitLossRow(DataTable table, string item, decimal amount, string percentage)
        {
            DataRow row = table.NewRow();
            row["البند"] = item;
            row["المبلغ"] = amount;
            row["النسبة"] = percentage;
            table.Rows.Add(row);
        }
    }
    }


    





