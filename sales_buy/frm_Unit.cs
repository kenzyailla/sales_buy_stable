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
    public partial class frm_Unit : DevExpress.XtraEditors.XtraForm
    {
        public frm_Unit()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();

        private void Autonumber()
        {
            tbl.Clear();
            tbl = db.readData("select max(Unit_ID) from Unit", "");
            if (tbl.Rows[0][0].ToString() == DBNull.Value.ToString())
                txt_ID.Text = "1";
            else
            {
                txt_ID.Text = (Convert.ToInt32(tbl.Rows[0][0]) + 1).ToString();
            }
            btnAdd.Enabled = true;
            btnNew.Enabled = true;

            btnupdate.Enabled = false;
            btndelete.Enabled = false;
            btndeleteall.Enabled = false;
          

        }
        int row;
        private void show()
        {
            tbl.Clear();
            tbl = db.readData("select * from Unit", "");
            if (tbl.Rows.Count <= 0)
            {
                MessageBox.Show("هذة الشاشة لا يوجد بها بيانات");
            }
            else
            {
                txt_ID.Text = tbl.Rows[row][0].ToString();
                txt_CustName.Text = tbl.Rows[row][1].ToString();
             
            }
            btnAdd.Enabled = false;
            btnNew.Enabled = false;

            btnupdate.Enabled = true;
            btndelete.Enabled = true;
            btndeleteall.Enabled = true;
        }
        private void frm_Unit_Load(object sender, EventArgs e)
        {
            Autonumber();
        }

        private void btnlast_Click(object sender, EventArgs e)
        {
            tbl.Clear();
            tbl = db.readData("select count(Unit_ID) from Unit", "");
            row = Convert.ToInt32(tbl.Rows[0][0]) - 1;
            show();
        }

        private void btnlaverse_Click(object sender, EventArgs e)
        {
            if (row == 0)
            {
                tbl.Clear();
                tbl = db.readData("select count(Unit_ID) from Unit", "");
                row = Convert.ToInt32(tbl.Rows[0][0]) - 1;
                show();
            }
            else
            {
                row--;
                show();
            }
        }

        private void btnnext_Click(object sender, EventArgs e)
        {
            tbl.Clear();
            tbl = db.readData("select count(Unit_ID) from Unit", "");
            if (Convert.ToInt32(tbl.Rows[0][0]) - 1 == row)
            {
                row = 0;
                show();
            }
            else
            {
                row++;
                show();
            }
        }

        private void btnfierst_Click(object sender, EventArgs e)
        {
            row = 0;
            show();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
           
            tbl = db.readData("select * from Unit where Unit_Name=N'" + txt_CustName.Text + "'", "");
            if (tbl.Rows.Count > 0)
            {
                MessageBox.Show("هذا السم مدخل مسبقا", "تأكيد"); return;
            }
           if (txt_CustName.Text == "")
            {
                MessageBox.Show("الرجاء ادخال اسم الوحدة", "تاكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Information); return;
            }
            db.excutData("insert into Unit values(" + txt_ID.Text + ",N'" + txt_CustName.Text + "')","");
            Autonumber();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            Autonumber();
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            db.excutData("update Unit set Unit_Name=N'" + txt_CustName.Text + "'where Unit_ID="+txt_ID.Text+"","");
            Autonumber();

        }
    }
}