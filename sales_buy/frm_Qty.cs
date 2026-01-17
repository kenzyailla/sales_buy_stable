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

namespace sales_buy
{
    public partial class frm_Qty : DevExpress.XtraEditors.XtraForm
    {
        public frm_Qty()
        {
            InitializeComponent();
            CustomizeDataGridView(dgv16);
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

        private void frm_Qty_Load(object sender, EventArgs e)
        {
            try {
                fillitem();
                kolhom();
                fillsup();
                dgvDetails.Visible = false;   // مخفي افتراضيًا
            }
            catch (Exception) { }

        }

        private void txtbarcod_TextChanged(object sender, EventArgs e)
        {
    


        }
       
            private void LoadSummary()
            {
                tbl.Clear();

                if (string.IsNullOrWhiteSpace(txtbarcod.Text))
                {
                    dgv16.DataSource = null;
                    dgvDetails.Visible = false;
                    return;
                }

                // 🔐 حماية من كسر الاستعلام
                string proName = txtbarcod.Text.Trim().Replace("'", "''");

                string sql = @"
SELECT
    p.Pro_Name,
    YEAR(d.[Date])  AS [Year],
    MONTH(d.[Date]) AS [Month],

    COUNT(DISTINCT d.Order_ID) AS InvoiceCount,  -- عدد الفواتير
    SUM(d.Qty) AS MonthlyQty,                    -- مجموع الشهر

    -- 🔹 المجموع السنوي
    SUM(SUM(d.Qty)) OVER (
        PARTITION BY p.Pro_Name, YEAR(d.[Date])
    ) AS YearlyQty

FROM Buy_Detalies d
INNER JOIN Products p ON d.Pro_ID = p.Pro_ID
WHERE d.[Date] IS NOT NULL
  AND p.Pro_Name = N'" + proName + @"'
GROUP BY
    p.Pro_Name,
    YEAR(d.[Date]),
    MONTH(d.[Date])
ORDER BY
    [Year],
    [Month];
";

                tbl = db.readData(sql, "");
                dgv16.DataSource = tbl;

                // إخفاء التفاصيل عند إعادة تحميل الملخص
                dgvDetails.Visible = false;
        

        }

        private void txtbarcod_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;

            frm_searshItem frm = new frm_searshItem();
            frm.txtfind.Text = txtbarcod.Text;
            frm.ShowDialog();

            if (frm.isok)
            {
                txtbarcod.Text = frm.dgvsearsh.CurrentRow.Cells[0].Value.ToString();
                LoadSummary(); // 👈 تحميل الملخص هنا
            }

        }

        private void dgv16_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            dgvDetails.Visible = true;
            dgvDetails.BringToFront();

            string proName = dgv16.Rows[e.RowIndex].Cells["Pro_Name"].Value
                             .ToString().Replace("'", "''");

            int year = Convert.ToInt32(dgv16.Rows[e.RowIndex].Cells["Year"].Value);
            int month = Convert.ToInt32(dgv16.Rows[e.RowIndex].Cells["Month"].Value);

            string sql = @"
SELECT
    d.Order_ID AS InvoiceNumber,
    CONVERT(date, d.[Date]) AS InvoiceDate,
    ISNULL(k.Kol_Name, N'بدون مورد') AS Supplier,
    d.Qty AS Quantity
FROM Buy_Detalies d
LEFT JOIN Kolhom k ON d.Sup_ID = k.Kol_ID
INNER JOIN Products p ON d.Pro_ID = p.Pro_ID
WHERE
    p.Pro_Name = N'" + proName + @"'
    AND YEAR(d.[Date]) = " + year + @"
    AND MONTH(d.[Date]) = " + month + @"
ORDER BY
    d.[Date], d.Order_ID;
";

            dgvDetails.DataSource = db.readData(sql, "");
        }
          
    }
}