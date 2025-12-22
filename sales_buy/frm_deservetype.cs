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
    public partial class frm_deservetype : DevExpress.XtraEditors.XtraForm
    {
        public frm_deservetype()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();

        private void Autonumber()
        {
            tbl.Clear();
            tbl = db.readData("select max(Des_ID) from Deserved_Type", "");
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
            txt_name.Clear();
          

        }
        int row;
        private void show()
        {
            tbl.Clear();
            tbl = db.readData("select * from Deserved_Type", "");
            if (tbl.Rows.Count <= 0)
            {
                MessageBox.Show("هذة الشاشة لا يوجد بها بيانات");
            }
            else
            {
                txt_ID.Text = tbl.Rows[row][0].ToString();
                txt_name.Text = tbl.Rows[row][1].ToString();
               
            }
            btnAdd.Enabled = false;
            btnNew.Enabled = false;

            btnupdate.Enabled = true;
            btndelete.Enabled = true;
            btndeleteall.Enabled = true;
        }
        private void frm_deservetype_Load(object sender, EventArgs e)
        {
            Autonumber();
        }

        private void btnlast_Click(object sender, EventArgs e)
        {
            tbl.Clear();
            tbl = db.readData("select count(Des_ID) from Deserved_Type", "");
            row = Convert.ToInt32(tbl.Rows[0][0]) - 1;
            show();

        }

        private void btnlaverse_Click(object sender, EventArgs e)
        {
            if (row == 0)
            {
                tbl.Clear();
                tbl = db.readData("select count(Des_ID) from Deserved_Type", "");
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
            tbl = db.readData("select count(Des_ID) from Deserved_Type", "");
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
            if (txt_name.Text == "")
            {
                MessageBox.Show("الرجاء ادخال اسم النوع", "تاكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Information); return;
            }
            db.excutData("insert into Deserved_Type values(" + txt_ID.Text + ",N'" + txt_name.Text + "')","");
            Autonumber();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            Autonumber();
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            if (txt_name.Text == "")
            {
                MessageBox.Show("الرجاء ادخال اسم النوع", "تاكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Information); return;
            }
            db.excutData("update  Deserved_Type set Name=N'" + txt_name.Text + "'where Des_ID=" + txt_ID.Text + "","");
            Autonumber();
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل انت متاكد من عملية الحذف", "تاكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                db.excutData("delete from Deserved_Type where Des_ID=" + txt_ID.Text + "","");
                Autonumber();
            }

        }
    }
}