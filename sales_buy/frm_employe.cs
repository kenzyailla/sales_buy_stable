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
    public partial class frm_employe : DevExpress.XtraEditors.XtraForm
    {
        public frm_employe()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();

        private void Autonumber()
        {
            tbl.Clear();
            tbl = db.readData("select max(Emp_ID) from Employee", "");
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
            txt_CustAdrrese.Clear();
            txt_CustName.Clear();
            txt_CustPhone.Clear();
            txt_Notes.Clear();

        }

        int row;
        private void show()
        {
            tbl.Clear();
            tbl = db.readData("select * from Employee", "");
            if (tbl.Rows.Count <= 0)
            {
                MessageBox.Show("هذة الشاشة لا يوجد بها بيانات");
            }
            else
            {
                txt_ID.Text = tbl.Rows[row][0].ToString();
                txt_CustName.Text = tbl.Rows[row][1].ToString();
                txtsalary.Text= tbl.Rows[row][2].ToString();
                dtpangel.Text= tbl.Rows[row][3].ToString();
                txt_CustAdrrese.Text = tbl.Rows[row][4].ToString();
                txt_CustPhone.Text = tbl.Rows[row][5].ToString();
                txt_Notes.Text = tbl.Rows[row][6].ToString();
            }
            btnAdd.Enabled = false;
            btnNew.Enabled = false;

            btnupdate.Enabled = true;
            btndelete.Enabled = true;
            btndeleteall.Enabled = true;
        }
        private void frm_employe_Load(object sender, EventArgs e)
        {
            try
            {
                Autonumber();
            }
            catch (Exception) { }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            Autonumber();
        }

        private void btnlast_Click(object sender, EventArgs e)
        {
            tbl.Clear();
            tbl = db.readData("select count(Emp_ID) from Employee", "");
            row = Convert.ToInt32(tbl.Rows[0][0]) - 1;
            show();
        }

        private void btnlaverse_Click(object sender, EventArgs e)
        {

            if (row == 0)
            {
                tbl.Clear();
                tbl = db.readData("select count(Emp_ID) from Employee", "");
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
            tbl = db.readData("select count(Emp_ID) from Employee", "");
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
            string d = dtpangel.Value.ToString("yyyy/MM/dd");

            if (txt_CustName.Text == "")
            {
                MessageBox.Show("الرجاء ادخال اسم الموظف", "تاكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Information); return;
            }
            db.excutData("insert into Employee values(" + txt_ID.Text + ",N'" + txt_CustName.Text + "'," + txtsalary.Text + ",N'" + d + "',N'" + txt_CustAdrrese.Text + "',N'" + txt_CustPhone.Text + "',N'" + txt_Notes.Text + "')","");
            Autonumber();
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            string d = dtpangel.Value.ToString("yyyy/MM/dd");

            db.excutData("update  Employee set Emp_Name=N'" + txt_CustName.Text + "',Salary=" + txtsalary.Text + ",Date=N'" + d + "',Emp_Addrese=N'" + txt_CustAdrrese.Text + "',Emp_Pone=N'" + txt_CustPhone.Text + "',[National _ID]=N'" + txt_Notes.Text + "'where Emp_ID=" + txt_ID.Text + "","");
            Autonumber();

        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل انت متاكد من عملية الحذف", "تاكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                db.excutData("delete from Employee where Emp_ID=" + txt_ID.Text + "","");
                Autonumber();

            }
        }

        private void btndeleteall_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("هل انت متاكد من عملية الحذف", "تاكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                db.excutData("delete from Employee","");
                Autonumber();

            }
        }
    }
}