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
    public partial class frm_reportSaheb : DevExpress.XtraEditors.XtraForm
    {
        public frm_reportSaheb()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();
        private void frm_reportSaheb_Load(object sender, EventArgs e)
        {
            tbl = db.readData("SELECT [Order_ID]as'رقم العملية' ,Stock_Data.Stock_Name as'اسم الخزنة' ,[Money]as'المبلغ السحوب' ,[Date]as'تاريخ السحب',[Name]as'اسم الساحب' ,[Type]as'نوع العملية' FROM [dbo].[Stock_Pull],Stock_Data where Stock_Pull.Stock_ID=Stock_Data.Stock_Id", "");
            dgvBuy.DataSource = tbl;
            decimal total = 0;
            for (int i = 0; i <= dgvBuy.Rows.Count - 1; i++)
            {
                total += Convert.ToDecimal(dgvBuy.Rows[i].Cells[2].Value);
            }
            textBox1.Text = Math.Round(total, 2).ToString();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string date1;
            string date2;
            date1 = dtpto.Value.ToString("yyyy/MM/dd");
            date2 = dtpangel.Value.ToString("yyyy/MM/dd");
            tbl.Clear();
            tbl = db.readData("SELECT [Order_ID]as'رقم العملية' ,Stock_Data.Stock_Name as'اسم الخزنة' ,[Money]as'المبلغ السحوب' ,[Date]as'تاريخ السحب',[Name]as'اسم الساحب' ,[Type]as'نوع العملية' FROM [dbo].[Stock_Pull],Stock_Data where Stock_Pull.Stock_ID=Stock_Data.Stock_Id  and  convert(date,Date, 111)between '" + date1 + "' and '" + date2 + "' ", "");
            dgvBuy.DataSource = tbl;
            decimal total = 0;
            for (int i = 0; i <= dgvBuy.Rows.Count - 1; i++)
            {
                total += Convert.ToDecimal(dgvBuy.Rows[i].Cells[2].Value);
            }
            textBox1.Text = Math.Round(total, 2).ToString();

        }
    }
}