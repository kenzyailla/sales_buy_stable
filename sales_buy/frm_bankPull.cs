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
    public partial class frm_bankPull : DevExpress.XtraEditors.XtraForm
    {
        public frm_bankPull()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();
        private void onloadscreen()
        {

            tbl.Clear();
            tbl = db.readData("select * from Bank ", "");
            if (tbl.Rows.Count <= 0)
            {
                db.excutData("insert into Bank values (0)","");
                tbl = db.readData("select * from Bank ", "");

            }
            if (Convert.ToDecimal(tbl.Rows[0][0]) <= 0)

            {
                label4.Text = "0";
            }
            else if (Convert.ToDecimal(tbl.Rows[0][0]) >= 1)
            {
                label4.Text = Convert.ToDecimal(tbl.Rows[0][0]) + "";
            }
            nudcheck.Value = 1;
            txtname.Clear();
            txtbankname.Clear();
            txtno.Clear();

        }
        private void frm_bankPull_Load(object sender, EventArgs e)
        {
            try
            {
                onloadscreen();
            }
            catch (Exception) { }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string d = dtpdate.Value.ToString("yyyy/MM/dd");
            string dt = dtpestehkak.Value.ToString("yyyy/MM/dd");

            if (txtname.Text == "")
            {
                MessageBox.Show("الرجاء ادخل اسم الساحب", "تاكيد"); return;
            }
            if (nudcheck.Value <= 1)
            {
                MessageBox.Show("لا يجوز ان يكون المبلغ اقل من واحد", "تاكيد"); return;

            }
            tbl = db.readData("select * from Bank", "");

            //if(nudcheck.Value>Convert.ToDecimal(tbl.Rows[0][0]))
            //{
            //    MessageBox.Show("لا يجوز ان تكون قيمة السحب اكبر من الموجود في البنك", "تاكيد"); return;
            //}
            db.excutData("update Bank set money=money-" + nudcheck.Value + "","");
            db.excutData("insert into Bank_Pull (Date,Date_reminder,Check_No,Check_Out,Banke_Name,type,Name)values(N'" + d + "',N'" + dt + "'," + txtno.Text + "," + nudcheck.Value + ",N'" + txtbankname.Text + "',N'سحب يدوي',N'" + txtname.Text + "')","");
            int id = 1;
            try
            {
                id = Convert.ToInt32(db.readData("select max(Order_ID) from Bank_Pull", "").Rows[0][0]);

            }
            catch (Exception) { }
            db.excutData("insert into Bank_2023 (Name,Date,Remender_Date,Chech_No,Bank_Name,Check_In,checkout,momo) values(N'" + txtname.Text + "',N'" + d + "',N'" + dt + "'," + txtno.Text + ",N'" + txtbankname.Text + "','0'," + nudcheck.Value + "," + id + ")","");

            onloadscreen();
        }
    }
}