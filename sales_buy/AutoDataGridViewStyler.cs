using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;
namespace sales_buy
{
    public static class AutoDataGridViewStyler
    {
        public static void EnableAutoStyle(DataGridView dgv)
        {
            if (dgv == null) return;

            // ضبط التنسيق الأساسي
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowTemplate.Height = 30;
            dgv.RowHeadersVisible = false;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.GridColor = ColorTranslator.FromHtml("#e0e0e0");
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.Black;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgv.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#ADD8E6");
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#f0f8ff");

            dgv.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#0078D7");
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // الحدث الذي يطبق FillWeight ومحاذاة الأعمدة بعد تحميل البيانات
            dgv.DataBindingComplete += (s, e) =>
            {
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                if (dgv.Columns.Count >= 9)
                {
                    dgv.Columns[0].FillWeight = 50;   // رقم المنتج
                    dgv.Columns[1].FillWeight = 300;  // اسم المنتج مضاعف
                    dgv.Columns[2].FillWeight = 80;   // الوحدة
                    dgv.Columns[3].FillWeight = 80;   // الكمية مضاعف
                    dgv.Columns[4].FillWeight = 100;  // السعر قبل الضريبة
                    dgv.Columns[5].FillWeight = 80;   // الخصم
                    dgv.Columns[6].FillWeight = 120;  // الإجمالي قبل الضريبة
                    dgv.Columns[7].FillWeight = 100;  // نسبة الضريبة
                    dgv.Columns[8].FillWeight = 120;  // قيمة الضريبة
                }

                // محاذاة كل الأعمدة مركزية
                foreach (DataGridViewColumn col in dgv.Columns)
                {
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            };
        }

    }
}
