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
using System.IO;
using Newtonsoft.Json;
namespace sales_buy
{
    public partial class frm_kabd : DevExpress.XtraEditors.XtraForm
    {
        public frm_kabd()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            CustomizeLabels(this);
        }
        database db = new database();
        DataTable tbl = new DataTable();
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            // مثال: تدرج لوني من الأزرق الفاتح إلى الأبيض
            using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                this.ClientRectangle,
                Color.LightSkyBlue,
                Color.White,
                45f))
            {
                g.FillRectangle(brush, this.ClientRectangle);
            }
        }



        public void kolhom()
        {
            cbxcustkabd.DataSource = db.readData("select * from Kolhom", "");
            cbxcustkabd.DisplayMember = "Kol_Name";
            cbxcustkabd.ValueMember = "Kol_ID";



        }

        public void fillcust()
        {
            cbxcustkabd.DataSource = db.readData("select * from Customers", "");
            cbxcustkabd.DisplayMember = "Cust_Name";
            cbxcustkabd.ValueMember = "Cust_ID";



        }
        public void fillsup()
        {



        }

        private void CustomizeLabels(Form form)
        {
            foreach (Control control in form.Controls)
            {
                if (control is Label lbl)
                {
                    lbl.BackColor = Color.Transparent; // يخلي الخلفية نفس لون الفورم
                    lbl.ForeColor = Color.Black;       // لون النص (ممكن تغيره حسب ذوقك)
                    lbl.Font = new Font("Noto Kufi Arabic", 11, FontStyle.Regular);
                    lbl.AutoSize = true;               // يضمن ظهور النص كامل
                }
            }

        }

        private void frm_kabd_Load(object sender, EventArgs e)
        {
            try
            {
                fillcust();
                kolhom();

                cbxname.Text = "بنك الاتحاد";
            }
            catch (Exception) { }
            // إنشاء متدرج لوني من أعلى لأسفل



        }
        //public void day1()
        //{
        //    decimal kadno = 0, accno = 0, accountabb = 0;
        //    DataTable tblkad = new DataTable();
        //    tblkad.Clear();

        //    tblkad = db.readData("select isnull(max(J_No)+1,1)from Tbl_Jornal ", "");

        //    kadno = Convert.ToDecimal(tblkad.Rows[0][0]);

        //    string dd = dtpdate.Value.ToString("yyyy/MM/dd");
        //    txtkad.Text = kadno.ToString();
        //    string not = "سند قيد" + " / " + Convert.ToString(txtId.Text);
        //    decimal cre = 0, deb = 0, diff = 0, kadd = 0, noo = 0;
        //    string type_ = "";



        //    db.excutData("insert into Tbl_Jornal (J_No,J_Date,J_Note,Sum_Credit,Sum_Debit,Acc_Balance) values(" + txtkad.Text + ",N'" + dd + "',N'" + not + "'," + cre + "," + deb + "," + diff + ")","");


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

        //    string dd = dtpdate.Value.ToString("yyyy/MM/dd");

        //    string not = dtpdate.Text + " / " + "سند قيد";
        //    decimal cre = 0, deb = 0, diff = 0, kadd = 0, noo = 0;

        //    //الى حساب نقدا او اجل
        //    try
        //    {
        //        int cash_ = 0, agel_ = 0; string nam1 = "",nam2="", nam3 = "";


        //        if (nud_cash.Value > 0)
        //        {
        //            nam1 = "الصناديق";

        //            not = "سند قيد" + " / " + Convert.ToString(txtId.Text);

        //            tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam1 + "'", "");
        //            accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

        //            for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
        //            {

        //                db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam1 + "'," + nud_cash.Value + ",0,N'" + not + "',"+txtkad.Text+")","");
        //            }


        //                nam2 = "بنك الاتحاد";

        //                not = "سند قيد" + " / " + Convert.ToString(txtId.Text);

        //                tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam2 + "'", "");
        //                accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

        //                for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
        //                {

        //                    db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam2 + "'," + nudcheck.Value + ",0,N'" + not + "'," + txtkad.Text + ")","");
        //                }

        //        }
        //        if (nud_cash.Value < 1)
        //        {
        //            nam1 = "بنك الاتحاد";

        //            not = "سند قيد" + " / " + Convert.ToString(txtId.Text);

        //            tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam1 + "'", "");
        //            accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

        //            for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
        //            {

        //                db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam1 + "'," + nudcheck.Value + ",0,N'" + not + "'," + txtkad.Text + ")","");
        //            }

        //        }
        //            nam3 = "العملاء";
        //        not = "سند قيد" + " / " + Convert.ToString(txtId.Text);

        //        tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam3 + "'", "");
        //        accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

        //        for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
        //        {

        //            db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam3 + "',0," + txttotal.Text + ",N'" + not + "'," + txtkad.Text + ")","");
        //        }



        //    }
        //    catch (Exception) { }
        //}

        //public void day1()
        //{
        //    try
        //    {
        //        decimal kadno = 0;
        //        DataTable tblkad = new DataTable();
        //        tblkad.Clear();

        //        tblkad = db.readData("SELECT ISNULL(MAX(J_No) + 1, 1) FROM Tbl_Jornal", "");

        //        if (tblkad.Rows.Count > 0 && tblkad.Rows[0][0] != DBNull.Value)
        //        {
        //            kadno = Convert.ToDecimal(tblkad.Rows[0][0]);
        //        }
        //        else
        //        {
        //            kadno = 1;
        //        }

        //        string dd = dtpdate.Value.ToString("yyyy/MM/dd");
        //        txtkad.Text = kadno.ToString();
        //        string not = "سند قبض" + " / " + Convert.ToString(txtId.Text);

        //        // قيم افتراضية - سيتم تحديثها لاحقاً
        //        decimal cre = 0, deb = 0, diff = 0;

        //        db.excutData("INSERT INTO Tbl_Jornal (J_No, J_Date, J_Note, Sum_Credit, Sum_Debit, Acc_Balance) VALUES (" +
        //                    txtkad.Text + ", N'" + dd + "', N'" + not + "', " + cre + ", " + deb + ", " + diff + ")", "");

        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("خطأ في day1: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}

        //public void day2()
        //{
        //    try
        //    {
        //        decimal kadno = 0, accountabb = 0;
        //        DataTable tblkad = new DataTable();
        //        DataTable tblcountno_ = new DataTable();

        //        tblkad = db.readData("SELECT ISNULL(MAX(J_No), 0) FROM Tbl_Jornal", "");

        //        if (tblkad.Rows.Count > 0 && tblkad.Rows[0][0] != DBNull.Value)
        //        {
        //            kadno = Convert.ToDecimal(tblkad.Rows[0][0]);
        //        }
        //        else
        //        {
        //            kadno = 1;
        //        }

        //        string not = "سند قبض" + " / " + Convert.ToString(txtId.Text);

        //        // التحقق من القيم قبل الاستخدام
        //        if (string.IsNullOrEmpty(txttotal.Text)) txttotal.Text = "0";
        //        decimal totalAmount = Convert.ToDecimal(txttotal.Text);

        //        if (totalAmount <= 0)
        //        {
        //            MessageBox.Show("يرجى إدخال مبلغ صحيح", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //            return;
        //        }

        //        // العملاء - دائن (تقليل ديون العملاء)
        //        tblcountno_ = db.readData("SELECT Acc_No FROM Tbl_Account WHERE Acc_Aname = N'العملاء'", "");
        //        if (tblcountno_.Rows.Count > 0)
        //        {
        //            accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
        //            db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
        //                        kadno + ", " + accountabb + ", N'العملاء', 0, " + totalAmount + ", N'" + not + "', " + kadno + ")", "");
        //        }
        //        else
        //        {
        //            MessageBox.Show("حساب العملاء غير موجود في النظام", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            return;
        //        }

        //        // قبض نقدي أو شيك
        //        if (nud_cash.Value > 0)
        //        {
        //            // الصناديق - مدين (دخول نقدي)
        //            tblcountno_ = db.readData("SELECT Acc_No FROM Tbl_Account WHERE Acc_Aname = N'الصناديق'", "");
        //            if (tblcountno_.Rows.Count > 0)
        //            {
        //                accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
        //                db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
        //                            kadno + ", " + accountabb + ", N'الصناديق', " + nud_cash.Value + ", 0, N'" + not + "', " + kadno + ")", "");
        //            }
        //        }

        //        // قبض بشيك
        //        if (nudcheck.Value > 0)
        //        {
        //            // بنك الاتحاد - مدين (زيادة رصيد البنك)
        //            tblcountno_ = db.readData("SELECT Acc_No FROM Tbl_Account WHERE Acc_Aname = N'بنك الاتحاد'", "");
        //            if (tblcountno_.Rows.Count > 0)
        //            {
        //                accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
        //                db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
        //                            kadno + ", " + accountabb + ", N'بنك الاتحاد', " + nudcheck.Value + ", 0, N'" + not + "', " + kadno + ")", "");
        //            }
        //            else
        //            {
        //                // البحث عن أي حساب بنك بديل
        //                tblcountno_ = db.readData("SELECT Acc_No, Acc_Aname FROM Tbl_Account WHERE Acc_Aname LIKE N'%بنك%'", "");
        //                if (tblcountno_.Rows.Count > 0)
        //                {
        //                    accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
        //                    string bankName = tblcountno_.Rows[0]["Acc_Aname"].ToString();
        //                    db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
        //                                kadno + ", " + accountabb + ", N'" + bankName + "', " + nudcheck.Value + ", 0, N'" + not + "', " + kadno + ")", "");
        //                }
        //                else
        //                {
        //                    MessageBox.Show("حساب البنك غير موجود في النظام", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //                    return;
        //                }
        //            }
        //        }

        //        // التحقق من توازن المبالغ
        //        decimal cashAmount = nud_cash.Value;
        //        decimal checkAmount = nudcheck.Value;
        //        decimal receivedTotal = cashAmount + checkAmount;

        //        if (receivedTotal != totalAmount)
        //        {
        //            MessageBox.Show($"المبلغ المستلم ({receivedTotal}) لا يساوي المبلغ الإجمالي ({totalAmount})", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //        }

        //        // تحديث المجاميع في الجدول الرئيسي
        //        UpdateJournalTotals(kadno);

        //        MessageBox.Show("تم حفظ سند القبض بنجاح", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);

        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("خطأ في day2: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}
        public void day1()
        {
            try
            {
                decimal kadno = 0;
                DataTable tblkad = new DataTable();
                tblkad.Clear();

                tblkad = db.readData("SELECT ISNULL(MAX(J_No) + 1, 1) FROM Tbl_Jornal", "");
                kadno = Convert.ToDecimal(tblkad.Rows[0][0]);

                string dd = dtpdate.Value.ToString("yyyy/MM/dd");
                txtkad.Text = kadno.ToString();
                string not = "سند قبض";

                decimal cre = 0, deb = 0, diff = 0;

                db.excutData("INSERT INTO Tbl_Jornal (J_No, J_Date, J_Note, Sum_Credit, Sum_Debit, Acc_Balance) VALUES (" +
                            kadno + ", N'" + dd + "', N'" + not + "', " + cre + ", " + deb + ", " + diff + ")", "");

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
                kadno = Convert.ToDecimal(tblkad.Rows[0][0]);

                string customerName = "اسم العميل"; // من cbx_sup
                decimal totalAmount = Convert.ToDecimal(txttotal.Text);

                if (totalAmount <= 0)
                {
                    MessageBox.Show("يرجى إدخال مبلغ صحيح", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 1. العملاء - دائن
                tblcountno_ = db.readData("SELECT Acc_No FROM Tbl_Account WHERE Acc_Aname = N'العملاء'", "");
                if (tblcountno_.Rows.Count > 0)
                {
                    accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
                    db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
                                kadno + ", " + accountabb + ", N'العملاء', 0, " + totalAmount + ", N'سند قبض / " + customerName + "', " + kadno + ")", "");
                }
                else
                {
                    MessageBox.Show("حساب العملاء غير موجود", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 2. قبض نقدي
                decimal cashAmount = nud_cash.Value;
                if (cashAmount > 0)
                {
                    tblcountno_ = db.readData("SELECT Acc_No FROM Tbl_Account WHERE Acc_Aname = N'الصناديق'", "");
                    if (tblcountno_.Rows.Count > 0)
                    {
                        accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
                        db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
                                    kadno + ", " + accountabb + ", N'الصناديق', " + cashAmount + ", 0, N'سند قبض نقدي / " + customerName + "', " + kadno + ")", "");
                    }
                }

                // 3. قبض بشيكات
                decimal checkAmount = 0;
                int checkNumber = 1;
                foreach (DataGridViewRow row in dgvstore.Rows)
                {
                    if (!row.IsNewRow && row.Cells[6].Value != null && row.Cells[4].Value != null)
                    {
                        string bankName = row.Cells[4].Value.ToString();
                        string checkNo = row.Cells[3].Value?.ToString() ?? "غير محدد";
                        decimal amount = Convert.ToDecimal(row.Cells[6].Value);
                        checkAmount += amount;

                        tblcountno_ = db.readData("SELECT Acc_No FROM Tbl_Account WHERE Acc_Aname = N'" + bankName + "'", "");
                        if (tblcountno_.Rows.Count > 0)
                        {
                            accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
                            string note = $"سند قبض / {customerName} / الشيك {checkNumber} / رقم {checkNo}";

                            db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
                                        kadno + ", " + accountabb + ", N'" + bankName + "', " + amount + ", 0, N'" + note + "', " + kadno + ")", "");

                            checkNumber++;
                        }
                    }
                }

                // التحقق من التوازن
                decimal receivedTotal = cashAmount + checkAmount;
                if (receivedTotal != totalAmount)
                {
                    MessageBox.Show($"تحذير: المبلغ المستلم ({receivedTotal:N2}) لا يساوي المبلغ الإجمالي ({totalAmount:N2})",
                                    "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                UpdateJournalTotals(kadno);

                MessageBox.Show($"تم حفظ سند القبض بنجاح", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في حفظ سند القبض: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void UpdateJournalTotals(decimal journalNo)
        {
            try
            {
                // حساب المجاميع من التفاصيل
                string sumQuery = @"
            SELECT 
                ISNULL(SUM(Acc_Debit), 0) as TotalDebit,
                ISNULL(SUM(Acc_Credit), 0) as TotalCredit,
                ISNULL(SUM(Acc_Debit), 0) - ISNULL(SUM(Acc_Credit), 0) as Balance
            FROM Tbl_Jornal_Detailes 
            WHERE J_No = " + journalNo;

                DataTable sums = db.readData(sumQuery, "");
                if (sums.Rows.Count > 0)
                {
                    decimal totalDebit = Convert.ToDecimal(sums.Rows[0]["TotalDebit"]);
                    decimal totalCredit = Convert.ToDecimal(sums.Rows[0]["TotalCredit"]);
                    decimal balance = Convert.ToDecimal(sums.Rows[0]["Balance"]);

                    // تحديث الجدول الرئيسي
                    db.excutData("UPDATE Tbl_Jornal SET Sum_Debit = " + totalDebit +
                                ", Sum_Credit = " + totalCredit +
                                ", Acc_Balance = " + balance +
                                " WHERE J_No = " + journalNo, "");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحديث المجاميع: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            //string d = dtpdate.Value.ToString("yyyy/MM/dd");
            //string dp = dtpestehkak.Value.ToString("yyyy/MM/dd");

            //decimal totalcheck = 0, totcheck = 0,balance = 0, credit = 0, debit = 0;
            //tbl.Clear();
            //for(int i = 0; i <= dgvstore.Rows.Count - 1; i++)
            //{
            //    totcheck += Convert.ToDecimal(dgvstore.Rows[i].Cells[5].Value);
            //}
            //txtnewtotal.Text= (Convert.ToDecimal(nud_cash.Value) + Convert.ToDecimal(totalcheck)).ToString();
            //string typeorder = "";
            //typeorder = "سند قبض";

            //debit = Convert.ToDecimal(txtnewtotal.Text);
            //balance = debit - credit;
            //credit = 0;
            //balance = 0;
            //db.excutData("insert into DEPARTMENT values(" + txtId.Text + ",N'" + typeorder + "',0," + cbxcustkabd.SelectedValue + ",N'" + d + "'," + credit + "," + debit + "," + balance + ")","");


            //for (int i = 0; i <= dgvstore.Rows.Count - 1; i++)
            //{


            //    totalcheck += Convert.ToDecimal(dgvstore.Rows[i].Cells[5].Value);
            //    db.excutData("insert into Bank_2023 (Name,Date,Remender_Date,Chech_No,Bank_Name,Check_In,checkout,nono) values(N'" + dgvstore.Rows[i].Cells[0].Value + "',N'" + dgvstore.Rows[i].Cells[1].Value + "',N'" + dgvstore.Rows[i].Cells[2].Value + "'," + dgvstore.Rows[i].Cells[3].Value + ",N'" + dgvstore.Rows[i].Cells[4].Value + "'," + dgvstore.Rows[i].Cells[5].Value + "," + dgvstore.Rows[i].Cells[6].Value + "," + dgvstore.Rows[i].Cells[7].Value + ")","");
            //}

            //txttotal.Text = (Convert.ToDecimal(nud_cash.Value) + Convert.ToDecimal(totalcheck)).ToString();
            //if (nudcheck.Value == 0)
            //{
            //    cbxname.Text = "بنك الاتحاد";
            //}


            //db.excutData("insert into KABD (kabd_ID,Cust_ID,Price,Date,Reasion,Bank_Name,CheckNO,RemenderDate,PriceCheck,totalcheck,order_id) values(" + txtId.Text + "," + cbxcustkabd.SelectedValue + "," + nud_cash.Value + ",N'" + d + "',N'" + txtnote.Text + "',N'" + cbxname.Text + "'," + txtno.Text + ",N'" + dp + "'," + totalcheck + "," + txttotal.Text + "," + txtrabt.Text + ")","");
            //if (nudcheck.Value > 0)
            //{
            //    for(int i = 0; i <= dgvstore.Rows.Count - 1; i++)
            //    {
            //        db.excutData("update Bank set Money=Money+" + dgvstore.Rows[i].Cells[5].Value + "","");

            //    }
            //}
            //day1();
            //day2();
            //txtId.Clear();
            //cbxcustkabd.Text = "";
            //txtnote.Clear();

            string d = dtpdate.Value.ToString("yyyy/MM/dd");
            string dp = dtpestehkak.Value.ToString("yyyy/MM/dd");

            decimal totalcheck = 0, totcheck = 0, balance = 0, credit = 0, debit = 0;
            tbl.Clear();

            for (int i = 0; i <= dgvstore.Rows.Count - 1; i++)
            {
                totcheck += Convert.ToDecimal(dgvstore.Rows[i].Cells[5].Value);
            }

            txtnewtotal.Text = (Convert.ToDecimal(nud_cash.Value) + Convert.ToDecimal(totalcheck)).ToString();
            string typeorder = "سند قبض";

            debit = Convert.ToDecimal(txtnewtotal.Text);
            balance = debit - credit;
            credit = 0;
            balance = 0;

            // إدخال DEPARTMENT
            db.excutData(
                "insert into DEPARTMENT values(" + txtId.Text + ",N'" + typeorder + "',0," + cbxcustkabd.SelectedValue +
                ",N'" + d + "'," + credit + "," + debit + "," + balance + ")", ""
            );

            // إدخال Bank_2023
            for (int i = 0; i <= dgvstore.Rows.Count - 1; i++)
            {
                totalcheck += Convert.ToDecimal(dgvstore.Rows[i].Cells[5].Value);

                string checkNoVal = dgvstore.Rows[i].Cells[3].Value == null || string.IsNullOrWhiteSpace(dgvstore.Rows[i].Cells[3].Value.ToString())
                    ? "NULL"
                    : "'" + dgvstore.Rows[i].Cells[3].Value.ToString() + "'";

                db.excutData(
                    "insert into Bank_2023 (Name,Date,Remender_Date,Chech_No,Bank_Name,Check_In,checkout,nono) values(" +
                    "N'" + dgvstore.Rows[i].Cells[0].Value + "'," +
                    "N'" + dgvstore.Rows[i].Cells[1].Value + "'," +
                    "N'" + dgvstore.Rows[i].Cells[2].Value + "'," +
                    checkNoVal + "," +
                    "N'" + dgvstore.Rows[i].Cells[4].Value + "'," +
                    dgvstore.Rows[i].Cells[5].Value + "," +
                    dgvstore.Rows[i].Cells[6].Value + "," +
                    dgvstore.Rows[i].Cells[7].Value + ")", ""
                );
            }

            txttotal.Text = (Convert.ToDecimal(nud_cash.Value) + Convert.ToDecimal(totalcheck)).ToString();
            if (nudcheck.Value == 0)
            {
                cbxname.Text = "بنك الاتحاد";
            }

            // تجهيز القيم اللي ممكن تكون NULL
            string checkNo = string.IsNullOrWhiteSpace(txtno.Text) ? "NULL" : "'" + txtno.Text + "'";
            string noteVal = string.IsNullOrWhiteSpace(txtnote.Text) ? "NULL" : "N'" + txtnote.Text + "'";
            string bankName = string.IsNullOrWhiteSpace(cbxname.Text) ? "NULL" : "N'" + cbxname.Text + "'";
            string dpVal = string.IsNullOrWhiteSpace(dp) ? "NULL" : "N'" + dp + "'";

            // إدخال KABD
            db.excutData(
                "insert into KABD (kabd_ID,Cust_ID,Price,Date,Reasion,Bank_Name,CheckNO,RemenderDate,PriceCheck,totalcheck,order_id) values(" +
                txtId.Text + "," +
                cbxcustkabd.SelectedValue + "," +
                nud_cash.Value + "," +
                "N'" + d + "'," +
                noteVal + "," +
                bankName + "," +
                checkNo + "," +
                dpVal + "," +
                totalcheck + "," +
                txttotal.Text + "," +
                txtrabt.Text + ")", ""
            );

            if (nudcheck.Value > 0)
            {
                for (int i = 0; i <= dgvstore.Rows.Count - 1; i++)
                {
                    db.excutData("update Bank set Money=Money+" + dgvstore.Rows[i].Cells[5].Value + "", "");
                }
            }

            day1();
            day2();
            txtId.Clear();
            cbxcustkabd.Text = "";
            txtnote.Clear();
        }

        private void cbx_sup_KeyDown(object sender, KeyEventArgs e)
        {
            frm_Namesearsh frm = new frm_Namesearsh();
            if (e.KeyCode == Keys.Enter)
            {
                frm.txt_searsh.Text = cbxcustkabd.Text;
                frm.ShowDialog();
                if (frm.isok == true)
                {
                    cbxcustkabd.Text = frm.dgvsearsh.CurrentRow.Cells[0].Value.ToString();
                }
            }
        }

        private void txtno_KeyPress(object sender, KeyPressEventArgs e)
        {
            string dd = dtpdate.Value.ToString("yyyy/MM/dd");
            string dpp = dtpestehkak.Value.ToString("yyyy/MM/dd");
            if (e.KeyChar == 13)
            {

                dgvstore.Rows.Add(1);
                int rowindex = dgvstore.Rows.Count - 1;
                dgvstore.Rows[rowindex].Cells[0].Value = cbxcustkabd.Text;
                dgvstore.Rows[rowindex].Cells[1].Value = dd;
                dgvstore.Rows[rowindex].Cells[2].Value = dpp;
                dgvstore.Rows[rowindex].Cells[3].Value = txtno.Text;
                dgvstore.Rows[rowindex].Cells[4].Value = cbxname.Text;
                dgvstore.Rows[rowindex].Cells[5].Value = nudcheck.Value;
                dgvstore.Rows[rowindex].Cells[6].Value = nudsader.Value;
                dgvstore.Rows[rowindex].Cells[7].Value = txtrabt.Text;



                txtrabt.Text = txtId.Text;
            }
        }

        private void txtId_TextChanged(object sender, EventArgs e)
        {
            txtrabt.Text = txtId.Text;
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {

        }

        private void btndelete_Click(object sender, EventArgs e)
        {

        }
    }
}
