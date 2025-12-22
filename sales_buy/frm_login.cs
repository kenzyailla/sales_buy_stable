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
    public partial class frm_login : DevExpress.XtraEditors.XtraForm
    {
        public frm_login()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();

        private void frm_login_Load(object sender, EventArgs e)
        {
            txtusername.Clear();
            txtusername.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Close();
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtusername_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                txtpassword.Focus();
            }
        }

        private void txtpassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                btnlogen_Click(null,null);
            }
        }

        private void btnlogen_Click(object sender, EventArgs e)
        {
            tbl.Clear();
            if (rbtmanger.Checked == true)
         
                tbl = db.readData("select * from Useres where User_Name=N'"+txtusername.Text+ "'and User_Password=N'"+txtpassword.Text+ "' and Type=N'مدير'", "");
            else if(rbtemp.Checked==true)
                tbl = db.readData("select * from Useres where User_Name=N'" + txtusername.Text + "'and User_Password=N'" + txtpassword.Text + "' and Type=N'مستخدم عادي'", "");
            if (tbl.Rows.Count <= 0)
            {
                DataTable tblstock = new DataTable();
                tblstock.Clear();
                db.readData("Select * from Stock_Data", "");
                if (tblstock.Rows.Count <= 0)
                {
                    string mm = "الخزنة الرئيسية";
                    db.excutData("insert into Stock_Data values(1,N'"+mm+"')","");
                }
                string type_ = "مدير";
                db.excutData("insert into Useres values(1,N'123',N123,N'"+type_+"',1,0)","");
                db.excutData("insert into User_Setting values(1,1,1,1,1,1,1,1)","");
                db.excutData("insert into User_Customers values(1,1,1)","");
                db.excutData("insert into User_Sale values(1,1,1,1,1)","");
                db.excutData("insert into User_Buy values(1,1,1,1)","");
                db.excutData("insert into User_Deserved values(1,1,1,1,1,1,1,1)","");
                db.excutData("insert into User_StockBank values(1,1,1,1,1,1,1,1,1)","");
                db.excutData("insert into User_Emp values(1,1,1,1,1,1,1,1)","");
                db.excutData("insert into User_Report values(1,1,1,1,1,1,1,1)","");
                db.excutData("insert into User_Return values(1,1,1)","");
                tbl.Clear();
                if (rbtmanger.Checked == true)

                    tbl = db.readData("select * from Useres where User_Name=N'" + txtusername.Text + "'and User_Password=N'" + txtpassword.Text + "' and Type=N'مدير'", "");
                else if (rbtemp.Checked == true)
                    tbl = db.readData("select * from Useres where User_Name=N'" + txtusername.Text + "'and User_Password=N'" + txtpassword.Text + "' and Type=N'مستخدم عادي'", "");

            }
            if (tbl.Rows.Count >= 1)
                {
                Properties.Settings.Default.user_name = txtusername.Text;
                Properties.Settings.Default.Stock_Id =Convert.ToInt32( tbl.Rows[0][4]);
                Properties.Settings.Default.Save();
                    this.Hide();
                    Form1 frm = new Form1();
                    frm.ShowDialog();
                }
          
            else
            {
                MessageBox.Show("كلمة المرور او اسم المستخدم المدخل خظأ", "تأكيد",MessageBoxButtons.OK,MessageBoxIcon.Warning);return;
            }
        }
    }
}