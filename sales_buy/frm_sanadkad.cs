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
    public partial class frm_sanadkad : DevExpress.XtraEditors.XtraForm
    {
        public frm_sanadkad()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();
        private void Autonumber()
        {
            tbl.Clear();
            tbl = db.readData("select max(J_No) from Tbl_Jornal", "");
            if (tbl.Rows[0][0].ToString() == DBNull.Value.ToString())
                txtid.Text = "1";
            else
            {
                txtid.Text = (Convert.ToInt32(tbl.Rows[0][0]) + 1).ToString();
            }

            try
            {
                dgvBuy.Rows.Clear();
            }
            catch (Exception) { }
            txtbaian.Clear();

        }
        private void frm_sanadkad_Load(object sender, EventArgs e)
        {
            try
            {
                Autonumber();
                int numberOfRowsToAdd = 8;

                for (int i = 0; i < numberOfRowsToAdd; i++)
                {
                    dgvBuy.Rows.Add();
                }
                //AddDailyTransactionsToSanadKad();
                AddQuickTransactionsButtons();
            }
            catch (Exception) { }

        }

      
     


        private void dgvBuy_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {

            try
            {
                int i = dgvBuy.CurrentCell.RowIndex;
                int j = dgvBuy.CurrentCell.ColumnIndex;
                if (j == 1)
                {
                    if (Convert.ToDouble(dgvBuy.Rows[i].Cells[j].Value) > 0)
                    {
                        tbl = db.readData("select * from Tbl_Account where Acc_No=" + dgvBuy.Rows[i].Cells[1].Value + "", "");


                        if (dgvBuy.Rows.Count > 0)
                        {
                            dgvBuy.Rows[i].Cells[1].Value = tbl.Rows[0][0];
                            dgvBuy.Rows[i].Cells[2].Value = tbl.Rows[0][2];
                        }
                        else
                        {
                            dgvBuy.Rows[i].Cells[0].Value = "";
                            dgvBuy.Rows[i].Cells[2].Value = "";


                        }
                    }
                }
            }
            catch (Exception) { }

        }
        int row = 0;
        private void show()
        {
            tbl.Clear();
            tbl = db.readData("select * from Tbl_Jornal", "");
            if (tbl.Rows.Count <= 0)
            {
                MessageBox.Show("هذة الشاشة لا يوجد بها بيانات");
            }
            else
            {
                try
                {
                    txtid.Text = tbl.Rows[row][0].ToString();
                    this.Text = tbl.Rows[0][1].ToString();
                    DateTime dt = DateTime.ParseExact(this.Text, "yyyy/MM/dd", null);
                    dtpangel.Value = dt;
                    txtbaian.Text = tbl.Rows[row][2].ToString();


                }
                catch (Exception) { }
                try
                {

                    DataTable tblstore = new DataTable();
                    tblstore.Clear();

                    tblstore = db.readData("SELECT [ID],Tbl_Account.[Acc_No],Tbl_Account.Acc_Aname ,[Tbl_Jornal_Detailes].[Acc_Debit] ,[Tbl_Jornal_Detailes].[Acc_Credit] ,[Acc_Note],Tbl_Jornal.[J_No] FROM [dbo].[Tbl_Jornal_Detailes],Tbl_Account,Tbl_Jornal where Tbl_Jornal_Detailes.Acc_No=Tbl_Account.Acc_No and  Tbl_Jornal_Detailes.ID=Tbl_Jornal.J_No  and Tbl_Jornal_Detailes.ID = " + txtid.Text + " ", "");
                    dgvBuy.Rows.Clear();
                    if (tblstore.Rows.Count >= 1)
                    {
                        foreach (DataRow row in tblstore.Rows)
                        {
                            dgvBuy.Rows.Add(1);
                            int indexrow = dgvBuy.Rows.Count - 1;
                            dgvBuy.Rows[indexrow].Cells[0].Value = row[0];
                            dgvBuy.Rows[indexrow].Cells[1].Value = row[1];
                            dgvBuy.Rows[indexrow].Cells[2].Value = row[2];
                            dgvBuy.Rows[indexrow].Cells[3].Value = row[3];
                            dgvBuy.Rows[indexrow].Cells[4].Value = row[4];
                            dgvBuy.Rows[indexrow].Cells[5].Value = row[5];

                        }
                    }

                }
                catch (Exception) { }
                decimal cred = 0, debit = 0;
                for (int ii = 0; ii <= dgvBuy.Rows.Count - 1; ii++)
                {
                    cred += Convert.ToDecimal(dgvBuy.Rows[ii].Cells[3].Value);
                    debit += Convert.ToDecimal(dgvBuy.Rows[ii].Cells[4].Value);

                }
                txtsumcred.Text = Math.Round(cred, 2).ToString();
                txtsumdeb.Text = Math.Round(debit, 2).ToString();
                txtdeff.Text = (Convert.ToDecimal(cred) - Convert.ToDecimal(debit)).ToString();


            }
        }
        private void btnlast_Click(object sender, EventArgs e)
        {
            tbl.Clear();
            tbl = db.readData("select count(J_No) from Tbl_Jornal", "");
            row = Convert.ToInt32(tbl.Rows[0][0]) - 1;
            show();
        }

        private void btnlaverse_Click(object sender, EventArgs e)
        {
            if (row == 0)
            {
                tbl.Clear();
                tbl = db.readData("select count(J_No) from Tbl_Jornal", "");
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
            tbl = db.readData("select count(J_No) from Tbl_Jornal", "");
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

        private void btnfierst_Click(object sender, EventArgs e)
        {
            row = 0;
            show();
        }

        private void حفظToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Autonumber();
        }

        private void حفظToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            // التحقق من وجود السند قبل الحفظ
            if (السندموجود(Convert.ToInt32(txtid.Text)))
            {
                MessageBox.Show("السند موجود مسبقاً! لا يمكن حفظه مرة أخرى", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataTable tbll = new DataTable();
            tbll.Clear();
            string d = dtpangel.Value.ToString("yyyy/MM/dd");
            string not = txtid.Text + " / " + "سند قيد";
            db.excutData("insert into Tbl_Jornal (J_No,J_Date,J_Note,Sum_Credit,Sum_Debit,Acc_Balance) values(" + txtid.Text + ",N'" + d + "',N'" + not + "'," + txtsumcred.Text + "," + txtsumdeb.Text + "," + txtdeff.Text + ")", "");
            for (int i = 0; i <= dgvBuy.Rows.Count - 1; i++)
            {
                if (Convert.ToDecimal(dgvBuy.Rows[i].Cells[1].Value) > 1)
                {
                    db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtid.Text + "," + dgvBuy.Rows[i].Cells[1].Value + ",N'" + dgvBuy.Rows[i].Cells[2].Value + "'," + dgvBuy.Rows[i].Cells[3].Value + "," + dgvBuy.Rows[i].Cells[4].Value + ",N'" + dgvBuy.Rows[i].Cells[5].Value + "'," + txtid.Text + ")", "");
                }
            }

            حفظالشيكاتالمفصلة();



            MessageBox.Show("تم الحفظ بنجاح", "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Autonumber();
        }

        private void dgvBuy_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = dgvBuy.CurrentCell.RowIndex;
            int j = dgvBuy.CurrentCell.ColumnIndex;
            if (j == 1)
            {
                frm_searshacount mj = new frm_searshacount();
                mj.ShowDialog();
                if (mj.IsOk == true)
                {
                    int ii = mj.dgvBuy.CurrentRow.Index;
                    dgvBuy.Rows[i].Cells[1].Value = mj.dgvBuy.Rows[ii].Cells[0].Value.ToString();
                    dgvBuy.Rows[i].Cells[2].Value = mj.dgvBuy.Rows[ii].Cells[1].Value.ToString();



                }
                dgvBuy.Rows[i].Cells[0].Value = txtid.Text;

            }
            if (Convert.ToDecimal(dgvBuy.Rows[i].Cells[3].Value) < 1)
            {
                dgvBuy.Rows[i].Cells[3].Value = 0;
            }
            if (Convert.ToDecimal(dgvBuy.Rows[i].Cells[4].Value) < 1)
            {
                dgvBuy.Rows[i].Cells[4].Value = 0;
            }
            decimal cred = 0, debit = 0;
            for (int ii = 0; ii <= dgvBuy.Rows.Count - 1; ii++)
            {
                cred += Convert.ToDecimal(dgvBuy.Rows[ii].Cells[3].Value);
                debit += Convert.ToDecimal(dgvBuy.Rows[ii].Cells[4].Value);

            }
            txtsumcred.Text = Math.Round(cred, 2).ToString();
            txtsumdeb.Text = Math.Round(debit, 2).ToString();
            txtdeff.Text = (Convert.ToDecimal(cred) - Convert.ToDecimal(debit)).ToString();

        }

        private void txtsearsh1_TextChanged(object sender, EventArgs e)
        {
            //try {

            //    show();

            //} catch (Exception) { }
        }

        private void جديدToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Autonumber();
        }

        private void تعديلToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                // التحقق من وجود رقم السند
                if (string.IsNullOrEmpty(txtid.Text))
                {
                    MessageBox.Show("يرجى إدخال رقم السند", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int journalNo = Convert.ToInt32(txtid.Text);

                // التحقق من وجود السند
                if (!السندموجود(journalNo))
                {
                    MessageBox.Show("السند غير موجود! لا يمكن التعديل", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // التحقق من توازن السند قبل التعديل
                if (!تحققمنتوازنالسند())
                {
                    DialogResult result = MessageBox.Show(
                        "السند غير متوازن! هل تريد المتابعة مع التعديل؟",
                        "تحذير",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (result != DialogResult.Yes)
                        return;
                }

                // تأكيد التعديل
                DialogResult confirmResult = MessageBox.Show(
                    $"هل تريد تعديل السند رقم {journalNo}؟",
                    "تأكيد التعديل",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmResult != DialogResult.Yes)
                    return;

                // بدء عملية التعديل
                if (تعديلالسند(journalNo))
                {
                    MessageBox.Show("تم تعديل السند بنجاح", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // تحديث البيانات المعروضة
                    show();
                }
                else
                {
                    MessageBox.Show("فشل في تعديل السند", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في التعديل: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }
        private bool تعديلالسند(int journalNo)
        {
            try
            {
                database db = new database();

                // تحديث تاريخ السند والبيان
                string date = dtpangel.Value.ToString("yyyy/MM/dd");
                string note = txtid.Text + " / " + "سند قيد - معدل";

                // تحديث الجدول الرئيسي
                string updateJournalQuery = $@"
            UPDATE Tbl_Jornal 
            SET J_Date = '{date}',
                J_Note = N'{note}',
                Sum_Credit = {Convert.ToDecimal(txtsumcred.Text)},
                Sum_Debit = {Convert.ToDecimal(txtsumdeb.Text)},
                Acc_Balance = {Convert.ToDecimal(txtdeff.Text)}
            WHERE J_No = {journalNo}";

                // حذف التفاصيل القديمة
                string deleteDetailsQuery = $"DELETE FROM Tbl_Jornal_Detailes WHERE J_No = {journalNo}";

                // إضافة التفاصيل الجديدة
                bool success = true;

                // تنفيذ التعديلات
                success &= db.excutData(deleteDetailsQuery, "");
                success &= db.excutData(updateJournalQuery, "");

                // إضافة التفاصيل الجديدة
                for (int i = 0; i < dgvBuy.Rows.Count; i++)
                {
                    if (dgvBuy.Rows[i].Cells[1].Value != null &&
                        Convert.ToDecimal(dgvBuy.Rows[i].Cells[1].Value) > 1)
                    {
                        string accNo = dgvBuy.Rows[i].Cells[1].Value.ToString();
                        string accName = dgvBuy.Rows[i].Cells[2].Value?.ToString() ?? "";
                        string accDebit = dgvBuy.Rows[i].Cells[3].Value?.ToString() ?? "0";
                        string accCredit = dgvBuy.Rows[i].Cells[4].Value?.ToString() ?? "0";
                        string accNote = dgvBuy.Rows[i].Cells[5].Value?.ToString() ?? "";

                        string insertDetailQuery = $@"
                    INSERT INTO Tbl_Jornal_Detailes 
                    (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No)
                    VALUES 
                    ({journalNo}, {accNo}, N'{accName}', {accDebit}, {accCredit}, N'{accNote}', {journalNo})";

                        success &= db.excutData(insertDetailQuery, "");
                    }
                }

                // تحديث الشيكات المفصلة إذا كانت موجودة
                if (dgvstore.Rows.Count > 0)
                {
                    success &= تحديثالشيكاتالمفصلة(journalNo);
                }

                return success;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تعديل السند: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        private bool تحديثالشيكاتالمفصلة(int journalNo)
        {
            try
            {
                database db = new database();

                // حذف الشيكات القديمة المرتبطة بهذا السند
                string deleteQuery = $"DELETE FROM Bank_2023 WHERE Link_ID = {journalNo}";
                db.excutData(deleteQuery, "");

                // إضافة الشيكات الجديدة
                for (int i = 0; i < dgvstore.Rows.Count; i++)
                {
                    if (dgvstore.Rows[i].Cells[0].Value != null &&
                        dgvstore.Rows[i].Cells[3].Value != null &&
                        dgvstore.Rows[i].Cells[6].Value != null)
                    {
                        string name = dgvstore.Rows[i].Cells[0].Value.ToString();
                        string date = dgvstore.Rows[i].Cells[1].Value?.ToString() ?? DateTime.Now.ToString("yyyy/MM/dd");
                        string remenderDate = dgvstore.Rows[i].Cells[2].Value?.ToString() ?? DateTime.Now.ToString("yyyy/MM/dd");
                        string chechNo = dgvstore.Rows[i].Cells[3].Value.ToString();
                        string bankName = dgvstore.Rows[i].Cells[4].Value?.ToString() ?? "";
                        decimal checkIn = Convert.ToDecimal(dgvstore.Rows[i].Cells[5].Value ?? 0);
                        decimal checkout = Convert.ToDecimal(dgvstore.Rows[i].Cells[6].Value ?? 0);

                        string insertQuery = $@"
                    INSERT INTO Bank_2023 
                    (Name, Date, Remender_Date, Chech_No, Bank_Name, Check_In, checkout, Link_ID) 
                    VALUES 
                    (N'{name}', '{date}', '{remenderDate}', 
                    {chechNo}, N'{bankName}', {checkIn}, {checkout}, {journalNo})";

                        db.excutData(insertQuery, "");
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحديث الشيكات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool تحققمنتوازنالسند()
        {
            try
            {
                decimal totalDebit = Convert.ToDecimal(txtsumdeb.Text);
                decimal totalCredit = Convert.ToDecimal(txtsumcred.Text);
                decimal difference = Math.Abs(totalDebit - totalCredit);

                // إذا كان الفرق أقل من 0.01 يعتبر متوازن
                return difference < 0.01m;
            }
            catch
            {
                return false;
            }
        }

        // دالة التحقق من وجود السند (موجودة مسبقاً لديك)
     
        private void txtno_KeyPress(object sender, KeyPressEventArgs e)
        {
            string dd = dtpangel.Value.ToString("yyyy/MM/dd");
            string dpp = dtpestehkak.Value.ToString("yyyy/MM/dd");
            cbxname.Text = "بنك الاتحاد";

            if (e.KeyChar == 13)
            {
                dgvstore.Rows.Add(1);
                int rowindex = dgvstore.Rows.Count - 1;
                dgvstore.Rows[rowindex].Cells[0].Value = txtname.Text;
                dgvstore.Rows[rowindex].Cells[1].Value = dd;
                dgvstore.Rows[rowindex].Cells[2].Value = dpp;
                dgvstore.Rows[rowindex].Cells[3].Value = txtno.Text;
                dgvstore.Rows[rowindex].Cells[4].Value = cbxname.Text;
                dgvstore.Rows[rowindex].Cells[5].Value = nudsader.Value;
                dgvstore.Rows[rowindex].Cells[6].Value = nudcheck.Value;
                dgvstore.Rows[rowindex].Cells[7].Value = txtrabt.Text;

                txtrabt.Text = txtid.Text;
            }
        }
        private void حفظالشيكاتالمفصلة()
        {
            try
            {
                // استخدام البيانات من dgvstore لحفظ الشيكات
                for (int i = 0; i < dgvstore.Rows.Count; i++)
                {
                    if (dgvstore.Rows[i].Cells[0].Value != null &&
                        dgvstore.Rows[i].Cells[3].Value != null &&
                        dgvstore.Rows[i].Cells[6].Value != null)
                    {
                        string name = dgvstore.Rows[i].Cells[0].Value.ToString();
                        string date = dgvstore.Rows[i].Cells[1].Value.ToString();
                        string remenderDate = dgvstore.Rows[i].Cells[2].Value.ToString();
                        string chechNo = dgvstore.Rows[i].Cells[3].Value.ToString();
                        string bankName = dgvstore.Rows[i].Cells[4].Value.ToString();
                        decimal checkIn = Convert.ToDecimal(dgvstore.Rows[i].Cells[5].Value);
                        decimal checkout = Convert.ToDecimal(dgvstore.Rows[i].Cells[6].Value);
                        int linkId = Convert.ToInt32(txtid.Text);

                        string query = $@"INSERT INTO Bank_2023 
                                (Name, Date, Remender_Date, Chech_No, Bank_Name, Check_In, checkout, Link_ID) 
                                VALUES 
                                (N'{name}', '{date}', '{remenderDate}', 
                                {chechNo}, N'{bankName}', {checkIn}, {checkout}, {linkId})";

                        db.excutData(query, "");
                    }
                }

                MessageBox.Show("تم حفظ الشيكات المفصلة بنجاح", "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في حفظ الشيكات: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toolStripTextBox1_Click(object sender, EventArgs e)
        {

        }

        private void تحققToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void تحققمنالسندToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtid.Text))
                {
                    MessageBox.Show("يرجى إدخال رقم السند", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int journalNo = Convert.ToInt32(txtid.Text);

                string query = $@"
            SELECT 
                SUM(Acc_Debit) as TotalDebit,
                SUM(Acc_Credit) as TotalCredit,
                SUM(Acc_Debit) - SUM(Acc_Credit) as Difference
            FROM Tbl_Jornal_Detailes 
            WHERE J_No = {journalNo}";

                DataTable result = db.readData(query, "");

                if (result.Rows.Count > 0)
                {
                    decimal totalDebit = Convert.ToDecimal(result.Rows[0]["TotalDebit"]);
                    decimal totalCredit = Convert.ToDecimal(result.Rows[0]["TotalCredit"]);
                    decimal difference = Convert.ToDecimal(result.Rows[0]["Difference"]);

                    // استخدام التقريب لحل مشكلة الفروق العشرية
                    decimal roundedDebit = Math.Round(totalDebit, 2);
                    decimal roundedCredit = Math.Round(totalCredit, 2);
                    decimal roundedDifference = Math.Round(difference, 2);

                    bool isBalanced = Math.Abs(roundedDifference) < 0.01m; // إذا كان الفرق أقل من 0.01 يعتبر متوازن

                    string message = $@"
المجاميع في السند {journalNo}:
المدين: {totalDebit:N6} (بعد التقريب: {roundedDebit:N2})
الدائن: {totalCredit:N6} (بعد التقريب: {roundedCredit:N2})  
الفرق: {difference:N6} (بعد التقريب: {roundedDifference:N2})
الحالة: {(isBalanced ? "متوازن" : "غير متوازن")}";

                    MessageBox.Show(message, "نتيجة التحقق", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"لا توجد تفاصيل للسند رقم {journalNo}", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في التحقق: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private bool السندموجود(int journalNo)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM Tbl_Jornal WHERE J_No = {journalNo}";
                DataTable result = db.readData(query, "");
                return Convert.ToInt32(result.Rows[0][0]) > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }
        private void اصلاحالسندToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtid.Text))
                {
                    MessageBox.Show("يرجى إدخال رقم السند", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int journalNo = Convert.ToInt32(txtid.Text);

                // حساب المجاميع الحقيقية من التفاصيل
                string calcQuery = $@"
            SELECT 
                SUM(Acc_Debit) as TotalDebit,
                SUM(Acc_Credit) as TotalCredit
            FROM Tbl_Jornal_Detailes 
            WHERE J_No = {journalNo}";

                DataTable calcResult = db.readData(calcQuery, "");

                if (calcResult.Rows.Count == 0)
                {
                    MessageBox.Show($"لا توجد تفاصيل للسند رقم {journalNo}", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal totalDebit = Convert.ToDecimal(calcResult.Rows[0]["TotalDebit"]);
                decimal totalCredit = Convert.ToDecimal(calcResult.Rows[0]["TotalCredit"]);

                // استخدام التقريب لحل مشكلة الفروق العشرية
                decimal roundedDebit = Math.Round(totalDebit, 2);
                decimal roundedCredit = Math.Round(totalCredit, 2);

                // تحديث الجدول الرئيسي بالقيم المقرّبة
                string updateQuery = $@"
            UPDATE Tbl_Jornal 
            SET Sum_Debit = {roundedDebit},
                Sum_Credit = {roundedCredit},
                Acc_Balance = {roundedDebit - roundedCredit}
            WHERE J_No = {journalNo}";

                if (db.excutData(updateQuery, ""))
                {
                    MessageBox.Show($"تم إصلاح السند {journalNo}\nالمدين: {roundedDebit}\nالدائن: {roundedCredit}\nالفرق: {roundedDebit - roundedCredit}", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في الإصلاح: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void اصلاحالتكرارفيالسندToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtid.Text))
                {
                    MessageBox.Show("يرجى إدخال رقم السند", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int journalNo = Convert.ToInt32(txtid.Text);

                // حذف التكرارات في التفاصيل - التصحيح هنا
                string deleteDuplicates = $@"
        WITH CTE AS (
            SELECT *, ROW_NUMBER() OVER (PARTITION BY ID, Acc_No, Acc_Debit, Acc_Credit ORDER BY ID) as rn
            FROM Tbl_Jornal_Detailes 
            WHERE J_No = {journalNo}
        )
        DELETE FROM CTE WHERE rn > 1";

                db.excutData(deleteDuplicates, "");

                MessageBox.Show($"تم إصلاح التكرار في السند {journalNo}", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في إصلاح التكرار: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void التحققمنجميعالسنداتToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show(
                    "هل تريد إصلاح جميع السندات؟ هذا سيصحح الفروق العشرية الصغيرة.",
                    "تأكيد الإصلاح الشامل",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes) return;

                // إصلاح جميع التفاصيل
                string fixAllDetailsQuery = @"
            UPDATE Tbl_Jornal_Detailes 
            SET 
                Acc_Debit = ROUND(Acc_Debit, 2),
                Acc_Credit = ROUND(Acc_Credit, 2)";

                db.excutData(fixAllDetailsQuery, "");

                // تحديث جميع السندات الرئيسية
                string fixAllJournalsQuery = @"
            UPDATE J
            SET 
                J.Sum_Debit = ROUND(D.TotalDebit, 2),
                J.Sum_Credit = ROUND(D.TotalCredit, 2),
                J.Acc_Balance = ROUND(D.TotalDebit - D.TotalCredit, 2)
            FROM Tbl_Jornal J
            INNER JOIN (
                SELECT 
                    J_No,
                    SUM(Acc_Debit) as TotalDebit,
                    SUM(Acc_Credit) as TotalCredit
                FROM Tbl_Jornal_Detailes 
                GROUP BY J_No
            ) D ON J.J_No = D.J_0";

                db.excutData(fixAllJournalsQuery, "");

                MessageBox.Show("تم إصلاح جميع السندات بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في الإصلاح الشامل: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void إنشاءحسابالضريبة()
        {
            try
            {
                database db = new database();

                string checkQuery = "SELECT COUNT(*) FROM Tbl_Account WHERE Acc_No = 222";
                DataTable result = db.readData(checkQuery, "");
                int count = Convert.ToInt32(result.Rows[0][0]);

                if (count == 0)
                {
                    string createQuery = @"
                INSERT INTO Tbl_Account (Acc_No, ParentID, Acc_Aname, Acc_Type, Acc_DC, Acc_Level)
                VALUES (222, 22, N'ضريبة المبيعات', 1, 1, 3)";

                    if (db.excutData(createQuery, ""))
                    {
                        MessageBox.Show("تم إنشاء حساب ضريبة المبيعات بنجاح", "تم");
                    }
                }
                else
                {
                    MessageBox.Show("حساب ضريبة المبيعات موجود بالفعل", "معلومات");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إنشاء الحساب: {ex.Message}", "خطأ");
            }
        }
        private void عرضالبياناتالمصححة()
        {
            try
            {
                database db = new database();

                string query = @"
            SELECT 
                JD.J_No as 'رقم السند',
                JD.Acc_No as 'رقم الحساب',
                JD.Acc_Name as 'اسم الحساب', 
                JD.Acc_Debit as 'مدين',
                JD.Acc_Credit as 'دائن',
                JD.Acc_Note as 'البيان'
            FROM Tbl_Jornal_Detailes JD
            WHERE JD.J_No IN (26, 27, 28, 31)
            ORDER BY JD.J_No, JD.Acc_Debit DESC";

                DataTable correctedData = db.readData(query, "");

                // عرض في DataGridView
                dgvBuy.DataSource = correctedData;

                // تنسيق الأعمدة
                dgvBuy.Columns["رقم السند"].Width = 80;
                dgvBuy.Columns["رقم الحساب"].Width = 80;
                dgvBuy.Columns["اسم الحساب"].Width = 150;
                dgvBuy.Columns["مدين"].Width = 80;
                dgvBuy.Columns["دائن"].Width = 80;
                dgvBuy.Columns["البيان"].Width = 200;

                // تنسيق الأرقام
                dgvBuy.Columns["مدين"].DefaultCellStyle.Format = "N3";
                dgvBuy.Columns["دائن"].DefaultCellStyle.Format = "N3";

                MessageBox.Show($"تم عرض {correctedData.Rows.Count} حركة مصححة", "البيانات المصححة");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في العرض: {ex.Message}", "خطأ");
            }
        }
        private void التحققمنالتوازن()
        {
            try
            {
                database db = new database();

                string query = @"
            SELECT 
                J.J_No as 'رقم السند',
                J.J_Note as 'البيان',
                SUM(JD.Acc_Debit) as 'مجموع مدين',
                SUM(JD.Acc_Credit) as 'مجموع دائن',
                SUM(JD.Acc_Debit) - SUM(JD.Acc_Credit) as 'الفرق',
                CASE 
                    WHEN SUM(JD.Acc_Debit) = SUM(JD.Acc_Credit) THEN 'متوازن'
                    ELSE 'غير متوازن'
                END as 'الحالة'
            FROM Tbl_Jornal_Detailes JD
            INNER JOIN Tbl_Jornal J ON JD.J_No = J.J_No
            WHERE J.J_No IN (26, 27, 28, 31)  -- السندات التي صححناها
            GROUP BY J.J_No, J.J_Note
            ORDER BY J.J_No";

                DataTable result = db.readData(query, "");

                string message = "نتيجة التصحيح:\n\n";
                bool allBalanced = true;

                foreach (DataRow row in result.Rows)
                {
                    string status = row["الحالة"].ToString();
                    decimal difference = Convert.ToDecimal(row["الفرق"]);

                    message += $"سند {row["رقم السند"]}: {status}";

                    if (status == "غير متوازن")
                    {
                        message += $" (فرق: {difference})";
                        allBalanced = false;
                    }

                    message += $"\nالبيان: {row["البيان"]}\n\n";
                }

                if (allBalanced)
                {
                    message += "🎉 جميع السندات متوازنة بنجاح!";
                }
                else
                {
                    message += "⚠️ هناك سندات غير متوازنة تحتاج مراجعة";
                }

                MessageBox.Show(message, "نتيجة التحقق");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في التحقق: {ex.Message}", "خطأ");
            }
        }
        private void تصحيحجميعالسندات()
        {
            try
            {
                database db = new database();

                // تصحيح سند 26 (فاتورة 2703)
                string fix26 = @"
            DELETE FROM Tbl_Jornal_Detailes WHERE J_No = 26;
            INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No)
            VALUES 
            (26, 111, N'الصناديق', 117.392, 0, N'فاتورة نقدية / سند قيد / 2703', 26),
            (26, 5002, N'المبيعات', 0, 101.200, N'فاتورة نقدية / سند قيد / 2703', 26),
            (26, 222, N'ضريبة المبيعات', 0, 16.192, N'فاتورة نقدية / سند قيد / 2703', 26)";

                // تصحيح سند 27 (فاتورة 2702)
                string fix27 = @"
            DELETE FROM Tbl_Jornal_Detailes WHERE J_No = 27;
            INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No)
            VALUES 
            (27, 111, N'الصناديق', 324.48, 0, N'فاتورة مبيعات رقم 2702', 27),
            (27, 5002, N'المبيعات', 0, 312, N'فاتورة مبيعات رقم 2702', 27),
            (27, 222, N'ضريبة المبيعات', 0, 12.48, N'فاتورة مبيعات رقم 2702', 27)";

                // تصحيح سند 28 (فاتورة 2704)
                string fix28 = @"
            DELETE FROM Tbl_Jornal_Detailes WHERE J_No = 28;
            INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No)
            VALUES 
            (28, 111, N'الصناديق', 4675.108, 0, N'فاتورة نقدية / سند قيد / 2704', 28),
            (28, 5002, N'المبيعات', 0, 4495.296, N'فاتورة نقدية / سند قيد / 2704', 28),
            (28, 222, N'ضريبة المبيعات', 0, 179.812, N'فاتورة نقدية / سند قيد / 2704', 28)";

                // تصحيح سند 31 (إيرادات الرسوم)
                string fix31 = @"
            DELETE FROM Tbl_Jornal_Detailes WHERE J_No = 31;
            INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No)
            VALUES 
            (31, 111, N'الصناديق', 1072, 0, N'مدرسة البنات', 31),
            (31, 43, N'إيرادات الرسوم الدراسية', 0, 1072, N'مدرسة البنات', 31)";

                // تنفيذ جميع التصحيحات
                bool success = true;
                success &= db.excutData(fix26, "");
                success &= db.excutData(fix27, "");
                success &= db.excutData(fix28, "");
                success &= db.excutData(fix31, "");

                if (success)
                {
                    MessageBox.Show("تم تصحيح جميع السندات بنجاح! ✓", "تم التصحيح");
                    التحققمنالتوازن(); // التحقق من التوازن بعد التصحيح
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في التصحيح: {ex.Message}", "خطأ");
            }
        }
        private void btnFullCorrection_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show(
                    "هل تريد تصحيح جميع السندات التالية؟\n\n" +
                    "✅ سند 26 - فاتورة 2703\n" +
                    "✅ سند 27 - فاتورة 2702\n" +
                    "✅ سند 28 - فاتورة 2704\n" +
                    "✅ سند 31 - إيرادات الرسوم\n\n" +
                    "سيتم حذف التسجيلات القديمة وإنشاء جديدة صحيحة.",
                    "تأكيد التصحيح الشامل",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // 1. إنشاء حساب الضريبة إذا needed
                    إنشاءحسابالضريبة();

                    // 2. تصحيح جميع السندات
                    تصحيحجميعالسندات();

                    // 3. عرض البيانات المصححة
                    عرضالبياناتالمصححة();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ");
            }
        }

        private void حذفToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل انت متاكد من عملية الحذف", "تاكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                db.excutData("delete from Tbl_Jornal where J_No=" + txtid.Text + "", "");
                
            }
        }
        private void AddDailyTransactionsToSanadKad()
        {
            // إنشاء مجموعة أزرار المعاملات السريعة
            GroupBox grpQuickTransactions = new GroupBox();
            grpQuickTransactions.Text = "معاملات سريعة";
            grpQuickTransactions.Size = new Size(180, 180);
            grpQuickTransactions.Location = new Point(650, 80); // مكان مناسب

            // أزرار المعاملات
            Button btnDeposit = new Button() { Text = "💰 إيداع بنك", Size = new Size(150, 30), Location = new Point(15, 25) };
            Button btnWithdraw = new Button() { Text = "💳 سحب بنك", Size = new Size(150, 30), Location = new Point(15, 60) };
            Button btnPersonal = new Button() { Text = "👤 مسحوبات", Size = new Size(150, 30), Location = new Point(15, 95) };
            Button btnCapital = new Button() { Text = "💼 رأس مال", Size = new Size(150, 30), Location = new Point(15, 130) };

            // أحداث الأزرار
            btnDeposit.Click += (s, e) => ShowQuickTransactionForm("إيداع بنك");
            btnWithdraw.Click += (s, e) => ShowQuickTransactionForm("سحب بنك");
            btnPersonal.Click += (s, e) => ShowQuickTransactionForm("مسحوبات");
            btnCapital.Click += (s, e) => ShowQuickTransactionForm("رأس مال");

            grpQuickTransactions.Controls.AddRange(new Control[] { btnDeposit, btnWithdraw, btnPersonal, btnCapital });
            this.Controls.Add(grpQuickTransactions);
        }
        private void ShowQuickTransactionForm(string transactionType)
        {
            Form quickForm = new Form();
            quickForm.Text = transactionType;
            quickForm.Size = new Size(350, 200);
            quickForm.StartPosition = FormStartPosition.CenterParent;

            TextBox txtAmount = new TextBox() { Location = new Point(100, 30), Size = new Size(150, 25), Text = "0" };
            TextBox txtDesc = new TextBox() { Location = new Point(100, 70), Size = new Size(150, 25), Text = transactionType };
            Button btnSave = new Button() { Text = "حفظ", Location = new Point(80, 110), Size = new Size(80, 30) };
            Button btnCancel = new Button() { Text = "إلغاء", Location = new Point(170, 110), Size = new Size(80, 30) };

            quickForm.Controls.AddRange(new Control[] {
        new Label() { Text = "المبلغ:", Location = new Point(20, 33) },
        txtAmount,
        new Label() { Text = "الوصف:", Location = new Point(20, 73) },
        txtDesc,
        btnSave, btnCancel
    });

            btnSave.Click += (s, e) => {
                if (decimal.TryParse(txtAmount.Text, out decimal amount) && amount > 0)
                {
                    ProcessQuickTransaction(transactionType, amount, txtDesc.Text);
                    quickForm.Close();
                }
                else
                {
                    MessageBox.Show("يرجى إدخال مبلغ صحيح");
                }
            };

            btnCancel.Click += (s, e) => quickForm.Close();
            quickForm.ShowDialog();
        }
        // أضف هذه الدوال في class frm_sanadkad
        private bool RecordCashDeposit(decimal amount, DateTime date, string description)
        {
            try
            {
                database db = new database();
                DataTable maxIds = db.readData("SELECT ISNULL(MAX(J_No), 0) + 1 as NewJNo FROM Tbl_Jornal", "");
                decimal kadno = Convert.ToDecimal(maxIds.Rows[0]["NewJNo"]);

                string dd = date.ToString("yyyy/MM/dd");

                string journalQuery = $@"
            INSERT INTO Tbl_Jornal (J_No, J_Date, J_Note, Sum_Credit, Sum_Debit, Acc_Balance) 
            VALUES ({kadno}, '{dd}', N'{description}', 0, 0, 0)";

                string debitQuery = $@"
            INSERT INTO Tbl_Jornal_Detailes (Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) 
            VALUES (113001, N'بنك الاتحاد', {amount}, 0, N'{description}', {kadno})";

                string creditQuery = $@"
            INSERT INTO Tbl_Jornal_Detailes (Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) 
            VALUES (111, N'الصناديق', 0, {amount}, N'{description}', {kadno})";

                db.excutData(journalQuery, "");
                db.excutData(debitQuery, "");
                db.excutData(creditQuery, "");

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في الإيداع: {ex.Message}");
                return false;
            }
        }

        private bool RecordCashWithdrawal(decimal amount, DateTime date, string description)
        {
            try
            {
                database db = new database();
                DataTable maxIds = db.readData("SELECT ISNULL(MAX(J_No), 0) + 1 as NewJNo FROM Tbl_Jornal", "");
                decimal kadno = Convert.ToDecimal(maxIds.Rows[0]["NewJNo"]);

                string dd = date.ToString("yyyy/MM/dd");

                string journalQuery = $@"
            INSERT INTO Tbl_Jornal (J_No, J_Date, J_Note, Sum_Credit, Sum_Debit, Acc_Balance) 
            VALUES ({kadno}, '{dd}', N'{description}', 0, 0, 0)";

                string debitQuery = $@"
            INSERT INTO Tbl_Jornal_Detailes (Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) 
            VALUES (111, N'الصناديق', {amount}, 0, N'{description}', {kadno})";

                string creditQuery = $@"
            INSERT INTO Tbl_Jornal_Detailes (Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) 
            VALUES (113001, N'بنك الاتحاد', 0, {amount}, N'{description}', {kadno})";

                db.excutData(journalQuery, "");
                db.excutData(debitQuery, "");
                db.excutData(creditQuery, "");

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في السحب: {ex.Message}");
                return false;
            }
        }

        private bool RecordPersonalWithdrawal(decimal amount, DateTime date, string description)
        {
            try
            {
                database db = new database();
                DataTable maxIds = db.readData("SELECT ISNULL(MAX(J_No), 0) + 1 as NewJNo FROM Tbl_Jornal", "");
                decimal kadno = Convert.ToDecimal(maxIds.Rows[0]["NewJNo"]);

                string dd = date.ToString("yyyy/MM/dd");

                string journalQuery = $@"
            INSERT INTO Tbl_Jornal (J_No, J_Date, J_Note, Sum_Credit, Sum_Debit, Acc_Balance) 
            VALUES ({kadno}, '{dd}', N'{description}', 0, 0, 0)";

                string debitQuery = $@"
            INSERT INTO Tbl_Jornal_Detailes (Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) 
            VALUES (3201, N'مسحوبات شخصية', {amount}, 0, N'{description}', {kadno})";

                string creditQuery = $@"
            INSERT INTO Tbl_Jornal_Detailes (Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) 
            VALUES (111, N'الصناديق', 0, {amount}, N'{description}', {kadno})";

                db.excutData(journalQuery, "");
                db.excutData(debitQuery, "");
                db.excutData(creditQuery, "");

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في المسحوبات: {ex.Message}");
                return false;
            }
        }

        private bool RecordAdditionalCapital(decimal amount, DateTime date, string description)
        {
            try
            {
                database db = new database();
                DataTable maxIds = db.readData("SELECT ISNULL(MAX(J_No), 0) + 1 as NewJNo FROM Tbl_Jornal", "");
                decimal kadno = Convert.ToDecimal(maxIds.Rows[0]["NewJNo"]);

                string dd = date.ToString("yyyy/MM/dd");

                string journalQuery = $@"
            INSERT INTO Tbl_Jornal (J_No, J_Date, J_Note, Sum_Credit, Sum_Debit, Acc_Balance) 
            VALUES ({kadno}, '{dd}', N'{description}', 0, 0, 0)";

                string debitQuery = $@"
            INSERT INTO Tbl_Jornal_Detailes (Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) 
            VALUES (111, N'الصناديق', {amount}, 0, N'{description}', {kadno})";

                string creditQuery = $@"
            INSERT INTO Tbl_Jornal_Detailes (Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) 
            VALUES (3001, N'رأس المال', 0, {amount}, N'{description}', {kadno})";

                db.excutData(journalQuery, "");
                db.excutData(debitQuery, "");
                db.excutData(creditQuery, "");

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إضافة رأس المال: {ex.Message}");
                return false;
            }
        }
      

        private void RefreshDataGrid()
        {
            // إذا كان لديك DataGridView في frm_sanadkad، قم بتحديثه
            if (dgvBuy != null)
            {
                // كود تحديث البيانات
            }
        }
        private void ProcessQuickTransaction(string type, decimal amount, string description)
        {
            try
            {
                bool success = false;

                switch (type)
                {
                    case "إيداع بنك":
                        success = RecordCashDeposit(amount, DateTime.Now, description);
                        break;
                    case "سحب بنك":
                        success = RecordCashWithdrawal(amount, DateTime.Now, description);
                        break;
                    case "مسحوبات":
                        success = RecordPersonalWithdrawal(amount, DateTime.Now, description);
                        break;
                    case "رأس مال":
                        success = RecordAdditionalCapital(amount, DateTime.Now, description);
                        break;
                }

                if (success)
                {
                    // تحديث DataGridView إذا كان موجوداً
                    RefreshDataIfNeeded();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ: {ex.Message}", "خطأ");
            }
        }

        private void RefreshDataIfNeeded()
        {
            // إذا كان لديك DataGridView في الفورم، قم بتحديثه هنا
            // مثال:
            // dataGridView1.DataSource = db.readData("SELECT * FROM Tbl_Jornal ORDER BY J_No DESC", "");
        }
        private void AddQuickTransactionsButtons()
        {
            // إزالة أي Panel موجود
            foreach (Control control in this.Controls.OfType<Panel>().ToList())
            {
                if (control.Name == "QuickTransactionsPanel")
                {
                    this.Controls.Remove(control);
                    control.Dispose();
                }
            }

            // إنشاء Panel بمحاذاة أقصى اليسار
            Panel panel = new Panel();
            panel.Size = new Size(200, 220);
            panel.Location = new Point(1100, 180); // X = 0 لأقصى اليسار
            panel.BackColor = Color.LightCyan;
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Name = "QuickTransactionsPanel";

            Label title = new Label();
            title.Text = "💰 المعاملات السريعة";
            title.Font = new Font("Noto Kufi Arabic", 11, FontStyle.Bold);
            title.ForeColor = Color.DarkBlue;
            title.Location = new Point(10, 10);
            title.Size = new Size(180, 25);
            title.TextAlign = ContentAlignment.MiddleCenter;
            panel.Controls.Add(title);

            // الأزرار
            string[] buttons = { "إيداع بنك", "سحب بنك", "مسحوبات", "رأس مال" };
            Color[] colors = { Color.LightGreen, Color.LightBlue, Color.LightYellow, Color.LightCoral };

            for (int i = 0; i < buttons.Length; i++)
            {
                Button btn = new Button();
                btn.Text = buttons[i];
                btn.Size = new Size(170, 40);
                btn.Location = new Point(15, 40 + (i * 45));
                btn.BackColor = colors[i];
                btn.Font = new Font("Noto Kufi Arabic", 9, FontStyle.Bold);
                btn.Click += (s, e) => ShowQuickTransactionForm(btn.Text);

                panel.Controls.Add(btn);
            }

            this.Controls.Add(panel);
            panel.BringToFront();
        }

        private void frm_sanadkad_Load_1(object sender, EventArgs e)
        {
            try
            {
                //MessageBox.Show("بدء frm_sanadkad_Load", "الخطوة 1");

                Autonumber();

                //MessageBox.Show("بعد Autonumber", "الخطوة 2");

                for (int i = 0; i < 8; i++)
                {
                    dgvBuy.Rows.Add();
                }

                //MessageBox.Show("قبل استدعاء الدالة", "الخطوة 3");

                AddQuickTransactionsButtons();

                //MessageBox.Show("بعد استدعاء الدالة", "الخطوة 4");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في التحميل: {ex.Message}");
            }
        }
    }
}