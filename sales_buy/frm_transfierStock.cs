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
    public partial class frm_transfierStock : DevExpress.XtraEditors.XtraForm
    {
        public frm_transfierStock()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();
        private void fillstock()
        {
            cbxgroup.DataSource = db.readData("select * from Stock_Data ", "");
            cbxgroup.DisplayMember = "Stock_Name";
            cbxgroup.ValueMember = "Stock_Id";

            comboBox1.DataSource = db.readData("select * from Stock_Data ", "");
            comboBox1.DisplayMember = "Stock_Name";
            comboBox1.ValueMember = "Stock_Id";


        }
        private void label4_Click(object sender, EventArgs e)
        {
           
        }
        private void onloadscreen()
        {
            
            tbl.Clear();
            tbl = db.readData("select * from Stock where Stock_ID=" + cbxgroup.SelectedValue + "", "");
            if (tbl.Rows.Count <= 0)
            {
                db.excutData("insert into Stock values (" + cbxgroup.SelectedValue + ",0)","");
                tbl = db.readData("select * from Stock where Stock_ID=" + cbxgroup.SelectedValue + "", "");

            }
            if (Convert.ToDecimal(tbl.Rows[0][1]) <= 0)

            {
                label4.Text = "0";
                label5.Text = "0";
            }
            else if (Convert.ToDecimal(tbl.Rows[0][1]) >= 1)
            {
                label4.Text = Convert.ToDecimal(tbl.Rows[0][1]) + "";
                label5.Text = Convert.ToDecimal(tbl.Rows[0][1]) + "";
            }
            numericUpDown1.Value = 1;
            textBox1.Clear();
            txtbarcode.Clear();


        }
        private void frm_transfierStock_Load(object sender, EventArgs e)
        {
           
                fillstock();
            try
            {
                onloadscreen();
            } catch (Exception) { }
        }
        private void fromscreen()
        {

            tbl.Clear();
            tbl = db.readData("select * from Stock where Stock_ID=" + cbxgroup.SelectedValue + "", "");
            if (tbl.Rows.Count <= 0)
            {
                db.excutData("insert into Stock values (" + cbxgroup.SelectedValue + ",0)","");
                tbl = db.readData("select * from Stock where Stock_ID=" + cbxgroup.SelectedValue + "", "");

            }
            if (Convert.ToDecimal(tbl.Rows[0][1]) <= 0)

            {
                label4.Text = "0";
               
            }
            else if (Convert.ToDecimal(tbl.Rows[0][1]) >= 1)
            {
                label4.Text = Convert.ToDecimal(tbl.Rows[0][1]) + "";
               
            }
            numericUpDown1.Value = 1;
            textBox1.Clear();
            txtbarcode.Clear();


        }
        private void toscreen()
        {

            tbl.Clear();
            tbl = db.readData("select * from Stock where Stock_ID=" + comboBox1.SelectedValue + "", "");
            if (tbl.Rows.Count <= 0)
            {
                db.excutData("insert into Stock values (" + comboBox1.SelectedValue + ",0)","");
                tbl = db.readData("select * from Stock where Stock_ID=" + comboBox1.SelectedValue + "", "");

            }
            if (Convert.ToDecimal(tbl.Rows[0][1]) <= 0)

            {
                label5.Text = "0";

            }
            else if (Convert.ToDecimal(tbl.Rows[0][1]) >= 1)
            {
                label5.Text = Convert.ToDecimal(tbl.Rows[0][1]) + "";

            }
            numericUpDown1.Value = 1;
            textBox1.Clear();
            txtbarcode.Clear();


        }
        private void cbxgroup_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try {

                fromscreen();
            } catch (Exception) { }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try {
                toscreen();
            } catch (Exception) { }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string d = dtpdate.Value.ToString("yyyy/MM/dd");

            if (comboBox1.Items.Count < 0)
            {
                MessageBox.Show("الرجاء املئ بيانات الخزنات اولا", "تاكيد"); return;

            }

            if (cbxgroup.SelectedValue == comboBox1.SelectedValue)
            {
                MessageBox.Show("لا يمكن التحويل لنفس الخزنة", "تاكيد"); return;
            }
            if (numericUpDown1.Value > Convert.ToDecimal(label4.Text))
            {
                MessageBox.Show("لا يمكن ان يكون مبلغ التحويل اكبر من المبلغ الموجود في الخزنة", "تاكيد"); return;

            }
            if (txtbarcode.Text == "")
            {
                MessageBox.Show("الرجاء ادخل اسم المسؤول عن التحويل", "تاكيد"); return;

            }
            db.excutData("update Stock set money=money-"+numericUpDown1.Value+ "where Stock_ID="+cbxgroup.SelectedValue+"","");
            db.excutData("update Stock set money=money+" + numericUpDown1.Value + "where Stock_ID=" + comboBox1.SelectedValue + "","");
            db.excutData("insert into Stock_Pull (Stock_ID,Money,Date,Name,Type)values(" + cbxgroup.SelectedValue + "," + numericUpDown1.Value + ",N'" + d + "',N'" + textBox1.Text + "',N'تحويل الى خزنة اخرى')","");
            db.excutData("insert into Stock_Insert (Stock_ID,Money,Date,Name,Type)values(" + cbxgroup.SelectedValue + "," + numericUpDown1.Value + ",N'" + d + "',N'" + textBox1.Text + "',N'تحويل من خزنة اخرى')","");
            db.excutData("insert into Stock_Transfier (Money,Date,From_,To_,Name,reason)values(" + numericUpDown1.Value + ",N'" + d + "',N'" +cbxgroup.SelectedValue + "',N'"+comboBox1.SelectedValue+"',N'"+txtbarcode.Text+"',N'"+textBox1.Text+"')","");
            onloadscreen();


        }
    }
}