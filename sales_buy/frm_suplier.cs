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
    public partial class frm_suplier : DevExpress.XtraEditors.XtraForm
    {
        public frm_suplier()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();

        private void Autonumber()
        {
            tbl.Clear();
            tbl = db.readData("select max(Sup_ID) from Supplierse", "");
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
            tbl = db.readData("select * from Supplierse", "");
            if (tbl.Rows.Count <= 0)
            {
                MessageBox.Show("هذة الشاشة لا يوجد بها بيانات");
            }
            else
            {
                txt_ID.Text = tbl.Rows[row][0].ToString();
                txt_CustName.Text = tbl.Rows[row][1].ToString();
                txt_CustAdrrese.Text = tbl.Rows[row][2].ToString();
                txt_CustPhone.Text = tbl.Rows[row][3].ToString();
                txt_Notes.Text = tbl.Rows[row][4].ToString();
            }
            btnAdd.Enabled = false;
            btnNew.Enabled = false;

            btnupdate.Enabled = true;
            btndelete.Enabled = true;
            btndeleteall.Enabled = true;
        }

           private void frm_suplier_Load(object sender, EventArgs e)
        {
            Autonumber();
        }

        private void btnfierst_Click(object sender, EventArgs e)
        {
            row = 0;
            show();
        }

        private void btnnext_Click(object sender, EventArgs e)
        {
            tbl.Clear();
            tbl = db.readData("select count(Sup_ID) from Supplierse", "");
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

        private void btnlaverse_Click(object sender, EventArgs e)
        {
            if (row == 0)
            {
                tbl.Clear();
                tbl = db.readData("select count(Sup_ID) from Supplierse", "");
                row = Convert.ToInt32(tbl.Rows[0][0]) - 1;
                show();
            }
            else
            {
                row--;
                show();
            }
        }

        private void btnlast_Click(object sender, EventArgs e)
        {
            tbl.Clear();
            tbl = db.readData("select count(Sup_ID) from Supplierse", "");
            row = Convert.ToInt32(tbl.Rows[0][0]) - 1;
            show();
        }

        private void btnAddd_Click(object sender, EventArgs e)
        {
            if (txt_CustName.Text == "")
            {
                MessageBox.Show("الرجاء ادخال اسم المورد", "تاكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Information); return;
            }
            db.excutData("insert into Supplierse values(" + txt_ID.Text + ",N'" + txt_CustName.Text + "',N'" + txt_CustAdrrese.Text + "',N'" + txt_CustPhone.Text + "',N'" + txt_Notes.Text + "')","");
            db.excutData("insert into Kolhom (Kol_ID,Kol_Name) values(" + txt_ID.Text+",N'"+txt_CustName.Text+"')","");
            Autonumber();
        }

        private void btnNeww_Click(object sender, EventArgs e)
        {
            Autonumber();
        }

        private void btnupdatee_Click(object sender, EventArgs e)
        {
            db.excutData("update Supplierse set Sup_Name=N'" + txt_CustName.Text + "',Cust_Addrese=N'" + txt_CustAdrrese.Text + "',Cust_Phone=N'" + txt_CustPhone.Text + "',Notes=N'" + txt_Notes.Text + "' where Sup_ID=" + txt_ID.Text + "","");
            Autonumber();

        }

        private void btndeletee_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل انت متاكد من عملية الحذف", "تاكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                db.excutData("delete from Supplierse where Sup_ID=" + txt_ID.Text + "","");
                Autonumber();
            }
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            DataTable tblsearsh = new DataTable();
            tblsearsh.Clear();
            tblsearsh = db.readData("select * from Supplierse where Sup_Name like N'%" + txtsearsh.Text + "%'", "");
            try
            {
                txt_ID.Text = tblsearsh.Rows[0][0].ToString();
                txt_CustName.Text = tblsearsh.Rows[0][1].ToString();
                txt_CustAdrrese.Text = tblsearsh.Rows[0][2].ToString();
                txt_CustPhone.Text = tblsearsh.Rows[0][3].ToString();
                txt_Notes.Text = tblsearsh.Rows[0][4].ToString();




            }
            catch (Exception) { }
            btnAdd.Enabled = false;
            btnNew.Enabled = false;

            btnupdate.Enabled = true;
            btndelete.Enabled = true;
            btndeleteall.Enabled = true;


        }

        private void frm_suplier_FormClosing(object sender, FormClosingEventArgs e)
        {
            try {

                frm_Buy.GetformBuy.kolhom();


            } catch (Exception) { }
        }
    }
   
}