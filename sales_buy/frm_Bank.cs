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
using System.Drawing.Drawing2D;

namespace sales_buy
{
    public partial class frm_Bank : DevExpress.XtraEditors.XtraForm
    {
        public frm_Bank()
        {
            InitializeComponent();
            CustomizeDataGridView(dgvSale);
        }
        database db = new database();
        DataTable tbl = new DataTable();
        private void CustomizeDataGridView(DataGridView dgv)
        {
            // الخلفية العامة
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;

            // خطوط الصفوف
            dgv.RowTemplate.Height = 30;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#f0f8ff");
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.Black;
            dgv.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#ADD8E6");
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;

            // محاذاة الصفوف والأعمدة
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // خيارات إضافية
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.GridColor = ColorTranslator.FromHtml("#e0e0e0");

            // بعد إضافة الأعمدة أو ملء البيانات، طبق الخط
            Font notoFont = new Font("Noto Kufi Arabic", 10.18868f);

            // رؤوس الأعمدة
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Noto Kufi Arabic", 10.18868f, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // لكل الأعمدة
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.DefaultCellStyle.Font = notoFont;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }
        public void kolhom()
        {
            cbxmoard.DataSource = db.readData("select * from Kolhom", "");
            cbxmoard.DisplayMember = "Kol_Name";
            cbxmoard.ValueMember = "Kol_ID";

        }
        private void frm_Bank_Load(object sender, EventArgs e)
        {
            kolhom();
            tbl = db.readData("SELECT [Order_Id]as'رقم العملية',[Name]as'الاسم',[Date]as'التاريخ',[Remender_Date]as'الاستحقاق',[Chech_No]as'رقم الشيك',[Bank_Name]as'اسم البنك',[Check_In]as'شيك وارد',[checkout]as'شيك صادر',[nono]as'رقم السند'FROM [dbo].[Bank_2023]", "");
            dgvSale.DataSource = tbl;
            decimal ward = 0, sader = 0;
            //for(int i = 0; i <= dgvSale.Rows.Count - 1; i++)
            //{
            //    ward +=Convert.ToDecimal( dgvSale.Rows[i].Cells[6].Value);
            //    sader += Convert.ToDecimal(dgvSale.Rows[i].Cells[7].Value);
            //  }
            //txtward.Text = Math.Round(ward, 2).ToString();
            //txtsader.Text = Math.Round(sader, 2).ToString();
            // افترض أن اسم الـ DateTimePicker هو dtp
            // إنشاء DateTimePicker
            // تعطيل DateTimePicker التقليدي وجعل الشكل بدون أسهم

           


        }

        private void label10_Click(object sender, EventArgs e)
        {
            string date1;
            string date2;
            date1 = dtpdate.Value.ToString("yyyy/MM/dd");
            date2 = dtpdateto.Value.ToString("yyyy/MM/dd");
          
            tbl = db.readData("SELECT [Order_Id]as'رقم العملية',[Name]as'الاسم',[Date]as'التاريخ',[Remender_Date]as'الاستحقاق',[Chech_No]as'رقم الشيك',[Bank_Name]as'اسم البنك',[Check_In]as'شيك وارد',[checkout]as'شيك صادر',[nono]as'رقم السند'FROM [dbo].[Bank_2023] where  convert(date,Remender_Date, 111)between '" + date1 + "' and '" + date2 + "'order by [Remender_Date]", "");
            dgvSale.DataSource = tbl;
            if (dgvSale.Columns.Count >= 9)
            {
                dgvSale.Columns[0].FillWeight = 80;   // رقم المنتج
                dgvSale.Columns[1].FillWeight = 300;  // اسم المنتج مضاعف
                dgvSale.Columns[2].FillWeight = 80;  // الوحدة
                dgvSale.Columns[3].FillWeight = 80;  // الكمية مضاعف
                dgvSale.Columns[4].FillWeight = 80;  // السعر قبل الضريبة
                dgvSale.Columns[5].FillWeight = 80;  // الخصم
                dgvSale.Columns[6].FillWeight = 80;
                dgvSale.Columns[7].FillWeight = 80;
                dgvSale.Columns[8].FillWeight = 80;


            }

         





            decimal ward = 0, sader = 0;
            for (int i = 0; i <= dgvSale.Rows.Count - 1; i++)
            {
                //ward += Convert.ToDecimal(dgvSale.Rows[i].Cells[6].Value);
                sader += Convert.ToDecimal(dgvSale.Rows[i].Cells[7].Value);
            }
            //txtward.Text = Math.Round(ward, 2).ToString();
            txtsader.Text = Math.Round(sader, 2).ToString();

        }

        private void txtId_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (dgvSale.Rows.Count >= 1)
                {

                    tbl = db.readData("SELECT [Order_Id]as'رقم العملية',[Name]as'الاسم',[Date]as'التاريخ',[Remender_Date]as'الاستحقاق',[Chech_No]as'رقم الشيك',[Bank_Name]as'اسم البنك',[Check_In]as'شيك وارد',[checkout]as'شيك صادر',[nono]as'رقم السند'FROM [dbo].[Bank_2023] where Chech_No="+txtId.Text+"", "");
                    dgvSale.DataSource = tbl;
                    decimal ward = 0, sader = 0;
                    for (int i = 0; i <= dgvSale.Rows.Count - 1; i++)
                    {
                        //ward += Convert.ToDecimal(dgvSale.Rows[i].Cells[6].Value);
                        sader += Convert.ToDecimal(dgvSale.Rows[i].Cells[7].Value);
                    }
                    //txtward.Text = Math.Round(ward, 2).ToString();
                    txtsader.Text = Math.Round(sader, 2).ToString();


                }



            }
        }

        private void cbxmoard_KeyDown(object sender, KeyEventArgs e)
        {
            frm_Namesearsh frm = new frm_Namesearsh();
            if (e.KeyCode == Keys.Enter)
            {
                string date1;
                string date2;
                date1 = dtpdate.Value.ToString("yyyy/MM/dd");
                date2 = dtpdateto.Value.ToString("yyyy/MM/dd");
                frm.txt_searsh.Text = cbxmoard.Text;
                frm.ShowDialog();
                if (frm.isok == true)
                {
                    cbxmoard.Text = frm.dgvsearsh.CurrentRow.Cells[0].Value.ToString();
                }
                tbl = db.readData("SELECT [Order_Id]as'رقم العملية',[Name]as'الاسم',[Date]as'التاريخ',[Remender_Date]as'الاستحقاق',[Chech_No]as'رقم الشيك',[Bank_Name]as'اسم البنك',[Check_In]as'شيك وارد',[checkout]as'شيك صادر',[nono]as'رقم السند'FROM [dbo].[Bank_2023] where Name=N'" + cbxmoard.Text + "' and convert(date,Remender_Date, 111)between '" + date1 + "' and '" + date2 + "'order by [Remender_Date]", "");
                dgvSale.DataSource = tbl;

               



                decimal ward = 0, sader = 0;
                for (int i = 0; i <= dgvSale.Rows.Count - 1; i++)
                {
                    //ward += Convert.ToDecimal(dgvSale.Rows[i].Cells[6].Value);
                    sader += Convert.ToDecimal(dgvSale.Rows[i].Cells[7].Value);
                }
                //txtward.Text = Math.Round(ward, 2).ToString();
                txtsader.Text = Math.Round(sader, 2).ToString();

            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            string date1;
            string date2;
            date1 = "2023/06/01";
            date2 = dtpdate.Value.ToString("yyyy/MM/dd");

            tbl = db.readData("SELECT [Order_Id]as'رقم العملية',[Name]as'الاسم',[Date]as'التاريخ',[Remender_Date]as'الاستحقاق',[Chech_No]as'رقم الشيك',[Bank_Name]as'اسم البنك',[Check_In]as'شيك وارد',[checkout]as'شيك صادر',[nono]as'رقم السند'FROM [dbo].[Bank_2023] where  convert(date,Remender_Date, 111)between '" + date1 + "' and '" + date2 + "'order by [Remender_Date]", "");
            dgvSale.DataSource = tbl;
            decimal ward = 0, sader = 0;
            for (int i = 0; i <= dgvSale.Rows.Count - 1; i++)
            {
                ward += Convert.ToDecimal(dgvSale.Rows[i].Cells[6].Value);
                sader += Convert.ToDecimal(dgvSale.Rows[i].Cells[7].Value);
            }
            //txtward.Text = Math.Round(ward, 2).ToString();
           textBox1.Text = (Math.Round(ward, 2)- Math.Round(sader, 2)).ToString();
        }
    }
}