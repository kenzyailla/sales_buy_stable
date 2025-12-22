using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace sales_buy
{
    public partial class frm_IncomeStatement : Form
    {
        private database db = new database();

        public frm_IncomeStatement()
        {
            InitializeComponent();
            SetupDefaults();
        }

        private void SetupDefaults()
        {
            dtpFrom.Value = new DateTime(2025, 1, 1);
            dtpTo.Value = DateTime.Now;
            SetupDataGridView();
        }

        private void SetupDataGridView()
        {
            if (dgvIncome == null) return;

            dgvIncome.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvIncome.ReadOnly = true;
            dgvIncome.RowHeadersVisible = false;
            dgvIncome.AllowUserToAddRows = false;
            dgvIncome.AllowUserToDeleteRows = false;
            dgvIncome.AllowUserToResizeRows = false;
            dgvIncome.AllowUserToResizeColumns = false;
            dgvIncome.ScrollBars = ScrollBars.Vertical;

            dgvIncome.BorderStyle = BorderStyle.FixedSingle;
            dgvIncome.BackgroundColor = Color.White;
            dgvIncome.GridColor = Color.LightGray;
            dgvIncome.RowTemplate.Height = 32;
            dgvIncome.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        }

        private void frm_IncomeStatement_Load(object sender, EventArgs e)
        {
            AdjustDataGridViewSize();
        }

        private void frm_IncomeStatement_Resize(object sender, EventArgs e)
        {
            AdjustDataGridViewSize();
        }

        private void AdjustDataGridViewSize()
        {
            if (dgvIncome != null && this.IsHandleCreated && !this.IsDisposed)
            {
                try
                {
                    int topArea = GetTopControlsHeight();
                    int bottomArea = GetBottomControlsHeight();

                    int x = 10;
                    int y = topArea;
                    int width = Math.Max(100, this.ClientSize.Width - 20);
                    int height = Math.Max(100, this.ClientSize.Height - topArea - bottomArea - 30);

                    dgvIncome.Location = new Point(x, y);
                    dgvIncome.Size = new Size(width, height);

                    if (dgvIncome.Columns.Count > 0)
                    {
                        AdjustColumnWidths();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error in AdjustDataGridViewSize: {ex.Message}");
                }
            }
        }

        private int GetTopControlsHeight()
        {
            int maxBottom = 0;
            if (dtpFrom != null) maxBottom = Math.Max(maxBottom, dtpFrom.Bottom);
            if (dtpTo != null) maxBottom = Math.Max(maxBottom, dtpTo.Bottom);
            if (btnShow != null) maxBottom = Math.Max(maxBottom, btnShow.Bottom);
            if (label1 != null) maxBottom = Math.Max(maxBottom, label1.Bottom);
            return maxBottom + 20;
        }

        private int GetBottomControlsHeight()
        {
            int bottomHeight = 120;

            if (lblNetIncome != null && lblTotalRevenue != null && lblTotalExpenses != null)
            {
                int topOfBottomControls = Math.Min(
                    Math.Min(lblTotalRevenue.Top, lblTotalExpenses.Top),
                    lblNetIncome.Top
                );
                bottomHeight = this.ClientSize.Height - topOfBottomControls + 40;
            }

            return bottomHeight;
        }

        private void AdjustColumnWidths()
        {
            if (dgvIncome.Width > 0)
            {
                int totalWidth = dgvIncome.Width - 20;
                dgvIncome.Columns["القسم"].Width = (int)(totalWidth * 0.25);
                dgvIncome.Columns["البند"].Width = (int)(totalWidth * 0.50);
                dgvIncome.Columns["المبلغ"].Width = (int)(totalWidth * 0.25);
            }
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                // تحقق من البيانات أولاً
                VerifyDataAfterFix();

                // ثم اعرض قائمة الدخل
                LoadIncomeStatement();

                MessageBox.Show("تم التصحيح بنجاح!", "نجاح");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ");
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private bool CheckDatabaseConnection()
        {
            try
            {
                string testQuery = "SELECT 1";
                DataTable result = db.readData(testQuery, "");
                return result.Rows.Count > 0;
            }
            catch
            {
                return false;
            }
        }

        private void LoadIncomeStatement()
        {
            string fromDate = dtpFrom.Value.ToString("yyyy/MM/dd");
            string toDate = dtpTo.Value.ToString("yyyy/MM/dd");

            DataTable incomeStatement = GenerateIncomeStatement(fromDate, toDate);
            DisplayFormattedIncomeStatement(incomeStatement);
            CalculateAndDisplayTotals(incomeStatement);
        }

        private DataTable GenerateIncomeStatement(string fromDate, string toDate)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("القسم", typeof(string));
            dt.Columns.Add("البند", typeof(string));
            dt.Columns.Add("المبلغ", typeof(decimal));

            decimal netSales = GetNetSales(fromDate, toDate);
            dt.Rows.Add("الإيرادات", "صافي المبيعات", netSales);

            decimal netPurchases = GetNetPurchases(fromDate, toDate);
            dt.Rows.Add("تكلفة المبيعات", "صافي المشتريات", netPurchases);

            decimal grossProfit = netSales - netPurchases;
            dt.Rows.Add("الربح الإجمالي", "إجمالي الربح (الخسارة)", grossProfit);

            AddOperatingExpenses(dt, fromDate, toDate);

            decimal totalOperatingExpenses = GetTotalOperatingExpenses(fromDate, toDate);
            decimal netIncome = grossProfit - totalOperatingExpenses;
            dt.Rows.Add("النتيجة النهائية", "صافي الدخل (الخسارة)", netIncome);

            return dt;
        }

        private decimal GetNetSales(string fromDate, string toDate)
        {
            string query = $@"
                SELECT 
                    ISNULL(SUM(CASE 
                        WHEN A.Acc_No = 5002 THEN JDD.Acc_Credit 
                        WHEN A.Acc_No = 311001 THEN -JDD.Acc_Debit 
                        ELSE 0 
                    END), 0) as NetSales
                FROM Tbl_Account A
                INNER JOIN Tbl_Jornal_Detailes JDD ON A.Acc_No = JDD.Acc_No
                INNER JOIN Tbl_Jornal J ON JDD.J_No = J.J_No
                WHERE (A.Acc_No = 5002 OR A.Acc_No = 311001)
                AND J.J_Date BETWEEN '{fromDate}' AND '{toDate}'";

            return ExecuteScalar(query, "NetSales");
        }
        public void VerifyDataAfterFix()
        {
            string fromDate = "2025/01/01";
            string toDate = DateTime.Now.ToString("yyyy/MM/dd");

            string verifyQuery = $@"
        SELECT 
            Acc_No,
            Acc_Name,
            SUM(Acc_Debit) as Total_Debit,
            SUM(Acc_Credit) as Total_Credit
        FROM Tbl_Jornal_Detailes 
        WHERE J_No IN (SELECT J_No FROM Tbl_Jornal WHERE J_Date BETWEEN '{fromDate}' AND '{toDate}')
        AND Acc_No IN (5001, 41104, 31101)
        GROUP BY Acc_No, Acc_Name";

            DataTable verifyData = db.readData(verifyQuery, "");

            string message = "البيانات بعد التصحيح:\n\n";
            foreach (DataRow row in verifyData.Rows)
            {
                message += $"{row["Acc_No"]} - {row["Acc_Name"]}: مدين {row["Total_Debit"]} | دائن {row["Total_Credit"]}\n";
            }

            MessageBox.Show(message, "تأكيد البيانات", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private decimal GetNetPurchases(string fromDate, string toDate)
        {
            string query = $@"
        SELECT 
            ISNULL(SUM(
                CASE 
                    WHEN Acc_No = 5001 THEN Acc_Debit      -- المشتريات (مدين)
                    WHEN Acc_No = 41104 THEN -Acc_Credit   -- الحسم المكتسب (نطرحه)
                    ELSE 0 
                END
            ), 0) as NetPurchases
        FROM Tbl_Jornal_Detailes 
        WHERE J_No IN (SELECT J_No FROM Tbl_Jornal WHERE J_Date BETWEEN '{fromDate}' AND '{toDate}')
        AND Acc_No IN (5001, 41104)";

            return ExecuteScalar(query, "NetPurchases");
        }

        private void AddOperatingExpenses(DataTable dt, string fromDate, string toDate)
        {
            string query = $@"
                SELECT 
                    A.Acc_Aname,
                    ISNULL(SUM(JDD.Acc_Debit), 0) as Amount
                FROM Tbl_Account A
                INNER JOIN Tbl_Jornal_Detailes JDD ON A.Acc_No = JDD.Acc_No
                INNER JOIN Tbl_Jornal J ON JDD.J_No = J.J_No
                WHERE A.Acc_No LIKE '3%'
                AND J.J_Date BETWEEN '{fromDate}' AND '{toDate}'
                GROUP BY A.Acc_Aname
                HAVING ISNULL(SUM(JDD.Acc_Debit), 0) > 0
                ORDER BY Amount DESC";

            DataTable expenses = db.readData(query, "");
            foreach (DataRow row in expenses.Rows)
            {
                dt.Rows.Add("المصروفات التشغيلية", row["Acc_Aname"], row["Amount"]);
            }

            decimal totalExpenses = GetTotalOperatingExpenses(fromDate, toDate);
            dt.Rows.Add("المصروفات التشغيلية", "إجمالي المصروفات التشغيلية", totalExpenses);
        }

        private decimal GetTotalOperatingExpenses(string fromDate, string toDate)
        {
            string query = $@"
                SELECT ISNULL(SUM(JDD.Acc_Debit), 0) as TotalExpenses
                FROM Tbl_Jornal_Detailes JDD
                INNER JOIN Tbl_Jornal J ON JDD.J_No = J.J_No
                INNER JOIN Tbl_Account A ON JDD.Acc_No = A.Acc_No
                WHERE A.Acc_No LIKE '3%'
                AND J.J_Date BETWEEN '{fromDate}' AND '{toDate}'";

            return ExecuteScalar(query, "TotalExpenses");
        }

        private decimal ExecuteScalar(string query, string columnName)
        {
            try
            {
                DataTable dt = db.readData(query, "");
                if (dt.Rows.Count > 0 && dt.Rows[0][columnName] != DBNull.Value)
                {
                    decimal result = Convert.ToDecimal(dt.Rows[0][columnName]);
                    System.Diagnostics.Debug.WriteLine($"{columnName}: {result}");
                    return result;
                }
                return 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"خطأ في حساب {columnName}: {ex.Message}");
                return 0;
            }
        }

        private void DisplayFormattedIncomeStatement(DataTable data)
        {
            try
            {
                dgvIncome.SuspendLayout();

                dgvIncome.DataSource = null;
                dgvIncome.DataSource = data;

                dgvIncome.Columns["القسم"].HeaderText = "القسم";
                dgvIncome.Columns["البند"].HeaderText = "البند";
                dgvIncome.Columns["المبلغ"].HeaderText = "المبلغ (د.أ)";

                dgvIncome.Columns["المبلغ"].DefaultCellStyle.Format = "N2";
                dgvIncome.Columns["المبلغ"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvIncome.Columns["القسم"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvIncome.Columns["البند"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                dgvIncome.ColumnHeadersDefaultCellStyle.Font = new Font("Noto Kufi Arabic", 10, FontStyle.Bold);
                dgvIncome.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvIncome.ColumnHeadersDefaultCellStyle.BackColor = Color.SteelBlue;
                dgvIncome.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgvIncome.EnableHeadersVisualStyles = false;

                dgvIncome.ColumnHeadersHeight = 35;

                AdjustColumnWidths();
                FormatDataGridRows();

                dgvIncome.ResumeLayout();
                dgvIncome.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في عرض البيانات: {ex.Message}", "خطأ");
            }
        }

        private void FormatDataGridRows()
        {
            dgvIncome.RowPrePaint += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < dgvIncome.Rows.Count)
                {
                    var row = dgvIncome.Rows[e.RowIndex];
                    string section = row.Cells["القسم"].Value?.ToString();
                    string item = row.Cells["البند"].Value?.ToString();

                    if (section == "الإيرادات")
                    {
                        row.DefaultCellStyle.ForeColor = Color.DarkGreen;
                        row.DefaultCellStyle.Font = new Font("Noto Kufi Arabic", 9, FontStyle.Regular);
                        row.DefaultCellStyle.BackColor = Color.White;
                    }
                    else if (section == "تكلفة المبيعات" || section == "المصروفات التشغيلية")
                    {
                        row.DefaultCellStyle.ForeColor = Color.DarkRed;
                        row.DefaultCellStyle.Font = new Font("Noto Kufi Arabic", 9, FontStyle.Regular);
                        row.DefaultCellStyle.BackColor = Color.White;
                    }
                    else if (section == "الربح الإجمالي" || section == "النتيجة النهائية")
                    {
                        row.DefaultCellStyle.Font = new Font("Noto Kufi Arabic", 10, FontStyle.Bold);
                        row.DefaultCellStyle.BackColor = Color.LightYellow;

                        if (item.Contains("خسارة"))
                        {
                            row.DefaultCellStyle.ForeColor = Color.Red;
                        }
                        else
                        {
                            row.DefaultCellStyle.ForeColor = Color.DarkGreen;
                        }
                    }
                }
            };
        }

        private void CalculateAndDisplayTotals(DataTable data)
        {
            decimal totalRevenue = 0;
            decimal totalExpenses = 0;
            decimal netIncome = 0;

            foreach (DataRow row in data.Rows)
            {
                string section = row["القسم"].ToString();
                string item = row["البند"].ToString();
                decimal amount = Convert.ToDecimal(row["المبلغ"]);

                if (section == "الإيرادات" && item == "صافي المبيعات")
                    totalRevenue = Math.Max(0, amount);
                else if (section == "المصروفات التشغيلية" && item == "إجمالي المصروفات التشغيلية")
                    totalExpenses = Math.Abs(amount);
                else if (section == "النتيجة النهائية" && item.Contains("صافي الدخل"))
                    netIncome = amount;
            }

            lblTotalRevenue.Text = $"إجمالي الإيرادات: {totalRevenue:N2} د.أ";
            lblTotalExpenses.Text = $"إجمالي المصروفات: {totalExpenses:N2} د.أ";
            lblNetIncome.Text = $"صافي الدخل: {netIncome:N2} د.أ";

            lblTotalRevenue.Font = new Font("Noto Kufi Arabic", 10, FontStyle.Bold);
            lblTotalExpenses.Font = new Font("Noto Kufi Arabic", 10, FontStyle.Bold);
            lblNetIncome.Font = new Font("Noto Kufi Arabic", 11, FontStyle.Bold);

            lblNetIncome.ForeColor = netIncome >= 0 ? Color.DarkGreen : Color.Red;

            if (netIncome < 0)
                lblNetIncome.Text += " ⚠️ خسارة";
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvIncome.Rows.Count == 0)
                {
                    MessageBox.Show("لا توجد بيانات للطباعة", "تحذير",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("سيتم تنفيذ الطباعة هنا", "طباعة",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في الطباعة: {ex.Message}", "خطأ");
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvIncome.Rows.Count == 0)
                {
                    MessageBox.Show("لا توجد بيانات للتصدير", "تحذير",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("سيتم تنفيذ التصدير هنا", "تصدير Excel",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في التصدير: {ex.Message}", "خطأ");
            }
        }
    }
}