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
    public partial class frm_mortbatreport : DevExpress.XtraEditors.XtraForm
    {
        public frm_mortbatreport()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();
        public void kolhom()
        {
            comboBox1.DataSource = db.readData("select * from Employee", "");
            comboBox1.DisplayMember = "Emp_Name";
            comboBox1.ValueMember = "Emp_ID";



        }
        private void frm_mortbatreport_Load(object sender, EventArgs e)
        {
            dtpangel.Text = DateTime.Now.ToShortTimeString();
            dtpto.Text = DateTime.Now.ToShortTimeString();
            kolhom();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (rbtall.Checked == true)
            {
                string date1;
                string date2;
                date1 = dtpangel.Value.ToString("yyyy-MM-dd");
                date2 = dtpto.Value.ToString("yyyy-MM-dd");
                tbl.Clear();
                tbl = db.readData("SELECT [Order_ID]as'رقم العملية' ,[Moratabate].[salary]as'المرتب' ,[solafwamashobat]as'السلف و المسحوبات' ,[safialrateb]as'صافي المرتب',Employee.Emp_Name as'اسم الموظف' ,[Moratabate].[Date]as'تاريخ',[Date_Remender]as'تاريخ الاستحقاق' ,[Notes]as'ملاحظات' FROM [dbo].[Moratabate],Employee where Moratabate.Emp_ID=Employee.Emp_ID and  convert(date,Moratabate.Date, 111 )between '" + date1 + "' and '" + date2 + "' ", "");
                dgvBuy.DataSource = tbl;
                decimal total = 0;
                for (int i = 0; i <= dgvBuy.Rows.Count - 1; i++)
                {
                    total += Convert.ToDecimal(dgvBuy.Rows[i].Cells[1].Value);
                }
                txtbarcod.Text = Math.Round(total, 2).ToString();
            }
            else if (rbton.Checked == true)
            {
                decimal mag = 0;
                string date1;
                string date2;
                date1 = dtpangel.Value.ToString("yyyy-MM-dd");
                date2 = dtpto.Value.ToString("yyyy-MM-dd");
                tbl.Clear();
                tbl = db.readData("SELECT [Order_ID]as'رقم العملية' ,[Moratabate].[salary]as'المرتب' ,[solafwamashobat]as'السلف و المسحوبات' ,[safialrateb]as'صافي المرتب',Employee.Emp_Name as'اسم الموظف' ,[Moratabate].[Date]as'تاريخ',[Date_Remender]as'تاريخ الاستحقاق' ,[Notes]as'ملاحظات' FROM [dbo].[Moratabate],Employee where Moratabate.Emp_ID=Employee.Emp_ID and Emp_Name=N'" + comboBox1.Text + "' and convert(date,Moratabate.Date, 111 )between '" + date1 + "' and '" + date2 + "' ", "");
                dgvBuy.DataSource = tbl;

                for (int i = 0; i <= dgvBuy.Rows.Count - 1; i++)
                {
                    mag += Convert.ToDecimal(dgvBuy.Rows[i].Cells[1].Value);
                }
                txtbarcod.Text = Math.Round(mag, 2).ToString();

            }
            }
        }
   
}