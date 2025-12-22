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

    public partial class frm_Buy : DevExpress.XtraEditors.XtraForm
    {

        private static frm_Buy frm;
        static void frm_formClosed(object sender, FormClosedEventArgs e)
        {
            frm = null;
        }
        public static frm_Buy GetformBuy
        {
            get
            {
                if (frm == null)
                {
                    frm = new frm_Buy();
                    frm.FormClosed += new FormClosedEventHandler(frm_formClosed);
                }
                return frm;
            }
        }


        public frm_Buy()
        {
            InitializeComponent();
            if (frm == null)
                frm = this;
            CustomizeDataGridView(dgvBuy);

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
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Noto Kufi Arabic", 10, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.ColumnHeadersHeight = 35;

            // خطوط الصفوف
            dgv.RowTemplate.Height = 30;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#f0f8ff");
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.Black;
            dgv.DefaultCellStyle.Font = new Font("Noto Kufi Arabic", 10);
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
        private void Autonumber()
        {

            cbxitem.Text = "اختر الصنف";
            txtdeorder.Clear();
            txtId.Clear();
            txttotal.Clear();
            cbxmoard.Text = "";
            dgvBuy.Rows.Clear();
            cbxstore.SelectedIndex = 0;

        }
        public void fillitem()
        {
            //cbxitem.DataSource = db.readData("select * from Products", "");
            //cbxitem.DisplayMember = "Pro_Name";
            //cbxitem.ValueMember = "Pro_ID";
            cbxitem.DataSource = db.readData(@"
        SELECT 
            Pro_ID,
            Pro_Name,
            CAST(Sale_Price as decimal(18,3)) as Sale_Price,
            CAST(Tax_value as decimal(18,3)) as Tax_value
        FROM Products", "");
            cbxitem.DisplayMember = "Pro_Name";
            cbxitem.ValueMember = "Pro_ID";

        }
        public void kolhom()
        {
            cbxmoard.DataSource = db.readData("select * from Kolhom", "");
            cbxmoard.DisplayMember = "Kol_Name";
            cbxmoard.ValueMember = "Kol_ID";

            cbxcustomer.DataSource = db.readData("select * from Kolhom", "");
            cbxcustomer.DisplayMember = "Kol_Name";
            cbxcustomer.ValueMember = "Kol_ID";

        }
        public void fillsup()
        {
            cbxmoard.DataSource = db.readData("select * from Supplierse", "");
            cbxmoard.DisplayMember = "Sup_Name";
            cbxmoard.ValueMember = "Sup_ID";


        }
        public void fillstor()
        {
            cbxstore.DataSource = db.readData("select * from Store", "");
            cbxstore.DisplayMember = "Store_Name";
            cbxstore.ValueMember = "Store_ID";


        }
        string stock_id = "";

        private void frm_Buy_Load(object sender, EventArgs e)
        {
            fillsup();
            kolhom();
            fillitem();
            fillstor();

            stock_id = "1";
            dtpdate.Text = DateTime.Now.ToLongDateString();
            dtpangel.Text = DateTime.Now.ToLongDateString();
            rdbagel.Checked = true;

            this.Load += (s, args) =>
            {

            };

        }

        private void txtmoard_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void txtitem_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void rdbcash_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cbxmoard_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {
                tbl = db.readData("SELECT * FROM Kolhom WHERE Kol_Name like N'%" + cbxmoard.Text + "%'", "");

                if (tbl.Rows.Count == 0)
                {
                    MessageBox.Show("اسم المورد غير صحيح ", "تاكيد");
                    return;
                }
                else
                {


                    // إذا موجود يفتح شاشة البحث
                    frm_Namesearsh frm = new frm_Namesearsh();
                    frm.txt_searsh.Text = cbxmoard.Text;

                    frm.ShowDialog();
                    if (frm.isok == true)
                    {
                        cbxmoard.Text = frm.dgvsearsh.CurrentRow.Cells[0].Value.ToString();
                    }
                }
            }
        }

        private void dgvBuy_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cbxmoard_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnaddmoard_Click(object sender, EventArgs e)
        {
            frm_suplier frm = new frm_suplier();
            frm.ShowDialog();
        }

        private void txtitem_TextChanged(object sender, EventArgs e)
        {




        }

        private void btnchoseitem_Click(object sender, EventArgs e)
        {
            DataTable tblitems = new DataTable();
            tblitems.Clear();

            DataTable tblPrice = new DataTable();
            tblPrice.Clear();

            DataTable tblunit = new DataTable();
            tblunit.Clear();



            //tblitems = db.readData("select * from Products where Pro_ID=" + cbxitem.SelectedValue + "", "");
            tblitems = db.readData(@"
    SELECT 
        CAST(Sale_Price as decimal(18,6)) as Sale_Price,
        CAST(Tax_value as decimal(18,6)) as Tax_value
    FROM Products 
    WHERE Pro_ID=" + cbxitem.SelectedValue, "");

            if (tblitems.Rows.Count >= 1)
            {

                int countqty = 0;
                try
                {
                    countqty = Convert.ToInt32(db.readData("select count(Pro_ID) from Product_Qty where Pro_ID=" + cbxitem.SelectedValue + "", "").Rows[0][0]);
                }
                catch (Exception) { }
                tblPrice = db.readData("select * from Product_Qty where Pro_ID=" + cbxitem.SelectedValue + "", "");
                try
                {


                }
                catch (Exception) { }
                try
                {
                    decimal mag = 0;
                    for (int i = 0; i <= dgvBuy.Rows.Count - 1; i++)
                    {
                        mag += Convert.ToDecimal(dgvBuy.Rows[i].Cells[6].Value);
                    }
                    txttotal.Text = Math.Round(mag, 3).ToString();
                    label7.Text = (dgvBuy.Rows.Count).ToString();
                }
                catch (Exception) { }
            }

        }
        private void txtitem_KeyPress(object sender, KeyPressEventArgs e)
        {

        }
        private void btndelete_Click(object sender, EventArgs e)
        {
            //if (dgvBuy.Rows.Count >= 1)
            //{
            //    int index = dgvBuy.SelectedRows[0].Index;
            //    dgvBuy.Rows.RemoveAt(index);
            //    if (dgvBuy.Rows.Count <= 0)
            //    {
            //        txttotal.Text = "0";
            //    }

            //    try
            //    {
            //        decimal mag = 0;
            //        for (int i = 0; i <= dgvBuy.Rows.Count - 1; i++)
            //        {
            //            mag += Convert.ToDecimal(dgvBuy.Rows[i].Cells[6].Value);
            //            dgvBuy.ClearSelection();
            //            dgvBuy.FirstDisplayedScrollingRowIndex = dgvBuy.Rows.Count - 1;
            //            dgvBuy.Rows[dgvBuy.Rows.Count - 1].Selected = true;
            //        }
            //        txttotal.Text = Math.Round(mag, 2).ToString();
            //        label7.Text = (dgvBuy.Rows.Count).ToString();
            //        حسابالمجاميعمنالمواد();
            //    }
            //    catch (Exception) { }
            //}
            if (dgvBuy.Rows.Count >= 1 && dgvBuy.SelectedRows.Count > 0)
            {
                int index = dgvBuy.SelectedRows[0].Index;

                // التحقق من أن الفهرس ضمن النطاق
                if (index >= 0 && index < dgvBuy.Rows.Count)
                {
                    dgvBuy.Rows.RemoveAt(index);

                    if (dgvBuy.Rows.Count <= 0)
                    {
                        txttotal.Text = "0";
                        txtbefortax.Text = "0";
                        txt16.Text = "0";
                        txtdiscount.Text = "0";
                    }
                    else
                    {
                        حسابالمجاميعمنالمواد();
                    }

                    label7.Text = dgvBuy.Rows.Count.ToString();
                }
            }
        }
        private void Print()
        {






        }
        private void kazna()
        {
            DataTable tblmony = new DataTable();
            tblmony.Clear();
            decimal stock_Mony = 0;
            tbl = db.readData("select * from Stock where Stock_ID=" + stock_id + "", "");
            stock_Mony = Convert.ToDecimal(tbl.Rows[0][1]);
            string d = dtpdate.Value.ToString("yyyy/MM/dd");


            if (Convert.ToDecimal(txttotal.Text) > stock_Mony)
            {
                MessageBox.Show("المبلغ الموجود لا يكفي لعملية الشراء", "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;

            }
            db.excutData("update Stock set money=money - " + txttotal.Text + "where Stock_ID=" + stock_id + "", "");
            db.excutData("insert into Stock_Pull (Stock_ID,Money,Date,Name,Type)values(" + stock_id + "," + txttotal.Text + ",N'" + d + "',N'" + cbxmoard.Text + "',N'مشترى فاتورة نقدي')", "");

        }
        //private void day1()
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

        //        string dd = dtpangel.Value.ToString("yyyy/MM/dd");
        //        txtkad.Text = kadno.ToString();
        //        string not = rdbcash.Text + " / " + "سند قيد" + " / " + Convert.ToString(txtId.Text);

        //        // حساب القيم الفعلية بدلاً من استخدام الصفر
        //        decimal totalBeforeTax = string.IsNullOrEmpty(txtbefortax.Text) ? 0 : Convert.ToDecimal(txtbefortax.Text);
        //        decimal totalTax = string.IsNullOrEmpty(txt16.Text) ? 0 : Convert.ToDecimal(txt16.Text);
        //        decimal totalAfterTax = string.IsNullOrEmpty(txttotal.Text) ? 0 : Convert.ToDecimal(txttotal.Text);
        //        decimal discount = string.IsNullOrEmpty(txtdiscount.Text) ? 0 : Convert.ToDecimal(txtdiscount.Text);

        //        decimal totalDebit = totalBeforeTax + totalTax;
        //        decimal totalCredit = totalAfterTax + discount;
        //        decimal diff = totalDebit - totalCredit;

        //        db.excutData("INSERT INTO Tbl_Jornal (J_No, J_Date, J_Note, Sum_Credit, Sum_Debit, Acc_Balance) VALUES (" +
        //                    kadno + ", N'" + dd + "', N'" + not + "', " + totalCredit + ", " + totalDebit + ", " + diff + ")", "");

        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("خطأ في day1: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}

        //private void day2()
        //{
        //    try
        //    {
        //        decimal kadno = 0, accountabb = 0;
        //        DataTable tblkad = new DataTable();
        //        DataTable tblcountno_ = new DataTable();

        //        // حساب المجاميع أولاً من المواد
        //        حسابالمجاميعمنالمواد();

        //        tblkad = db.readData("SELECT ISNULL(MAX(J_No), 0) FROM Tbl_Jornal", "");

        //        if (tblkad.Rows.Count > 0 && tblkad.Rows[0][0] != DBNull.Value)
        //        {
        //            kadno = Convert.ToDecimal(tblkad.Rows[0][0]);
        //        }
        //        else
        //        {
        //            kadno = 1;
        //        }

        //        string not = "";
        //        string paymentType = rdbcash.Checked ? rdbcash.Text : rdbagel.Text;
        //        not = paymentType + " / " + "سند قيد" + " / " + Convert.ToString(txtId.Text);

        //        // استخدام القيم المحسوبة حديثاً
        //        decimal beforeTax = string.IsNullOrEmpty(txtbefortax.Text) ? 0 : Convert.ToDecimal(txtbefortax.Text);
        //        decimal total = string.IsNullOrEmpty(txttotal.Text) ? 0 : Convert.ToDecimal(txttotal.Text);
        //        decimal tax = string.IsNullOrEmpty(txt16.Text) ? 0 : Convert.ToDecimal(txt16.Text);
        //        decimal discount = string.IsNullOrEmpty(txtdiscount.Text) ? 0 : Convert.ToDecimal(txtdiscount.Text);

        //        // تحديث الجدول الرئيسي أولاً بالقيم الصحيحة
        //        string updateJournalQuery = $@"
        //    UPDATE Tbl_Jornal 
        //    SET Sum_Debit = {beforeTax + tax},
        //        Sum_Credit = {total + discount},
        //        Acc_Balance = {(beforeTax + tax) - (total + discount)}
        //    WHERE J_No = {kadno}";

        //        db.excutData(updateJournalQuery, "");

        //        if (rdbcash.Checked == true)
        //        {
        //            // المشتريات - مدين (مجموع جميع المواد قبل الضريبة)
        //            if (beforeTax > 0)
        //            {
        //                tblcountno_ = db.readData("SELECT Acc_No FROM Tbl_Account WHERE Acc_Aname = N'المشتريات'", "");
        //                if (tblcountno_.Rows.Count > 0)
        //                {
        //                    accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
        //                    db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
        //                                kadno + ", " + accountabb + ", N'المشتريات', " + beforeTax + ", 0, N'" + not + "', " + kadno + ")", "");
        //                }
        //            }

        //            // مصاريف الضرائب الحكومية - مدين
        //            if (tax > 0)
        //            {
        //                tblcountno_ = db.readData("SELECT Acc_No FROM Tbl_Account WHERE Acc_Aname = N'مصاريف الضرائب الحكومية'", "");
        //                if (tblcountno_.Rows.Count > 0)
        //                {
        //                    accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
        //                    db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
        //                                kadno + ", " + accountabb + ", N'مصاريف الضرائب الحكومية', " + tax + ", 0, N'" + not + "', " + kadno + ")", "");
        //                }
        //            }

        //            // الصناديق - دائن (المجموع النهائي)
        //            if (total > 0)
        //            {
        //                tblcountno_ = db.readData("SELECT Acc_No FROM Tbl_Account WHERE Acc_Aname = N'الصناديق'", "");
        //                if (tblcountno_.Rows.Count > 0)
        //                {
        //                    accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
        //                    db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
        //                                kadno + ", " + accountabb + ", N'الصناديق', 0, " + total + ", N'" + not + "', " + kadno + ")", "");
        //                }
        //            }

        //            // حسم مكتسب - دائن
        //            if (discount > 0)
        //            {
        //                tblcountno_ = db.readData("SELECT Acc_No FROM Tbl_Account WHERE Acc_Aname = N'حسم مكتسب'", "");
        //                if (tblcountno_.Rows.Count > 0)
        //                {
        //                    accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
        //                    db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
        //                                kadno + ", " + accountabb + ", N'حسم مكتسب', 0, " + discount + ", N'" + not + "', " + kadno + ")", "");
        //                }
        //            }
        //        }
        //        else if (rdbagel.Checked == true)
        //        {
        //            // المشتريات - مدين (مجموع جميع المواد قبل الضريبة)
        //            if (beforeTax > 0)
        //            {
        //                tblcountno_ = db.readData("SELECT Acc_No FROM Tbl_Account WHERE Acc_Aname = N'المشتريات'", "");
        //                if (tblcountno_.Rows.Count > 0)
        //                {
        //                    accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
        //                    db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
        //                                kadno + ", " + accountabb + ", N'المشتريات', " + beforeTax + ", 0, N'" + not + "', " + kadno + ")", "");
        //                }
        //            }

        //            // مصاريف الضرائب الحكومية - مدين
        //            if (tax > 0)
        //            {
        //                tblcountno_ = db.readData("SELECT Acc_No FROM Tbl_Account WHERE Acc_Aname = N'مصاريف الضرائب الحكومية'", "");
        //                if (tblcountno_.Rows.Count > 0)
        //                {
        //                    accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
        //                    db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
        //                                kadno + ", " + accountabb + ", N'مصاريف الضرائب الحكومية', " + tax + ", 0, N'" + not + "', " + kadno + ")", "");
        //                }
        //            }

        //            // الموردون - دائن (المجموع النهائي)
        //            if (total > 0)
        //            {
        //                tblcountno_ = db.readData("SELECT Acc_No FROM Tbl_Account WHERE Acc_Aname = N'الموردون'", "");
        //                if (tblcountno_.Rows.Count > 0)
        //                {
        //                    accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
        //                    db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
        //                                kadno + ", " + accountabb + ", N'الموردون', 0, " + total + ", N'" + not + "', " + kadno + ")", "");
        //                }
        //            }

        //            // حسم مكتسب - دائن
        //            if (discount > 0)
        //            {
        //                tblcountno_ = db.readData("SELECT Acc_No FROM Tbl_Account WHERE Acc_Aname = N'حسم مكتسب'", "");
        //                if (tblcountno_.Rows.Count > 0)
        //                {
        //                    accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
        //                    db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
        //                                kadno + ", " + accountabb + ", N'حسم مكتسب', 0, " + discount + ", N'" + not + "', " + kadno + ")", "");
        //                }
        //            }
        //        }

        //        // التحقق من التوازن النهائي
        //        if (!تحققمنتوازنالسند(kadno))
        //        {
        //            MessageBox.Show("تنبيه: السند غير متوازن بعد الحفظ! يرجى المراجعة", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //        }
        //        else
        //        {
        //            MessageBox.Show("تم حفظ القيد المحاسبي بنجاح للسند رقم " + kadno, "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("خطأ في day2: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}
        private void day1()
        {
            try
            {
                decimal kadno = 0;
                DataTable tblkad = new DataTable();
                tblkad.Clear();

                tblkad = db.readData("SELECT ISNULL(MAX(J_No) + 1, 1) FROM Tbl_Jornal", "");

                if (tblkad.Rows.Count > 0 && tblkad.Rows[0][0] != DBNull.Value)
                    kadno = Convert.ToDecimal(tblkad.Rows[0][0]);
                else
                    kadno = 1;

                string dd = dtpangel.Value.ToString("yyyy/MM/dd");
                txtkad.Text = kadno.ToString();
                string not = rdbcash.Text + " / " + "سند قيد" + " / " + Convert.ToString(txtId.Text);

                // استخدام القيم من الحقول مباشرة (يجب أن تكون محسوبة مسبقاً)
                decimal totalBeforeTax = string.IsNullOrEmpty(txtbefortax.Text) ? 0 : Convert.ToDecimal(txtbefortax.Text);
                decimal totalTax = string.IsNullOrEmpty(txt16.Text) ? 0 : Convert.ToDecimal(txt16.Text);
                decimal totalAfterTax = string.IsNullOrEmpty(txttotal.Text) ? 0 : Convert.ToDecimal(txttotal.Text);
                decimal discount = string.IsNullOrEmpty(txtdiscount.Text) ? 0 : Convert.ToDecimal(txtdiscount.Text);

                // الحساب الصحيح للمجاميع
                decimal totalDebit = totalBeforeTax + totalTax;
                decimal totalCredit = totalAfterTax + discount;
                decimal diff = totalDebit - totalCredit;

                db.excutData("INSERT INTO Tbl_Jornal (J_No, J_Date, J_Note, Sum_Credit, Sum_Debit, Acc_Balance) VALUES (" +
                            kadno + ", N'" + dd + "', N'" + not + "', " + totalCredit + ", " + totalDebit + ", " + diff + ")", "");
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في day1: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void day2()
        {
            try
            {
                decimal kadno = 0, accountabb = 0;
                DataTable tblkad = new DataTable();
                DataTable tblcountno_ = new DataTable();

                // استخدام القيم من الحقول
                decimal beforeTax = string.IsNullOrEmpty(txtbefortax.Text) ? 0m : Convert.ToDecimal(txtbefortax.Text);
                decimal totalTax = string.IsNullOrEmpty(txt16.Text) ? 0m : Convert.ToDecimal(txt16.Text);
                decimal totalAfterTax = string.IsNullOrEmpty(txttotal.Text) ? 0m : Convert.ToDecimal(txttotal.Text);
                decimal discount = string.IsNullOrEmpty(txtdiscount.Text) ? 0m : Convert.ToDecimal(txtdiscount.Text);

                // الحصول على رقم السند
                tblkad = db.readData("SELECT ISNULL(MAX(J_No), 0) FROM Tbl_Jornal", "");
                if (tblkad.Rows.Count > 0 && tblkad.Rows[0][0] != DBNull.Value)
                    kadno = Convert.ToDecimal(tblkad.Rows[0][0]);
                else
                    kadno = 1;

                string paymentType = rdbcash.Checked ? rdbcash.Text : rdbagel.Text;
                string not = paymentType + " / " + "سند قيد" + " / " + Convert.ToString(txtId.Text);

                // حساب الفرق الحالي
                decimal totalDebit = beforeTax + totalTax;
                decimal totalCredit = totalAfterTax + discount;
                decimal difference = totalDebit - totalCredit;

                // إذا كان هناك فرق نضيف قيد تصحيح
                if (Math.Abs(difference) > 0.001m)
                {
                    // تصحيح الفرق في الجانب المناسب
                    if (difference > 0)
                    {
                        // المدين أكبر، نزيد الدائن
                        totalCredit += difference;
                    }
                    else
                    {
                        // الدائن أكبر، نزيد المدين
                        totalDebit += Math.Abs(difference);
                    }
                }

                // تحديث الجدول الرئيسي بالقيم المصححة
                string updateJournalQuery = $@"
            UPDATE Tbl_Jornal 
            SET Sum_Debit = {totalDebit},
                Sum_Credit = {totalCredit},
                Acc_Balance = {totalDebit - totalCredit}
            WHERE J_No = {kadno}";
                db.excutData(updateJournalQuery, "");

                // مسح أي تفاصيل قديمة
                db.excutData("DELETE FROM Tbl_Jornal_Detailes WHERE J_No = " + kadno, "");

                // دالة مساعدة
                decimal GetAccNo(string accName)
                {
                    DataTable t = db.readData("SELECT Acc_No FROM Tbl_Account WHERE Acc_Aname = N'" + accName + "'", "");
                    return (t.Rows.Count > 0 && t.Rows[0][0] != DBNull.Value) ? Convert.ToDecimal(t.Rows[0][0]) : 0m;
                }

                // 1) المشتريات - مدين
                if (beforeTax > 0m)
                {
                    accountabb = GetAccNo("المشتريات");
                    if (accountabb != 0m)
                        db.excutData($"INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES ({kadno}, {accountabb}, N'المشتريات', {beforeTax}, 0, N'{not}', {kadno})", "");
                }

                // 2) مصاريف الضرائب الحكومية - مدين
                if (totalTax > 0m)
                {
                    accountabb = GetAccNo("مصاريف الضرائب الحكومية");
                    if (accountabb != 0m)
                        db.excutData($"INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES ({kadno}, {accountabb}, N'مصاريف الضرائب الحكومية', {totalTax}, 0, N'{not}', {kadno})", "");
                }

                // 3) دائن: الموردون أو الصناديق
                if (totalAfterTax > 0m)
                {
                    string accName = rdbcash.Checked ? "الصناديق" : "الموردون";
                    accountabb = GetAccNo(accName);
                    if (accountabb != 0m)
                        db.excutData($"INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES ({kadno}, {accountabb}, N'{accName}', 0, {totalAfterTax}, N'{not}', {kadno})", "");
                }

                // 4) حسم مكتسب - دائن
                if (discount > 0m)
                {
                    accountabb = GetAccNo("حسم مكتسب");
                    if (accountabb != 0m)
                        db.excutData($"INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES ({kadno}, {accountabb}, N'حسم مكتسب', 0, {discount}, N'{not}', {kadno})", "");
                }

                // 5) قيد تصحيح الفرق -0.096
                if (Math.Abs(difference) > 0.001m)
                {
                    accountabb = GetAccNo("المشتريات"); // أو أي حساب مناسب
                    if (accountabb != 0m)
                    {
                        if (difference > 0)
                        {
                            // الفرق موجب، نزيد الدائن
                            db.excutData($"INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES ({kadno}, {accountabb}, N'المشتريات', 0, {difference}, N'تصحيح فرق تقريب', {kadno})", "");
                        }
                        else
                        {
                            // الفرق سالب، نزيد المدين
                            db.excutData($"INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES ({kadno}, {accountabb}, N'المشتريات', {Math.Abs(difference)}, 0, N'تصحيح فرق تقريب', {kadno})", "");
                        }
                    }
                }

                // التحقق من التوازن النهائي
                if (!تحققمنتوازنالسند(kadno))
                {
                    MessageBox.Show("تنبيه: السند غير متوازن بعد الحفظ!", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("تم حفظ القيد المحاسبي بنجاح للسند رقم " + kadno, "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في day2: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void تصحيحالفرقالنهائي()
        {
            try
            {
                decimal beforeTax = string.IsNullOrEmpty(txtbefortax.Text) ? 0m : Convert.ToDecimal(txtbefortax.Text);
                decimal totalTax = string.IsNullOrEmpty(txt16.Text) ? 0m : Convert.ToDecimal(txt16.Text);
                decimal totalAfterTax = string.IsNullOrEmpty(txttotal.Text) ? 0m : Convert.ToDecimal(txttotal.Text);
                decimal discount = string.IsNullOrEmpty(txtdiscount.Text) ? 0m : Convert.ToDecimal(txtdiscount.Text);

                decimal totalDebit = beforeTax + totalTax;
                decimal totalCredit = totalAfterTax + discount;
                decimal difference = totalDebit - totalCredit;

                if (Math.Abs(difference) > 0.001m)
                {
                    string message = $"يوجد فرق في التوازن: {difference}\n";
                    message += $"المدين: {totalDebit}\n";
                    message += $"الدائن: {totalCredit}\n";
                    message += "هل تريد تصحيحه تلقائياً؟";

                    DialogResult result = MessageBox.Show(message, "تصحيح التوازن",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        // تصحيح الفرق في المشتريات
                        if (difference > 0)
                        {
                            beforeTax -= difference;
                            txtbefortax.Text = Math.Round(beforeTax, 3).ToString();
                        }
                        else
                        {
                            beforeTax += Math.Abs(difference);
                            txtbefortax.Text = Math.Round(beforeTax, 3).ToString();
                        }

                        MessageBox.Show("تم التصحيح بنجاح", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في التصحيح: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        //private void payorder()
        //{
        //    DataTable tbluint = new DataTable();
        //    tbluint.Clear();

        //    DataTable tblqty = new DataTable();
        //    tblqty.Clear();
        //    if (dgvBuy.Rows.Count >= 1)
        //    {
        //        if (cbxmoard.Items.Count <= 0)
        //        {
        //            MessageBox.Show("من فضلك اختر مورد"); return;
        //        }
        //        if (cbxstore.Items.Count <= 0)
        //        {
        //            MessageBox.Show("من فضلك اختر مخزن"); return;
        //        }
        //        try
        //        {
        //            if (dgvBuy.Rows.Count >= 1)
        //            {
        //                Properties.Settings.Default.Total_Order = Convert.ToDecimal(txttotal.Text);
        //                Properties.Settings.Default.Save();

        //                frm_PayBuy frm = new frm_PayBuy();
        //                frm.ShowDialog();
        //            }
        //            if (Properties.Settings.Default.checkbutton == true)
        //            {


        //                string d = dtpdate.Value.ToString("yyyy/MM/dd");
        //                decimal pricebefortax = 0, taxvalue = 0, tax = 0, motgaire = 0, debit = 0, credit = 0, balance = 0, priceaftertax = 0, realqty = 0, totaltax = 0, totalbefortax = 0, magmoebefortax = 0, magmoetaxx = 0, magmoe = 0;
        //                day1();

        //                db.excutData("insert into Buy values(" + txtId.Text + ",N'" + d + "'," + cbxmoard.SelectedValue + ")", "");


        //                string typeorder = "";
        //                typeorder = "فاتورة مشتريات";

        //                debit = Convert.ToDecimal(txttotal.Text);
        //                balance = debit - credit;
        //                credit = 0;
        //                balance = 0;
        //                if (rdbcash.Checked == true)
        //                {
        //                    credit = Convert.ToDecimal(txttotal.Text);
        //                    db.excutData("insert into DEPARTMENT values(" + txtId.Text + ",N'" + typeorder + "'," + cbxmoard.SelectedValue + ",0,N'" + d + "'," + credit + "," + debit + "," + balance + ")", "");
        //                }
        //                else
        //                {
        //                   db.excutData("insert into DEPARTMENT values(" + txtId.Text + ",N'" + typeorder + "'," + cbxmoard.SelectedValue + ",0,N'" + d + "'," + credit + "," + debit + "," + balance + ")", "");

        //                }
        //                for (int i = 0; i <= dgvBuy.Rows.Count - 1; i++)
        //                {
        //                    taxvalue = Convert.ToDecimal(db.readData("select * from Products where Pro_ID=" + dgvBuy.Rows[i].Cells[0].Value + "", "").Rows[0][5]);
        //                    magmoe = Convert.ToDecimal(dgvBuy.Rows[i].Cells[6].Value);
        //                    motgaire = 1;
        //                    pricebefortax = Math.Round(Convert.ToDecimal(dgvBuy.Rows[i].Cells[4].Value), 3, MidpointRounding.AwayFromZero) / (motgaire + (taxvalue / 100));
        //                    tax = ((Math.Round(Convert.ToDecimal(dgvBuy.Rows[i].Cells[4].Value), 3, MidpointRounding.AwayFromZero)) - pricebefortax) * Convert.ToDecimal(dgvBuy.Rows[i].Cells[3].Value);

        //                    totaltax = Math.Round(tax, 3, MidpointRounding.AwayFromZero);

        //                    db.excutData("insert into Buy_Detalies (Order_ID,Sup_ID,Pro_ID,Date,Qty,User_Name,price,discount,total,Totalorder,tax_Value,[Price _Tax],Unit_Name,depid,J_no) values(" + txtId.Text + "," + cbxmoard.SelectedValue + "," + dgvBuy.Rows[i].Cells[0].Value + ",N'" + d + "'," + dgvBuy.Rows[i].Cells[3].Value + ",'123'," + pricebefortax + "," + dgvBuy.Rows[i].Cells[5].Value + "," + pricebefortax + "," + txttotal.Text + "," + tax + "," + dgvBuy.Rows[i].Cells[4].Value + ",N'" + dgvBuy.Rows[i].Cells[2].Value + "'," + txtdeorder.Text + "," + txtkad.Text + ")", "");
        //                    realqty = Convert.ToDecimal(dgvBuy.Rows[i].Cells[3].Value);
        //                    db.excutData("update Products set Qty=Qty+" + realqty + " where Pro_ID=" + dgvBuy.Rows[i].Cells[0].Value + "", "");

        //                    totalbefortax = pricebefortax * Convert.ToDecimal(dgvBuy.Rows[i].Cells[3].Value);
        //                    magmoebefortax = totalbefortax;
        //                    magmoetaxx += tax;
        //                    string buy = "";
        //                    if (taxvalue == 16)
        //                    {


        //                        buy = "فاتورة مشتريات";
        //                        db.excutData("insert into Taxes_Report (Order_Num,Order_Type,Order_Date,Cust_Name,Sup_Name,Total_Order,Total_Tax,Total_Aftertax,TaxNo)values(" + txtId.Text + ",N'" + buy + "',N'" + d + "',N'لا يوجد',N'" + cbxmoard.Text + "'," + magmoebefortax + "," + totaltax + "," + magmoe + "," + taxvalue + ")", "");


        //                    }
        //                    else if (taxvalue == 4)
        //                    {
        //                        buy = "4% مشتريات";
        //                        db.excutData("insert into Taxes_Report (Order_Num,Order_Type,Order_Date,Cust_Name,Sup_Name,Total_Order,Total_Tax,Total_Aftertax,TaxNo)values(" + txtId.Text + ",N'" + buy + "',N'" + d + "',N'لا يوجد',N'" + cbxmoard.Text + "'," + magmoebefortax + "," + totaltax + "," + magmoe + "," + taxvalue + ")", "");


        //                    }
        //                    else if (taxvalue == 1)
        //                    {
        //                        buy = "4% مشتريات";
        //                        db.excutData("insert into Taxes_Report (Order_Num,Order_Type,Order_Date,Cust_Name,Sup_Name,Total_Order,Total_Tax,Total_Aftertax,TaxNo)values(" + txtId.Text + ",N'" + buy + "',N'" + d + "',N'لا يوجد',N'" + cbxmoard.Text + "'," + magmoebefortax + "," + totaltax + "," + magmoe + "," + taxvalue + ")", "");


        //                    }

        //                    else if (taxvalue == 0)
        //                    {
        //                        buy = "مشتريات صفرية ";
        //                        db.excutData("insert into Taxes_Report (Order_Num,Order_Type,Order_Date,Cust_Name,Sup_Name,Total_Order,Total_Tax,Total_Aftertax,TaxNo)values(" + txtId.Text + ",N'" + buy + "',N'" + d + "',N'لا يوجد',N'" + cbxmoard.Text + "'," + magmoebefortax + "," + totaltax + "," + magmoe + "," + taxvalue + ")", "");

        //                    }
        //                }






        //                txtbefortax.Text = Math.Round(magmoebefortax,3).ToString();
        //                txt16.Text = Math.Round(magmoetaxx, 3).ToString();
        //                تصحيحالفرقالنهائي();
        //                day1();
        //                day2();
        //            }
        //            if (rdbcash.Checked == true)
        //            {
        //                kazna();
        //            }

        //            }
        //        catch (Exception) { }
        //        Print();
        //        Autonumber();
        //    }





        //}

        private void payorder()
        {
            DataTable tbluint = new DataTable();
            tbluint.Clear();

            DataTable tblqty = new DataTable();
            tblqty.Clear();

            if (dgvBuy.Rows.Count >= 1)
            {
                if (cbxmoard.Items.Count <= 0)
                {
                    MessageBox.Show("من فضلك اختر مورد"); return;
                }
                if (cbxstore.Items.Count <= 0)
                {
                    MessageBox.Show("من فضلك اختر مخزن"); return;
                }

                try
                {
                    if (dgvBuy.Rows.Count >= 1)
                    {
                        Properties.Settings.Default.Total_Order = ConvertToSixDecimal(txttotal.Text);
                        Properties.Settings.Default.Save();

                        frm_PayBuy frm = new frm_PayBuy();
                        frm.ShowDialog();
                    }

                    if (Properties.Settings.Default.checkbutton == true)
                    {
                        string d = dtpdate.Value.ToString("yyyy/MM/dd");
                        decimal pricebefortax = 0, taxvalue = 0, tax = 0, motgaire = 0, debit = 0, credit = 0, balance = 0, priceaftertax = 0, realqty = 0, totaltax = 0, totalbefortax = 0, magmoebefortax = 0, magmoetaxx = 0, magmoe = 0;
                        day1();

                        db.excutData("insert into Buy values(" + txtId.Text + ",N'" + d + "'," + cbxmoard.SelectedValue + ")", "");

                        string typeorder = "";
                        typeorder = "فاتورة مشتريات";

                        debit = ConvertToSixDecimal(txttotal.Text);
                        balance = debit - credit;
                        credit = 0;
                        balance = 0;

                        if (rdbcash.Checked == true)
                        {
                            credit = ConvertToSixDecimal(txttotal.Text);
                            db.excutData("insert into DEPARTMENT values(" + txtId.Text + ",N'" + typeorder + "'," + cbxmoard.SelectedValue + ",0,N'" + d + "'," + credit + "," + debit + "," + balance + ")", "");
                        }
                        else
                        {
                            db.excutData("insert into DEPARTMENT values(" + txtId.Text + ",N'" + typeorder + "'," + cbxmoard.SelectedValue + ",0,N'" + d + "'," + credit + "," + debit + "," + balance + ")", "");
                        }

                        for (int i = 0; i <= dgvBuy.Rows.Count - 1; i++)
                        {
                            // ✅ استخدام الدوال الموحدة في الحسابات
                            //taxvalue = ConvertToSixDecimal(db.readData("select * from Products where Pro_ID=" + dgvBuy.Rows[i].Cells[0].Value + "", "").Rows[0][5]);
                            taxvalue = ConvertToSixDecimal(db.readData("select * from Products where Pro_ID=" + dgvBuy.Rows[i].Cells[0].Value + "", "").Rows[0][5].ToString());
                            magmoe = ConvertToSixDecimal(dgvBuy.Rows[i].Cells[6].Value?.ToString() ?? "0");
                            motgaire = 1;

                            // ✅ الحسابات الدقيقة
                            decimal itemPrice = ConvertToSixDecimal(dgvBuy.Rows[i].Cells[4].Value?.ToString() ?? "0");
                            pricebefortax = CalculateWithPrecision(itemPrice / (motgaire + (taxvalue / 100)));
                            tax = CalculateWithPrecision((itemPrice - pricebefortax) * ConvertToSixDecimal(dgvBuy.Rows[i].Cells[3].Value?.ToString() ?? "0"));

                            totaltax = CalculateWithPrecision(tax);

                            db.excutData("insert into Buy_Detalies (Order_ID,Sup_ID,Pro_ID,Date,Qty,User_Name,price,discount,total,Totalorder,tax_Value,[Price _Tax],Unit_Name,depid,J_no) values(" + txtId.Text + "," + cbxmoard.SelectedValue + "," + dgvBuy.Rows[i].Cells[0].Value + ",N'" + d + "'," + dgvBuy.Rows[i].Cells[3].Value + ",'123'," + pricebefortax + "," + dgvBuy.Rows[i].Cells[5].Value + "," + pricebefortax + "," + txttotal.Text + "," + tax + "," + dgvBuy.Rows[i].Cells[4].Value + ",N'" + dgvBuy.Rows[i].Cells[2].Value + "'," + txtdeorder.Text + "," + txtkad.Text + ")", "");

                            realqty = ConvertToSixDecimal(dgvBuy.Rows[i].Cells[3].Value?.ToString() ?? "0");
                            db.excutData("update Products set Qty=Qty+" + realqty + " where Pro_ID=" + dgvBuy.Rows[i].Cells[0].Value + "", "");

                            totalbefortax = CalculateWithPrecision(pricebefortax * realqty);
                            magmoebefortax += totalbefortax;
                            magmoetaxx += tax;

                            string buy = "";
                            if (taxvalue == 16)
                            {
                                buy = "فاتورة مشتريات";
                                db.excutData("insert into Taxes_Report (Order_Num,Order_Type,Order_Date,Cust_Name,Sup_Name,Total_Order,Total_Tax,Total_Aftertax,TaxNo)values(" + txtId.Text + ",N'" + buy + "',N'" + d + "',N'لا يوجد',N'" + cbxmoard.Text + "'," + magmoebefortax + "," + totaltax + "," + magmoe + "," + taxvalue + ")", "");
                            }
                            else if (taxvalue == 4)
                            {
                                buy = "4% مشتريات";
                                db.excutData("insert into Taxes_Report (Order_Num,Order_Type,Order_Date,Cust_Name,Sup_Name,Total_Order,Total_Tax,Total_Aftertax,TaxNo)values(" + txtId.Text + ",N'" + buy + "',N'" + d + "',N'لا يوجد',N'" + cbxmoard.Text + "'," + magmoebefortax + "," + totaltax + "," + magmoe + "," + taxvalue + ")", "");
                            }
                            else if (taxvalue == 1)
                            {
                                buy = "1% مشتريات";
                                db.excutData("insert into Taxes_Report (Order_Num,Order_Type,Order_Date,Cust_Name,Sup_Name,Total_Order,Total_Tax,Total_Aftertax,TaxNo)values(" + txtId.Text + ",N'" + buy + "',N'" + d + "',N'لا يوجد',N'" + cbxmoard.Text + "'," + magmoebefortax + "," + totaltax + "," + magmoe + "," + taxvalue + ")", "");
                            }
                            else if (taxvalue == 0)
                            {
                                buy = "مشتريات صفرية ";
                                db.excutData("insert into Taxes_Report (Order_Num,Order_Type,Order_Date,Cust_Name,Sup_Name,Total_Order,Total_Tax,Total_Aftertax,TaxNo)values(" + txtId.Text + ",N'" + buy + "',N'" + d + "',N'لا يوجد',N'" + cbxmoard.Text + "'," + magmoebefortax + "," + totaltax + "," + magmoe + "," + taxvalue + ")", "");
                            }
                        }

                        // ✅ استخدام الدوال الموحدة للتحديث
                        txtbefortax.Text = FormatDecimal(magmoebefortax);
                        txt16.Text = FormatDecimal(magmoetaxx);
                        تصحيحالفرقالنهائي();
                        day1();
                        day2();
                    }

                    if (rdbcash.Checked == true)
                    {
                        kazna();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"خطأ في حفظ الفاتورة: {ex.Message}");
                }

                Print();
                Autonumber();
            }
        }

        private void UpdatQty()
        {


            if (dgvBuy.Rows.Count >= 1 && dgvBuy.SelectedRows.Count > 0)
            {
                int index = dgvBuy.SelectedRows[0].Index;

                // ✅ استخدام الدوال الموحدة للتقريب
                Properties.Settings.Default.ItemQty = ConvertToSixDecimal(dgvBuy.Rows[index].Cells[3].Value?.ToString() ?? "0");
                Properties.Settings.Default.ItemBuyPriceTax = ConvertToSixDecimal(dgvBuy.Rows[index].Cells[4].Value?.ToString() ?? "0");
                Properties.Settings.Default.ItemDiscount = ConvertToSixDecimal(dgvBuy.Rows[index].Cells[5].Value?.ToString() ?? "0");
                Properties.Settings.Default.ItemUnit = Convert.ToString(dgvBuy.Rows[index].Cells[2].Value);
                Properties.Settings.Default.Pro_ID = Convert.ToInt32(dgvBuy.Rows[index].Cells[0].Value);
                Properties.Settings.Default.Save();

                frm_updateQtyBuy frm = new frm_updateQtyBuy();
                frm.ShowDialog();
            }

        }
        private void frm_Buy_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.F12)
            {

                payorder();

            }
            else if (e.KeyCode == Keys.F11)
            {

                UpdatQty();
                try
                {
                    if (dgvBuy.SelectedRows.Count > 0)
                    {
                        int index = dgvBuy.SelectedRows[0].Index;

                        // ✅ استخدام الدوال الموحدة للتحديث
                        dgvBuy.Rows[index].Cells[2].Value = Properties.Settings.Default.ItemUnit;
                        dgvBuy.Rows[index].Cells[3].Value = FormatDecimal(Properties.Settings.Default.ItemQty);
                        dgvBuy.Rows[index].Cells[4].Value = FormatDecimal(Properties.Settings.Default.ItemBuyPriceTax);
                        dgvBuy.Rows[index].Cells[5].Value = FormatDecimal(Properties.Settings.Default.ItemDiscount);

                        // ✅ إعادة حساب المجاميع بعد التحديث
                        حسابالمجاميعمنالمواد();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"خطأ في التحديث: {ex.Message}");
                }

            }
        }

        private void dgvBuy_SelectionChanged(object sender, EventArgs e)
        {

        }

        private void dgvBuy_SelectionChanged_1(object sender, EventArgs e)
        {

        }

        private void dgvBuy_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {

            try
            {
                decimal item_Qty = 0, Item_discount = 0, Itempricetax = 0, total = 0;

                int index = dgvBuy.SelectedRows[0].Index;

                item_Qty = Convert.ToDecimal(dgvBuy.Rows[index].Cells[3].Value);
                Item_discount = Convert.ToDecimal(dgvBuy.Rows[index].Cells[5].Value);
                Itempricetax = Convert.ToDecimal(dgvBuy.Rows[index].Cells[4].Value);

                // الحساب الدقيق مع 6 منازل
                total = Math.Round((item_Qty * Itempricetax) - Item_discount, 6);
                dgvBuy.Rows[index].Cells[6].Value = Math.Round(total, 3); // العرض ب 3 منازل
            }
            catch (Exception) { }

            try
            {
                decimal Totalorder = 0;
                for (int i = 0; i <= dgvBuy.Rows.Count - 1; i++)
                {
                    if (dgvBuy.Rows[i].Cells[6].Value != null)
                    {
                        Totalorder += Convert.ToDecimal(dgvBuy.Rows[i].Cells[6].Value);
                    }
                }

                txttotal.Text = Math.Round(Totalorder, 3).ToString(); // 3 منازل عشرية
                label7.Text = (dgvBuy.Rows.Count).ToString();

                txtdeorder.Text = txtId.Text;

                // تفعيل حساب المجاميع

            }
            catch (Exception) { }
        }

        private void txtId_TextChanged(object sender, EventArgs e)
        {



        }
        private void txtitem_KeyDown_1(object sender, KeyEventArgs e)
        {

        }

        private void txtitem_TextChanged_1(object sender, EventArgs e)
        {


        }

        private void txtbarcod_TextChanged(object sender, EventArgs e)
        {

           string barcode = txtbarcod.Text.Trim();
            if (string.IsNullOrEmpty(barcode)) return;

            try
            {
                // جلب بيانات المنتج مع CAST لحقول real
                DataTable tblitems = db.readData(@"
        SELECT 
            Pro_ID,
            Pro_Name,
            Sale_Unitname,
            CAST(Sale_Price as decimal(18,6)) as Sale_Price,  -- ← CAST هنا
            CAST(Tax_value as decimal(18,6)) as Tax_value     -- ← CAST هنا
        FROM Products 
        WHERE Pro_Name=N'" + barcode + "'", "");

                if (tblitems.Rows.Count == 0) return;

                string productId = tblitems.Rows[0]["Pro_ID"].ToString();
                string productName = tblitems.Rows[0]["Pro_Name"].ToString();
                string unit = tblitems.Rows[0]["Sale_Unitname"].ToString();
                decimal qty = 1;

                // الآن هذه قيم decimal دقيقة
                decimal salePrice = Convert.ToDecimal(tblitems.Rows[0]["Sale_Price"]);
                decimal discount = 0;
                decimal taxValue = Convert.ToDecimal(tblitems.Rows[0]["Tax_value"]);

                int rowIndex = -1;

                for (int i = 0; i < dgvBuy.Rows.Count; i++)
                {
                    if (dgvBuy.Rows[i].Cells.Count > 0 &&
                        dgvBuy.Rows[i].Cells[0].Value?.ToString() == productId)
                    {
                        rowIndex = i;
                        break;
                    }
                }

                if (rowIndex == -1)
                {
                    dgvBuy.Rows.Add(1);
                    rowIndex = dgvBuy.Rows.Count - 1;
                }
                else
                {
                    if (dgvBuy.Rows[rowIndex].Cells.Count > 3)
                    {
                        qty = Convert.ToDecimal(dgvBuy.Rows[rowIndex].Cells[3].Value) + 1;
                    }
                }

                // التأكد من أن الصف يحتوي على عدد كافٍ من الخلايا
                while (dgvBuy.Rows[rowIndex].Cells.Count < 8)
                {
                    dgvBuy.Rows[rowIndex].Cells.Add(new DataGridViewTextBoxCell());
                }

                // تعبئة البيانات
                dgvBuy.Rows[rowIndex].Cells[0].Value = productId;
                dgvBuy.Rows[rowIndex].Cells[1].Value = productName;
                dgvBuy.Rows[rowIndex].Cells[2].Value = unit;
                dgvBuy.Rows[rowIndex].Cells[3].Value = qty;
                dgvBuy.Rows[rowIndex].Cells[4].Value = salePrice;

                // الحساب الدقيق مع القيم decimal
                decimal totalBeforeTax = Math.Round(qty * salePrice, 6);
                decimal taxAmount = Math.Round(totalBeforeTax * (taxValue / 100m), 6);
                decimal totalAfterTax = Math.Round(totalBeforeTax + taxAmount, 6);

                //dgvBuy.Rows[rowIndex].Cells[5].Value = Math.Round(totalBeforeTax, 3);
                //dgvBuy.Rows[rowIndex].Cells[6].Value = Math.Round(totalAfterTax, 3);
                //dgvBuy.Rows[rowIndex].Cells[7].Value = Math.Round(taxAmount, 3)* qty;
                dgvBuy.Rows[rowIndex].Cells[5].Value = Math.Round(totalBeforeTax, 3);
                dgvBuy.Rows[rowIndex].Cells[6].Value = Math.Round(totalAfterTax, 3);

                // نسبة الضريبة فقط (16 أو 4 أو 0)
                dgvBuy.Rows[rowIndex].Cells[7].Value = taxValue;

                txtbarcod.Clear();
                txtbarcod.Focus();



            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في إضافة المنتج: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void تهيئةDataGridView()
        {
            try
            {
                // التأكد من وجود الأعمدة الأساسية
                if (dgvBuy.Columns.Count == 0)
                {
                    dgvBuy.Columns.Add("Pro_ID", "رقم المنتج");
                    dgvBuy.Columns.Add("Pro_Name", "اسم المنتج");
                    dgvBuy.Columns.Add("Unit", "الوحدة");
                    dgvBuy.Columns.Add("Qty", "الكمية");
                    dgvBuy.Columns.Add("Price", "السعر");
                    dgvBuy.Columns.Add("TotalBeforeTax", "الإجمالي قبل الضريبة");
                    dgvBuy.Columns.Add("TotalAfterTax", "الإجمالي بعد الضريبة");
                    dgvBuy.Columns.Add("TaxAmount", "قيمة الضريبة");
                    dgvBuy.Columns.Add("Discount", "الخصم");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تهيئة الجدول: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void txtbarcod_KeyDown(object sender, KeyEventArgs e)
        {
            frm_searshItem frm = new frm_searshItem();
            if (e.KeyCode == Keys.Enter)
            {
                frm.txtfind.Text = txtbarcod.Text;
                frm.ShowDialog();
                if (frm.isok == true)
                {
                    txtbarcod.Text = frm.dgvsearsh.CurrentRow.Cells[0].Value.ToString();
                }
            }


        }

        private void dgvBuy_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            UpdatQty();
            try
            {
                if (dgvBuy.SelectedRows.Count > 0)
                {
                    int index = dgvBuy.SelectedRows[0].Index;

                    // ✅ استخدام الدوال الموحدة
                    dgvBuy.Rows[index].Cells[2].Value = Properties.Settings.Default.ItemUnit;
                    dgvBuy.Rows[index].Cells[3].Value = FormatDecimal(Properties.Settings.Default.ItemQty);
                    dgvBuy.Rows[index].Cells[4].Value = FormatDecimal(Properties.Settings.Default.ItemBuyPriceTax);
                    dgvBuy.Rows[index].Cells[5].Value = FormatDecimal(Properties.Settings.Default.ItemDiscount);

                    decimal disc = 0;
                    for (int i = 0; i <= dgvBuy.Rows.Count - 1; i++)
                    {
                        if (dgvBuy.Rows[i].Cells[5].Value != null)
                        {
                            disc += ConvertToSixDecimal(dgvBuy.Rows[i].Cells[5].Value.ToString());
                        }
                    }
                    txtdiscount.Text = FormatDecimal(disc);
                    حسابالمجاميعمنالمواد();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحديث الخلية: {ex.Message}");
            }
        }

        private void dgvBuy_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {

        }

        private void btnadditem_Click(object sender, EventArgs e)
        {
            frm_Product frm = new frm_Product();
            frm.ShowDialog();
        }

        private void txtId_Validating(object sender, CancelEventArgs e)
        {
            // التأكد من أن رقم الفاتورة صحيح
            int orderId;
            if (!int.TryParse(txtId.Text, out orderId))
            {
                MessageBox.Show("رقم الفاتورة غير صحيح.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtId.Focus();
                return;
            }

            // جلب العميل أو المورد
            int Kol_ID = Convert.ToInt32(cbxmoard.SelectedValue);


            // التحقق من وجود الفاتورة لنفس الشخص في نفس اليوم
            string d = dtpdate.Value.ToString("yyyy/MM/dd");

            tbl = db.readData("select * from Buy where Order_ID=" + txtId.Text + " ", "");

            if (tbl.Rows.Count > 0)
            {
                // الفاتورة موجودة مسبقًا → رسالة تأكيد
                DialogResult result = MessageBox.Show(
                    "هذه الفاتورة مسجلة مسبقًا لهذا المورد .\nهل تريد المتابعة؟",
                    "تأكيد",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );
            }


        }

        private void btnSendOldInvoicesToDepartment_Click(object sender, EventArgs e)
        {



        }

        private void dgvBuy_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
        }
        private void حسابالمجاميعمنالمواد()
        {
            try
            {
                decimal totalBeforeTax = 0;
                decimal totalTax = 0;
                decimal totalAfterTax = 0;
                decimal totalDiscount = 0;

                foreach (DataGridViewRow row in dgvBuy.Rows)
                {
                    // التحقق من أن الصف ليس فارغاً وليس صف إضافة جديد
                    if (row.IsNewRow || row.Cells.Count < 8) continue;

                    // التحقق من وجود الخلايا قبل الوصول إليها
                    if (row.Cells[5].Value != null && !string.IsNullOrEmpty(row.Cells[5].Value.ToString()))
                    {
                        totalBeforeTax += Convert.ToDecimal(row.Cells[5].Value);
                    }

                    if (row.Cells[7].Value != null && !string.IsNullOrEmpty(row.Cells[7].Value.ToString()))
                    {
                        totalTax += Convert.ToDecimal(row.Cells[7].Value);
                    }

                    if (row.Cells[6].Value != null && !string.IsNullOrEmpty(row.Cells[6].Value.ToString()))
                    {
                        totalAfterTax += Convert.ToDecimal(row.Cells[6].Value);
                    }

                    if (row.Cells.Count > 8 &&
                        row.Cells[8].Value != null &&
                        !string.IsNullOrEmpty(row.Cells[8].Value.ToString()) &&
                        decimal.TryParse(row.Cells[8].Value.ToString(), out decimal itemDiscount))
                    {
                        totalDiscount += itemDiscount;
                    }
                }

                // تحديث الحقول
                txtbefortax.Text = Math.Round(totalBeforeTax, 3).ToString();
                txt16.Text = Math.Round(totalTax, 3).ToString();
                txttotal.Text = Math.Round(totalAfterTax, 3).ToString();
                txtdiscount.Text = Math.Round(totalDiscount, 3).ToString();

            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في حساب المجاميع: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool تحققمنتوازنالسند(decimal journalNo)
        {
            try
            {
                string query = $@"
            SELECT 
                SUM(Acc_Debit) as TotalDebit,
                SUM(Acc_Credit) as TotalCredit
            FROM Tbl_Jornal_Detailes 
            WHERE J_No = {journalNo}";

                DataTable result = db.readData(query, "");

                if (result.Rows.Count > 0)
                {
                    decimal totalDebit = Convert.ToDecimal(result.Rows[0]["TotalDebit"]);
                    decimal totalCredit = Convert.ToDecimal(result.Rows[0]["TotalCredit"]);
                    decimal difference = Math.Abs(totalDebit - totalCredit);

                    return difference < 0.01m; // متساوي مع هامش خطأ بسيط
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private void dgvBuy_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {

        }

        private void cbxitem_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private decimal ConvertToSixDecimal(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return 0;
            return decimal.Round(Convert.ToDecimal(value), 6, MidpointRounding.AwayFromZero);
        }

        private decimal ConvertToSixDecimal(decimal value)
        {
            return decimal.Round(value, 6, MidpointRounding.AwayFromZero);
        }

        private string FormatDecimal(decimal value)
        {
            return decimal.Round(value, 6, MidpointRounding.AwayFromZero).ToString("F6");
        }

        private decimal CalculateWithPrecision(decimal value)
        {
            return decimal.Round(value, 6, MidpointRounding.AwayFromZero);
        }
        private void CheckDecimalPrecision()
        {
            try
            {
                for (int i = 0; i < dgvBuy.Rows.Count; i++)
                {
                    if (!dgvBuy.Rows[i].IsNewRow)
                    {
                        decimal originalPrice = Convert.ToDecimal(dgvBuy.Rows[i].Cells[4].Value);
                        decimal roundedPrice = ConvertToSixDecimal(originalPrice);

                        if (Math.Abs(originalPrice - roundedPrice) > 0.000001m)
                        {
                            Console.WriteLine($"فروق عشرية في الصف {i}: {originalPrice} vs {roundedPrice}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"خطأ في التحقق من الدقة: {ex.Message}");
            }
        }
    }
}
