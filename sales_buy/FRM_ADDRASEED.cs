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
    public partial class FRM_ADDRASEED : DevExpress.XtraEditors.XtraForm
    {
        public FRM_ADDRASEED()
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
            tbl = db.readData("select * from Stock where Stock_ID="+cbxstock.SelectedValue+"", "");
            if (tbl.Rows.Count <= 0)
            {
                db.excutData("insert into Stock values (" + cbxstock.SelectedValue + ",0)","");
                tbl = db.readData("select * from Stock where Stock_ID=" + cbxstock.SelectedValue + "", "");

            }
            if (Convert.ToDecimal(tbl.Rows[0][1]) <= 0)
              
            {
                label4.Text = "0";
            }else if (Convert.ToDecimal(tbl.Rows[0][1]) >= 1)
            {
                label4.Text = Convert.ToDecimal(tbl.Rows[0][1]) +"";
            }
            nudcheck.Value = 1;
            txtreson.Clear();
            txtname.Clear();


        }
        private void FRM_ADDRASEED_Load(object sender, EventArgs e)
        {
            try {
                onloadscreen();

            } catch (Exception) { }
        }
        public void day1()
        {
            decimal kadno = 0, accno = 0, accountabb = 0;
            DataTable tblkad = new DataTable();
            tblkad.Clear();

            tblkad = db.readData("select isnull(max(J_No)+1,1)from Tbl_Jornal ", "");

            kadno = Convert.ToDecimal(tblkad.Rows[0][0]);

            string dd = dtpdate.Value.ToString("yyyy/MM/dd");
            txtkad.Text = kadno.ToString();
            string not = "سند قيد" + " / " + "ايداع رصيد في الخزنة";
            decimal cre = 0, deb = 0, diff = 0, kadd = 0, noo = 0;




            db.excutData("insert into Tbl_Jornal (J_No,J_Date,J_Note,Sum_Credit,Sum_Debit,Acc_Balance) values(" + txtkad.Text + ",N'" + dd + "',N'" + not + "'," + cre + "," + deb + "," + diff + ")","");


        }
        public void day2()
        {
            decimal kadno = 0, accno = 0, accountabb = 0;
            DataTable tblkad = new DataTable();
            tblkad.Clear();
            DataTable tblcountno_ = new DataTable();
            tblcountno_.Clear();
            tblkad = db.readData("select max(J_No)+1 from Tbl_Jornal ", "");
            kadno = Convert.ToDecimal(tblkad.Rows[0][0]);

            string dd = dtpdate.Value.ToString("yyyy/MM/dd");

            string not = dtpdate.Text + " / " + "سند قيد";
            decimal cre = 0, deb = 0, diff = 0, kadd = 0, noo = 0;

            //الى حساب نقدا او اجل
            try
            {
                int cash_ = 0, agel_ = 0; string nam1 = "", nam2 = "", nam3 = "";


              
                    nam1 = "راس المال";

                    not = "سند قيد" + " / " + "ايداع رصيد في الخزنة";

                    tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam1 + "'", "");
                    accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

                    for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
                    {

                        db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam1 + "',0," + nudcheck.Value + ",N'" + not + "'," + txtkad.Text + ")","");
                    }
                 nam3 = "الصناديق";
                not = "سند قيد" + " / " + "ايداع رصيد في الخزنة";

                tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam3 + "'", "");
                accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

                for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
                {

                    db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam3 + "'," + nudcheck.Value + ",0,N'" + not + "'," + txtkad.Text + ")","");
                }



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
                    MessageBox.Show("الرجاء ادخل اسم المودع", "تاكيد");return;
                }
                if (nudcheck.Value <= 1)
                {
                    MessageBox.Show("لا يجوز ان يكون المبلغ اقل من واحد", "تاكيد"); return;

                }
                db.excutData("update Stock set money=money+"+nudcheck.Value+ "where Stock_ID=" + cbxstock.SelectedValue + "","");
                db.excutData("insert into Stock_Insert (Stock_ID,Money,Date,Name,Type,reson)values("+cbxstock.SelectedValue+","+nudcheck.Value+",N'"+d+"',N'"+txtname.Text+"',N'ايداع يدوي',N'"+txtreson.Text+"')","");
                day1();
                day2();

                onloadscreen();
             
            }
        }
    }
}