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
    public partial class frm_sahebrassedkhazna : DevExpress.XtraEditors.XtraForm
    {
        public frm_sahebrassedkhazna()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();
        private void fillstock()
        {
            cbxstock.DataSource = db.readData("select * from Stock_Data ", "");
            cbxstock.DisplayMember = "Stock_Name";
            cbxstock.ValueMember = "Stock_Id";

        }
        private void onloadscreen()
        {
            fillstock();
            tbl.Clear();
            tbl = db.readData("select * from Stock where Stock_ID=" + cbxstock.SelectedValue + "", "");
            if (tbl.Rows.Count <= 0)
            {
                db.excutData("insert into Stock values (" + cbxstock.SelectedValue + ",0)","");
                tbl = db.readData("select * from Stock where Stock_ID=" + cbxstock.SelectedValue + "", "");

            }
            if (Convert.ToDecimal(tbl.Rows[0][1]) <= 0)

            {
                label4.Text = "0";
            }
            else if (Convert.ToDecimal(tbl.Rows[0][1]) >= 1)
            {
                label4.Text = Convert.ToDecimal(tbl.Rows[0][1]) + "";
            }
            nudcheck.Value = 1;
          
            txtname.Clear();


        }

        private void frm_sahebrassedkhazna_Load(object sender, EventArgs e)
        {
            try
            {
                onloadscreen();

            }
            catch (Exception) { }

        }

        private void cbxstock_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                tbl.Clear();
                tbl = db.readData("select * from Stock where Stock_ID=" + cbxstock.SelectedValue + "", "");
                if (tbl.Rows.Count <= 0)
                {
                    db.excutData("insert into Stock values (" + cbxstock.SelectedValue + ",0)","");
                    tbl = db.readData("select * from Stock where Stock_ID=" + cbxstock.SelectedValue + "", "");

                }
                if (Convert.ToDecimal(tbl.Rows[0][1]) <= 0)

                {
                    label4.Text = "0";
                }
                else if (Convert.ToDecimal(tbl.Rows[0][1]) >= 1)
                {
                    label4.Text = Convert.ToDecimal(tbl.Rows[0][1]) + "";
                }
                nudcheck.Value = 1;
               
                txtname.Clear();
            }
            catch (Exception) { }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cbxstock.Items.Count >= 1)
            {
                string d = dtpdate.Value.ToString("yyyy/MM/dd");

                if (txtname.Text == "")
                {
                    MessageBox.Show("الرجاء ادخل اسم الساحب", "تاكيد"); return;
                }
                if (nudcheck.Value <= 1)
                {
                    MessageBox.Show("لا يجوز ان يكون المبلغ اكبر من صفر", "تاكيد"); return;

                }
                tbl.Clear();
                tbl = db.readData("select * from Stock where Stock_ID=" + cbxstock.SelectedValue + "", "");
                if (nudcheck.Value>Convert.ToDecimal(tbl.Rows[0][1]))

                {
                    MessageBox.Show("لا يجوز سحب قيمة اكبر من الموجود بالخزنة", "تاكيد"); return;
                }



                db.excutData("update Stock set money=money-" + nudcheck.Value + "where Stock_ID=" + cbxstock.SelectedValue + "","");
                db.excutData("insert into Stock_Pull (Stock_ID,Money,Date,Name,Type)values(" + cbxstock.SelectedValue + "," + nudcheck.Value + ",N'" + d + "',N'" + txtname.Text + "',N'سحب يدوي')","");
                onloadscreen();
            }

        }
    }
}