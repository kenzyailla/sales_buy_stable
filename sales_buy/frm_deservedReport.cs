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
    public partial class frm_deservedReport : DevExpress.XtraEditors.XtraForm
    {
        public frm_deservedReport()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();
        public void kolhom()
        {
            comboBox1.DataSource = db.readData("select * from Deserved_Type", "");
            comboBox1.DisplayMember = "Name";
            comboBox1.ValueMember = "Des_ID";
        }

        private void frm_deservedReport_Load(object sender, EventArgs e)
        {
            kolhom();
            tbl = db.readData("SELECT Deserved.[Des_ID]as'رقم العملية',[Price]as'المبلغ المصروف',[Date]as'تاريخ الصرف' ,[Notes]as'ملاحظات',[Deserved_Type].Name as'نوع الصرف' FROM [dbo].[Deserved],Deserved_Type where Deserved.Type_ID=Deserved_Type.Des_ID", "");
            dgvBuy.DataSource = tbl;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string date1;
            string date2;
            date1 = dtpangel.Value.ToString("yyyy/MM/dd");
            date2 = dtpto.Value.ToString("yyyy/MM/dd");
            tbl.Clear();
           if (rbtall.Checked == true)
            {
            tbl = db.readData("SELECT Deserved.[Des_ID]as'رقم العملية',[Price]as'المبلغ المصروف',[Date]as'تاريخ الصرف' ,[Notes]as'ملاحظات',[Deserved_Type].Name as'نوع الصرف' FROM [dbo].[Deserved],Deserved_Type where Deserved.Type_ID=Deserved_Type.Des_ID and  convert(date,Date, 111)between '" + date1 + "' and '" + date2 + "'", "");
            dgvBuy.DataSource = tbl;
                decimal toto = 0;
                for (int i = 0; i <= dgvBuy.Rows.Count - 1; i++)
                {
                    toto += Convert.ToDecimal(dgvBuy.Rows[i].Cells[1].Value);

                }
                txtbarcod.Text = Math.Round(toto, 2).ToString();


            }else if (rbton.Checked == true)
            {
                tbl = db.readData("SELECT Deserved.[Des_ID]as'رقم العملية',[Price]as'المبلغ المصروف',[Date]as'تاريخ الصرف' ,[Notes]as'ملاحظات',[Deserved_Type].Name as'نوع الصرف' FROM [dbo].[Deserved],Deserved_Type where Deserved.Type_ID=Deserved_Type.Des_ID and [Deserved_Type].Name=N'"+comboBox1.Text+"' and convert(date,Date, 111)between '" + date1 + "' and '" + date2 + "'", "");
                dgvBuy.DataSource = tbl;
                decimal toto = 0;
                for (int i = 0; i <= dgvBuy.Rows.Count - 1; i++)
                {
                    toto += Convert.ToDecimal(dgvBuy.Rows[i].Cells[1].Value);

                }
                txtbarcod.Text = Math.Round(toto, 2).ToString();


            }
        }
    }
}