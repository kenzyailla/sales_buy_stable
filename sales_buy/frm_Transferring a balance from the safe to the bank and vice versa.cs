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
    public partial class frm_Transferring_a_balance_from_the_safe_to_the_bank_and_vice_versa : DevExpress.XtraEditors.XtraForm
    {
        public frm_Transferring_a_balance_from_the_safe_to_the_bank_and_vice_versa()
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
            nudprice.Value = 0;
            txtbarcode.Clear();
          


        }

        private void frm_Transferring_a_balance_from_the_safe_to_the_bank_and_vice_versa_Load(object sender, EventArgs e)
        {
            fillstock();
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
            string not = "سند قيد" + " / " + "تحويل من الخزنة والبنك";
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

            string not = "سند قيد" + " / " + "تحويل من الخزنة والبنك";
            decimal cre = 0, deb = 0, diff = 0, kadd = 0, noo = 0;

            //الى حساب نقدا او اجل
            try
            {
                int cash_ = 0, agel_ = 0; string nam1 = "", nam2 = "", nam3 = "";

               
                   if (rbtnstock.Checked == true)
                    {
                       
                    nam1 = "الصناديق";
                    not = "سند قيد" + " / " + "تحويل من الخزنة للبنك";

                        tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam1 + "'", "");
                        accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

                        for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
                        {

                            db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam1 + "',0," + nudprice.Value + ",N'" + not + "'," + txtkad.Text + ")","");
                        }


                    nam3 = "بنك الاتحاد";
                    not = "سند قيد" + " / " + "تحويل من الخزنة للبنك";
                        tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam3 + "'", "");
                        accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

                        for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
                        {

                            db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam3 + "'," + nudprice.Value + ",0,N'" + not + "'," + txtkad.Text + ")","");
                        }

                   
                }
                if (rbtnbank.Checked == true)
                {
                    nam3 = "بنك الاتحاد";

                    not = "سند قيد" + " / " + "تحويل من البنك للخزنة";

                    tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam3 + "'", "");
                    accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

                    for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
                    {

                        db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam3 + "',0," + nudprice.Value + ",N'" + not + "'," + txtkad.Text + ")","");
                    }


                    nam1 = "الصناديق";
                    not = "سند قيد" + " / " + "تحويل من البنك للخزنة";
                    tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam1 + "'", "");
                    accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

                    for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
                    {

                        db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam1 + "'," + nudprice.Value + ",0,N'" + not + "',"+txtkad.Text+")","");
                    }


                }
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
            nudprice.Value = 0;
            txtbarcode.Clear();



     


    }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string d = dtpdate.Value.ToString("yyyy/MM/dd");

            if (cbxgroup.Items.Count < 0)
            {
                MessageBox.Show("الرجاء املئ بيانات الخزنات اولا", "تاكيد"); return;

            }


            if (nudprice.Value > Convert.ToDecimal(label4.Text))
            {
                MessageBox.Show("لا يمكن ان يكون مبلغ التحويل اكبر من المبلغ الموجود في الخزنة", "تاكيد"); return;

            }
            if (txtbarcode.Text == "")
            {
                MessageBox.Show("الرجاء ادخل اسم المسؤول عن التحويل", "تاكيد"); return;

            }
            if (rbtnstock.Checked == true)
            {
                if (nudprice.Value > Convert.ToDecimal(label4.Text))
                {
                    MessageBox.Show("لا يجوز مبلغ التحويل اكبر من المبلغ الموجود في الخزنة المحددة", "تاكيد"); return;
                }
                db.excutData("update Stock set money=money-" + nudprice.Value + "where Stock_ID=" + cbxgroup.SelectedValue + "","");
                db.excutData("insert into Stock_Pull (Stock_ID,Money,Date,Name,Type)values(" + cbxgroup.SelectedValue + "," + nudprice.Value + ",N'" + d + "',N'" + txtbarcode.Text + "',N'تحويل من الخزنة للبنك')","");
                db.excutData("update Bank set Money=Money+" + nudprice.Value + "","");
                db.excutData("insert into Bank_Insert (Date,Check_In,Type,Name)values(N'" + d + "'," + nudprice.Value + ",N'تحويل من الخزنة للبنك',N'" + txtbarcode.Text + "')","");
               
                //onloadscreen();
            }
            if (rbtnbank.Checked == true)
            {


                if (nudprice.Value > Convert.ToDecimal(label5.Text))
                {
                    MessageBox.Show("لا يجوز مبلغ التحويل اكبر من المبلغ الموجود في البنك ", "تاكيد"); return;
                }

                db.excutData("update Stock set money=money+" + nudprice.Value + "where Stock_ID=" + cbxgroup.SelectedValue + "","");
                db.excutData("insert into Stock_Insert (Stock_ID,Money,Date,Name,Type)values(" + cbxgroup.SelectedValue + "," + nudprice.Value + ",N'" + d + "',N'" + txtbarcode.Text + "',N'تحويل من خزنة اخرى')","");
                db.excutData("update Bank set Money=Money-" + nudprice.Value + "","");
                db.excutData("insert into Bank_Pull (Date,Check_In,type,Name)values(N'" + d + "'," + nudprice.Value + ",N'تحويل من البنك للخزنة',N'" + txtbarcode.Text + "')","");

            }
            //db.excutData("insert into Stock_Transfier (Money,Date,From_,To_,Name,reason)values(" + numericUpDown1.Value + ",N'" + d + "',N'" + cbxgroup.SelectedValue + "',N'" + comboBox1.SelectedValue + "',N'" + txtbarcode.Text + "',N'" + textBox1.Text + "')", "تمت العملية بنجاح");
            day1();
            day2();
            onloadscreen();

        }

       
    }
    }