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
    public partial class FRM_StOCK : DevExpress.XtraEditors.XtraForm
    {
        public FRM_StOCK()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();

        private void Autonumber()
        {
            tbl.Clear();
            tbl = db.readData("select max(Stock_Id) from Stock_Data", "");
            if (tbl.Rows[0][0].ToString() == DBNull.Value.ToString())
                txtID.Text = "1";
            else
            {
                txtID.Text = (Convert.ToInt32(tbl.Rows[0][0]) + 1).ToString();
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
            tbl = db.readData("select * from Stock_Data", "");
            if (tbl.Rows.Count <= 0)
            {
                MessageBox.Show("هذة الشاشة لا يوجد بها بيانات");
            }
            else
            {
                txtID.Text = tbl.Rows[row][0].ToString();
                txtName.Text = tbl.Rows[row][1].ToString();
              
            }
            btnAdd.Enabled = false;
            btnNew.Enabled = false;

            btnupdate.Enabled = true;
            btndelete.Enabled = true;
            btndeleteall.Enabled = true;
        }
        private void FRM_StOCK_Load(object sender, EventArgs e)
        {
            Autonumber();
        }
        private void btnlast_Click(object sender, EventArgs e)
        {
        }

        private void btnfierst_Click(object sender, EventArgs e)
        {
           
        }

        private void btnlaverse_Click(object sender, EventArgs e)
        {





        }

        private void btnnext_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "")
            {
                MessageBox.Show("الرجاء ادخال اسم الخزنة", "تاكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Information); return;
            }
            db.excutData("insert into Stock_Data values(" + txtID.Text + ",N'" + txtName.Text + "')","");
            Autonumber();
            txtName.Text = "";
        }

        private void btnlast_Click_1(object sender, EventArgs e)
        {
            tbl.Clear();
            tbl = db.readData("select count(Stock_Id) from Stock_Data", "");
            row = Convert.ToInt32(tbl.Rows[0][0]) - 1;
            show();

        }

        private void btnlaverse_Click_1(object sender, EventArgs e)
        {
            if (row == 0)
            {
                tbl.Clear();
                tbl = db.readData("select count(Stock_Id) from Stock_Data", "");
                row = Convert.ToInt32(tbl.Rows[0][0]) - 1;
                show();
            }
            else
            {
                row--;
                show();
            }


        }

        private void btnnext_Click_1(object sender, EventArgs e)
        {
            tbl.Clear();
            tbl = db.readData("select count(Stock_Id) from Stock_Data", "");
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

        private void btnfierst_Click_1(object sender, EventArgs e)
        {
            row = 0;
            show();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            Autonumber();
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "")
            {
                MessageBox.Show("الرجاء ادخال اسم الخزنة", "تاكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Information); return;
            }
            db.excutData("update  Stock_Data set  Stock_Name=N'" + txtName.Text + "'where Stock_Id=" + txtID.Text + "","");
            Autonumber();
            txtName.Text = "";
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            if (tbl.Rows.Count >= 1)
            {
                MessageBox.Show("هل انت متاكد من حذف البيانات", "تاكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Information); return;


            }
            db.excutData("delete from Stock_Data where Stock_Id=" + txtID.Text + " ","");

            Autonumber();
        }

        private void btndeleteall_Click(object sender, EventArgs e)
        {
            if (tbl.Rows.Count >= 1)
            {
                MessageBox.Show("هل انت متاكد من حذف كل البيانات", "تاكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Information); return;
            }


                db.excutData("delete from Stock_Data ","");
            Autonumber();

        }

    }
}