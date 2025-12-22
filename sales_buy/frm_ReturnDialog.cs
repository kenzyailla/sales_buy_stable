using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sales_buy
{
    public partial class frm_ReturnDialog : Form
    {
        database db = new database();

        public DataTable dt_Inv = new DataTable();

        public frm_ReturnDialog()
        {
            InitializeComponent();

            getData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {

            this.Close();

        }

        public void getData()
        {

            dt_Inv = db.readData(@"select ROW_NUMBER() over(order by Order_ID) as seq, Order_ID,InvoiceReference,convert( Date,Sales.Date) InvDate,OrginalOrderID,Kolhom.Kol_Name,
                                   isnull((select sum( Qty * Price ) as SubTotal  from Sales_Detalies where Order_ID = Sales.Order_ID),0) SubTotal,
                                   isnull((select sum( Qty * Price  * TaxNo / 100 )   from Sales_Detalies where Order_ID = Sales.Order_ID),0) TaxAmount,
                                   isnull((select sum( Qty * Price * (1+ (TaxNo / 100)) )    from Sales_Detalies where Order_ID = Sales.Order_ID),0) Total
                                   from Sales 
                                   left join Kolhom on Kolhom.Kol_ID = Sales.Cust_ID
                                   where InvoiceType = 'Return Sales'", "");

            gridInvoice.DataSource = dt_Inv;
        }

        private void txtFiter_TextChanged(object sender, EventArgs e)
        {

            string filterText = txtFiter.Text.Trim().Replace("'", "''"); // لحماية من SQL injection

            if (string.IsNullOrEmpty(filterText))
            {
                (gridInvoice.DataSource as DataTable).DefaultView.RowFilter = "";
                return;
            }

            // فلترة على كل الأعمدة
            string filter = string.Join(" OR ", dt_Inv.Columns.Cast<DataColumn>()
                .Where(col => col.DataType == typeof(string) || col.DataType == typeof(int) || col.DataType == typeof(decimal) || col.DataType == typeof(DateTime))
                .Select(col => $"CONVERT([{col.ColumnName}], System.String) LIKE '%{filterText}%'"));

            (gridInvoice.DataSource as DataTable).DefaultView.RowFilter = filter;
        }

        private void frm_ReturnDialog_Load(object sender, EventArgs e)
        {

        }
    }


}

//using System;
//using System.Data;
//using System.Drawing;
//using System.Linq;
//using System.Windows.Forms;

//namespace sales_buy
//{
//    public partial class frm_ReturnDialog : Form
//    {
//        database db = new database();
//        public DataTable dt_Inv = new DataTable();

//        // ⭐ الخاصية لإرجاع الفاتورة المختارة
//        public int SelectedInvoiceId { get; private set; }
//        public string SelectedInvoiceReference { get; private set; }

//        public frm_ReturnDialog()
//        {
//            InitializeComponent(); // ⭐ يتم من Designer.cs

//            // ⭐ تهيئة العناصر
//            InitializeControls();
//        }

//        private void InitializeControls()
//        {
//            try
//            {
//                // ⭐ تأكد من وجود gridInvoice
//                if (gridInvoice == null)
//                {
//                    MessageBox.Show("خطأ: gridInvoice غير موجود في التصميم");
//                    return;
//                }

//                // ⭐ إعداد gridInvoice
//                gridInvoice.CellDoubleClick += GridInvoice_CellDoubleClick;
//                gridInvoice.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
//                gridInvoice.ReadOnly = true;
//                gridInvoice.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
//                gridInvoice.RowHeadersVisible = false;

//                // ⭐ إعداد txtFiter للبحث
//                // ⭐ إعداد txtFiter للبحث
//                if (txtFiter != null)
//                {
//                    txtFiter.TextChanged += TxtFiter_TextChanged;

//                    // ⭐ فقط ضع نصاً افتراضياً (بدون Placeholder)
//                    txtFiter.Text = "ابحث برقم الفاتورة أو اسم العميل...";
//                    txtFiter.ForeColor = Color.Gray;

//                    txtFiter.GotFocus += (s, e) =>
//                    {
//                        if (txtFiter.Text == "ابحث برقم الفاتورة أو اسم العميل...")
//                        {
//                            txtFiter.Text = "";
//                            txtFiter.ForeColor = SystemColors.WindowText;
//                        }
//                    };

//                    txtFiter.LostFocus += (s, e) =>
//                    {
//                        if (string.IsNullOrWhiteSpace(txtFiter.Text))
//                        {
//                            txtFiter.Text = "ابحث برقم الفاتورة أو اسم العميل...";
//                            txtFiter.ForeColor = Color.Gray;
//                        }
//                    };
//                }

//                // ⭐ إزالة txtFiterr إذا كان غير مستخدم
//                if (txtFiterr != null && Controls.Contains(txtFiterr))
//                {
//                    Controls.Remove(txtFiterr);
//                    txtFiterr.Dispose();
//                    txtFiterr = null;
//                }

//                // ⭐ تحميل البيانات
//                LoadData();
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"خطأ في تهيئة الفورم: {ex.Message}");
//            }
//        }

//        private void LoadData()
//        {
//            try
//            {
//                dt_Inv = db.readData(@"
//            SELECT 
//                ROW_NUMBER() OVER(ORDER BY Sales.Order_ID DESC) as seq,
//                Sales.Order_ID,
//                Sales.InvoiceReference,
//                CONVERT(varchar, Sales.Date, 103) as InvDate,
//                Sales.OrginalOrderID,
//                Kolhom.Kol_Name,
//                ISNULL((SELECT SUM(Qty * Price) 
//                        FROM Sales_Detalies 
//                        WHERE Order_ID = Sales.Order_ID), 0) as SubTotal,
//                ISNULL((SELECT SUM(Qty * Price * TaxNo / 100) 
//                        FROM Sales_Detalies 
//                        WHERE Order_ID = Sales.Order_ID), 0) as TaxAmount,
//                ISNULL((SELECT SUM(Qty * Price * (1 + (TaxNo / 100))) 
//                        FROM Sales_Detalies 
//                        WHERE Order_ID = Sales.Order_ID), 0) as Total,
//                ISNULL(Sales.UUID, '') as TaxStatus  -- ⭐ استبدال TaxStatus بـ UUID
//            FROM Sales 
//            LEFT JOIN Kolhom ON Kolhom.Kol_ID = Sales.Cust_ID
//            WHERE Sales.InvoiceType = 'Return Sales'
//            ORDER BY Sales.Order_ID DESC", "");

//                gridInvoice.DataSource = dt_Inv;

//                // ⭐ تنسيق الأعمدة الرقمية
//                FormatNumericColumns();

//                // ⭐ تلوين الصفوف حسب حالة UUID
//                ColorRowsByStatus();

//                // ⭐ تحديث العداد إذا كان label1 موجوداً
//                if (label1 != null)
//                {
//                    label1.Text = $"عدد الفواتير: {dt_Inv.Rows.Count}";
//                    label1.Font = new Font("Arial", 10, FontStyle.Bold);
//                    label1.ForeColor = Color.DarkBlue;
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"خطأ في تحميل البيانات: {ex.Message}",
//                              "خطأ",
//                              MessageBoxButtons.OK,
//                              MessageBoxIcon.Error);
//            }
//        }

//        private void FormatNumericColumns()
//        {
//            if (gridInvoice.Columns.Contains("SubTotal"))
//            {
//                gridInvoice.Columns["SubTotal"].DefaultCellStyle.Format = "N2";
//                gridInvoice.Columns["SubTotal"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
//            }

//            if (gridInvoice.Columns.Contains("TaxAmount"))
//            {
//                gridInvoice.Columns["TaxAmount"].DefaultCellStyle.Format = "N2";
//                gridInvoice.Columns["TaxAmount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
//            }

//            if (gridInvoice.Columns.Contains("Total"))
//            {
//                gridInvoice.Columns["Total"].DefaultCellStyle.Format = "N2";
//                gridInvoice.Columns["Total"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
//            }
//        }

//        private void ColorRowsByStatus()
//        {
//            // استخدم UUID أو QrCode لتحديد الحالة
//            foreach (DataGridViewRow row in gridInvoice.Rows)
//            {
//                if (row.Cells["TaxStatus"].Value != null)
//                {
//                    string uuid = row.Cells["TaxStatus"].Value.ToString().ToUpper();

//                    if (!string.IsNullOrEmpty(uuid) && uuid != "DRAFT")
//                    {
//                        row.DefaultCellStyle.BackColor = Color.FromArgb(220, 255, 220); // أخضر فاتح
//                    }
//                    else
//                    {
//                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 200); // أصفر فاتح
//                    }
//                }
//            }
//        }

//        // ⭐ حدث النقر المزدوج على صف في الجدول
//        private void GridInvoice_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
//        {
//            if (e.RowIndex >= 0 && e.RowIndex < gridInvoice.Rows.Count)
//            {
//                SelectInvoiceAndClose();
//            }
//        }

//        // ⭐ زر الاختيار (يمكن إضافته يدوياً)
//        private void AddSelectButton()
//        {
//            Button btnSelect = new Button();
//            btnSelect.Text = "✅ اختيار";
//            btnSelect.Font = new Font("Arial", 10, FontStyle.Bold);
//            btnSelect.Size = new Size(120, 35);
//            btnSelect.Location = new Point(900, 70);
//            btnSelect.BackColor = Color.FromArgb(46, 204, 113);
//            btnSelect.ForeColor = Color.White;
//            btnSelect.FlatStyle = FlatStyle.Flat;
//            btnSelect.Click += BtnSelect_Click;
//            this.Controls.Add(btnSelect);
//        }

//        private void BtnSelect_Click(object sender, EventArgs e)
//        {
//            if (gridInvoice.CurrentRow != null)
//            {
//                SelectInvoiceAndClose();
//            }
//            else
//            {
//                MessageBox.Show("الرجاء اختيار فاتورة من القائمة",
//                              "تحذير",
//                              MessageBoxButtons.OK,
//                              MessageBoxIcon.Warning);
//            }
//        }

//        // ⭐ زر الإغلاق الموجود في Designer
//        private void btnClose_Click(object sender, EventArgs e)
//        {
//            this.DialogResult = DialogResult.Cancel;
//            this.Close();
//        }

//        // ⭐ دالة لاختيار الفاتورة وإغلاق الفورم
//        private void SelectInvoiceAndClose()
//        {
//            if (gridInvoice.CurrentRow == null)
//                return;

//            DataGridViewRow selectedRow = gridInvoice.CurrentRow;

//            SelectedInvoiceId = Convert.ToInt32(selectedRow.Cells["Order_ID"].Value);
//            SelectedInvoiceReference = selectedRow.Cells["InvoiceReference"].Value?.ToString() ?? "";

//            // ⭐ إرجاع النتيجة وإغلاق الفورم
//            this.DialogResult = DialogResult.OK;
//            this.Close();
//        }

//        // ⭐ حدث البحث - استخدم txtFiter الحقيقي
//        private void TxtFiter_TextChanged(object sender, EventArgs e)
//        {
//            if (txtFiter == null || gridInvoice.DataSource == null)
//                return;

//            string filterText = txtFiter.Text.Trim();

//            if (string.IsNullOrEmpty(filterText))
//            {
//                if (gridInvoice.DataSource is DataTable dt)
//                {
//                    dt.DefaultView.RowFilter = "";
//                }
//                return;
//            }

//            try
//            {
//                if (gridInvoice.DataSource is DataTable dt)
//                {
//                    // البحث في جميع الأعمدة
//                    string[] searchableColumns = {
//                        "InvoiceReference",
//                        "Kol_Name",
//                        "TaxStatus",
//                        "InvDate"
//                    };

//                    string filter = string.Join(" OR ",
//                        searchableColumns.Select(col => $"[{col}] LIKE '%{filterText}%'"));

//                    // البحث في Order_ID أيضاً إذا كان رقماً
//                    if (int.TryParse(filterText, out int orderId))
//                    {
//                        filter += $" OR [Order_ID] = {orderId}";
//                    }

//                    dt.DefaultView.RowFilter = filter;

//                    // تحديث العداد
//                    if (label1 != null)
//                    {
//                        int filteredCount = dt.DefaultView.Count;
//                        label1.Text = $"عدد الفواتير: {filteredCount} (بعد البحث)";
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"خطأ في البحث: {ex.Message}");
//            }
//        }

//        // ⭐ دالة لتحديث البيانات
//        public void RefreshData()
//        {
//            LoadData();
//        }

//        // ⭐ تحسين التصميم بعد تحميل البيانات
//        protected override void OnLoad(EventArgs e)
//        {
//            base.OnLoad(e);

//            // تحسين حجم النوافذ
//            if (gridInvoice != null)
//            {
//                gridInvoice.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
//            }

//            // إضافة زر الاختيار إذا لم يكن موجوداً
//            AddSelectButton();
//        }
//    }
//}