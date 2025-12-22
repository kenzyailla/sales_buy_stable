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
    public partial class frm_customs : DevExpress.XtraEditors.XtraForm
    {
        public frm_customs()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();

        private void Autonumber()
        {
            tbl.Clear();
            tbl = db.readData("select max(Cust_ID) from Customers","");
            if (tbl.Rows[0][0].ToString() == DBNull.Value.ToString()) 
            txt_ID.Text = "1";
            else{
             txt_ID.Text=(Convert.ToInt32 (tbl.Rows[0][0])+ 1).ToString();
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
            tbl = db.readData("select * from Customers", "");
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


        private void frm_customs_Load(object sender, EventArgs e)
        {
            Autonumber();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            Autonumber();
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            if (txt_CustName.Text == "")
            {
                MessageBox.Show("الرجاء ادخال اسم العميل", "تاكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Information);return;
            }
            tbl.Clear();
            tbl = db.readData("select * from Customers where Cust_Name =N'" + txt_CustName.Text + "'", "");
            if (tbl.Rows.Count > 0)
            {
                MessageBox.Show("اسم العميل مدخل مسبقا", "تاكيد"); return;
            }
            db.excutData("insert into Customers values("+txt_ID.Text+",N'"+txt_CustName.Text+"',N'"+txt_CustAdrrese.Text+"',N'"+txt_CustPhone.Text+"',N'"+txt_Notes.Text+"',N'"+txtNationalIDNumber.Text+ "',N'" + txttaxno.Text + "')", "");
            db.excutData("insert into Kolhom values ("+txt_ID.Text+",N'"+txt_CustName.Text+ "',N'" + txtNationalIDNumber.Text + "',N'" + txttaxno.Text + "')", "");
            frm_account an = new frm_account();
            
            int cust = 1;

            if (cust == 1)
            {
                an.rbtn1.Checked = true;
            }
           
               decimal no__ = 0;
               an. txtab.Text = "1121";
                tbl = db.readData("select isnull( max(Acc_No),0)+1 from Tbl_Account where Acc_Parent_No=1121", "");
                no__ = Convert.ToDecimal(tbl.Rows[0][0]);

            an.txtaccount.Text = no__.ToString();
            an.txtacountname.Text = "";
            an.txtacountlevel.Text = "5";
            an.cbxaccount.Text = "فرعي";
            db.excutData("insert into Tbl_Account values(" + an.txtaccount.Text + "," + an.txtab.Text + ",N'" + txt_CustName.Text + "'," + an.cbxaccount.SelectedValue + "," + an.cbxreport.SelectedValue + "," + an.txtacountlevel.Text + "," + an.txtdebit.Text + "," + an.txtcreadit.Text + "," + an.txtraseed.Text + ")","");

            Autonumber();
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            db.excutData("update Customers set Cust_Name=N'" + txt_CustName.Text + "',Cust_Addrese=N'" + txt_CustAdrrese.Text + "',Cust_Phone=N'" + txt_CustPhone.Text + "',Notes=N'" + txt_Notes.Text + "' where Cust_ID=" + txt_ID.Text + "","");
            db.excutData("update Kolhom set Kol_Name=N'" + txt_CustName.Text + "' where Kol_ID=" + txt_ID.Text + "","");

            Autonumber();
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل انت متاكد من عملية الحذف", "تاكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                db.excutData("delete from Customers where Cust_ID=" + txt_ID.Text + "","");
                Autonumber();
            }
        }
        private void btndeleteall_Click(object sender, EventArgs e)
        {
            
        }

        private void btnlast_Click(object sender, EventArgs e)
        {
            tbl.Clear();
            tbl = db.readData("select count(Cust_ID) from Customers", "");
            row=Convert.ToInt32( tbl.Rows[0][0])-1;
            show();
        }

        private void btnfierst_Click(object sender, EventArgs e)
        {
            row = 0;
            show();
        }

        private void btnlaverse_Click(object sender, EventArgs e)
        {
            if (row == 0) {
                tbl.Clear();
                tbl = db.readData("select count(Cust_ID) from Customers", "");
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
            tbl = db.readData("select count(Cust_ID) from Customers", "");
            if (Convert.ToInt32(tbl.Rows[0][0])-1 == row)
            {
                row=0;
                show();
            }
            else
            {
                row ++;
                show();
            }
       
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            DataTable tblsearsh = new DataTable();
            tblsearsh.Clear();
            tblsearsh = db.readData("select * from Customers where Cust_Name like N'%" + txtsearsh.Text+"%'", "");
            try {
                txt_ID.Text = tblsearsh.Rows[0][0].ToString();
                txt_CustName.Text = tblsearsh.Rows[0][1].ToString();
                txt_CustAdrrese.Text = tblsearsh.Rows[0][2].ToString();
                txt_CustPhone.Text = tblsearsh.Rows[0][3].ToString();
                txt_Notes.Text = tblsearsh.Rows[0][4].ToString();




            } catch (Exception) { }
            btnAdd.Enabled = false;
            btnNew.Enabled = false;

            btnupdate.Enabled = true;
            btndelete.Enabled = true;
            btndeleteall.Enabled = true;


        }

        private void frm_customs_FormClosing(object sender, FormClosingEventArgs e)
        {
            try {

                frm_Sale.GetformSale.kolhom();

            } catch (Exception) { }
        }
    }
}