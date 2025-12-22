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
    public partial class frm_EmployeSalary : DevExpress.XtraEditors.XtraForm
    {
        public frm_EmployeSalary()
        {
            InitializeComponent();
            CustomizeDataGridView(dgvMashobat);
        }
        database db = new database();
        DataTable tbl = new DataTable();
        private void CustomizeDataGridView(DataGridView dgv)
        {
            // الخلفية العامة
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;

            // رؤوس الأعمدة
            dgv.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#0078D7");
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersHeight = 35;

            // خطوط الصفوف
            dgv.RowTemplate.Height = 30;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#f0f8ff");
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.Black;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgv.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#ADD8E6");
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;

            // محاذاة الأعمدة
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            // خيارات إضافية
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // إظهار خطوط الشبكة بلون فاتح
            dgv.GridColor = ColorTranslator.FromHtml("#e0e0e0");
        }
        public void kolhom()
        {
            cbxname.DataSource = db.readData("select * from Employee", "");
            cbxname.DisplayMember = "Emp_Name";
            cbxname.ValueMember = "Emp_ID";



        }
        private void Autonumber()
        {
            tbl.Clear();
            tbl = db.readData("select max(Order_ID) from Moratabate", "");
            if (tbl.Rows[0][0].ToString() == DBNull.Value.ToString())
                txt_ID.Text = "1";
            else
            {
                txt_ID.Text = (Convert.ToInt32(tbl.Rows[0][0]) + 1).ToString();
            }

            cbxname.Text = "";
          
          

        }
        string stock_id = "";
        private void frm_EmployeSalary_Load(object sender, EventArgs e)
        {
            try {
                Autonumber();
                kolhom();
                stock_id = "1";


            } catch (Exception) { }
        }

        private void cbxname_SelectionChangeCommitted(object sender, EventArgs e)
        {
            decimal rateb = 0, qtymashob = 0, priceitem = 0, itemno = 0, koll = 0;
            tbl.Clear();
            try
            {
                tbl = db.readData("select Salary,Date from Employee where Emp_ID=" + cbxname.SelectedValue + "", "");
                //rateb = Convert.ToDecimal(tbl.Rows[0][2]);
                txt_CustName.Text = (tbl.Rows[0][0]).ToString();
                this.Text = tbl.Rows[0][1].ToString();
                DateTime dt = DateTime.ParseExact(this.Text, "yyyy/MM/dd", null);
                dtpreminder.Value = dt;

                try
                {
                    DataTable tbll = new DataTable();
                    tbll.Clear();
                    decimal total_ = 0;
                    tbll = db.readData("select * from Employee_salaryMines where Emp_ID=" + cbxname.SelectedValue + "and Pay=N'No'", "");
                    for (int i = 0; i <= tbll.Rows.Count - 1; i++)
                    {
                        total_ += Convert.ToDecimal(tbll.Rows[i][4]);

                    }

                    txt_CustAdrrese.Text = (Math.Round(total_, 2)).ToString();
                    txtSalaryAmount.Text = (Convert.ToDecimal(txt_CustName.Text) - Convert.ToDecimal(txt_CustAdrrese.Text)).ToString();
                }
                catch (Exception) { }

            }
            catch (Exception) { }
            if (cbxname.SelectedValue == null) return;

            try
            {
                LoadEmployeeBasicData();
                LoadEmployeeDeductions();
                LoadEmployeePurchases();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء جلب البيانات:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadEmployeeBasicData()
        {
            try
            {
                DataTable tbl = db.readData("SELECT Salary, Date FROM Employee WHERE Emp_ID = " + cbxname.SelectedValue, "");

                if (tbl.Rows.Count > 0)
                {
                    txt_CustName.Text = tbl.Rows[0][0].ToString();
                    this.Text = tbl.Rows[0][1].ToString();

                    DateTime dt = DateTime.ParseExact(this.Text, "yyyy/MM/dd", null);
                    dtpreminder.Value = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل البيانات الأساسية للموظف: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadEmployeeDeductions()
        {
            try
            {
                DataTable tbll = new DataTable();
                decimal total_ = 0;

                tbll = db.readData("SELECT * FROM Employee_salaryMines WHERE Emp_ID = " + cbxname.SelectedValue + " AND Pay = N'No'", "");

                foreach (DataRow row in tbll.Rows)
                {
                    total_ += Convert.ToDecimal(row[4]);
                }

                txt_CustAdrrese.Text = Math.Round(total_, 2).ToString();

                // التحقق من وجود قيمة في الراتب قبل الطرح
                if (!string.IsNullOrEmpty(txt_CustName.Text) && decimal.TryParse(txt_CustName.Text, out decimal salary))
                {
                    decimal deductions = Convert.ToDecimal(txt_CustAdrrese.Text);
                    txtSalaryAmount.Text = (salary - deductions).ToString();
                }
            }
            catch (Exception ex)
            {
                // في حالة الخطأ، يمكن تعيين قيم افتراضية
                txt_CustAdrrese.Text = "0";
                txtSalaryAmount.Text = txt_CustName.Text;
            }
        }

        private void LoadEmployeePurchases()
        {
            decimal totalSum = 0;

            try
            {
                if (cbxname.SelectedValue == null) return;

                int empID = Convert.ToInt32(cbxname.SelectedValue);
                string dateFrom = dtpFrom.Value.ToString("yyyy/MM/dd");
                string dateTo = dtpTo.Value.ToString("yyyy/MM/dd");

                // تنظيف DataGridView قبل تعبئة البيانات
                dgvMashobat.DataSource = null;
                dgvMashobat.Rows.Clear();
                dgvMashobat.Columns.Clear();
                textBox1.Text = "0";

                // ✅ استعلام بدون TRY_CONVERT لجلب آخر سعر للمادة بدون تكرار
                string sql = $@"
            SELECT 
                p.Pro_Name AS [اسم المادة],
                eb.Qty AS [الكمية],
                bd.[Price _Tax] AS [سعر الوحدة],
                (eb.Qty * bd.[Price _Tax]) AS [الإجمالي],
                eb.[Date] AS [التاريخ]
            FROM Employy_BrowsItem eb
            INNER JOIN Products p ON eb.Item_ID = p.Pro_ID
            OUTER APPLY (
                SELECT TOP 1 [Price _Tax]
                FROM Buy_Detalies bd2
                WHERE bd2.Pro_ID = eb.Item_ID
                ORDER BY bd2.Order_ID DESC
            ) AS bd
            WHERE eb.Emp_ID = {empID}
              AND CONVERT(datetime, eb.[Date], 111) >= CONVERT(datetime, '{dateFrom}', 111)
              AND CONVERT(datetime, eb.[Date], 111) <= CONVERT(datetime, '{dateTo}', 111)
            ORDER BY CONVERT(datetime, eb.[Date], 111) DESC";

                // قراءة البيانات
                DataTable dt = db.readData(sql, "");

                if (dt != null && dt.Rows.Count > 0)
                {
                    dgvMashobat.DataSource = dt;

                    // حساب الإجمالي الكلي
                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["الإجمالي"] != DBNull.Value)
                            totalSum += Convert.ToDecimal(row["الإجمالي"]);
                    }

                    textBox1.Text = Math.Round(totalSum, 2).ToString();

                    // تنسيق الأعمدة
                    if (dgvMashobat.Columns.Count >= 5)
                    {
                        dgvMashobat.Columns[0].Width = 300; // اسم المادة
                        dgvMashobat.Columns[1].Width = 80;  // الكمية
                        dgvMashobat.Columns[2].Width = 100; // سعر الوحدة
                        dgvMashobat.Columns[3].Width = 120; // الإجمالي
                        dgvMashobat.Columns[4].Width = 100; // التاريخ

                        // محاذاة الأرقام إلى اليمين
                        dgvMashobat.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        dgvMashobat.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        dgvMashobat.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                }
                else
                {
                    textBox1.Text = "0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل مشتريات الموظف:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatDataGridView()
        {
            if (dgvMashobat.Columns.Count >= 6)
            {
                dgvMashobat.Columns[0].Width = 150; // اسم الموظف
                dgvMashobat.Columns[1].Width = 300; // المادة
                dgvMashobat.Columns[2].Width = 80;  // الكمية
                dgvMashobat.Columns[3].Width = 100; // سعر الوحدة
                dgvMashobat.Columns[4].Width = 120; // الإجمالي
                dgvMashobat.Columns[5].Width = 100; // التاريخ
            }
        }

        private void cbxname_SelectedValueChanged(object sender, EventArgs e)
        {
            
        }
        private void paybrowes()
        {
            DataTable tblprice = new DataTable();
            tblprice.Clear();
            tblprice = db.readData("select Price from Employee_salaryMines where Emp_ID=" + cbxname .SelectedValue+ "", "");
            decimal tatsa =Convert.ToDecimal( txt_CustName.Text);
            for(int i = 0; i <= tblprice.Rows.Count - 1; i++)
            {
                if(tatsa> Convert.ToDecimal(tblprice.Rows[i][0]))
                {
                    db.excutData("update Employee_salaryMines set Pay=N'yes'where Emp_ID="+cbxname.SelectedValue+ "and Pay=N'No'and Emp_Name=N'"+cbxname.Text+ "'and Price="+ Convert.ToDecimal(tblprice.Rows[i][0]) + "","");
                    tatsa = tatsa - Convert.ToDecimal(tblprice.Rows[i][0]);
                }
            }




        }
        //public void day1()
        //{
        //    decimal kadno = 0, accno = 0, accountabb = 0;
        //    DataTable tblkad = new DataTable();
        //    tblkad.Clear();

        //    tblkad = db.readData("select isnull(max(J_No)+1,1)from Tbl_Jornal ", "");

        //    kadno = Convert.ToDecimal(tblkad.Rows[0][0]);

        //    string dd = dtpreminder.Value.ToString("yyyy/MM/dd");
        //    txtkad.Text = kadno.ToString();
        //    string not = "سند قيد" + " / " + "رواتب موظفين";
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

        //    string dd = dtpreminder.Value.ToString("yyyy/MM/dd");

        //    string not = "سند قيد" + " / " + "رواتب موظفين";
        //    decimal cre = 0, deb = 0, diff = 0, kadd = 0, noo = 0;

        //    //الى حساب نقدا او اجل
        //    try
        //    {
        //        int cash_ = 0, agel_ = 0; string nam1 = "", nam2 = "", nam3 = "";




        //            nam1 = "الصناديق";
        //            not = "سند قيد" + " / " + "رواتب موظفين";

        //            tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam1 + "'", "");
        //            accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

        //            for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
        //            {

        //                db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam1 + "',0," + txt_CustPhone.Text + ",N'" + not + "'," + txtkad.Text + ")","");
        //            }


        //            nam3 = "تكاليف العمال و الموظفين";
        //            not = "سند قيد" + " / " + "رواتب موظفين";
        //            tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam3 + "'", "");
        //            accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

        //            for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
        //            {

        //                db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam3 + "'," + txt_CustPhone.Text + ",0,N'" + not + "',"+ txtkad .Text+ ")","");
        //            }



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

                string dd = dtpreminder.Value.ToString("yyyy/MM/dd");
                txtkad.Text = kadno.ToString();
                string not = "سند صرف" + " / " + "رواتب موظفين";

                // قيم افتراضية - سيتم تحديثها لاحقاً
                decimal cre = 0, deb = 0, diff = 0;

                db.excutData("INSERT INTO Tbl_Jornal (J_No, J_Date, J_Note, Sum_Credit, Sum_Debit, Acc_Balance) VALUES (" +
                            txtkad.Text + ", N'" + dd + "', N'" + not + "', " + cre + ", " + deb + ", " + diff + ")", "");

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

                decimal salaryAmount = Convert.ToDecimal(txtSalaryAmount.Text); // استبدل txt_CustPhone

                if (salaryAmount <= 0)
                {
                    MessageBox.Show("يرجى إدخال مبلغ صحيح للراتب", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 1. تكاليف العمال والموظفين - مدين
                tblcountno_ = db.readData("SELECT Acc_No FROM Tbl_Account WHERE Acc_Aname = N'تكاليف العمال و الموظفين'", "");
                if (tblcountno_.Rows.Count > 0)
                {
                    accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
                    db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
                                kadno + ", " + accountabb + ", N'تكاليف العمال و الموظفين', " + salaryAmount + ", 0, N'سند صرف رواتب', " + kadno + ")", "");
                }

                // 2. الصناديق - دائن
                tblcountno_ = db.readData("SELECT Acc_No FROM Tbl_Account WHERE Acc_Aname = N'الصناديق'", "");
                if (tblcountno_.Rows.Count > 0)
                {
                    accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
                    db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
                                kadno + ", " + accountabb + ", N'الصناديق', 0, " + salaryAmount + ", N'سند صرف رواتب', " + kadno + ")", "");
                }

                UpdateJournalTotals(kadno);

                MessageBox.Show("تم حفظ سند صرف الرواتب بنجاح", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في حفظ سند الرواتب: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        // دالة إضافية للتحقق من توازن القيد
        private bool ValidateSalaryEntry(decimal journalNo, decimal salaryAmount)
        {
            try
            {
                string balanceQuery = @"
            SELECT 
                ISNULL(SUM(Acc_Debit), 0) as TotalDebit,
                ISNULL(SUM(Acc_Credit), 0) as TotalCredit
            FROM Tbl_Jornal_Detailes 
            WHERE J_No = " + journalNo;

                DataTable balanceData = db.readData(balanceQuery, "");
                if (balanceData.Rows.Count > 0)
                {
                    decimal totalDebit = Convert.ToDecimal(balanceData.Rows[0]["TotalDebit"]);
                    decimal totalCredit = Convert.ToDecimal(balanceData.Rows[0]["TotalCredit"]);

                    return totalDebit == totalCredit && totalDebit == salaryAmount;
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في التحقق من توازن القيد: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            decimal stock_Mony = 0;
            tbl.Clear();
            tbl = db.readData("select * from Stock where Stock_ID=" + stock_id + "", "");
            stock_Mony = Convert.ToDecimal(tbl.Rows[0][1]);
            if (cbxname.Items.Count <= 0)
            {
                MessageBox.Show("تأكد من اكمال بيانات الموظفين", "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
            }
            if (Convert.ToDecimal( txtSalaryAmount.Text) > stock_Mony)
            {
                MessageBox.Show("المبلغ الموجود لا يكفي لصرف الراتب", "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;

            }
            string d = dtpestehkak.Value.ToString("yyyy/MM/dd");
            string dt = dtpreminder.Value.ToString("yyyy/MM/dd");
            db.excutData("update Stock set money=money - " +txtSalaryAmount.Text + "where Stock_ID=" + stock_id + "","");
            db.excutData("insert into Stock_Pull (Stock_ID,Money,Date,Name,Type)values(" + stock_id + "," + txtSalaryAmount.Text + ",N'" + d + "',N'123',N'صرف الراتب')","");
            db.excutData("insert into Moratabate values("+txt_ID.Text+","+ txt_CustName .Text+ ","+ txt_CustAdrrese.Text + ","+ txtSalaryAmount .Text+ ","+cbxname.SelectedValue+",N'"+d+"',N'"+dt+"',N'"+txt_Notes.Text+"')","");

            try {
                paybrowes();

            } catch (Exception) { }
            day1();
            day2();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
        }
    }
}