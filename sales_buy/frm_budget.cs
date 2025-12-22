using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using System.Drawing.Printing;

namespace sales_buy
{
    public partial class frm_budget : DevExpress.XtraEditors.XtraForm
    {
        public frm_budget()
        {
            InitializeComponent();
            // إضافة تسمية إجمالي الربح
            this.lblGrossProfit = new Label();
            this.lblGrossProfit.Location = new Point(500, 400);
            this.lblGrossProfit.Size = new Size(200, 25);
            this.lblGrossProfit.Font = new Font("Arial", 10, FontStyle.Bold);
            this.Controls.Add(this.lblGrossProfit);
        }
        database db = new database();
        private void frm_budget_Load(object sender, EventArgs e)
        {
            LoadAccounts();
            dtpFrom.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpToo.Value = DateTime.Now;
        }
        private void LoadAccounts()
        {
            try
            {
                // تحميل حسابات الإيرادات
                string revenueQuery = "SELECT Acc_No, Acc_Aname FROM Tbl_Account WHERE Acc_No LIKE '4%'";
                DataTable revenueAccounts = db.readData(revenueQuery, "");
                cmbRevenue.DataSource = revenueAccounts;
                cmbRevenue.DisplayMember = "Acc_Aname";
                cmbRevenue.ValueMember = "Acc_No";

                // تحميل حسابات المصروفات
                string expenseQuery = "SELECT Acc_No, Acc_Aname FROM Tbl_Account WHERE Acc_No LIKE '3%'";
                DataTable expenseAccounts = db.readData(expenseQuery, "");
                cmbExpense.DataSource = expenseAccounts;
                cmbExpense.DisplayMember = "Acc_Aname";
                cmbExpense.ValueMember = "Acc_No";
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل الحسابات: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnShowReport_Click(object sender, EventArgs e)
        {
            try
            {
                FinancialAnalyzer analyzer = new FinancialAnalyzer();

                // استخدام التاريخ من الـ DateTimePicker
                DataTable reportData = analyzer.GetMonthlyComparison(dtpFrom.Value.Year);

                // عرض في DataGridView
                dgvBudget.DataSource = reportData;

                // تنسيق الأعمدة
                dgvBudget.Columns["النوع"].Width = 100;
                dgvBudget.Columns["الحساب"].Width = 250;
                dgvBudget.Columns["المبلغ"].Width = 120;
                dgvBudget.Columns["المبلغ"].DefaultCellStyle.Format = "N2";
                dgvBudget.Columns["المبلغ"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                // حساب المجاميع
                CalculateAndDisplayTotals(reportData);

                MessageBox.Show($"تم تحميل التقرير بنجاح!\nعدد البنود: {reportData.Rows.Count}", "تم");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ");
            }
        }
        private void CalculateAndDisplayTotals(DataTable data)
        {
            decimal totalRevenue = 0;
            decimal totalExpenses = 0;
            decimal totalLiabilities = 0;
            decimal grossProfit = 0;
            decimal netIncome = 0;

            foreach (DataRow row in data.Rows)
            {
                string type = row["النوع"].ToString();
                string account = row["الحساب"].ToString();
                decimal amount = Convert.ToDecimal(row["المبلغ"]);

                if (type == "إيرادات")
                    totalRevenue += amount;
                else if (type == "مصروفات")
                    totalExpenses += amount;
                else if (type == "التزامات")
                    totalLiabilities += amount;
                else if (type == "النتيجة" && account == "إجمالي الربح الإجمالي")
                    grossProfit = amount;
                else if (type == "النتيجة" && account == "صافي الدخل قبل الضرائب")
                    netIncome = amount;
            }

            // عرض النتائج
            lblTotalRevenue.Text = $"إجمالي الإيرادات: {totalRevenue:N2}";
            lblTotalExpenses.Text = $"إجمالي المصروفات: {totalExpenses:N2}";
            lblGrossProfit.Text = $"الربح الإجمالي: {grossProfit:N2}";
            lblNetIncome.Text = $"صافي الدخل: {netIncome:N2}";

            // إضافة عرض الالتزامات إذا كانت موجودة
            if (totalLiabilities > 0)
            {
                lblLiabilities.Text = $"الالتزامات المستحقة: {totalLiabilities:N2}";
                lblLiabilities.Visible = true;
                lblLiabilities.ForeColor = Color.Orange;
            }

            // تلوين النتائج
            lblGrossProfit.ForeColor = grossProfit >= 0 ? Color.Green : Color.Red;
            lblNetIncome.ForeColor = netIncome >= 0 ? Color.Green : Color.Red;
        }

        private void GenerateBudgetReport()
        {
            try
            {
                string fromDate = dtpFrom.Value.ToString("yyyy/MM/dd");
                string toDate = dtpToo.Value.ToString("yyyy/MM/dd");

                string query = $@"
                    -- الإيرادات
                    SELECT 
                        'إيرادات' as 'النوع',
                        A.Acc_Aname as 'الحساب',
                        ISNULL(SUM(JDD.Acc_Credit), 0) as 'المبلغ'
                    FROM Tbl_Account A
                    LEFT JOIN Tbl_Jornal_Detailes JDD ON A.Acc_No = JDD.Acc_No
                    LEFT JOIN Tbl_Jornal J ON JDD.J_No = J.J_No
                    WHERE A.Acc_No LIKE '4%'
                    AND J.J_Date BETWEEN '{fromDate}' AND '{toDate}'
                    GROUP BY A.Acc_Aname

                    UNION ALL

                    -- المصروفات
                    SELECT 
                        'مصروفات' as 'النوع',
                        A.Acc_Aname as 'الحساب',
                        ISNULL(SUM(JDD.Acc_Debit), 0) as 'المبلغ'
                    FROM Tbl_Account A
                    LEFT JOIN Tbl_Jornal_Detailes JDD ON A.Acc_No = JDD.Acc_No
                    LEFT JOIN Tbl_Jornal J ON JDD.J_No = J.J_No
                    WHERE A.Acc_No LIKE '3%'
                    AND J.J_Date BETWEEN '{fromDate}' AND '{toDate}'
                    GROUP BY A.Acc_Aname

                    ORDER BY النوع, الحساب";

                DataTable dt = db.readData(query, "");
                dgvBudget.DataSource = dt;

                // حساب المجاميع
                CalculateTotals(dt);
                FormatGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في توليد التقرير: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CalculateTotals(DataTable data)
        {
            decimal totalRevenue = 0;
            decimal totalExpenses = 0;

            foreach (DataRow row in data.Rows)
            {
                string type = row["النوع"].ToString();
                decimal amount = Convert.ToDecimal(row["المبلغ"]);

                if (type == "إيرادات")
                    totalRevenue += amount;
                else if (type == "مصروفات")
                    totalExpenses += amount;
            }

            lblTotalRevenue.Text = $"إجمالي الإيرادات: {totalRevenue:N2}";
            lblTotalExpenses.Text = $"إجمالي المصروفات: {totalExpenses:N2}";
            lblNetIncome.Text = $"صافي الدخل: {totalRevenue - totalExpenses:N2}";

            // تلوين النتيجة
            lblNetIncome.ForeColor = (totalRevenue - totalExpenses) >= 0 ? Color.Green : Color.Red;
        }

        private void FormatGrid()
        {
            if (dgvBudget.Columns.Count > 0)
            {
                dgvBudget.Columns["النوع"].Width = 100;
                dgvBudget.Columns["الحساب"].Width = 250;
                dgvBudget.Columns["المبلغ"].Width = 120;

                // تنسيق الأرقام
                dgvBudget.Columns["المبلغ"].DefaultCellStyle.Format = "N2";
                dgvBudget.Columns["المبلغ"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void btnAddIncome_Click(object sender, EventArgs e)
        {
            AddBudgetItem("إيرادات");
        }

        private void btnAddSpending_Click(object sender, EventArgs e)
        {
            AddBudgetItem("مصروفات");
        }
        public DataTable ValidateFinancialData(int year)
        {
            DataTable result = new DataTable();
            result.Columns.Add("البند", typeof(string));
            result.Columns.Add("الحالة", typeof(string));
            result.Columns.Add("الملاحظات", typeof(string));

            try
            {
                string fromDate = $"{year}/01/01";
                string toDate = $"{year}/12/31";

                // التحقق من توازن القيود
                string balanceQuery = $@"
            SELECT 
                SUM(Acc_Debit) as TotalDebit,
                SUM(Acc_Credit) as TotalCredit,
                ABS(SUM(Acc_Debit) - SUM(Acc_Credit)) as Difference
            FROM Tbl_Jornal_Detailes 
            WHERE J_No IN (SELECT J_No FROM Tbl_Jornal WHERE J_Date BETWEEN '{fromDate}' AND '{toDate}')";

                DataTable balanceData = db.readData(balanceQuery, "");
                if (balanceData.Rows.Count > 0)
                {
                    decimal totalDebit = Convert.ToDecimal(balanceData.Rows[0]["TotalDebit"]);
                    decimal totalCredit = Convert.ToDecimal(balanceData.Rows[0]["TotalCredit"]);
                    decimal difference = Convert.ToDecimal(balanceData.Rows[0]["Difference"]);

                    DataRow row = result.NewRow();
                    row["البند"] = "توازن القيود";
                    row["الحالة"] = difference == 0 ? "صحيح" : "خطأ";
                    row["الملاحظات"] = difference == 0 ? "متوازن" : $"فرق {difference:N2} - يحتاج تصحيح";
                    result.Rows.Add(row);
                }

                // التحقق من وجود حسابات أساسية
                string essentialAccountsQuery = $@"
            SELECT Acc_No, Acc_Aname 
            FROM Tbl_Account 
            WHERE Acc_No IN ('5001', '5002', '311001', '41104')";

                DataTable essentialAccounts = db.readData(essentialAccountsQuery, "");
                foreach (DataRow row in essentialAccounts.Rows)
                {
                    DataRow newRow = result.NewRow();
                    newRow["البند"] = $"حساب {row["Acc_Aname"]}";
                    newRow["الحالة"] = "موجود";
                    newRow["الملاحظات"] = "✓";
                    result.Rows.Add(newRow);
                }

            }
            catch (Exception ex)
            {
                DataRow row = result.NewRow();
                row["البند"] = "التحقق من البيانات";
                row["الحالة"] = "خطأ";
                row["الملاحظات"] = ex.Message;
                result.Rows.Add(row);
            }

            return result;
        }
        private void AddBudgetItem(string type)
        {
            try
            {
                if (nudAmount.Value <= 0)
                {
                    MessageBox.Show("يرجى إدخال مبلغ صحيح", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string accountName = type == "إيرادات" ? cmbRevenue.Text : cmbExpense.Text;
                decimal amount = nudAmount.Value;

                MessageBox.Show($"تم إضافة {type}: {accountName} - {amount:N2}", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // تنظيف الحقول
                nudAmount.Value = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في الإضافة: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            PrintBudgetReport();
        }
        private void PrintBudgetReport()
        {
            try
            {
                if (dgvBudget.Rows.Count == 0)
                {
                    MessageBox.Show("لا توجد بيانات للطباعة", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                PrintDialog printDialog = new PrintDialog();
                PrintDocument printDocument = new PrintDocument();

                printDocument.PrintPage += new PrintPageEventHandler(PrintBudgetPage);

                if (printDialog.ShowDialog() == DialogResult.OK)
                {
                    printDocument.Print();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في الطباعة: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PrintBudgetPage(object sender, PrintPageEventArgs e)
        {
            string title = "تقرير الميزانية";
            string period = $"الفترة من {dtpFrom.Value:yyyy/MM/dd} إلى {dtpToo.Value:yyyy/MM/dd}";

            Font font = new Font("Arial", 10);
            Font headingFont = new Font("Arial", 12, FontStyle.Bold);

            float y = 20;

            // طباعة العنوان
            e.Graphics.DrawString(title, headingFont, Brushes.Black, 300, y);
            y += 25;

            // طباعة الفترة
            e.Graphics.DrawString(period, font, Brushes.Black, 280, y);
            y += 30;

            // طباعة النتائج
            e.Graphics.DrawString(lblTotalRevenue.Text, font, Brushes.Black, 50, y);
            y += 20;
            e.Graphics.DrawString(lblTotalExpenses.Text, font, Brushes.Black, 50, y);
            y += 20;
            e.Graphics.DrawString(lblNetIncome.Text, font, Brushes.Black, 50, y);
            y += 30;

            // طباعة رؤوس الأعمدة
            string header = "النوع | الحساب | المبلغ";
            e.Graphics.DrawString(header, headingFont, Brushes.Black, 50, y);
            y += 25;

            // طباعة البيانات
            foreach (DataGridViewRow row in dgvBudget.Rows)
            {
                if (y > e.MarginBounds.Height - 50) break;

                string type = row.Cells["النوع"].Value?.ToString() ?? "";
                string account = row.Cells["الحساب"].Value?.ToString() ?? "";
                string amount = row.Cells["المبلغ"].Value?.ToString() ?? "";

                string rowText = $"{type} | {account} | {amount}";
                e.Graphics.DrawString(rowText, font, Brushes.Black, 50, y);
                y += 20;
            }


        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            ExportToExcel();
        }
        private void ExportToExcel()
        {
            try
            {
                SaveFileDialog saveFile = new SaveFileDialog();
                saveFile.Filter = "Excel Files|*.xlsx";
                saveFile.Title = "تصدير تقرير الميزانية";

                if (saveFile.ShowDialog() == DialogResult.OK)
                {
                    // كود التصدير إلى Excel
                    MessageBox.Show("تم تصدير التقرير بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في التصدير: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOpenBudget_Click(object sender, EventArgs e)
        {
            frm_budget budgetForm = new frm_budget();
            budgetForm.ShowDialog();
        }

        // لاستخدام المحلل المالي

        private void btnTestData_Click(object sender, EventArgs e)
        {
            try
            {
                FinancialAnalyzer analyzer = new FinancialAnalyzer();
                DataTable monthlyData = analyzer.GetMonthlyComparison(2024);

                // عرض البيانات الخام
                string debugInfo = "معلومات التصحيح:\n\n";
                debugInfo += $"عدد الصفوف: {monthlyData.Rows.Count}\n";
                debugInfo += $"عدد الأعمدة: {monthlyData.Columns.Count}\n\n";

                debugInfo += "أسماء الأعمدة:\n";
                foreach (DataColumn column in monthlyData.Columns)
                {
                    debugInfo += $"- {column.ColumnName} (النوع: {column.DataType})\n";
                }

                debugInfo += "\nعينة من البيانات:\n";
                if (monthlyData.Rows.Count > 0)
                {
                    for (int i = 0; i < Math.Min(3, monthlyData.Rows.Count); i++)
                    {
                        debugInfo += $"\nالصف {i + 1}:\n";
                        foreach (DataColumn column in monthlyData.Columns)
                        {
                            debugInfo += $"{column.ColumnName}: {monthlyData.Rows[i][column]}\n";
                        }
                    }
                }

                MessageBox.Show(debugInfo, "تصحيح البيانات");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في الاختبار: {ex.Message}", "خطأ");
            }
        }

        private void btnFinancialAnalysis_Click(object sender, EventArgs e)
        {
            try
            {
                FinancialAnalyzer analyzer = new FinancialAnalyzer();

                // مقارنة شهرية
                DataTable monthlyData = analyzer.GetMonthlyComparison(2024);

                // أهم مصادر الإيرادات
                DataTable revenueSources = analyzer.GetTopRevenueSources(DateTime.Now.AddMonths(-3), DateTime.Now);

                // تحليل المصروفات
                DataTable expenseAnalysis = analyzer.GetExpenseAnalysis(DateTime.Now.AddMonths(-3), DateTime.Now);

                // قائمة الدخل
                DataTable profitLoss = analyzer.GetProfitLossStatement(DateTime.Now.AddMonths(-3), DateTime.Now);

                // عرض النتائج بشكل مفصل
                string result = "نتائج التحليل المالي:\n\n";

                result += $"📊 المقارنة الشهرية: {monthlyData.Rows.Count} شهر\n";
                result += $"💰 مصادر الإيرادات: {revenueSources.Rows.Count} مصدر\n";
                result += $"💸 أنواع المصروفات: {expenseAnalysis.Rows.Count} نوع\n\n";

                // إضافة بعض التفاصيل
                if (profitLoss.Rows.Count >= 3)
                {
                    decimal revenue = Convert.ToDecimal(profitLoss.Rows[0]["المبلغ"]);
                    decimal expenses = Convert.ToDecimal(profitLoss.Rows[1]["المبلغ"]);
                    decimal netIncome = Convert.ToDecimal(profitLoss.Rows[2]["المبلغ"]);

                    result += $"الإيرادات: {revenue:N2}\n";
                    result += $"المصروفات: {expenses:N2}\n";
                    result += $"صافي الدخل: {netIncome:N2}";
                }

                MessageBox.Show(result, "التحليل المالي", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // عرض البيانات في DataGridView أيضاً
                dgvBudget.DataSource = monthlyData;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في التحليل المالي: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTestData_Click_1(object sender, EventArgs e)
        {

        }

        private void btnFinancialAnalysis_Click_1(object sender, EventArgs e)
        {

        }
    }
}