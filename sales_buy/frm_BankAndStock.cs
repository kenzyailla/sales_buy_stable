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
    public partial class frm_BankAndStock : DevExpress.XtraEditors.XtraForm
    {
        public frm_BankAndStock()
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

            }
            else if (Convert.ToDecimal(tbl.Rows[0][1]) >= 1)
            {
                label4.Text = Convert.ToDecimal(tbl.Rows[0][1]) + "";

            }
            DataTable tblbank = new DataTable();
            tblbank.Clear();
            tblbank = db.readData("select * from Bank", "");
            if (Convert.ToDecimal(tblbank.Rows[0][0]) <= 0)

            {
                label5.Text = "0";

            }
            else if (Convert.ToDecimal(tblbank.Rows[0][0]) >= 1)
            {
                label5.Text = Convert.ToDecimal(tblbank.Rows[0][0]) + "";

            }
         



        }
        private void frm_BankAndStock_Load(object sender, EventArgs e)
        {
            fillstock();
            try
            {
                fillstock();
                onloadscreen();

            }
            catch (Exception) { }
        }

        private void cbxgroup_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DataTable tblbank = new DataTable();
            tblbank.Clear();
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
            tblbank = db.readData("select * from Bank", "");
            if (Convert.ToDecimal(tblbank.Rows[0][0]) <= 0)

            {
                label5.Text = "0";

            }
            else if (Convert.ToDecimal(tblbank.Rows[0][0]) >= 1)
            {
                label5.Text = Convert.ToDecimal(tblbank.Rows[0][0]) + "";

            }


        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            FRM_ADDRASEED frm = new FRM_ADDRASEED();
            frm.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frm_addraseedbank frm = new frm_addraseedbank();
            frm.ShowDialog();
        }
    }
}