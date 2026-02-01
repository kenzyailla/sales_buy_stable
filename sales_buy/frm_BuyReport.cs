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
using System.Data.SqlClient;

namespace sales_buy
{
    public partial class frm_BuyReport : DevExpress.XtraEditors.XtraForm
    {
        public frm_BuyReport()
        {
            InitializeComponent();
            CustomizeDataGridView(dgv16);
            FormatTotalTextBoxes();
            dgv1.DoubleClick += (s, e) => ExpandGrid(dgv1);
            dgv16.DoubleClick += (s, e) => ExpandGrid(dgv16);
            dgv0.DoubleClick += (s, e) => ExpandGrid(dgv0);
            dgv4.DoubleClick += (s, e) => ExpandGrid(dgv4);


        }
        database db = new database();
        DataTable tbl = new DataTable();

        private void CustomizeDataGridView(DataGridView dgv)
        {
            // الخلفية العامة
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;

            // رؤوس الأعمدة
            dgv.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#0078D7");
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Noto Kufi Arabic", 10, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersHeight = 35;

            // خطوط الصفوف
            dgv.RowTemplate.Height = 30;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#f0f8ff");
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.Black;
            dgv.DefaultCellStyle.Font = new Font("Noto Kufi Arabic", 10);
            dgv.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#ADD8E6");
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;

            // محاذاة الأعمدة
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            // خيارات إضافية
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // إظهار خطوط الشبكة بلون فاتح
            dgv.GridColor = ColorTranslator.FromHtml("#e0e0e0");
        }
        public void fillitem()
        {
            cbxsup.DataSource = db.readData("select * from Products", "");
            cbxsup.DisplayMember = "Pro_Name";
            cbxsup.ValueMember = "Pro_ID";

        }
        public void kolhom()
        {
            cbxsup.DataSource = db.readData("select * from Kolhom", "");
            cbxsup.DisplayMember = "Kol_Name";
            cbxsup.ValueMember = "Kol_ID";

        }
        public void fillsup()
        {
            cbxsup.DataSource = db.readData("select * from Supplierse", "");
            cbxsup.DisplayMember = "Sup_Name";
            cbxsup.ValueMember = "Sup_ID";


        }
        private void frm_BuyReport_Load(object sender, EventArgs e)
        {

            try
            {
                // تحديد التاريخ الافتراضي
                dtpangel.Text = "2023-01-01";

                // استعلام البيانات (بسنة 2023 مثلاً)
                string query = @"
        SELECT 
            [Order_ID] as 'رقم الفاتورة',
            Kolhom.Kol_Name as 'اسم المورد',
            Products.Pro_Name as 'الصنف',
            [Date] as 'التاريخ',
            [Buy_Detalies].[Qty] as 'الكمية',
            [Unit_Name] as 'الوحدة',
            [price] as 'السعر',
            [Buy_Detalies].[tax_Value] as 'الضريبة',
            [Price _Tax] as 'السعر بعد الضريبة',
            [total] as 'المجموع',
            [Totalorder] as 'الاجمالي',
            [discount] as 'الخصم',
            [User_Name] as 'اسم المستخدم'
        FROM [dbo].[Buy_Detalies]
        INNER JOIN Kolhom ON Buy_Detalies.Sup_ID = Kolhom.Kol_ID
        INNER JOIN Products ON Buy_Detalies.Pro_ID = Products.Pro_ID
        
         WHERE[Date] >= @fromDate AND[Date] <= @toDate";
        var prms = new List<SqlParameter>
{
    new SqlParameter("@fromDate", SqlDbType.Date)
    {
        Value = new DateTime(2023, 1, 1)
    },
    new SqlParameter("@toDate", SqlDbType.Date)
    {
        Value = new DateTime(2023, 12, 31)
    }
};

                // جلب البيانات
                var sw = new System.Diagnostics.Stopwatch();
                sw.Start();

                tbl = db.ReadDataSafe(query, prms);
                dgv16.DataSource = tbl;

                sw.Stop();
                MessageBox.Show("وقت جلب البيانات + تعبئة الجدول: " + sw.ElapsedMilliseconds + " ms");

                // حساب الإجمالي من SQL مباشرة
                DataTable tblTotal = db.readData(
                    "SELECT ISNULL(SUM([Totalorder]),0) FROM [dbo].[Buy_Detalies] WHERE [Date] >= '2023-01-01' AND [Date] <= '2023-12-31'",
                    "");

                if (tblTotal.Rows.Count > 0)
                {
                    textBox1.Text = Math.Round(Convert.ToDecimal(tblTotal.Rows[0][0]), 2).ToString();
                }

                // استدعاء الدوال الأخرى
                fillitem();
                kolhom();
                fillsup();
              


            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message);
            }
        }
        private void HideSummaryControls(bool hide)
        {
            // عناصر البحث
            txtsearshinvoic.Visible = !hide;
            simpleButton3.Visible = !hide;

            // عناصر الضريبة والمجاميع
            L16.Visible = !hide;
            txtdgAll.Visible = !hide;
            txtdgtAll.Visible = !hide;
            txtdgafterAll.Visible = !hide;

            L4.Visible = !hide;
            txtdg16.Visible = !hide;
            txtdgt16.Visible = !hide;
            txtdgafter16.Visible = !hide;

            L1.Visible = !hide;
            txtdg4.Visible = !hide;
            txtdgt4.Visible = !hide;
            txtdgafter4.Visible = !hide;

            L0.Visible = !hide;
            txtdg1.Visible = !hide;
            txtdgt1.Visible = !hide;
            txtdgafter1.Visible = !hide;

            txtdg0.Visible = !hide;
            txtdgt0.Visible = !hide;
            txtdgafter0.Visible = !hide;
            label5.Visible = !hide;
            button1.Visible = !hide;
            btnAdd.Visible = !hide;
            textBox1.Visible = !hide;
        }
        private void RestoreLayout()
        {
            // إظهار كل عناصر المجاميع
            HideSummaryControls(false);

            // إعادة جميع الداتا جريد
            dgv1.Visible = true;
            dgv16.Visible = true;
            dgv0.Visible = true;
            dgv4.Visible = true;

            dgv1.Dock = DockStyle.None;
            dgv16.Dock = DockStyle.None;
            dgv0.Dock = DockStyle.None;
            dgv4.Dock = DockStyle.None;

            // إخفاء زر الرجوع
            btnBack.Visible = false;
        }

        private void ExpandGrid(DataGridView selectedGrid)
        {
            // إخفاء كل الـ DataGridView الأخرى
            dgv1.Visible = false;
            dgv16.Visible = false;
            dgv0.Visible = false;
            dgv4.Visible = false;

            // إخفاء بقية العناصر
            HideSummaryControls(true);

            // تكبير الداتا جريد المطلوبة
            selectedGrid.Visible = true;
            selectedGrid.Dock = DockStyle.Fill;
            // إظهار زر الرجوع
            btnBack.Visible = true;
        }

        private void cbxitem_KeyDown(object sender, KeyEventArgs e)
        {
            frm_Namesearsh frm = new frm_Namesearsh();
            if (e.KeyCode == Keys.Enter)
            {
                frm.txt_searsh.Text = cbxsup.Text;
                frm.ShowDialog();
                if (frm.isok == true)
                {
                    cbxsup.Text = frm.dgvsearsh.CurrentRow.Cells[0].Value.ToString();
                }
            }
        }

        private void txtbarcod_KeyDown(object sender, KeyEventArgs e)
        {
            frm_searshItem frm = new frm_searshItem();
            if (e.KeyCode == Keys.Enter)
            {
                frm.txtfind.Text = txtbarcod.Text;
                frm.ShowDialog();
                if (frm.isok == true)
                {
                    txtbarcod.Text = frm.dgvsearsh.CurrentRow.Cells[0].Value.ToString();
                }
            }
        }

        private void txtbarcod_TextChanged(object sender, EventArgs e)
        {

            string date1;
            string date2;
            date1 = dtpangel.Value.ToString("yyyy/MM/dd");
            date2 = dtpto.Value.ToString("yyyy/MM/dd");
            //tbl.Clear();
            //tbl = db.readData("SELECT [Order_ID]as'رقم الفاتورة',Kolhom.Kol_Name as'اسم المورد',Products.Pro_Name as'الصنف',[Date]as'التاريخ',[Buy_Detalies].[Qty]as'الكمية',[Unit_Name]as'الوحدة',[price]as'السعر',[Buy_Detalies].[tax_Value]as'الضريبة',[Price _Tax]as'السعر بعد الضريبة',[total]as'المجموع'FROM [dbo].[Buy_Detalies],Kolhom ,Products where Buy_Detalies.Pro_ID =Products.Pro_ID and Buy_Detalies.Sup_ID=Kolhom.Kol_ID and Products.Pro_Name=N'" + txtbarcod.Text + "'and  convert(date,Date, 111)between '" + date1 + "' and '" + date2 + "' ", "");
            //dgv16.DataSource = tbl;
            string query = @"
SELECT 
    d.Order_ID       AS N'رقم الفاتورة',
    k.Kol_Name       AS N'اسم المورد',
    p.Pro_Name       AS N'الصنف',
    d.[Date]         AS N'التاريخ',
    d.Qty            AS N'الكمية',
    d.Unit_Name      AS N'الوحدة',
    d.price          AS N'السعر',
    d.tax_Value      AS N'الضريبة',
    d.[Price _Tax]   AS N'السعر بعد الضريبة',
    d.total          AS N'المجموع'
FROM Buy_Detalies d
INNER JOIN Products p ON d.Pro_ID = p.Pro_ID
INNER JOIN Kolhom  k ON d.Sup_ID = k.Kol_ID
WHERE p.Pro_Name = @proName
  AND d.[Date] >= @fromDate
  AND d.[Date] <= @toDate";

            var prms = new List<SqlParameter>
{
    new SqlParameter("@proName", SqlDbType.NVarChar, 250)
    {
        Value = txtbarcod.Text.Trim()
    },
    new SqlParameter("@fromDate", SqlDbType.Date)
    {
        Value = Convert.ToDateTime(date1)
        // أو dtpFrom.Value.Date
    },
    new SqlParameter("@toDate", SqlDbType.Date)
    {
        Value = Convert.ToDateTime(date2)
        // أو dtpTo.Value.Date
    }
};
            tbl = db.ReadDataSafe(query, prms);
            dgv16.DataSource = tbl;

            if (dgv16.Columns.Count > 0)
            {
                // جعل عمود التاريخ أول شيء
                dgv16.Columns["التاريخ"].DisplayIndex = 0;
                dgv16.Columns["التاريخ"].Width = 90;
                dgv16.Columns["رقم الفاتورة"].Width = 80;
                dgv16.Columns["اسم المورد"].Width = 200;
                dgv16.Columns["الصنف"].Width = 275;
                dgv16.Columns["الكمية"].Width = 70;
                dgv16.Columns["الوحدة"].Width = 70;
                dgv16.Columns["السعر"].Width = 80;
                dgv16.Columns["الضريبة"].Width = 80;
                dgv16.Columns["السعر بعد الضريبة"].Width = 80;

                dgv16.Columns["المجموع"].Width = 90;


            }


            // محاذاة كل الأعمدة مركزية
            foreach (DataGridViewColumn col in dgv16.Columns)
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            decimal toto = 0, aftertax = 0;
            for (int i = 0; i <= dgv16.Rows.Count - 1; i++)
            {
                toto += Convert.ToDecimal(dgv16.Rows[i].Cells[4].Value);
                aftertax += Convert.ToDecimal(dgv16.Rows[i].Cells[4].Value) * Convert.ToDecimal(dgv16.Rows[i].Cells[8].Value);

            }
           
            textBox1.Text = Math.Round(aftertax, 2).ToString();
        }

        private void cbxsup_SelectedIndexChanged(object sender, EventArgs e)
        {
            string date1;
            string date2;
            date1 = dtpangel.Value.ToString("yyyy-MM-dd");
            date2 = dtpto.Value.ToString("yyyy-MM-dd");
            tbl.Clear();

            //tbl = db.readData("SELECT [Order_ID]as'رقم الفاتورة',Products.Pro_Name as'الصنف',[Date]as'التاريخ',[Buy_Detalies].[Qty]as'الكمية',[Unit_Name]as'الوحدة',[price]as'السعر',[Buy_Detalies].[tax_Value]as'الضريبة',[Price _Tax]as'السعر بعد الضريبة',[total]as'المجموع',[Totalorder]as'الاجمالي' FROM [dbo].[Buy_Detalies],Kolhom ,Products where Buy_Detalies.Pro_ID =Products.Pro_ID and Buy_Detalies.Sup_ID=Kolhom.Kol_ID and Kolhom.Kol_Name=N'" + cbxsup.Text + "'and  convert(date,Date, 111 )between '" + date1 + "' and '" + date2 + "' ", "");
            //dgv16.DataSource = tbl;
            string query = @"
SELECT
    d.Order_ID        AS N'رقم الفاتورة',
    p.Pro_Name        AS N'الصنف',
    d.[Date]          AS N'التاريخ',
    d.Qty             AS N'الكمية',
    d.Unit_Name       AS N'الوحدة',
    d.price           AS N'السعر',
    d.tax_Value       AS N'الضريبة',
    d.[Price _Tax]    AS N'السعر بعد الضريبة',
    d.total           AS N'المجموع',
    d.Totalorder      AS N'الاجمالي'
FROM [dbo].[Buy_Detalies] d
INNER JOIN Kolhom   k ON d.Sup_ID = k.Kol_ID
INNER JOIN Products p ON d.Pro_ID = p.Pro_ID
WHERE k.Kol_Name = @supName
  AND d.[Date] >= @fromDate
  AND d.[Date] <= @toDate";

            var prms = new List<SqlParameter>
{
    new SqlParameter("@supName", SqlDbType.NVarChar, 250)
    {
        Value = cbxsup.Text.Trim()
    },
    new SqlParameter("@fromDate", SqlDbType.Date)
    {
        Value = dtpangel.Value.Date
    },
    new SqlParameter("@toDate", SqlDbType.Date)
    {
        Value = dtpto.Value.Date
    }
};

            tbl = db.ReadDataSafe(query, prms);
            dgv16.DataSource = tbl;


            if (tbl.Rows.Count > 0)
            {
                dgv16.DataSource = tbl;


            }
            decimal total = 0;
            for (int i = 0; i <= dgv16.Rows.Count - 1; i++)
            {
                total += Convert.ToDecimal(dgv16.Rows[i].Cells[8].Value);
            }
            textBox1.Text = Math.Round(total, 2).ToString();

            if (dgv16.Columns.Count > 0)
            {
                // جعل عمود التاريخ أول شيء
                dgv16.Columns["التاريخ"].DisplayIndex = 0;
                dgv16.Columns["التاريخ"].Width = 100;
                dgv16.Columns["رقم الفاتورة"].Width = 80;
                //dgvBuy.Columns["اسم المورد"].Width = 250;
                dgv16.Columns["الصنف"].Width = 300;
                dgv16.Columns["الكمية"].Width = 70;
                dgv16.Columns["الوحدة"].Width = 70;
                dgv16.Columns["السعر"].Width = 80;
                dgv16.Columns["الضريبة"].Width = 80;
                dgv16.Columns["السعر بعد الضريبة"].Width = 80;

                dgv16.Columns["المجموع"].Width = 100;

            }
            // محاذاة كل الأعمدة مركزية
            foreach (DataGridViewColumn col in dgv16.Columns)
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }
        private void txtsearshinvoic_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (e.KeyChar == (char)13) // عند الضغط على Enter
            {
                string input = txtsearshinvoic.Text.Trim();

                if (!string.IsNullOrEmpty(input))
                {
                    if (int.TryParse(input, out int invoiceId))
                    {
                        // استعلام الفاتورة الواحدة
                        string query = $@"
                SELECT 
                    [Order_ID] as 'رقم الفاتورة',
                    Kolhom.Kol_Name as 'اسم المورد',
                    Products.Pro_Name as 'الصنف',
                    [Date] as 'التاريخ',
                    [Buy_Detalies].[Qty] as 'الكمية',
                    [Unit_Name] as 'الوحدة',
                    [price] as 'السعر',
                    [Buy_Detalies].[tax_Value] as 'الضريبة',
                    [Price _Tax] as 'السعر بعد الضريبة',
                    [total] as 'المجموع',
                    [Totalorder] as 'الاجمالي'
                   
                FROM [dbo].[Buy_Detalies]
                LEFT JOIN Kolhom ON Buy_Detalies.Sup_ID = Kolhom.Kol_ID
                LEFT JOIN Products ON Buy_Detalies.Pro_ID = Products.Pro_ID
                WHERE Order_ID = {invoiceId}
                ";

                        tbl = db.readData(query, "");

                        // مسح البيانات السابقة قبل عرض الفاتورة الجديدة
                        dgv16.DataSource = null;
                        dgv16.Rows.Clear();

                        if (tbl.Rows.Count > 0)
                        {
                            dgv16.DataSource = tbl;


                            if (dgv16.Columns.Count > 0)
                            {
                                // جعل عمود التاريخ أول شيء
                                dgv16.Columns["التاريخ"].DisplayIndex = 0;
                                dgv16.Columns["التاريخ"].Width = 80;
                                dgv16.Columns["رقم الفاتورة"].Width = 75;
                                dgv16.Columns["اسم المورد"].Width = 120;
                                dgv16.Columns["الصنف"].Width = 100;
                                dgv16.Columns["الكمية"].Width = 70;
                                dgv16.Columns["الوحدة"].Width = 70;
                                dgv16.Columns["السعر"].Width = 75;
                                dgv16.Columns["الضريبة"].Width = 75;
                                dgv16.Columns["السعر بعد الضريبة"].Width = 75;

                                dgv16.Columns["المجموع"].Width = 80;

                            }
                            // محاذاة كل الأعمدة مركزية
                            foreach (DataGridViewColumn col in dgv16.Columns)
                            {
                                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                            }


                        }
                        else
                        {
                            MessageBox.Show("رقم الفاتورة غير موجود."); return;
                        }

                        // مسح التكست بعد البحث (اختياري)
                        txtsearshinvoic.Clear();
                    }
                    else
                    {
                        MessageBox.Show("الرجاء إدخال رقم فاتورة صحيح.");
                    }
                }
                textBox1.Text = (dgv16.CurrentRow.Cells[10].Value).ToString();
            }

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = @"
SELECT 
    Kolhom.Kol_Name AS [اسم المورد],
    COUNT(Order_ID) AS [عدد الفواتير المشتراه],
    SUM(ISNULL(total, 0)) AS [مجموع قيمة المشتريات بعد الضريبة]
FROM Buy_Detalies
INNER JOIN Kolhom ON Kolhom.Kol_ID = Buy_Detalies.Sup_ID 
GROUP BY Kolhom.Kol_ID, Kolhom.Kol_Name
ORDER BY SUM(total) DESC";

                // استخدم جدول مؤقت أولاً
                DataTable tempTable = db.readData(sql, "");

                // تحقق من البيانات مباشرة من الاستعلام
                if (tempTable.Rows.Count > 0)
                {
                    string firstRow = $"أول صف - المورد: {tempTable.Rows[0][0]}, الفواتير: {tempTable.Rows[0][1]}, المجموع: {tempTable.Rows[0][2]}";
                    MessageBox.Show(firstRow);
                }

                // انسخ البيانات إلى الجدول الرئيسي
                tbl.Clear();
                tbl = tempTable.Copy();

                dgv16.DataSource = null;
                dgv16.DataSource = tbl;

                // احسب المجموع من الجدول المعروض
                decimal totalAll = 0m;
                for (int i = 0; i < dgv16.Rows.Count; i++)
                {
                    if (dgv16.Rows[i].Cells[2].Value != null)
                    {
                        if (decimal.TryParse(dgv16.Rows[i].Cells[2].Value.ToString(), out decimal cellValue))
                        {
                            totalAll += cellValue;
                        }
                    }
                }

                textBox1.Text = Math.Round(totalAll, 2).ToString("0.##");

                MessageBox.Show($"تم حساب المجموع: {totalAll}");

            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
 
      private void Cbxsup_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }
      
private void CheckDifference()
        {
            string testSupplier = "اسم المورد للتجربة"; // ضع اسم مورد للاختبار

            // استعلام الدالة الأولى
            string sql1 = $@"
WITH per_invoice AS (
    SELECT 
        bd.Sup_ID,
        bd.Order_ID,
        MAX(CAST(bd.total AS DECIMAL(18,3))) AS invoice_total
    FROM Buy_Detalies bd
    WHERE bd.total > 0
    GROUP BY bd.Sup_ID, bd.Order_ID
)
SELECT SUM(per_invoice.invoice_total) AS FirstMethodTotal
FROM per_invoice
INNER JOIN Kolhom k ON per_invoice.Sup_ID = k.Kol_ID
WHERE k.Kol_Name = N'{testSupplier}'";

            // استعلام الدالة الثانية
            string sql2 = $@"
SELECT SUM(bd.total) AS SecondMethodTotal
FROM Buy_Detalies bd
INNER JOIN Kolhom k ON bd.Sup_ID = k.Kol_ID
WHERE k.Kol_Name = N'{testSupplier}'";

            DataTable result1 = db.readData(sql1, "");
            DataTable result2 = db.readData(sql2, "");

            decimal total1 = result1.Rows[0][0] != DBNull.Value ? Convert.ToDecimal(result1.Rows[0][0]) : 0;
            decimal total2 = result2.Rows[0][0] != DBNull.Value ? Convert.ToDecimal(result2.Rows[0][0]) : 0;

            MessageBox.Show($"الطريقة الأولى: {total1}\nالطريقة الثانية: {total2}\nالفرق: {Math.Abs(total1 - total2)}");
        }
     
private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string sql = @"
SELECT 
    Kolhom.Kol_Name AS [اسم المورد],
    COUNT(Order_ID) AS [عدد الفواتير المشتراه],
    SUM(ISNULL(total, 0)) AS [مجموع قيمة المشتريات بعد الضريبة]
FROM Buy_Detalies
INNER JOIN Kolhom ON Kolhom.Kol_ID = Buy_Detalies.Sup_ID 
GROUP BY Kolhom.Kol_ID, Kolhom.Kol_Name
ORDER BY SUM(total) DESC";

                // استخدم جدول مؤقت أولاً
                DataTable tempTable = db.readData(sql, "");

                // تحقق من البيانات مباشرة من الاستعلام
                if (tempTable.Rows.Count > 0)
                {
                    string firstRow = $"أول صف - المورد: {tempTable.Rows[0][0]}, الفواتير: {tempTable.Rows[0][1]}, المجموع: {tempTable.Rows[0][2]}";
                    MessageBox.Show(firstRow);
                }

                // انسخ البيانات إلى الجدول الرئيسي
                tbl.Clear();
                tbl = tempTable.Copy();

                dgv16.DataSource = null;
                dgv16.DataSource = tbl;

                // احسب المجموع من الجدول المعروض
                decimal totalAll = 0m;
                for (int i = 0; i < dgv16.Rows.Count; i++)
                {
                    if (dgv16.Rows[i].Cells[2].Value != null)
                    {
                        if (decimal.TryParse(dgv16.Rows[i].Cells[2].Value.ToString(), out decimal cellValue))
                        {
                            totalAll += cellValue;
                        }
                    }
                }

                textBox1.Text = Math.Round(totalAll, 2).ToString("0.##");

                MessageBox.Show($"تم حساب المجموع: {totalAll}");

            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
 
      




        private void dgvBuy_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //int row = 0;
            //frm_BuyUpdate ft = new frm_BuyUpdate();
            //decimal k_ = 0;
            //k_ = Convert.ToDecimal(dgvBuy.CurrentRow.Cells[0].Value);

            //ft.txtId.Text = k_.ToString();
            //if (ft.txtId.Text == k_.ToString())
            //{
            //    ft.kmm();
            //    ft.ShowDialog();
            //}

            if (e.RowIndex < 0) return;

            // فقط تحديد الصف بدون أي عمليات أخرى
            dgv16.ClearSelection();
            dgv16.Rows[e.RowIndex].Selected = true;

        }

        private void cbxsup_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            string date1;
            string date2;
            date1 = dtpangel.Value.ToString("yyyy-MM-dd");
            date2 = dtpto.Value.ToString("yyyy-MM-dd");
            tbl.Clear();

            // تغيير Totalorder إلى total
            tbl = db.readData(@"SELECT [Order_ID]as'رقم الفاتورة',Products.Pro_Name as'الصنف',[Date]as'التاريخ',
                       [Buy_Detalies].[Qty]as'الكمية',[Unit_Name]as'الوحدة',[price]as'السعر',
                       [Buy_Detalies].[tax_Value]as'الضريبة',[Price _Tax]as'السعر بعد الضريبة',
                       [total]as'المجموع'  -- استخدام total بدل Totalorder
                       FROM [dbo].[Buy_Detalies],Kolhom ,Products 
                       WHERE Buy_Detalies.Pro_ID = Products.Pro_ID 
                       AND Buy_Detalies.Sup_ID = Kolhom.Kol_ID 
                       AND Kolhom.Kol_Name = N'" + cbxsup.Text +
                               "' AND convert(date,Date, 111) between '" + date1 + "' and '" + date2 + "'", "");

            dgv16.DataSource = tbl;

            if (tbl.Rows.Count > 0)
            {
                dgv16.DataSource = tbl;
            }

            decimal total = 0;
            for (int i = 0; i <= dgv16.Rows.Count - 1; i++)
            {
                // تغيير الخلية من 9 إلى 8 لأننا أزلنا Totalorder
                total += Convert.ToDecimal(dgv16.Rows[i].Cells[8].Value);
            }
            textBox1.Text = Math.Round(total, 2).ToString();
            if (dgv16.Columns.Count > 0)
            {
                // جعل عمود التاريخ أول شيء
                dgv16.Columns["التاريخ"].DisplayIndex = 0;
                dgv16.Columns["التاريخ"].Width = 100;
                dgv16.Columns["رقم الفاتورة"].Width = 80;
                //dgvBuy.Columns["اسم المورد"].Width = 300;
                dgv16.Columns["الصنف"].Width = 250;
                dgv16.Columns["الكمية"].Width = 70;
                dgv16.Columns["الوحدة"].Width = 70;
                dgv16.Columns["السعر"].Width = 80;
                dgv16.Columns["الضريبة"].Width = 80;
                dgv16.Columns["السعر بعد الضريبة"].Width = 80;

                dgv16.Columns["المجموع"].Width = 100;

            }
            // محاذاة كل الأعمدة مركزية
            foreach (DataGridViewColumn col in dgv16.Columns)
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string date1 = dtpangel.Value.ToString("yyyy-MM-dd");
            string date2 = dtpto.Value.ToString("yyyy-MM-dd");

            // جلب البيانات
            tbl.Clear();
            tbl = db.readData(@"
        SELECT 
            Order_Id,
            Sup_Name,        -- المورد
            Order_Date,
            Total_Order,
            Total_Tax,
            Total_Aftertax,
            TaxNo
        FROM Taxes_Report
        WHERE CONVERT(date, Order_Date, 111) BETWEEN '" + date1 + "' AND '" + date2 + @"'
    ", "");

            // إنشاء DataTables لكل نسبة
            DataTable dt16 = tbl.Clone();
            DataTable dt4 = tbl.Clone();
            DataTable dt1 = tbl.Clone();
            DataTable dt0 = tbl.Clone();

            // مجاميع لكل نسبة
            decimal order16 = 0, tax16 = 0, after16 = 0;
            decimal order4 = 0, tax4 = 0, after4 = 0;
            decimal order1 = 0, tax1 = 0, after1 = 0;
            decimal order0 = 0, tax0 = 0, after0 = 0;

            // تقسيم الصفوف حسب النسبة والتأكد من Sup_Name
            foreach (DataRow row in tbl.Rows)
            {
                if (row["Sup_Name"].ToString() == "لا يوجد") continue;

                decimal taxRate = Convert.ToDecimal(row["TaxNo"]);
                decimal totalOrder = Math.Round(Convert.ToDecimal(row["Total_Order"]), 2);
                decimal totalTax = Math.Round(Convert.ToDecimal(row["Total_Tax"]), 2);
                decimal totalAfter = Math.Round(Convert.ToDecimal(row["Total_Aftertax"]), 2);

                switch (taxRate)
                {
                    case 16m:
                        dt16.ImportRow(row);
                        order16 += totalOrder;
                        tax16 += totalTax;
                        after16 += totalAfter;
                        break;
                    case 4m:
                        dt4.ImportRow(row);
                        order4 += totalOrder;
                        tax4 += totalTax;
                        after4 += totalAfter;
                        break;
                    case 1m:
                        dt1.ImportRow(row);
                        order1 += totalOrder;
                        tax1 += totalTax;
                        after1 += totalAfter;
                        break;
                    case 0m:
                        dt0.ImportRow(row);
                        order0 += totalOrder;
                        tax0 += totalTax;
                        after0 += totalAfter;
                        break;
                }
            }

            // ربط DataGridViews
            dgv16.DataSource = dt16.DefaultView;
            dgv4.DataSource = dt4.DefaultView;
            dgv1.DataSource = dt1.DefaultView;
            dgv0.DataSource = dt0.DefaultView;

            // تنسيق DataGridViews
            FormatDataGrid(dgv16);
            FormatDataGrid(dgv4);
            FormatDataGrid(dgv1);
            FormatDataGrid(dgv0);

            // عرض المجاميع لكل نسبة
            txtdg16.Text = order16.ToString("N2");
            txtdgt16.Text = tax16.ToString("N2");
            txtdgafter16.Text = after16.ToString("N2");

            txtdg4.Text = order4.ToString("N2");
            txtdgt4.Text = tax4.ToString("N2");
            txtdgafter4.Text = after4.ToString("N2");

            txtdg1.Text = order1.ToString("N2");
            txtdgt1.Text = tax1.ToString("N2");
            txtdgafter1.Text = after1.ToString("N2");

            txtdg0.Text = order0.ToString("N2");
            txtdgt0.Text = tax0.ToString("N2");
            txtdgafter0.Text = after0.ToString("N2");

            // المجاميع الكلية لجميع النسب
            decimal totalOrderAll = order16 + order4 + order1 + order0;
            decimal totalTaxAll = tax16 + tax4 + tax1 + tax0;
            decimal totalAfterAll = after16 + after4 + after1 + after0;

            txtdgAll.Text = totalOrderAll.ToString("N2");
            txtdgtAll.Text = totalTaxAll.ToString("N2");
            txtdgafterAll.Text = totalAfterAll.ToString("N2");
            FormatTotalTextBoxes();
        }

        // دالة لتنسيق كل DataGridView
        private void FormatDataGrid(DataGridView dgv)
        {
            if (dgv.Columns.Count == 0) return;

            dgv.Columns["Order_Id"].HeaderText = "رقم الفاتورة";
            dgv.Columns["Order_Id"].Width = 75;

            dgv.Columns["Sup_Name"].HeaderText = "اسم المورد";
            dgv.Columns["Sup_Name"].Width = 120;

            dgv.Columns["Order_Date"].HeaderText = "التاريخ";
            dgv.Columns["Order_Date"].Width = 80;

            dgv.Columns["Total_Order"].HeaderText = "المجموع قبل الضريبة";
            dgv.Columns["Total_Order"].Width = 90;
            dgv.Columns["Total_Order"].DefaultCellStyle.Format = "N2";
            dgv.Columns["Total_Order"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            dgv.Columns["Total_Tax"].HeaderText = "الضريبة";
            dgv.Columns["Total_Tax"].Width = 80;
            dgv.Columns["Total_Tax"].DefaultCellStyle.Format = "N2";
            dgv.Columns["Total_Tax"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            dgv.Columns["Total_Aftertax"].HeaderText = "المجموع بعد الضريبة";
            dgv.Columns["Total_Aftertax"].Width = 80;
            dgv.Columns["Total_Aftertax"].DefaultCellStyle.Format = "N2";
            dgv.Columns["Total_Aftertax"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Noto Kufi Arabic", 9, FontStyle.Bold);
            dgv.DefaultCellStyle.Font = new Font("Noto Kufi Arabic", 9, FontStyle.Regular);
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);

            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;
        }
        void FormatTotalTextBoxes()
        {
            // 🟢 مجاميع النسب المختلفة
            TextBox[] boxes16 = { txtdg16, txtdgt16, txtdgafter16 };
            TextBox[] boxes4 = { txtdg4, txtdgt4, txtdgafter4 };
            TextBox[] boxes1 = { txtdg1, txtdgt1, txtdgafter1 };
            TextBox[] boxes0 = { txtdg0, txtdgt0, txtdgafter0 };

            // 🟢 مجاميع الكلية
            TextBox[] boxesAll = { txtdgAll, txtdgtAll, txtdgafterAll };

            // 🎨 ألوان خلفية لكل نسبة
            Color bg16 = Color.LightCoral;
            Color bg4 = Color.LightGoldenrodYellow;
            Color bg1 = Color.LightSkyBlue;
            Color bg0 = Color.LightGray;
            Color bgAll = Color.LightGreen;

            // 🎨 ألوان نص لكل نسبة
            Color fg16 = Color.DarkRed;
            Color fg4 = Color.DarkGoldenrod;
            Color fg1 = Color.DarkBlue;
            Color fg0 = Color.DimGray;
            Color fgAll = Color.DarkGreen;

            // ✨ دالة لتطبيق التنسيق العام
            void ApplyStyle(TextBox[] boxes, Color bg, Color fg)
            {
                foreach (TextBox tb in boxes)
                {
                    tb.Font = new Font("Noto Kufi Arabic", 12, FontStyle.Bold);
                    tb.BackColor = bg;
                    tb.ForeColor = fg;
                    tb.TextAlign = HorizontalAlignment.Center;
                    tb.ReadOnly = true;
                    tb.BorderStyle = BorderStyle.FixedSingle;
                }
            }

            // ✅ تطبيق التنسيقات على كل مجموعة
            ApplyStyle(boxes16, bg16, fg16);
            ApplyStyle(boxes4, bg4, fg4);
            ApplyStyle(boxes1, bg1, fg1);
            ApplyStyle(boxes0, bg0, fg0);
            ApplyStyle(boxesAll, bgAll, fgAll);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            RestoreLayout();
        }
    }
}