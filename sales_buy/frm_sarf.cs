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
using System.Data.SqlClient;

namespace sales_buy
{
    public partial class frm_sarf : DevExpress.XtraEditors.XtraForm
    {
        database db = new database();
        bool isLoading = false; // لتجنب حدث CellEndEdit أثناء تعبئة البيانات
        public frm_sarf()
        {
            InitializeComponent();
            dgvstore.CellEndEdit += dgvstore_CellEndEdit;
        }
        //database db = new database();
        DataTable tbl = new DataTable();
        int rowIndexForEdit = -1;
       
        public void kolhom()
        {
            //cbx_sup.DataSource = db.readData("select * from Kolhom", "");
            //cbx_sup.DisplayMember = "Kol_Name";
            //cbx_sup.ValueMember = "Kol_ID";
            var dt = db.readData("select Kol_ID, Kol_Name, IDType from Kolhom", "");
            cbx_sup.DataSource = dt;
            cbx_sup.DisplayMember = "Kol_Name";
            cbx_sup.ValueMember = "Kol_ID";

            // تعيين الصف الأول تلقائيًا إذا يوجد
            if (dt.Rows.Count > 0)
                cbx_sup.SelectedIndex = 0;


        }

        public void fillcust()
        {
            cbxcust.DataSource = db.readData("select * from Customers", "");
            cbxcust.DisplayMember = "Cust_Name";
            cbxcust.ValueMember = "Cust_ID";



        }
        public void fillsup()
        {
            cbx_sup.DataSource = db.readData("select * from Supplierse", "");
            cbx_sup.DisplayMember = "Sup_Name";
            cbx_sup.ValueMember = "Sup_ID";


        }
        private void label15_Click(object sender, EventArgs e)
        {

        }
        public void ShowSarfData(int orderId)
        {
            try { 
            // 1️⃣ تفريغ الحقول والفورم
            //dgvstore.Rows.Clear();
            //txtId.Text = "";
            //cbx_sup.SelectedIndex = -1;
            //txttotal.Text = "";
            //nud_cash.Value = 0;
            //nudcheck.Value = 0;
            //txtrabt.Text = "";
            //txtnote.Text = "";
            //cbxname.Text = "";

                // 2️⃣ جلب بيانات السند من جدول Surf
                DataTable dtSarf = db.readData("SELECT * FROM Surf WHERE order_id=" + orderId, "");
                if (dtSarf.Rows.Count > 0)
            {
                DataRow row = dtSarf.Rows[0];

                txtId.Text = row["kabd_ID"].ToString();
                cbx_sup.SelectedValue = row["Sup_ID"];
                txttotal.Text = row["totalcheck"].ToString();
                nud_cash.Value = Convert.ToDecimal(row["Price"]);       // المبلغ النقدي
                nudcheck.Value = Convert.ToDecimal(row["PriceCheck"]); // مجموع الشيكات
                txtrabt.Text = row["CheckNO"].ToString();             // رقم الشيك الرئيسي
                txtnote.Text = row["Reasion"].ToString();
                cbxname.Text = row["Bank_Name"].ToString();
            }

            // 3️⃣ جلب الشيكات المرتبطة من Bank_2023 حسب order_id (عمود nono)
            // نستخدم AS لتجنب كلمة Name المحجوزة
            DataTable dtChecks = db.readData(
                @"SELECT [Name] AS CheckOwner, [Date], [Remender_Date], [Chech_No], [Bank_Name], [Check_In], [checkout], [nono] 
              FROM Bank_2023 
              WHERE nono=" + orderId, "");

            // 4️⃣ تعبئة DataGridView
            foreach (DataRow chk in dtChecks.Rows)
            {
                int rowIndex = dgvstore.Rows.Add();
                dgvstore.Rows[rowIndex].Cells[0].Value = chk["CheckOwner"]; // اسم صاحب الشيك
                dgvstore.Rows[rowIndex].Cells[1].Value = chk["Date"];
                dgvstore.Rows[rowIndex].Cells[2].Value = chk["Remender_Date"];
                dgvstore.Rows[rowIndex].Cells[3].Value = chk["Chech_No"];
                dgvstore.Rows[rowIndex].Cells[4].Value = chk["Bank_Name"];
                dgvstore.Rows[rowIndex].Cells[5].Value = chk["Check_In"];
                dgvstore.Rows[rowIndex].Cells[6].Value = chk["checkout"];
                dgvstore.Rows[rowIndex].Cells[7].Value = chk["nono"];
            }
        }
    catch (Exception ex)
    {
        MessageBox.Show("حدث خطأ أثناء جلب بيانات السند: " + ex.Message);
    }
}

        private void frm_sarf_Load(object sender, EventArgs e)
        {
            //fillcust();
            kolhom();
            //fillsup();
            cbxname.Text = "بنك الاتحاد";
            // إضافة زر تحصيل الشيكات الآجلة
            Button btnCollect = new Button();
            btnCollect.Text = "تحصيل الشيكات المستحقة";
            btnCollect.Size = new Size(150, 30);
            btnCollect.Location = new Point(600, 20);
            btnCollect.Click += btnCollectChecks_Click;
            this.Controls.Add(btnCollect);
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
            string not = "سند قيد" + " / " + Convert.ToString(txtId.Text);
            decimal cre = 0, deb = 0, diff = 0, kadd = 0, noo = 0;
           



            db.excutData("insert into Tbl_Jornal (J_No,J_Date,J_Note,Sum_Credit,Sum_Debit,Acc_Balance) values(" + txtkad.Text + ",N'" + dd + "',N'" + not + "'," + cre + "," + deb + "," + diff + ")","");


        }
        //public void day2()
        //{
        //    try
        //    {
        //        decimal kadno = 0, accountabb = 0;
        //        DataTable tblkad = new DataTable();
        //        DataTable tblcountno_ = new DataTable();

        //        tblkad = db.readData("SELECT ISNULL(MAX(J_No), 0) FROM Tbl_Jornal", "");
        //        kadno = Convert.ToDecimal(tblkad.Rows[0][0]);

        //        string supplierName = "دار الدواء للصناعات البيطرية";
        //        decimal totalAmount = 0;

        //        // حساب المجموع من الشيكات
        //        foreach (DataGridViewRow row in dgvstore.Rows)
        //        {
        //            if (!row.IsNewRow && row.Cells[6].Value != null)
        //            {
        //                totalAmount += Convert.ToDecimal(row.Cells[6].Value);
        //            }
        //        }

        //        if (totalAmount <= 0)
        //        {
        //            MessageBox.Show("يرجى إدخال مبالغ الشيكات", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //            return;
        //        }

        //        // 1. المشتريات - مدين ← مع إضافة ID
        //        tblcountno_ = db.readData("SELECT Acc_No FROM Tbl_Account WHERE Acc_Aname = N'المشتريات'", "");
        //        if (tblcountno_.Rows.Count > 0)
        //        {
        //            accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
        //            db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
        //                        kadno + ", " + accountabb + ", N'المشتريات', " + totalAmount + ", 0, N'سند صرف مشتريات / " + supplierName + "', " + kadno + ")", "");
        //        }
        //        else
        //        {
        //            MessageBox.Show("حساب المشتريات غير موجود", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //            return;
        //        }

        //        // 2. إدخال الشيكات المتعددة ← مع إضافة ID
        //        int checkNumber = 1;
        //        foreach (DataGridViewRow row in dgvstore.Rows)
        //        {
        //            if (!row.IsNewRow && row.Cells[6].Value != null && row.Cells[4].Value != null)
        //            {
        //                string bankName = row.Cells[4].Value.ToString();
        //                string checkNo = row.Cells[3].Value?.ToString() ?? "غير محدد";
        //                decimal amount = Convert.ToDecimal(row.Cells[6].Value);

        //                tblcountno_ = db.readData("SELECT Acc_No FROM Tbl_Account WHERE Acc_Aname = N'" + bankName + "'", "");
        //                if (tblcountno_.Rows.Count > 0)
        //                {
        //                    accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
        //                    string note = $"سند صرف مشتريات / {supplierName} / الشيك {checkNumber} / رقم {checkNo}";

        //                    // هنا تم إضافة ID ←
        //                    db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
        //                                kadno + ", " + accountabb + ", N'" + bankName + "', 0, " + amount + ", N'" + note + "', " + kadno + ")", "");

        //                    checkNumber++;
        //                }
        //                else
        //                {
        //                    MessageBox.Show($"حساب البنك '{bankName}' غير موجود", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //                }
        //            }
        //        }

        //        // 3. تحديث المجاميع
        //        UpdateJournalTotals(kadno);

        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"خطأ في حفظ سند الصرف: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}

        public void day2()
        {
            try
            {
                decimal kadno = 0, accountabb = 0;
                DataTable tblkad = new DataTable();
                DataTable tblcountno_ = new DataTable();

                tblkad = db.readData("SELECT ISNULL(MAX(J_No), 0) FROM Tbl_Jornal", "");
                kadno = Convert.ToDecimal(tblkad.Rows[0][0]);

                string supplierName = cbx_sup.Text;
                decimal totalAmount = 0;

                // حساب المجموع من الشيكات
                foreach (DataGridViewRow row in dgvstore.Rows)
                {
                    if (!row.IsNewRow && row.Cells[6].Value != null)
                    {
                        totalAmount += Convert.ToDecimal(row.Cells[6].Value);
                    }
                }

                if (totalAmount <= 0)
                {
                    MessageBox.Show("يرجى إدخال مبالغ الشيكات", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // تحديد نوع الحساب بناءً على نوع العميل/المورد
                string accountType = "";
                string debitAccount = "";
                string debitAccountName = "";

                // جلب نوع الحساب من Kolhom
                var dtKolType = db.readData("SELECT IDType FROM Kolhom WHERE Kol_ID = " + cbx_sup.SelectedValue, "");
                if (dtKolType.Rows.Count > 0)
                {
                    string idType = dtKolType.Rows[0]["IDType"].ToString();

                    if (idType == "TN") // مورد
                    {
                        debitAccount = "221"; // الموردون
                        debitAccountName = "الموردون";
                        accountType = "مورد";
                    }
                    else // زبون أو آخر
                    {
                        debitAccount = "1121"; // العملاء
                        debitAccountName = "العملاء";
                        accountType = "عميل";
                    }
                }

                // 1. الحساب المدين (الموردون/العملاء) - مدين
                tblcountno_ = db.readData($"SELECT Acc_No FROM Tbl_Account WHERE Acc_No = {debitAccount}", "");
                if (tblcountno_.Rows.Count > 0)
                {
                    accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
                    db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
                                kadno + ", " + accountabb + ", N'" + debitAccountName + "', " + totalAmount + ", 0, N'سند صرف / " + supplierName + "', " + kadno + ")", "");
                }
                else
                {
                    MessageBox.Show($"حساب {debitAccountName} غير موجود", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 2. إدخال الشيكات الآجلة - دائن في شيكات تحت التحصيل
                int checkNumber = 1;
                foreach (DataGridViewRow row in dgvstore.Rows)
                {
                    if (!row.IsNewRow && row.Cells[6].Value != null && row.Cells[4].Value != null)
                    {
                        string bankName = row.Cells[4].Value.ToString();
                        string checkNo = row.Cells[3].Value?.ToString() ?? "غير محدد";
                        decimal amount = Convert.ToDecimal(row.Cells[6].Value);
                        DateTime dueDate = Convert.ToDateTime(row.Cells[2].Value); // تاريخ الاستحقاق

                        // استخدام حساب "شيكات تحت التحصيل" بدلاً من حساب البنك مباشرة
                        string note = $"شيك آجل ل{accountType} {supplierName} / الشيك {checkNumber} / رقم {checkNo} / يستحق {dueDate:yyyy/MM/dd}";

                        // دائن: شيكات تحت التحصيل (113002)
                        db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
                                    kadno + ", 113002, N'شيكات تحت التحصيل', 0, " + amount + ", N'" + note + "', " + kadno + ")", "");

                        checkNumber++;
                    }
                }

                // 3. تحديث المجاميع
                UpdateJournalTotals(kadno);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في حفظ سند الصرف: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // دالة لتحصيل الشيكات الآجلة عند استحقاقها


        private void UpdateJournalTotals(decimal journalNo)
        {
            try
            {
                string sumQuery = $@"
            SELECT 
                ISNULL(SUM(Acc_Debit), 0) as TotalDebit,
                ISNULL(SUM(Acc_Credit), 0) as TotalCredit
            FROM Tbl_Jornal_Detailes 
            WHERE J_No = {journalNo}";

                DataTable sums = db.readData(sumQuery, "");

                if (sums.Rows.Count > 0)
                {
                    decimal totalDebit = Convert.ToDecimal(sums.Rows[0]["TotalDebit"]);
                    decimal totalCredit = Convert.ToDecimal(sums.Rows[0]["TotalCredit"]);

                    // تحديث الجدول الرئيسي بدون التحقق من rowsAffected
                    string updateQuery = $@"
                UPDATE Tbl_Jornal 
                SET Sum_Debit = {totalDebit}, 
                    Sum_Credit = {totalCredit}, 
                    Acc_Balance = {totalDebit - totalCredit}
                WHERE J_No = {journalNo}";

                    // نفذ الأمر بدون التحقق من القيمة المرجعة
                    db.excutData(updateQuery, "");

                    // التحقق من التوازن فقط
                    if (totalDebit == totalCredit)
                    {
                        MessageBox.Show($"✅ تم حفظ القيد بنجاح\nالمدين: {totalDebit:N2} = الدائن: {totalCredit:N2}",
                                        "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show($"⚠️  القيد غير متوازن!\nالمدين: {totalDebit:N2}\nالدائن: {totalCredit:N2}\nالفرق: {Math.Abs(totalDebit - totalCredit):N2}",
                                        "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحديث المجاميع: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void txtno_TextChanged(object sender, EventArgs e)
        {
            
           
           
          


        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            try
            {
                // --- Helpers ---
                string Esc(object o) => o?.ToString().Replace("'", "''") ?? "";
                int ToInt(object o) { int v = 0; int.TryParse(o?.ToString(), out v); return v; }
                decimal ToDec(object o) { decimal v = 0; decimal.TryParse(o?.ToString(), out v); return v; }

                // --- التحقق من رقم الفاتورة ---
                if (!int.TryParse(txtId.Text, out int kabdId))
                {
                    MessageBox.Show("الرجاء إدخال رقم صالح في الحقل txtId", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // --- التحقق من اختيار مورد أو زبون ---
                if (cbx_sup.SelectedValue == null)
                {
                    MessageBox.Show("الرجاء اختيار مورد أو زبون من القائمة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int kolId = Convert.ToInt32(cbx_sup.SelectedValue);

                // --- جلب نوع Kolhom ---
                var dtKol = db.readData("select IDType from Kolhom where Kol_ID=" + kolId, "");
                if (dtKol == null || dtKol.Rows.Count == 0)
                {
                    MessageBox.Show("لم يتم العثور على الحساب في جدول Kolhom", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string idType = dtKol.Rows[0]["IDType"]?.ToString(); // TN = مورد
                int supId = 0, custId = 0;
                string typeorder;

                // --- تحديد نوع السند والربط ---
                if (idType == "TN") // مورد
                {
                    typeorder = "سند صرف";
                    supId = kolId;
                    custId = 0;
                }
                else // زبون
                {
                    typeorder = "سند قبض";
                    custId = kolId;
                    supId = 0;
                }

                // --- التواريخ ---
                string d = dtpdate.Value.ToString("yyyy/MM/dd");
                string dp = dtpestehkak.Value.ToString("yyyy/MM/dd");

                // --- حساب إجمالي الشيكات ---
                decimal totcheck = 0;
                for (int i = 0; i < dgvstore.Rows.Count; i++)
                {
                    if (dgvstore.Rows[i].IsNewRow) continue;
                    totcheck += ToDec(dgvstore.Rows[i].Cells[6].Value); // checkout
                }

                txtnew.Text = (nud_cash.Value + totcheck).ToString();
                decimal debit = ToDec(txtnew.Text);
                decimal credit = 0m;
                decimal balance = debit - credit;

                // --- إدخال DEPARTMENT ---
                string sqlDept = "insert into DEPARTMENT values("
                                 + kabdId + ",N'" + Esc(typeorder) + "',"
                                 + supId + "," + custId + ",N'" + Esc(d) + "',"
                                 + debit + "," + credit + "," + balance + ")";
                db.excutData(sqlDept, "");

                // --- التحقق من الشيكات المكررة ---
                var existingChecks = new HashSet<int>();
                for (int i = 0; i < dgvstore.Rows.Count; i++)
                {
                    if (dgvstore.Rows[i].IsNewRow) continue;
                    int chk = ToInt(dgvstore.Rows[i].Cells[3].Value);
                    if (chk == 0) continue;

                    var dt = db.readData("select Chech_No from Bank_2023 where Chech_No=" + chk, "");
                    if (dt.Rows.Count > 0) existingChecks.Add(chk);
                }

                // --- إدخال الشيكات الجديدة فقط ---
                decimal totalcheck = 0;
                for (int i = 0; i < dgvstore.Rows.Count; i++)
                {
                    if (dgvstore.Rows[i].IsNewRow) continue;

                    int chk = ToInt(dgvstore.Rows[i].Cells[3].Value);
                    if (chk == 0 || existingChecks.Contains(chk)) continue;

                    string name = Esc(dgvstore.Rows[i].Cells[0].Value);
                    string dateCell = Esc(dgvstore.Rows[i].Cells[1].Value);
                    string remDate = Esc(dgvstore.Rows[i].Cells[2].Value);
                    string bankName = Esc(dgvstore.Rows[i].Cells[4].Value);
                    decimal checkIn = ToDec(dgvstore.Rows[i].Cells[5].Value);
                    decimal checkout = ToDec(dgvstore.Rows[i].Cells[6].Value);
                    string nono = Esc(dgvstore.Rows[i].Cells[7].Value);

                    int linkId = supId != 0 ? supId : custId;
                   
                    string insBank =
                        "insert into Bank_2023 (Name,Date,Remender_Date,Chech_No,Bank_Name,Check_In,checkout,nono,Link_ID) " +
                        "values(N'" + name + "',N'" + dateCell + "',N'" + remDate + "'," + chk + ",N'" + bankName + "'," + checkIn + "," + checkout + ",'" + nono + "'," + linkId + ")";
                    db.excutData(insBank, "");

                    totalcheck += checkout;
                }

                txttotal.Text = (nud_cash.Value + totalcheck).ToString();

                // --- إدخال Surf ---
                string checkNoValueForSurf = string.IsNullOrWhiteSpace(txtno.Text) ? "NULL" : ("'" + Esc(txtno.Text) + "'");
                string surfSql =
                    "insert into Surf (kabd_ID,Sup_ID,Cust_ID,Price,Date,Reasion,Bank_Name,CheckNO,RemenderDate,PriceCheck,totalcheck,order_id) " +
                    "values(" + kabdId + "," + supId + "," + custId + "," + nud_cash.Value + ",N'" + Esc(d) + "',N'" + Esc(txtnote.Text) + "',N'" + Esc(cbxname.Text) + "'," + checkNoValueForSurf + ",N'" + Esc(dp) + "'," + totcheck + "," + totalcheck + "," + Esc(txtrabt.Text) + ")";
                db.excutData(surfSql, "");

                // --- تحديث البنك للشيكات الجديدة ---
                for (int i = 0; i < dgvstore.Rows.Count; i++)
                {
                    if (dgvstore.Rows[i].IsNewRow) continue;
                    int checkNo = ToInt(dgvstore.Rows[i].Cells[3].Value);
                    if (checkNo == 0 || existingChecks.Contains(checkNo)) continue;
                    decimal checkInVal = ToDec(dgvstore.Rows[i].Cells[5].Value);
                    string bankName = Esc(dgvstore.Rows[i].Cells[4].Value);

                    if (!string.IsNullOrWhiteSpace(bankName))
                        db.excutData("update Bank set Money = Money - " + checkInVal + " where BankName = N'" + bankName + "'", "");
                }

                // --- إعادة تهيئة الحقول ---
               

                MessageBox.Show("تم حفظ البيانات بنجاح مع إدخال الشيكات ونوع السند الصحيح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء الحفظ: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            day1();
            day2();
            txtId.Text = ""; txtno.Text = ""; txtrabt.Text = ""; txttotal.Text = "";
            dgvstore.Rows.Clear(); nudcheck.Value = 0; nud_cash.Value = 0;
        }

        //private void btnAdd_Click(object sender, EventArgs e)
        //{
        //  
        //}

        private void ClearFields()
        {
            txtId.Text = "";
            txtno.Text = "";
            txtrabt.Text = "";
            txttotal.Text = "";
            dgvstore.Rows.Clear();
            nudcheck.Value = 0;
            nud_cash.Value = 0;
            day1();
            day2();
        }

        //}

        private void cbx_sup_KeyDown(object sender, KeyEventArgs e)
        {
            frm_Namesearsh frm = new frm_Namesearsh();
            if (e.KeyCode == Keys.Enter)
            {
                frm.txt_searsh.Text = cbx_sup.Text;
                frm.ShowDialog();
                if (frm.isok == true)
                {
                    cbx_sup.Text = frm.dgvsearsh.CurrentRow.Cells[0].Value.ToString();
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
                dgvstore.Rows[rowindex].Cells[0].Value = cbx_sup.Text;
                dgvstore.Rows[rowindex].Cells[1].Value = dd;
                dgvstore.Rows[rowindex].Cells[2].Value = dpp;
                dgvstore.Rows[rowindex].Cells[3].Value = txtno.Text;
                dgvstore.Rows[rowindex].Cells[4].Value = cbxname.Text;
                dgvstore.Rows[rowindex].Cells[5].Value = nudsader.Value;
                dgvstore.Rows[rowindex].Cells[6].Value = nudcheck.Value;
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

        private void dgvstore_DoubleClick(object sender, EventArgs e)
        {

        }

        private void dgvstore_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvstore.Rows[e.RowIndex];

                // إرجاع القيم للحقول
                cbx_sup.Text = row.Cells[0].Value.ToString();
                dtpdate.Value = Convert.ToDateTime(row.Cells[1].Value);
                dtpestehkak.Value = Convert.ToDateTime(row.Cells[2].Value);
                txtno.Text = row.Cells[3].Value.ToString();
                cbxname.Text = row.Cells[4].Value.ToString();
                nudsader.Value = Convert.ToDecimal(row.Cells[5].Value);
                nudcheck.Value = Convert.ToDecimal(row.Cells[6].Value);
                txtrabt.Text = row.Cells[7].Value.ToString();

                // تخزين رقم الصف الحالي للتعديل لاحقًا
                rowIndexForEdit = e.RowIndex;
            }
        }

        private void dgvstore_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
           
            if (isLoading) return; // تجاهل الحدث أثناء تعبئة البيانات
            if (e.RowIndex < 0) return;

            var row = dgvstore.Rows[e.RowIndex];

            try
            {
                int orderId = 0;
                int.TryParse(row.Cells[7].Value?.ToString(), out orderId);
                if (orderId == 0) return;

                // قراءة القيم من DataGridView
                string name = row.Cells[0].Value?.ToString() ?? "";
                string date = row.Cells[1].Value?.ToString() ?? "";
                string remDate = row.Cells[2].Value?.ToString() ?? "";
                double checkNo = 0, checkIn = 0, checkout = 0;
                double.TryParse(row.Cells[3].Value?.ToString(), out checkNo);
                double.TryParse(row.Cells[5].Value?.ToString(), out checkIn);
                double.TryParse(row.Cells[6].Value?.ToString(), out checkout);
                string bankName = row.Cells[4].Value?.ToString() ?? "";

                // تحديث جدول Bank_2023
                string sqlBank = $@"
UPDATE Bank_2023
SET [Name] = N'{name}',
    [Date] = N'{date}',
    [Remender_Date] = N'{remDate}',
    [Chech_No] = {checkNo},
    [Bank_Name] = N'{bankName}',
    [Check_In] = {checkIn},
    [checkout] = {checkout}
WHERE nono = {orderId} AND Chech_No = {checkNo}";
                db.excutData(sqlBank, "");

                // حساب مجموع الشيكات الحالي
                double totalcheck = 0;
                for (int i = 0; i < dgvstore.Rows.Count; i++)
                {
                    double val = 0;
                    double.TryParse(dgvstore.Rows[i].Cells[6].Value?.ToString(), out val);
                    totalcheck += val;
                }
                decimal grandTotal = nud_cash.Value + Convert.ToDecimal(totalcheck);
                // تحديث جدول Surf
                string sqlSurf = $@"
UPDATE Surf
SET PriceCheck = {totalcheck},
    totalcheck = {grandTotal}
WHERE order_id = {orderId}";
                db.excutData(sqlSurf, "");

                // تحديث جدول Department
                string sqlDept = $@"
UPDATE Department
SET debit = {grandTotal}
WHERE order_id = {orderId}";
                db.excutData(sqlDept, "");

                // تحديث المجموع في الفورم
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء تحديث البيانات: " + ex.Message);
            }

        }

        private void txtId_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13) // عند الضغط على Enter
            {
                if (int.TryParse(txtId.Text, out int orderId))
                {
                    ShowSarfData(orderId);
                }
                else
                {
                    MessageBox.Show("الرجاء إدخال رقم سند صالح.");
                }
            }
        }

        private void frm_sarf_FormClosing(object sender, FormClosingEventArgs e)
        {
           

        }

        private void btnCollectChecks_Click(object sender, EventArgs e)
        {
            try
            {
                string currentDate = DateTime.Now.ToString("yyyy/MM/dd");

                // استعلام أكثر دقة مع تجنب الشيكات المحصلة مسبقاً
                string query = $@"
            SELECT 
                chk.[Chech_No], 
                chk.[checkout], 
                chk.[Remender_Date], 
                chk.[Name],
                chk.[Bank_Name]
            FROM Bank_2023 chk
            WHERE CONVERT(date, chk.[Remender_Date]) <= '{currentDate}' 
            AND chk.[checkout] > 0 
            AND NOT EXISTS (
                SELECT 1 FROM Tbl_Jornal_Detailes jd
                WHERE jd.Acc_Note LIKE '%شيك رقم ' + CAST(chk.[Chech_No] AS NVARCHAR(50)) + '%'
                AND jd.Acc_Note LIKE '%تحصيل%'
                AND jd.Acc_No = 113002  -- شيكات تحت التحصيل
            )
            ORDER BY chk.[Remender_Date]";

                DataTable dueChecks = db.readData(query, "");

                if (dueChecks.Rows.Count == 0)
                {
                    MessageBox.Show("لا توجد شيكات مستحقة للتحصيل اليوم", "معلومات", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // عرض النافذة المخصصة
                ShowChecksForm(dueChecks);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في عرض الشيكات المستحقة: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ShowChecksForm(DataTable dueChecks)
        {
            Form checksForm = new Form();
            checksForm.Text = "الشيكات المستحقة للتحصيل";
            checksForm.Size = new Size(600, 400);
            checksForm.StartPosition = FormStartPosition.CenterScreen;
            checksForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            checksForm.MaximizeBox = false;
            checksForm.MinimizeBox = false;

            // DataGridView لعرض الشيكات
            DataGridView dgvChecks = new DataGridView();
            dgvChecks.Location = new Point(10, 10);
            dgvChecks.Size = new Size(560, 250);
            dgvChecks.ReadOnly = true;
            dgvChecks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChecks.DataSource = dueChecks;

            // أزرار
            Button btnCollectAll = new Button();
            btnCollectAll.Text = "تحصيل الكل";
            btnCollectAll.Size = new Size(100, 30);
            btnCollectAll.Location = new Point(150, 270);

            Button btnCollectSelected = new Button();
            btnCollectSelected.Text = "تحصيل المحدد";
            btnCollectSelected.Size = new Size(100, 30);
            btnCollectSelected.Location = new Point(260, 270);

            Button btnClose = new Button();
            btnClose.Text = "إغلاق";
            btnClose.Size = new Size(100, 30);
            btnClose.Location = new Point(370, 270);

            // إضافة العناصر للفورم
            checksForm.Controls.AddRange(new Control[] { dgvChecks, btnCollectAll, btnCollectSelected, btnClose });

            // الأحداث
            btnCollectAll.Click += (s, e) =>
            {
                if (MessageBox.Show("هل تريد تحصيل جميع الشيكات؟", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    CollectAllChecks(dueChecks);
                    checksForm.Close();
                }
            };

            btnCollectSelected.Click += (s, e) =>
            {
                if (dgvChecks.SelectedRows.Count > 0)
                {
                    CollectSelectedChecks(dgvChecks);
                    checksForm.Close();
                }
                else
                {
                    MessageBox.Show("يرجى تحديد شيك واحد على الأقل", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            btnClose.Click += (s, e) => checksForm.Close();

            // إضافة زر X للإغلاق يعمل بشكل صحيح
            checksForm.ControlBox = true;

            checksForm.ShowDialog();
        }
       

        private void CollectSelectedChecks(DataGridView dgv)
        {
            try
            {
                int collectedCount = 0;
                foreach (DataGridViewRow row in dgv.SelectedRows)
                {
                    ProcessCheckCollection_Simple(
                        row.Cells["Chech_No"].Value.ToString(),
                        Convert.ToDecimal(row.Cells["checkout"].Value),
                        DateTime.Now
                    );
                    collectedCount++;
                }
                MessageBox.Show($"تم تحصيل {collectedCount} شيك بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحصيل الشيكات المحددة: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ShowChecksSimpleForm(DataTable dueChecks)
        {
            Form simpleForm = new Form();
            simpleForm.Text = "الشيكات المستحقة";
            simpleForm.Size = new Size(500, 300);
            simpleForm.StartPosition = FormStartPosition.CenterScreen;

            ListBox listBox = new ListBox();
            listBox.Location = new Point(10, 10);
            listBox.Size = new Size(460, 200);
            listBox.SelectionMode = SelectionMode.MultiSimple;

            foreach (DataRow row in dueChecks.Rows)
            {
                listBox.Items.Add($"رقم: {row["Chech_No"]} - مبلغ: {row["checkout"]} - مستفيد: {row["Name"]}");
            }

            Button btnCollect = new Button() { Text = "تحصيل المحدد", Location = new Point(150, 220), Size = new Size(100, 30) };
            Button btnClose = new Button() { Text = "إغلاق", Location = new Point(260, 220), Size = new Size(100, 30) };

            btnCollect.Click += (s, e) => {
                if (listBox.SelectedItems.Count > 0)
                {
                    // تنفيذ التحصيل
                    MessageBox.Show("تم التحصيل", "نجاح");
                    simpleForm.Close();
                }
            };

            btnClose.Click += (s, e) => simpleForm.Close();

            simpleForm.Controls.AddRange(new Control[] { listBox, btnCollect, btnClose });
            simpleForm.ShowDialog();
        }
        private void CollectAllChecks(DataTable checks)
        {
            try
            {
                foreach (DataRow row in checks.Rows)
                {
                    string checkNo = row["Chech_No"]?.ToString() ?? "غير محدد";
                    decimal amount = Convert.ToDecimal(row["checkout"]);

                    // استخدم النسخة البسيطة
                    ProcessCheckCollection_Simple(checkNo, amount, DateTime.Now);

                    // انتظر بين كل شيك
                    System.Threading.Thread.Sleep(1000);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ");
            }
        }
        public void ProcessCheckCollection_Simple(string checkNumber, decimal amount, DateTime collectionDate)
        {
            try
            {
                DataTable maxIds = db.readData(@"
            SELECT 
                ISNULL(MAX(ID), 0) + 1 as NextID 
            FROM Tbl_Jornal_Detailes", "");

                decimal nextID = Convert.ToDecimal(maxIds.Rows[0]["NextID"]);
                // كل شيء في استعلام واحد
                string completeQuery = $@"
            DECLARE @NewJNo DECIMAL = (SELECT ISNULL(MAX(J_No), 0) + 1 FROM Tbl_Jornal);
            
            -- سند القيد الرئيسي
            INSERT INTO Tbl_Jornal (J_No, J_Date, J_Note, Sum_Credit, Sum_Debit, Acc_Balance) 
            VALUES (@NewJNo, '{collectionDate:yyyy/MM/dd}', N'تحصيل شيك آجل رقم {checkNumber}', 0, 0, 0);
            
            -- القيد المدين
            INSERT INTO Tbl_Jornal_Detailes (ID,Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) 
            VALUES ({nextID},113002, N'شيكات تحت التحصيل', {amount}, 0, N'تحصيل شيك رقم {checkNumber}', @NewJNo);
            
            -- القيد الدائن  
            INSERT INTO Tbl_Jornal_Detailes (ID,Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) 
            VALUES ({nextID},113001, N'بنك الاتحاد', 0, {amount}, N'تحصيل شيك رقم {checkNumber}', @NewJNo);
            
            -- إرجاع رقم السند للتأكد
            SELECT @NewJNo as NewJournalNo;";

                DataTable result = db.readData(completeQuery, "");

                if (result.Rows.Count > 0)
                {
                    decimal newJNo = Convert.ToDecimal(result.Rows[0]["NewJournalNo"]);
                    MessageBox.Show($"✅ تم إنشاء السند رقم {newJNo} بنجاح", "نجاح");

                    // تحقق بعد ثانيتين
                    System.Threading.Thread.Sleep(2000);
                    VerifyDataImmediately(newJNo);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ خطأ: {ex.Message}", "خطأ");
            }
        }
        private void VerifyDataImmediately(decimal journalNo)
        {
            try
            {
                string verifyQuery = $@"
            -- تحقق من السند الرئيسي
            SELECT J_No, J_Date, J_Note FROM Tbl_Jornal WHERE J_No = {journalNo};
            
            -- تحقق من تفاصيل السند
            SELECT Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note 
            FROM Tbl_Jornal_Detailes 
            WHERE J_No = {journalNo};";

                // إذا كان readData لا يدعم استعلامات متعددة، افصلهم
                DataTable journal = db.readData($"SELECT J_No, J_Date, J_Note FROM Tbl_Jornal WHERE J_No = {journalNo}", "");
                DataTable details = db.readData($"SELECT Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note FROM Tbl_Jornal_Detailes WHERE J_No = {journalNo}", "");

                string message = $"تحقق من السند {journalNo}:\n\n";

                if (journal.Rows.Count > 0)
                {
                    message += $"✅ السند الرئيسي موجود\n";
                    message += $"التاريخ: {journal.Rows[0]["J_Date"]}\n";
                    message += $"البيان: {journal.Rows[0]["J_Note"]}\n\n";
                }
                else
                {
                    message += "❌ السند الرئيسي غير موجود\n\n";
                }

                if (details.Rows.Count > 0)
                {
                    message += $"✅ عدد القيود: {details.Rows.Count}\n";
                    foreach (DataRow row in details.Rows)
                    {
                        message += $"{row["Acc_Name"]}: مدين {row["Acc_Debit"]} | دائن {row["Acc_Credit"]}\n";
                    }
                }
                else
                {
                    message += "❌ لا توجد قيود تفصيلية\n";
                }

                MessageBox.Show(message, "نتيجة التحقق");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في التحقق: {ex.Message}", "خطأ تحقق");
            }
        }



        // ودالة ProcessCheckCollection تكون هكذا (بدون bankName):

        //private void ShowChecksSimpleForm(DataTable dueChecks)
        //{
        //    Form simpleForm = new Form();
        //    simpleForm.Text = "الشيكات المستحقة";
        //    simpleForm.Size = new Size(500, 300);
        //    simpleForm.StartPosition = FormStartPosition.CenterScreen;

        //    ListBox listBox = new ListBox();
        //    listBox.Location = new Point(10, 10);
        //    listBox.Size = new Size(460, 200);
        //    listBox.SelectionMode = SelectionMode.MultiSimple;

        //    foreach (DataRow row in dueChecks.Rows)
        //    {
        //        listBox.Items.Add($"رقم: {row["Chech_No"]} - مبلغ: {row["checkout"]} - مستفيد: {row["Name"]}");
        //    }

        //    Button btnCollect = new Button() { Text = "تحصيل المحدد", Location = new Point(150, 220), Size = new Size(100, 30) };
        //    Button btnClose = new Button() { Text = "إغلاق", Location = new Point(260, 220), Size = new Size(100, 30) };

        //    btnCollect.Click += (s, e) => {
        //        if (listBox.SelectedItems.Count > 0)
        //        {
        //            // تنفيذ التحصيل
        //            MessageBox.Show("تم التحصيل", "نجاح");
        //            simpleForm.Close();
        //        }
        //    };

        //    btnClose.Click += (s, e) => simpleForm.Close();

        //    simpleForm.Controls.AddRange(new Control[] { listBox, btnCollect, btnClose });
        //    simpleForm.ShowDialog();
        //}
    }
}