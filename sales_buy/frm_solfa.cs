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
    public partial class frm_solfa : DevExpress.XtraEditors.XtraForm
    {
        public frm_solfa()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();

        public void kolhom()
        {
            cbxname.DataSource = db.readData("select * from Employee", "");
            cbxname.DisplayMember = "Emp_Name";
            cbxname.ValueMember = "Emp_ID";



        }
        private void Autonumber()
        {
            tbl.Clear();
            tbl = db.readData("select max(Order_ID) from Salary", "");
            if (tbl.Rows[0][0].ToString() == DBNull.Value.ToString())
                txt_id.Text = "1";
            else
            {
                txt_id.Text = (Convert.ToInt32(tbl.Rows[0][0]) + 1).ToString();
            }

            cbxname.Text = "";
            rbtperson_CheckedChanged(null, null);
            txt_debit.Text = "مؤسسة يزن للتجهيزات العلمية";

        }string stock_id = "";
        private void frm_solfa_Load(object sender, EventArgs e)
        {
            kolhom();
            Autonumber();
            stock_id = "1";
        }

        private void rbtperson_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtperson.Enabled == true)
            {
                cbxname.Enabled = false;
                txtperson.Enabled = true;
            }
        }

        private void rbtemployee_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtemployee.Enabled == true)
            {
                cbxname.Enabled = true;
                txtperson.Enabled = false;
            }
        }
        //public void day1()
        //{
        //    decimal kadno = 0, accno = 0, accountabb = 0;
        //    DataTable tblkad = new DataTable();
        //    tblkad.Clear();

        //    tblkad = db.readData("select isnull(max(J_No)+1,1)from Tbl_Jornal ", "");

        //    kadno = Convert.ToDecimal(tblkad.Rows[0][0]);

        //    string dd = dtpsolaf.Value.ToString("yyyy/MM/dd");
        //    txtkad.Text = kadno.ToString();
        //    string not = "سند قيد" + " / " + "رواتب موظفين";
        //    decimal cre = 0, deb = 0, diff = 0, kadd = 0, noo = 0;
        //    string type_ = "";


        //        //cre = nudcheck.Value;
        //        //deb =nudcheck.Value ;

        //        db.excutData("insert into Tbl_Jornal (J_No,J_Date,J_Note,Sum_Credit,Sum_Debit,Acc_Balance) values(" + txtkad.Text + ",N'" + dd + "',N'" + not + "'," + cre + "," + deb + "," + diff + ")","");


        //}


        //public void day2()
        //{


        //    decimal kadno = 0, accno = 0, accountabb = 0;
        //    DataTable tblkad = new DataTable();
        //    tblkad.Clear();
        //    DataTable tblcountno_ = new DataTable();
        //    tblcountno_.Clear();
        //    tblkad = db.readData("select max(J_No)+1 from Tbl_Jornal ", "");
        //    kadno = Convert.ToDecimal(tblkad.Rows[0][0]);

        //    string dd = dtpsolaf.Value.ToString("yyyy/MM/dd");

        //    string not = "سند قيد" + " / " + "رواتب موظفين";
        //    decimal cre = 0, deb = 0, diff = 0, kadd = 0, noo = 0;

        //    //الى حساب نقدا او اجل
        //    try
        //    {
        //        int cash_ = 0, agel_ = 0; string nam1 = "", nam2 = "", nam3 = "";




        //        nam1 = "الصناديق";
        //        not = "سند قيد" + " / " + "رواتب موظفين";

        //        tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam1 + "'", "");
        //        accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

        //        for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
        //        {

        //            db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam1 + "',0," + nudcheck.Value + ",N'" + not + "'," + txtkad.Text + ")","");
        //        }


        //        nam3 = "تكاليف العمال و الموظفين";
        //        not = "سند قيد" + " / " + "رواتب موظفين";
        //        tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam3 + "'", "");
        //        accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

        //        for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
        //        {

        //            db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam3 + "'," + nudcheck.Value + ",0,N'" + not + "',"+txtkad.Text+")","");
        //        }



        //    }
        //    catch (Exception) { }
        //}
        public void day1()
        {
            try
            {
                decimal kadno = 0;
                DataTable tblkad = new DataTable();
                tblkad.Clear();

                tblkad = db.readData("SELECT ISNULL(MAX(J_No) + 1, 1) FROM Tbl_Jornal", "");

                if (tblkad.Rows.Count > 0 && tblkad.Rows[0][0] != DBNull.Value)
                {
                    kadno = Convert.ToDecimal(tblkad.Rows[0][0]);
                }
                else
                {
                    kadno = 1;
                }

                string dd = dtpsolaf.Value.ToString("yyyy/MM/dd");
                txtkad.Text = kadno.ToString();

                // تعديل الوصف ليكون خاصاً بالمرتبات
                string not = "سند صرف مرتبات موظفين";
                if (IsAdvancePayment())
                {
                    not = "سند صرف سلف موظفين";
                }

                // قيم افتراضية - سيتم تحديثها لاحقاً
                decimal cre = 0, deb = 0, diff = 0;

                db.excutData("INSERT INTO Tbl_Jornal (J_No, J_Date, J_Note, Sum_Credit, Sum_Debit, Acc_Balance) VALUES (" +
                            txtkad.Text + ", '" + dd + "', N'" + not + "', " + cre + ", " + deb + ", " + diff + ")", "");

            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في day1: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void day2()
        {
            try
            {
                decimal kadno = 0, accountabb = 0;
                DataTable tblkad = new DataTable();
                DataTable tblcountno_ = new DataTable();

                tblkad = db.readData("SELECT ISNULL(MAX(J_No), 0) FROM Tbl_Jornal", "");

                if (tblkad.Rows.Count > 0 && tblkad.Rows[0][0] != DBNull.Value)
                {
                    kadno = Convert.ToDecimal(tblkad.Rows[0][0]);
                }
                else
                {
                    MessageBox.Show("لا يوجد سند يومية مفتوح", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string not = "سند صرف مرتبات موظفين";
                if (IsAdvancePayment())
                {
                    not = "سند صرف سلف موظفين";
                }

                decimal paymentAmount = nudcheck.Value;
                if (paymentAmount <= 0)
                {
                    MessageBox.Show("يرجى إدخال مبلغ صحيح للمرتب", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // الصناديق - دائن (خروج نقدي) - باستخدام Acc_Aname
                tblcountno_ = db.readData("SELECT Acc_No, Acc_Aname FROM Tbl_Account WHERE Acc_Aname = N'الصناديق'", "");
                if (tblcountno_.Rows.Count > 0)
                {
                    accountabb = Convert.ToDecimal(tblcountno_.Rows[0]["Acc_No"]);
                    string accountName = tblcountno_.Rows[0]["Acc_Aname"].ToString();
                    db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
                                kadno + ", " + accountabb + ", N'" + accountName + "', 0, " + paymentAmount + ", N'" + not + "', " + kadno + ")", "");
                }
                else
                {
                    MessageBox.Show("حساب الصناديق غير موجود في النظام", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // مصروف مرتبات - مدين (مصروف تشغيلي) - باستخدام Acc_Aname
                tblcountno_ = db.readData("SELECT Acc_No, Acc_Aname FROM Tbl_Account WHERE Acc_Aname = N'مرتبات الموظفين'", "");
                if (tblcountno_.Rows.Count > 0)
                {
                    accountabb = Convert.ToDecimal(tblcountno_.Rows[0]["Acc_No"]);
                    string accountName = tblcountno_.Rows[0]["Acc_Aname"].ToString();
                    db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
                                kadno + ", " + accountabb + ", N'" + accountName + "', " + paymentAmount + ", 0, N'" + not + "', " + kadno + ")", "");
                }
                else
                {
                    // محاولة البحث باسم بديل - باستخدام Acc_Aname
                    tblcountno_ = db.readData("SELECT Acc_No, Acc_Aname FROM Tbl_Account WHERE Acc_Aname LIKE N'%مرتبات%' OR Acc_Aname LIKE N'%مرتب%' OR Acc_Aname LIKE N'%أجور%'", "");
                    if (tblcountno_.Rows.Count > 0)
                    {
                        accountabb = Convert.ToDecimal(tblcountno_.Rows[0]["Acc_No"]);
                        string accountName = tblcountno_.Rows[0]["Acc_Aname"].ToString();
                        db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
                                    kadno + ", " + accountabb + ", N'" + accountName + "', " + paymentAmount + ", 0, N'" + not + "', " + kadno + ")", "");
                    }
                    else
                    {
                        // إذا لم يوجد حساب مرتبات، استخدم حساب المصروفات العمومية
                        tblcountno_ = db.readData("SELECT Acc_No, Acc_Aname FROM Tbl_Account WHERE Acc_Aname LIKE N'%مصروفات%عمومية%' OR Acc_Aname LIKE N'%مصروفات%'", "");
                        if (tblcountno_.Rows.Count > 0)
                        {
                            accountabb = Convert.ToDecimal(tblcountno_.Rows[0]["Acc_No"]);
                            string accountName = tblcountno_.Rows[0]["Acc_Aname"].ToString();
                            db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
                                        kadno + ", " + accountabb + ", N'" + accountName + "', " + paymentAmount + ", 0, N'" + not + "', " + kadno + ")", "");
                        }
                        else
                        {
                            MessageBox.Show("حساب المصروفات غير موجود في النظام", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                }

                // تحديث المجاميع في الجدول الرئيسي
                UpdateJournalTotals(kadno);

                MessageBox.Show("تم حفظ سند صرف المرتبات بنجاح", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في day2: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // دالة تحديث مجاميع اليومية
        private void UpdateJournalTotals(decimal journalNo)
        {
            try
            {
                // حساب المجاميع من جدول التفاصيل
                DataTable totals = db.readData(
                    "SELECT SUM(Acc_Debit) as TotalDebit, SUM(Acc_Credit) as TotalCredit " +
                    "FROM Tbl_Jornal_Detailes WHERE J_No = " + journalNo, "");

                if (totals.Rows.Count > 0)
                {
                    decimal totalDebit = totals.Rows[0]["TotalDebit"] != DBNull.Value ?
                        Convert.ToDecimal(totals.Rows[0]["TotalDebit"]) : 0;
                    decimal totalCredit = totals.Rows[0]["TotalCredit"] != DBNull.Value ?
                        Convert.ToDecimal(totals.Rows[0]["TotalCredit"]) : 0;
                    decimal balance = totalDebit - totalCredit;

                    // تحديث الجدول الرئيسي
                    db.excutData("UPDATE Tbl_Jornal SET " +
                                "Sum_Debit = " + totalDebit + ", " +
                                "Sum_Credit = " + totalCredit + ", " +
                                "Acc_Balance = " + balance + " " +
                                "WHERE J_No = " + journalNo, "");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحديث المجاميع: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // دالة مساعدة للتحقق إذا كان السداد سلفة
        private bool IsAdvancePayment()
        {
            // هنا يمكنك إضافة منطق التحكم الخاص بك
            // مثال: إذا كان هناك CheckBox يسمى chkAdvance
            // return chkAdvance.Checked;
            return false;
        }
        // دالة مساعدة للتحقق إذا كان السداد سلفة
      
     


        private void btnAdd_Click(object sender, EventArgs e)
        {
            decimal stock_Mony = 0;
            tbl.Clear();
            tbl = db.readData("select * from Stock where Stock_ID="+stock_id+"", "");
            stock_Mony =Convert.ToDecimal( tbl.Rows[0][1]);
            if ( cbxname.Items.Count <= 0)
            {
                MessageBox.Show("تأكد من اكمال بيانات الموظفين", "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }
            if (nudcheck.Value <= 0)
            {
                MessageBox.Show("لايمكن ان تكون الكمية المسحوبة اقل من واحد", "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;

            }
            string d = dtpsolaf.Value.ToString("yyyy/MM/dd");
            string dt = dtpestehkak.Value.ToString("yyyy/MM/dd");
            string name = "";
            if (rbtemployee.Checked == true)
            {
                name = cbxname.Text;
            }
            else
            {
                name = txtperson.Text;
            }
            if (nudcheck.Value > stock_Mony)
            {
                MessageBox.Show("لا يوجد هذا المبلغ في الخزنة", "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;

            }
            if (rbtemployee.Checked == true)
            {
                db.excutData("insert into Employee_salaryMines(Emp_ID,Emp_Name,Date,Price,Pay)values(" + cbxname.SelectedValue + ",N'" + name + "',N'" + d + "'," + nudcheck.Value + ",'No')","");
            }
            db.excutData("insert into Stock_Pull (Stock_ID,Money,Date,Name,Type)values(" + stock_id + "," + nudcheck.Value + ",N'" + d + "',N'" + txt_debit.Text + "',N'سحب سلفة')","");
            db.excutData("update Stock set money=money - "+nudcheck.Value+ "where Stock_ID="+stock_id+"","");
            db.excutData("insert into Salary values(" + txt_id.Text + ",N'" +txt_debit.Text + "',N'" + name + "',N'" + d + "',N'" + dt + "',"+nudcheck.Value+",N'"+txtnots.Text+"')","");
            day1();
            day2();
            Autonumber();

        }
    }
}