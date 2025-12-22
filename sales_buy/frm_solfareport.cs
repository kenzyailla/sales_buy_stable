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
    public partial class frm_solfareport : DevExpress.XtraEditors.XtraForm
    {
        public frm_solfareport()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();

        private void frm_solfareport_Load(object sender, EventArgs e)
        {
            dtpangel.Text = DateTime.Now.ToShortTimeString();
            dtpto.Text = DateTime.Now.ToShortTimeString();

        }

        private void rbtall_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtall.Checked == true)
            {
                string date1;
                string date2;
                date1 = dtpangel.Value.ToString("yyyy-MM-dd");
                date2 = dtpto.Value.ToString("yyyy-MM-dd");
                tbl.Clear();
                tbl = db.readData("SELECT [Order_ID]as'رقم العملية' ,[Borowfrom]as'دائن' ,[Borowto]as'مدين',[date]as'التاريخ',[date_Remender]as'تاريخ الاستحقاق',[price]as'المبلغ',[notes]as'ملاحظات' FROM [dbo].[Salary] where  convert(date,Salary.Date, 111 )between '" + date1 + "' and '" + date2 + "' ", "");
                dgvBuy.DataSource = tbl;
                decimal total = 0;
                for (int i = 0; i <= dgvBuy.Rows.Count - 1; i++)
                {
                    total += Convert.ToDecimal(dgvBuy.Rows[i].Cells[5].Value);
                }
                txtbarcod.Text = Math.Round(total, 2).ToString();
            }
        }

        private void rbton_CheckedChanged(object sender, EventArgs e)
        {
            if (rbton.Checked == true)
            {
                string date1;
                string date2;
                date1 = dtpangel.Value.ToString("yyyy-MM-dd");
                date2 = dtpto.Value.ToString("yyyy-MM-dd");
                tbl.Clear();
                tbl = db.readData("SELECT [Order_ID]as'رقم العملية' ,[Borowfrom]as'دائن' ,[Borowto]as'مدين',[date]as'التاريخ',[date_Remender]as'تاريخ الاستحقاق',[price]as'المبلغ',[notes]as'ملاحظات' FROM [dbo].[Salary] where Borowto=N'"+comboBox1.Text+"'and convert(date,Salary.Date, 111 )between '" + date1 + "' and '" + date2 + "' ", "");
                dgvBuy.DataSource = tbl;
                decimal total = 0;
                for (int i = 0; i <= dgvBuy.Rows.Count - 1; i++)
                {
                    total += Convert.ToDecimal(dgvBuy.Rows[i].Cells[5].Value);
                }
                txtbarcod.Text = Math.Round(total, 2).ToString();
            }
        }
    }
}