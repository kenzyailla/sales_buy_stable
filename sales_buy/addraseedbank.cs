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
    public partial class frm_addraseedbank : DevExpress.XtraEditors.XtraForm
    {
        public frm_addraseedbank()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();
        private void onloadscreen()
        {
           
            tbl.Clear();
            tbl = db.readData("select * from Bank ", "");
            if (tbl.Rows.Count <= 0)
            {
                db.excutData("insert into Bank values (0)","");
                tbl = db.readData("select * from Bank ", "");

            }
            if (Convert.ToDecimal(tbl.Rows[0][0]) <= 0)

            {
                label4.Text = "0";
            }
            else if (Convert.ToDecimal(tbl.Rows[0][0]) >= 1)
            {
                label4.Text = Convert.ToDecimal(tbl.Rows[0][0]) + "";
            }
            nudcheck.Value = 1;
            txtname.Clear();
            txtbankname.Clear();
            txtno.Clear();

        }

        private void frm_addraseedbank_Load(object sender, EventArgs e)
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
            string not = "سند قيد" + " / " + "ايداع رصيد من الخزنة للبنك";
            decimal cre = 0, deb = 0, diff = 0, kadd = 0, noo = 0;
            string type_ = "";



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

            string not = "سند قيد" + " / " + "ايداع رصيد من الخزنة للبنك";
            decimal cre = 0, deb = 0, diff = 0, kadd = 0, noo = 0;

            //الى حساب نقدا او اجل
            try
            {
                int cash_ = 0, agel_ = 0; string nam1 = "", nam2 = "", nam3 = "";


               
                    nam1 = "الصناديق";

                    not = "سند قيد" + " / " + "ايداع رصيد من الخزنة للبنك";

                tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam1 + "'", "");
                    accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

                    for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
                    {

                        db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note)values(" + txtkad.Text + "," + accountabb + ",N'" + nam1 + "',0,"+nudcheck.Value+",N'" + not + "')","");
                    }


                    nam2 = "بنك الاتحاد";

                    not = "سند قيد" + " / " + "ايداع رصيد من الخزنة للبنك";

                tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam2 + "'", "");
                    accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

                    for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
                    {

                        db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note)values(" + txtkad.Text + "," + accountabb + ",N'" + nam2 + "'," + nudcheck.Value + ",0,N'" + not + "')","");
                    }

              
               



            }
            catch (Exception) { }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
          
                string d = dtpdate.Value.ToString("yyyy/MM/dd");
                 string dt = dtpestehkak.Value.ToString("yyyy/MM/dd");

            if (txtname.Text == "")
                {
                    MessageBox.Show("الرجاء ادخل اسم المودع", "تاكيد"); return;
                }
                if (nudcheck.Value <= 1)
                {
                    MessageBox.Show("لا يجوز ان يكون المبلغ اقل من واحد", "تاكيد"); return;

                }
                db.excutData("update Bank set money=money+"+nudcheck.Value+"","");


            db.excutData("insert into Bank_Insert (Date,[date _remender],Check_No,Check_In,Banke_Name,Type,Name)values(N'" + d + "',N'" + dt + "',"+txtno.Text+","+nudcheck.Value+",N'"+txtbankname.Text+"',N'ايداع يدوي',N'" + txtname.Text + "')","");
            int id = 1;
            try
            {
                id = Convert.ToInt32(db.readData("select max(Order_ID) from Bank_Insert", "").Rows[0][0]);

            }
            catch (Exception) { }
            db.excutData("insert into Bank_2023 (Name,Date,Remender_Date,Chech_No,Bank_Name,Check_In,checkout,onon) values(N'" + txtname.Text + "',N'" +d + "',N'" + dt + "'," + txtno.Text + ",N'" + txtbankname.Text + "'," + nudcheck.Value + ",'0',"+id+")","");
            day1();
            day2();
            onloadscreen();
           
        }
    }
}