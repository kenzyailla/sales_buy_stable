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
    public partial class frm_mezanmoraga : DevExpress.XtraEditors.XtraForm
    {
        public frm_mezanmoraga()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();
        private void frm_mezanmoraga_Load(object sender, EventArgs e)
        {
            dtpangel.Text = "2023-01-01";

        }
      private void btnshow_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    string startDate = dtpangel.Value.ToString("yyyy/MM/dd");
            //    string endDate = dtpto.Value.ToString("yyyy/MM/dd");

            //    string query = $@"
            //SELECT 
            //    J.J_No as N'رقم السند',
            //    J.J_Date as N'التاريخ', 
            //    J.J_Note as N'البيان',
            //    ISNULL(SUM(D.Acc_Debit), 0) as N'مدين',
            //    ISNULL(SUM(D.Acc_Credit), 0) as N'دائن',
            //    ISNULL(SUM(D.Acc_Debit), 0) - ISNULL(SUM(D.Acc_Credit), 0) as N'الفرق',
            //    CASE 
            //        WHEN ISNULL(SUM(D.Acc_Debit), 0) = ISNULL(SUM(D.Acc_Credit), 0) THEN N'متوازن'
            //        ELSE N'غير متوازن'
            //    END as N'الحالة'
            //FROM Tbl_Jornal J
            //LEFT JOIN Tbl_Jornal_Detailes D ON J.J_No = D.J_No
            //WHERE J.J_Date BETWEEN '{startDate}' AND '{endDate}'
            //GROUP BY J.J_No, J.J_Date, J.J_Note
            //ORDER BY J.J_No";

            //    DataTable dt = db.readData(query, "");
            //    dgvAudit.DataSource = dt;

            //    // تنسيق الأعمدة
            //    dgvAudit.Columns["رقم السند"].Width = 80;
            //    dgvAudit.Columns["التاريخ"].Width = 100;
            //    dgvAudit.Columns["البيان"].Width = 200;
            //    dgvAudit.Columns["مدين"].Width = 100;
            //    dgvAudit.Columns["دائن"].Width = 100;
            //    dgvAudit.Columns["الفرق"].Width = 80;
            //    dgvAudit.Columns["الحالة"].Width = 100;

            //    // تنسيق الأرقام
            //    dgvAudit.Columns["مدين"].DefaultCellStyle.Format = "N2";
            //    dgvAudit.Columns["دائن"].DefaultCellStyle.Format = "N2";
            //    dgvAudit.Columns["الفرق"].DefaultCellStyle.Format = "N2";

            //    // محاذاة الأرقام لليمين
            //    dgvAudit.Columns["مدين"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            //    dgvAudit.Columns["دائن"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            //    dgvAudit.Columns["الفرق"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            //    // حساب الإحصائيات
            //    int totalJournals = dt.Rows.Count;
            //    int balanced = 0;
            //    int unbalanced = 0;

            //    foreach (DataRow row in dt.Rows)
            //    {
            //        if (row["الحالة"].ToString() == "متوازن")
            //            balanced++;
            //        else
            //            unbalanced++;
            //    }

            //    MessageBox.Show($"تم عرض {totalJournals} سند\nمتوازن: {balanced}\nغير متوازن: {unbalanced}", "نتيجة البحث", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("خطأ في عرض البيانات: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}

            try
            {
                string startDate = dtpangel.Value.ToString("yyyy/MM/dd");
                string endDate = dtpto.Value.ToString("yyyy/MM/dd");

                string query = $@"
            SELECT 
                J.J_No as N'رقم السند',
                J.J_Date as N'التاريخ', 
                J.J_Note as N'البيان',
                ROUND(ISNULL(SUM(D.Acc_Debit), 0), 2) as N'مدين',
                ROUND(ISNULL(SUM(D.Acc_Credit), 0), 2) as N'دائن',
                ROUND(ISNULL(SUM(D.Acc_Debit), 0) - ISNULL(SUM(D.Acc_Credit), 0), 2) as N'الفرق',
                CASE 
                    WHEN ROUND(ISNULL(SUM(D.Acc_Debit), 0) - ISNULL(SUM(D.Acc_Credit), 0), 2) = 0 THEN N'متوازن'
                    ELSE N'غير متوازن'
                END as N'الحالة'
            FROM Tbl_Jornal J
            LEFT JOIN Tbl_Jornal_Detailes D ON J.J_No = D.J_No
            WHERE J.J_Date BETWEEN '{startDate}' AND '{endDate}'
            GROUP BY J.J_No, J.J_Date, J.J_Note
            ORDER BY J.J_No";

                DataTable dt = db.readData(query, "");
                dgvAudit.DataSource = dt;

                // تنسيق الأعمدة
                dgvAudit.Columns["رقم السند"].Width = 80;
                dgvAudit.Columns["التاريخ"].Width = 100;
                dgvAudit.Columns["البيان"].Width = 200;
                dgvAudit.Columns["مدين"].Width = 100;
                dgvAudit.Columns["دائن"].Width = 100;
                dgvAudit.Columns["الفرق"].Width = 80;
                dgvAudit.Columns["الحالة"].Width = 100;

                // تنسيق الأرقام
                dgvAudit.Columns["مدين"].DefaultCellStyle.Format = "N2";
                dgvAudit.Columns["دائن"].DefaultCellStyle.Format = "N2";
                dgvAudit.Columns["الفرق"].DefaultCellStyle.Format = "N2";

                // محاذاة الأرقام لليمين
                dgvAudit.Columns["مدين"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvAudit.Columns["دائن"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvAudit.Columns["الفرق"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                // حساب الإحصائيات
                int totalJournals = dt.Rows.Count;
                int balanced = 0;
                int unbalanced = 0;

                foreach (DataRow row in dt.Rows)
                {
                    if (row["الحالة"].ToString() == "متوازن")
                        balanced++;
                    else
                        unbalanced++;
                }

                MessageBox.Show($"تم عرض {totalJournals} سند\nمتوازن: {balanced}\nغير متوازن: {unbalanced}", "نتيجة البحث", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في عرض البيانات: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void dgvAudit_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvAudit.Rows.Count)
            {
                DataGridViewRow row = dgvAudit.Rows[e.RowIndex];

                if (row.Cells["الحالة"].Value?.ToString() == "غير متوازن")
                {
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                    row.DefaultCellStyle.ForeColor = Color.DarkRed;
                    row.DefaultCellStyle.Font = new Font(dgvAudit.Font, FontStyle.Bold);
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                    row.DefaultCellStyle.ForeColor = Color.DarkGreen;
                }
            }
        }
    }
}