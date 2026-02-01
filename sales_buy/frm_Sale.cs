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
using ZXing;
using Newtonsoft.Json;
using System.Text.Json;
using System.IO;
using System.Xml;
using System.Net.Http;
using System.Data.SqlClient;
using System.Diagnostics;
using ZXing.Common;
using System.Runtime.InteropServices;
using Humanizer;
using System.Data.Common;
using QRCoder;
using Zen.Barcode;
using System.Net;


using System.Drawing.Imaging;
using System.Xml.Serialization;
using System.Net.Http.Headers;
using DevExpress.Data.NetCompatibility.Extensions;
using System.Globalization;
using System.Reflection;

namespace sales_buy
{
    public partial class frm_Sale : DevExpress.XtraEditors.XtraForm
    {

        private static frm_Sale frm;
        static void frm_formClosed(object sender, FormClosedEventArgs e)
        {
            frm = null;
        }
        public static frm_Sale GetformSale
        {
            get
            {
                if (frm == null)
                {
                    frm = new frm_Sale();
                    frm.FormClosed += new FormClosedEventHandler(frm_formClosed);
                }
                return frm;
            }
        }

        public object SecureHelper { get; private set; }

        public frm_Sale()
        {
            InitializeComponent();
            if (frm == null)
                frm = this;
            CustomizeDataGridView(dgvSale);
        }
        database db = new database();
        DataTable tbl = new DataTable();
        private void CustomizeDataGridView(DataGridView dgv)
        {
          
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;

            // خطوط الصفوف
            dgv.RowTemplate.Height = 30;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#f0f8ff");
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.Black;
            dgv.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#ADD8E6");
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;

            // محاذاة الصفوف والأعمدة
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            // خيارات إضافية
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.GridColor = ColorTranslator.FromHtml("#e0e0e0");

            // بعد إضافة الأعمدة أو ملء البيانات، طبق الخط
            Font notoFont = new Font("Noto Kufi Arabic", 10.18868f);

            // رؤوس الأعمدة
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Noto Kufi Arabic", 10.18868f, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            // لكل الأعمدة
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.DefaultCellStyle.Font = notoFont;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

    

        private void Autonumber(int? forcedId = null)
        {
            if (forcedId.HasValue)
            {
                txtId.Text = forcedId.Value.ToString();
            }
            else
            {
                tbl.Clear();
                tbl = db.readData("select max(Order_ID) from Sales", "");
                if (tbl.Rows[0][0].ToString() == DBNull.Value.ToString())
                    txtId.Text = "1";
                else
                    txtId.Text = (Convert.ToInt32(tbl.Rows[0][0]) + 1).ToString();
            }

            cbxitem.Text = "اختر الصنف";
            txtdeorder.Text = txtId.Text;
            dgvSale.Rows.Clear();
            cbxstore.SelectedIndex = 0;
            txtdeorder.Text = txtId.Text;

            DataTable tblkad = new DataTable();
            tblkad.Clear();
            tbl = db.readData("select max(J_No) from Tbl_Jornal", "");
            if (tbl.Rows[0][0].ToString() == DBNull.Value.ToString())
                txtkad.Text = "1";
            else
                txtkad.Text = (Convert.ToInt32(tbl.Rows[0][0]) + 1).ToString();
        }
        public void Fawtara(int? forcedInvoiceNumber = null)
        {
            if (forcedInvoiceNumber.HasValue)
            {
                // إعادة استخدام نفس رقم المرجع
                string refCode = $"EIN{forcedInvoiceNumber.Value:D5}";
                txtInvoiceRef.Text = refCode;
                return;
            }

            DataTable tblfawtra = new DataTable();
            tblfawtra.Clear();
            DataTable tbl = db.readData("SELECT InvoiceReference FROM Sales WHERE InvoiceReference IS NOT NULL", "");

            int maxNumber = 83;

            foreach (DataRow row in tbl.Rows)
            {
                string reference = row["InvoiceReference"].ToString(); // مثل EIN00083
                string numberPart = new string(reference.Where(char.IsDigit).ToArray()); // "00083"

                if (int.TryParse(numberPart, out int num))
                {
                    if (num > maxNumber)
                        maxNumber = num;
                }
            }

            int nextNumber = maxNumber + 1;
            string newRef = $"EIN{nextNumber:D5}";

            txtInvoiceRef.Text = newRef;
        }

        public void fillitem()
        {
            cbxitem.DataSource = db.readData("select * from Products", "");
            cbxitem.DisplayMember = "Pro_Name";
            cbxitem.ValueMember = "Pro_ID";

        }
        public void kolhom()
        {
            cbxmoard.DataSource = db.readData("select * from Kolhom", "");
            cbxmoard.DisplayMember = "Kol_Name";
            cbxmoard.ValueMember = "Kol_ID";

        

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
        string StockID = "";
        private void frm_Sale_Load(object sender, EventArgs e)
        {
            // تنسيق الأعمدة الرقمية لعرض 3 خانات عشرية
            for (int i = 3; i <= 8; i++) // الأعمدة من الكمية وحتى قيمة الضريبة
            {
                dgvSale.Columns[i].DefaultCellStyle.Format = "0.000";
            }

            fillsup();
            kolhom();
            fillitem();
            fillstor();
            try
            {

                Autonumber();
                Fawtara();

            }
            catch (Exception) { }
            dtpdate.Text = DateTime.Now.ToLongDateString();
            dtpangel.Text = DateTime.Now.ToLongDateString();
            StockID = "1";
            rdbagel.Checked = true;
            txtbarcod.Focus();

           
        }

        private void cbxmoard_KeyDown(object sender, KeyEventArgs e)
        {
            frm_Namesearsh frm = new frm_Namesearsh();
            if (e.KeyCode == Keys.Enter)
            {
                frm.txt_searsh.Text = cbxmoard.Text;
                frm.ShowDialog();
                if (frm.isok == true)
                {
                    cbxmoard.Text = frm.dgvsearsh.CurrentRow.Cells[0].Value.ToString();
                }
            }
        }

        private void btnaddmoard_Click(object sender, EventArgs e)
        {
            frm_customs frm = new frm_customs();
            frm.ShowDialog();
        }


        //private void btnchoseitem_Click(object sender, EventArgs e)
        //{
       

        //}
        private void btnchoseitem_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable tblitems = db.readData("SELECT * FROM Products WHERE Pro_ID = " + cbxitem.SelectedValue + "", "");
                if (tblitems.Rows.Count == 0) return;

                // البيانات من جدول المنتجات
                string productid = tblitems.Rows[0]["Pro_ID"].ToString();
                string productname = tblitems.Rows[0]["Pro_Name"].ToString();
                string unit = tblitems.Rows[0]["Sale_Unitname"].ToString();
                decimal taxRate = Convert.ToDecimal(tblitems.Rows[0]["Tax_value"]);

                // القيم المدخلة يدويًا
                decimal priceBeforeTax = Properties.Settings.Default.ItemSalePrice;
                decimal discount = Properties.Settings.Default.ItemDiscount;
                decimal qty = Properties.Settings.Default.ItemQty;

                // ✅ تعديل في حالة الفاتورة الصفرية
                if (rbtnzero.Checked)
                {
                    taxRate = 0.000m;
                }

                // ✅ حسابات الضريبة
                decimal taxPerUnit = Math.Round(priceBeforeTax * taxRate / 100, 3);
                decimal taxTotal = Math.Round(taxPerUnit * qty, 3);
                decimal totalBeforeTax = Math.Round((priceBeforeTax - discount) * qty, 3);

                // إضافة الصف إلى الداتا جريد
                dgvSale.Rows.Add();
                int rowindex = dgvSale.Rows.Count - 1;

                dgvSale.Rows[rowindex].Cells[0].Value = productid;
                dgvSale.Rows[rowindex].Cells[1].Value = productname;
                dgvSale.Rows[rowindex].Cells[2].Value = unit;
                dgvSale.Rows[rowindex].Cells[3].Value = qty.ToString("0.000");
                dgvSale.Rows[rowindex].Cells[4].Value = priceBeforeTax.ToString("0.000");
                dgvSale.Rows[rowindex].Cells[5].Value = discount.ToString("0.000");
                dgvSale.Rows[rowindex].Cells[6].Value = totalBeforeTax.ToString("0.000");
                dgvSale.Rows[rowindex].Cells[7].Value = taxRate.ToString("0.000");
                dgvSale.Rows[rowindex].Cells[8].Value = taxTotal.ToString("0.000");

                // تحديث الإجماليات
                decimal totalBeforeSum = 0;
                decimal totalDiscountSum = 0;
                decimal totalWithTaxSum = 0;
                decimal totalTaxSum = 0;

                for (int row = 0; row < dgvSale.Rows.Count; row++)
                {
                    decimal rowQty = Convert.ToDecimal(dgvSale.Rows[row].Cells[3].Value);
                    decimal rowPriceBeforeTax = Convert.ToDecimal(dgvSale.Rows[row].Cells[4].Value);
                    decimal rowDiscount = Convert.ToDecimal(dgvSale.Rows[row].Cells[5].Value);
                    decimal rowTaxRate = Convert.ToDecimal(dgvSale.Rows[row].Cells[7].Value);

                    decimal rowTotalBeforeTax = (rowPriceBeforeTax - rowDiscount) * rowQty;
                    decimal rowTaxTotal = Math.Round(rowPriceBeforeTax * rowTaxRate / 100 * rowQty, 3);
                    decimal rowTotalWithTax = rowTotalBeforeTax + rowTaxTotal;

                    totalBeforeSum += rowTotalBeforeTax;
                    totalDiscountSum += rowDiscount * rowQty;
                    totalTaxSum += rowTaxTotal;
                    totalWithTaxSum += rowTotalWithTax;
                }

                txttotalbefore.Text = totalBeforeSum.ToString("0.000");
                txtsumtax.Text = totalTaxSum.ToString("0.000");
                txttotal.Text = totalWithTaxSum.ToString("0.000");
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء إضافة الصنف: " + ex.Message);
            }
        }


        private void btndelete_Click(object sender, EventArgs e)
        {
            if (dgvSale.Rows.Count >= 1)
            {
                int index = dgvSale.SelectedRows[0].Index;
                dgvSale.Rows.RemoveAt(index);
                if (dgvSale.Rows.Count <= 0)
                {
                    txttotal.Text = "0";
                }

                try
                {
                    decimal mag = 0;
                    for (int i = 0; i <= dgvSale.Rows.Count - 1; i++)
                    {
                        mag += Convert.ToDecimal(dgvSale.Rows[i].Cells[6].Value);
                        dgvSale.ClearSelection();
                        dgvSale.FirstDisplayedScrollingRowIndex = dgvSale.Rows.Count - 1;
                        dgvSale.Rows[dgvSale.Rows.Count - 1].Selected = true;
                    }
                    txttotal.Text = Math.Round(mag, 2).ToString();
                    label7.Text = (dgvSale.Rows.Count).ToString();
                }
                catch (Exception) { }
            }
        }
        private void kazna()
        {
            DataTable tblmony = new DataTable();
            tblmony.Clear();
            decimal stock_Mony = 0;
            tbl = db.readData("select * from Stock where Stock_ID=" + StockID + "", "");
            stock_Mony = Convert.ToDecimal(tbl.Rows[0][1]);
            string d = dtpdate.Value.ToString("yyyy/MM/dd");


            db.excutData("update Stock set money=money + " + txttotal.Text + "where Stock_ID=" + StockID + "", "");
            db.excutData("insert into Stock_Insert (Stock_ID,Money,Date,Name,Type)values(" + StockID + "," + txttotal.Text + ",N'" + d + "',N'" + cbxmoard.Text + "',N'بيع نقدي')", "");
        }
       

        private void day1()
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

                string dd = dtpdate.Value.ToString("yyyy/MM/dd");
                txtkad.Text = kadno.ToString();
                string not = rdbcash.Text + " / " + "سند قيد" + " / " + Convert.ToString(txtId.Text);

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

        private void day2()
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
                    kadno = 1;
                }

                string dd = dtpangel.Value.ToString("yyyy/MM/dd");
                string not = rdbcash.Text + " / " + "سند قيد" + " / " + Convert.ToString(txtId.Text);

                // التحقق من القيم قبل الاستخدام
                if (string.IsNullOrEmpty(txttotal.Text)) txttotal.Text = "0";
                if (string.IsNullOrEmpty(txttotalbefore.Text)) txttotalbefore.Text = "0";
                if (string.IsNullOrEmpty(txttaxx.Text)) txttaxx.Text = "0";
                if (string.IsNullOrEmpty(txtdiscount.Text)) txtdiscount.Text = "0";

                decimal total = Convert.ToDecimal(txttotal.Text);
                decimal totalBefore = Convert.ToDecimal(txttotalbefore.Text);
                decimal tax = Convert.ToDecimal(txttaxx.Text);
                decimal discount = Convert.ToDecimal(txtdiscount.Text);

                if (rdbcash.Checked == true)
                {
                    // الصناديق - مدين
                    tblcountno_ = db.readData("SELECT Acc_No FROM Tbl_Account WHERE Acc_Aname = N'الصناديق'", "");
                    if (tblcountno_.Rows.Count > 0)
                    {
                        accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
                        db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
                                    kadno + ", " + accountabb + ", N'الصناديق', " + total + ", 0, N'" + not + "', " + kadno + ")", "");
                    }

                    // المبيعات - دائن
                    tblcountno_ = db.readData("SELECT Acc_No FROM Tbl_Account WHERE Acc_Aname = N'المبيعات'", "");
                    if (tblcountno_.Rows.Count > 0)
                    {
                        accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
                        db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
                                    kadno + ", " + accountabb + ", N'المبيعات', 0, " + totalBefore + ", N'" + not + "', " + kadno + ")", "");
                    }

                   
                    tblcountno_ = db.readData("SELECT Acc_No FROM Tbl_Account WHERE Acc_Aname = N'ضريبة المبيعات'", "");
                    if (tblcountno_.Rows.Count > 0)
                    {
                        accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
                        db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
                                    kadno + ", " + accountabb + ", N'ضريبة المبيعات', 0, " + tax + ", N'" + not + "', " + kadno + ")", "");
                    }

                    // حسم مسموح به - مدين
                    tblcountno_ = db.readData("SELECT Acc_No FROM Tbl_Account WHERE Acc_Aname = N'حسم مسموح به'", "");
                    if (tblcountno_.Rows.Count > 0)
                    {
                        accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
                        // الحصول على قيمة الخصم من الـ DataGridView إذا كانت متوفرة
                        if (dgvSale.Rows.Count > 0 && dgvSale.Rows[0].Cells[5].Value != null)
                        {
                            discount = Convert.ToDecimal(dgvSale.Rows[0].Cells[5].Value);
                        }
                        db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
                                    kadno + ", " + accountabb + ", N'حسم مسموح به', " + discount + ", 0, N'" + not + "', " + kadno + ")", "");
                    }
                }
                else if (rdbagel.Checked == true)
                {
                    // العملاء - مدين
                    tblcountno_ = db.readData("SELECT Acc_No FROM Tbl_Account WHERE Acc_Aname = N'العملاء'", "");
                    if (tblcountno_.Rows.Count > 0)
                    {
                        accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
                        db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
                                    kadno + ", " + accountabb + ", N'العملاء', " + total + ", 0, N'" + not + "', " + kadno + ")", "");
                    }

                    // المبيعات - دائن
                    tblcountno_ = db.readData("SELECT Acc_No FROM Tbl_Account WHERE Acc_Aname = N'المبيعات'", "");
                    if (tblcountno_.Rows.Count > 0)
                    {
                        accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
                        db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
                                    kadno + ", " + accountabb + ", N'المبيعات', 0, " + totalBefore + ", N'" + not + "', " + kadno + ")", "");
                    }

                    // مصاريف الضرائب الحكومية - دائن
                    tblcountno_ = db.readData("SELECT Acc_No FROM Tbl_Account WHERE Acc_Aname = N'ضريبة المبيعات'", "");
                    if (tblcountno_.Rows.Count > 0)
                    {
                        accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
                        db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
                                    kadno + ", " + accountabb + ", N'ضريبة المبيعات', 0, " + tax + ", N'" + not + "', " + kadno + ")", "");
                    }

                    // حسم مسموح به - مدين
                    tblcountno_ = db.readData("SELECT Acc_No FROM Tbl_Account WHERE Acc_Aname = N'حسم مسموح به'", "");
                    if (tblcountno_.Rows.Count > 0)
                    {
                        accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
                        // الحصول على قيمة الخصم من الـ DataGridView إذا كانت متوفرة
                        if (dgvSale.Rows.Count > 0 && dgvSale.Rows[0].Cells[5].Value != null)
                        {
                            discount = Convert.ToDecimal(dgvSale.Rows[0].Cells[5].Value);
                        }
                        db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
                                    kadno + ", " + accountabb + ", N'حسم مسموح به', " + discount + ", 0, N'" + not + "', " + kadno + ")", "");
                    }

                    MessageBox.Show("تم الحفظ بنجاح", "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // تحديث المجاميع في الجدول الرئيسي
                UpdateJournalTotals(kadno);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في day2: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private bool ValidateDiscounts()
        {
            foreach (DataGridViewRow row in dgvSale.Rows)
            {
                if (row.IsNewRow) continue;

                decimal price = Convert.ToDecimal(row.Cells[4].Value);
                decimal discount = Convert.ToDecimal(row.Cells[5].Value);

                if (discount > price)
                {
                    MessageBox.Show($"⚠️ الخصم في الصنف {row.Cells[1].Value} يتجاوز السعر الأساسي!");
                    return false;
                }
            }
            return true;
        }

        //private void payorder()
        //{
        //    DataTable tbluint = new DataTable();
        //    DataTable tblqty = new DataTable();

        //    tbluint.Clear();
        //    tblqty.Clear();

        //    if (dgvSale.Rows.Count >= 1)
        //    {
        //        if (cbxmoard.Items.Count <= 0)
        //        {
        //            MessageBox.Show("من فضلك اختر عميل"); return;
        //        }
        //        if (cbxstore.Items.Count <= 0)
        //        {
        //            MessageBox.Show("من فضلك اختر مخزن"); return;
        //        }

        //        try
        //        {
        //            if (dgvSale.Rows.Count >= 1)
        //            {
        //                Properties.Settings.Default.Total_Order = Convert.ToDecimal(txttotal.Text);
        //                Properties.Settings.Default.Save();

        //                frm_PayBuy frm = new frm_PayBuy();
        //                frm.ShowDialog();
        //            }

        //            if (Properties.Settings.Default.checkbutton == true)
        //            {
        //                decimal pricebefortax = 0, totaltax = 0, totalbefortax = 0;
        //                decimal magbefor = 0, magtax = 0;
        //                decimal debit = 0, credit = 0, balance = 0;
        //                decimal realqty = 0;
        //                string d = dtpdate.Value.ToString("yyyy/MM/dd");

        //                string typeorder = "";

        //                if (rdbcash.Checked || rdbagel.Checked)
        //                    typeorder = "فاتورة مبيعات";
        //                else if (rbtnzero.Checked)
        //                    typeorder = "فاتورة مبيعات معفاة من الضريبة";

        //                credit = Convert.ToDecimal(txttotal.Text);
        //                debit = rdbcash.Checked ? credit : 0;
        //                balance = debit - credit;

        //                db.excutData("insert into Sales (Order_ID,Date,Cust_ID,InvoiceReference) values(" +
        //                    txtId.Text + ",N'" + d + "'," + cbxmoard.SelectedValue + ",N'" + txtInvoiceRef.Text + "')", "");
        //                int cust_id = 0, sup_id = 0;

        //                int Kol_ID = Convert.ToInt32(cbxmoard.SelectedValue);

        //                // تحديد إذا الشخص عميل أو مورد حسب الرقم
        //                if (Kol_ID < 1000)
        //                {
        //                    cust_id = Kol_ID;   // عميل
        //                                        // المدين والدائن حسب نوع الفاتورة
        //                    if (typeorder.Contains("فاتورة مبيعات"))
        //                    {
        //                        debit = Convert.ToDecimal(txttotal.Text);   // العميل مدين بالمبلغ
        //                        credit = 0;
        //                    }
        //                    else if (typeorder.Contains("فاتورة مشتريات") || typeorder.Contains("فاتورة شراء"))
        //                    {
        //                        debit = 0;
        //                        credit = Convert.ToDecimal(txttotal.Text);  // العميل دائن (نادراً لكن حسب حالتك)
        //                    }
        //                }
        //                else
        //                {
        //                    sup_id = Kol_ID;    // مورد
        //                                        // المدين والدائن حسب نوع الفاتورة
        //                    if (typeorder.Contains("فاتورة مشتريات") || typeorder.Contains("فاتورة شراء"))
        //                    {
        //                        debit = 0;
        //                        credit = Convert.ToDecimal(txttotal.Text);  // المورد دائن بالمبلغ
        //                    }
        //                    else if (typeorder.Contains("فاتورة مبيعات"))
        //                    {
        //                        debit = Convert.ToDecimal(txttotal.Text);  // المورد مدين (إذا بيعت له)
        //                        credit = 0;
        //                    }
        //                }

        //                // الآن الحفظ في DEPARTMENT
        //                db.excutData("INSERT INTO DEPARTMENT (order_id, order_type, sup_id, cust_id, DATE, credit, debit, balance) VALUES (" +
        //                    txtId.Text + ", N'" + typeorder + "', " + sup_id + ", " + cust_id + ", N'" + d + "', " +
        //                    credit.ToString("0.000") + ", " + debit.ToString("0.000") + ", " + balance.ToString("0.000") + ")",
        //                "");

        //                for (int i = 0; i < dgvSale.Rows.Count; i++)
        //                {
        //                    decimal qty = Convert.ToDecimal(dgvSale.Rows[i].Cells[3].Value);
        //                    decimal priceBeforeTax = Convert.ToDecimal(dgvSale.Rows[i].Cells[4].Value);
        //                    decimal discount = Convert.ToDecimal(dgvSale.Rows[i].Cells[5].Value);
        //                    string unit = dgvSale.Rows[i].Cells[2].Value.ToString();
        //                    int proID = Convert.ToInt32(dgvSale.Rows[i].Cells[0].Value);

        //                    decimal taxRate = rbtnzero.Checked ? 0.000m : Convert.ToDecimal(dgvSale.Rows[i].Cells[7].Value);

        //                    decimal priceAfterDiscount = priceBeforeTax - discount;
        //                    decimal taxPerUnit = priceAfterDiscount * taxRate / 100;
        //                    decimal priceAfterTax = priceBeforeTax + taxPerUnit;
        //                    decimal totalBeforeTax = (priceBeforeTax - discount) * qty;
        //                    decimal totalTax = taxPerUnit * qty;
        //                    decimal totalAfterTax = totalBeforeTax + totalTax;
        //                    // ✅ حسابات مصححة مع الخصم


        //                    magbefor += totalBeforeTax;
        //                    magtax += totalTax;

        //                    // Sales_Detalies
        //                    db.excutData($@"
        //                INSERT INTO Sales_Detalies 
        //                (Order_ID, Cust_ID, Pro_ID, Date, Qty, User_Name, price, discount, total, Totalorder, Unit, Tax_Value, Price_Tax, deorder, TaxNo)
        //                VALUES (
        //                    {txtId.Text},
        //                    {cbxmoard.SelectedValue},
        //                    {proID},
        //                    N'{d}',
        //                    {qty.ToString("0.00000")},
        //                    N'123',
        //                    {priceBeforeTax.ToString("0.00000")},
        //                    {discount.ToString("0.00000")},
        //                    {totalBeforeTax.ToString("0.00000")},
        //                    {txttotal.Text},
        //                    N'{unit}',
        //                    {taxPerUnit.ToString("0.00000")},
        //                    {priceAfterTax.ToString("0.00000")},
        //                    {txtdeorder.Text},
        //                    {taxRate.ToString("0.00000")}
        //                )
        //            ", "");

        //                    string buy = (taxRate == 0) ? "مبيعات صفرية" :
        //                                 (taxRate == 4) ? "4% مبيعات" : "فاتورة مبيعات";

        //                    db.excutData($@"
        //                INSERT INTO Taxes_Report 
        //                (Order_Num, Order_Type, Order_Date, Cust_Name, Sup_Name, Total_Order, Total_Tax, Total_Aftertax, TaxNo)
        //                VALUES (
        //                    {txtId.Text},
        //                    N'{buy}',
        //                    N'{d}',
        //                    N'{cbxmoard.Text}',
        //                    N'لا يوجد',
        //                    {totalBeforeTax.ToString("0.00000")},
        //                    {totalTax.ToString("0.00000")},
        //                    {totalAfterTax.ToString("0.00000")},
        //                    {taxRate.ToString("0.00000")}
        //                )
        //            ", "");
        //                }

        //                // ✅ تحديث الإجماليات النهائية
        //                txttaxx.Text = magtax.ToString("0.00000");
        //                txttotalbefore.Text = magbefor.ToString("0.00000");

        //                MessageBox.Show("تمت العملية بنجاح", "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Information);


        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            MessageBox.Show("حدث خطأ أثناء الحفظ: " + ex.Message);
        //        }
        //    }
        //    day1();
        //    day2();
        //}


        private void payorder()
        {
            if (dgvSale.Rows.Count < 1)
                return;

            if (cbxmoard.Items.Count <= 0)
            {
                MessageBox.Show("من فضلك اختر عميل");
                return;
            }

            if (cbxstore.Items.Count <= 0)
            {
                MessageBox.Show("من فضلك اختر مخزن");
                return;
            }

            Properties.Settings.Default.Total_Order = ConvertToSixDecimal(txttotal.Text);
            Properties.Settings.Default.Save();

            frm_PayBuy frm = new frm_PayBuy();
            frm.ShowDialog();

            if (Properties.Settings.Default.checkbutton != true)
                return;

            string d = dtpdate.Value.ToString("yyyy/MM/dd");

            using (SqlConnection con = new SqlConnection(db.ConnectionString))
            {
                con.Open();
                SqlTransaction trans = con.BeginTransaction();

                try
                {
                    // ================== تحديد نوع الفاتورة ==================
                    string typeorder =
                        (rbtnzero.Checked) ? "فاتورة مبيعات معفاة من الضريبة" : "فاتورة مبيعات";

                    // ================== Sales (رأس الفاتورة) ==================
                    db.ExecuteSafe(
                        @"INSERT INTO Sales (Order_ID,Date,Cust_ID,InvoiceReference)
                  VALUES (@OrderID,@Date,@CustID,@InvRef)",
                        new List<SqlParameter>
                        {
                    new SqlParameter("@OrderID", txtId.Text),
                    new SqlParameter("@Date", d),
                    new SqlParameter("@CustID", cbxmoard.SelectedValue),
                    new SqlParameter("@InvRef", txtInvoiceRef.Text)
                        },
                        con, trans
                    );

                    // ================== DEPARTMENT ==================
                    decimal totalOrder = ConvertToSixDecimal(txttotal.Text);
                    decimal debit = (rdbcash.Checked) ? totalOrder : 0m;
                    decimal credit = totalOrder;
                    decimal balance = debit - credit;

                    db.ExecuteSafe(
                        @"INSERT INTO DEPARTMENT
                  (order_id, order_type, sup_id, cust_id, DATE, credit, debit, balance)
                  VALUES
                  (@OrderID,@Type,0,@CustID,@Date,@Credit,@Debit,@Balance)",
                        new List<SqlParameter>
                        {
                    new SqlParameter("@OrderID", txtId.Text),
                    new SqlParameter("@Type", typeorder),
                    new SqlParameter("@CustID", cbxmoard.SelectedValue),
                    new SqlParameter("@Date", d),
                    new SqlParameter("@Credit", credit),
                    new SqlParameter("@Debit", debit),
                    new SqlParameter("@Balance", balance)
                        },
                        con, trans
                    );

                    // ================== تجميع الضرائب حسب النسبة ==================
                    Dictionary<decimal, (decimal beforeTax, decimal tax)> taxSummary
                        = new Dictionary<decimal, (decimal, decimal)>();

                    // ================== Sales_Detalies ==================
                    for (int i = 0; i < dgvSale.Rows.Count; i++)
                    {
                        int proId = Convert.ToInt32(dgvSale.Rows[i].Cells[0].Value);
                        decimal qty = ConvertToSixDecimal(dgvSale.Rows[i].Cells[3].Value.ToString());
                        decimal priceBeforeTax = ConvertToSixDecimal(dgvSale.Rows[i].Cells[4].Value.ToString());
                        decimal discount = ConvertToSixDecimal(dgvSale.Rows[i].Cells[5].Value.ToString());
                        string unit = dgvSale.Rows[i].Cells[2].Value.ToString();

                        decimal taxRate = rbtnzero.Checked
                            ? 0m
                            : ConvertToSixDecimal(dgvSale.Rows[i].Cells[7].Value.ToString());

                        // ===== الحسابات =====
                        decimal priceAfterDiscount = priceBeforeTax - discount;
                        decimal taxPerUnit = Math.Round(priceAfterDiscount * taxRate / 100m, 6, MidpointRounding.AwayFromZero);
                        decimal priceAfterTax = priceAfterDiscount + taxPerUnit;

                        decimal totalBeforeTax = Math.Round(priceAfterDiscount * qty, 6, MidpointRounding.AwayFromZero);
                        decimal totalTax = Math.Round(taxPerUnit * qty, 6, MidpointRounding.AwayFromZero);
                        decimal totalAfterTax = totalBeforeTax + totalTax;

                        // تجميع حسب نسبة الضريبة
                        if (!taxSummary.ContainsKey(taxRate))
                            taxSummary[taxRate] = (0, 0);

                        taxSummary[taxRate] = (
                            taxSummary[taxRate].beforeTax + totalBeforeTax,
                            taxSummary[taxRate].tax + totalTax
                        );

                        // ---------- Sales_Detalies ----------
                        db.ExecuteSafe(
                            @"INSERT INTO Sales_Detalies
                      (Order_ID, Cust_ID, Pro_ID, Date, Qty, User_Name,
                       price, discount, total, Totalorder, Unit,
                       Tax_Value, Price_Tax, deorder, TaxNo)
                      VALUES
                      (@OrderID,@CustID,@ProID,@Date,@Qty,@User,
                       @Price,@Discount,@Total,@TotalOrder,@Unit,
                       @TaxValue,@PriceTax,@DeOrder,@TaxNo)",
                            new List<SqlParameter>
                            {
                        new SqlParameter("@OrderID", txtId.Text),
                        new SqlParameter("@CustID", cbxmoard.SelectedValue),
                        new SqlParameter("@ProID", proId),
                        new SqlParameter("@Date", d),
                        new SqlParameter("@Qty", qty),
                        new SqlParameter("@User", "123"),
                        new SqlParameter("@Price", priceBeforeTax),
                        new SqlParameter("@Discount", discount),
                        new SqlParameter("@Total", totalBeforeTax),
                        new SqlParameter("@TotalOrder", totalOrder),
                        new SqlParameter("@Unit", unit),
                        new SqlParameter("@TaxValue", taxPerUnit),
                        new SqlParameter("@PriceTax", priceAfterTax),
                        new SqlParameter("@DeOrder", txtdeorder.Text),
                        new SqlParameter("@TaxNo", taxRate)
                            },
                            con, trans
                        );
                    }

                    // ================== Taxes_Report (حسب نسبة الضريبة) ==================
                    foreach (var item in taxSummary)
                    {
                        decimal rate = item.Key;
                        decimal beforeTax = item.Value.beforeTax;
                        decimal tax = item.Value.tax;

                        string saleType =
                            rate == 0 ? "مبيعات صفرية" :
                            rate == 4 ? "4% مبيعات" :
                            "فاتورة مبيعات";

                        db.ExecuteSafe(
                            @"INSERT INTO Taxes_Report
                      (Order_Num, Order_Type, Order_Date, Cust_Name, Sup_Name,
                       Total_Order, Total_Tax, Total_Aftertax, TaxNo)
                      VALUES
                      (@OrderID,@Type,@Date,@CustName,N'لا يوجد',
                       @BeforeTax,@Tax,@AfterTax,@TaxNo)",
                            new List<SqlParameter>
                            {
                        new SqlParameter("@OrderID", txtId.Text),
                        new SqlParameter("@Type", saleType),
                        new SqlParameter("@Date", d),
                        new SqlParameter("@CustName", cbxmoard.Text),
                        new SqlParameter("@BeforeTax", beforeTax),
                        new SqlParameter("@Tax", tax),
                        new SqlParameter("@AfterTax", beforeTax + tax),
                        new SqlParameter("@TaxNo", rate)
                            },
                            con, trans
                        );
                    }

                    trans.Commit();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    MessageBox.Show("تم التراجع عن العملية بالكامل\n" + ex.Message);
                    return;
                }
            }

            // ================== UI ==================
            day1();
            day2();
            MessageBox.Show("تمت العملية بنجاح", "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private decimal ConvertToSixDecimal(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return 0;
            return decimal.Round(Convert.ToDecimal(value), 6, MidpointRounding.AwayFromZero);
        }

        private void Print(int orderId, decimal totalOrder)
        {
            // -----------------------------
            // جلب بيانات التقرير
            DataTable tblrpt = db.readData($@"
        SELECT   
            [Order_ID] AS 'رقم الفاتورة',
            Kolhom.Kol_Name AS 'اسم العميل',
            Products.Pro_Name AS 'اسم الصنف',
            [Date] AS 'التاريخ',
            CAST([Sales_Detalies].[Qty] AS decimal(18,3)) AS 'الكمية',
            CAST([price] AS decimal(18,3)) AS 'السعر',
            CAST([discount] AS decimal(18,3)) AS 'الخصم',
            CAST([total] AS decimal(18,3)) AS 'المجموع',
            [Unit] AS 'الوحدة',
            CAST([Sales_Detalies].[Tax_Value] * [Sales_Detalies].[Qty] AS decimal(18,3)) AS 'الضريبة',
            CAST([Price_Tax] AS decimal(18,3)) AS 'السعر بعد الضريبة',
            CAST([TaxNo] AS decimal(18,3)) AS 'نسبة الضريبة'
        FROM Sales_Detalies
        INNER JOIN Products ON Sales_Detalies.Pro_ID = Products.Pro_ID
        INNER JOIN Kolhom ON Kolhom.Kol_ID = Sales_Detalies.Cust_ID
        WHERE Order_ID = {orderId}", "");

            if (tblrpt.Rows.Count == 0)
            {
                MessageBox.Show("لم يتم العثور على بيانات للفاتورة.");
                return;
            }

            // -----------------------------
            // توليد QR Code
            string qrCodeValue = string.Empty;
            DataTable dt_Qr = db.readData($"SELECT QrCode FROM Sales WHERE Order_ID={orderId}", "");
            if (dt_Qr.Rows.Count > 0)
                qrCodeValue = dt_Qr.Rows[0]["QrCode"].ToString();

            bool isPosted = !string.IsNullOrWhiteSpace(qrCodeValue);
            string qrFile = generateQrCode(qrCodeValue, orderId); // استخدم دالة QR الموحدة

            // -----------------------------
            // تحويل المبلغ إلى حروف
            MonyToString mn = new MonyToString();
            string Taf = mn.NumToStr((double)totalOrder) + " لاغير";

            // -----------------------------
            // إعداد التقرير
            frm_printing frm = new frm_printing();
            rptsalesnewprint rpt = new rptsalesnewprint();

            rpt.SetDatabaseLogon("", "", ".\\SQLEXPRESS", "kenzy_system");
            rpt.SetDataSource(tblrpt);
            rpt.SetParameterValue("ID", orderId);
            rpt.SetParameterValue("toto", totalOrder);
            rpt.SetParameterValue("ArabicWords", Taf);
            rpt.SetParameterValue("QRCode", qrFile);
            rpt.SetParameterValue("IsPosted", isPosted);

            // تمرير النص
            string conditions = string.IsNullOrWhiteSpace(rtbConditions.Text)
                ? ""
                : rtbConditions.Text.Trim();

            rpt.SetParameterValue("ConditionsText", conditions);


            string type = rdbcash.Checked ? "Cash" :
                          rdbagel.Checked ? "Credit" : "فاتورة صفرية";
            rpt.SetParameterValue("Type", type);

            frm.crystalReportViewer1.ReportSource = rpt;

            // الطباعة
            System.Drawing.Printing.PrintDocument printDocument = new System.Drawing.Printing.PrintDocument();
            rpt.PrintOptions.PrinterName = printDocument.PrinterSettings.PrinterName;

            frm.ShowDialog();
        }
      
        //الدالة الجديدة
        private string generateQrCode(string qrText, int orderId)
        {
            try
            {
                string appPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "InvoicesImages");
                if (!Directory.Exists(appPath))
                    Directory.CreateDirectory(appPath);

                string qrPath = Path.Combine(appPath, $"QRCode_{orderId}.png");

                QRCodeGenerator qrGenerator = new QRCodeGenerator();
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrText, QRCodeGenerator.ECCLevel.Q);
                QRCode qrCode = new QRCode(qrCodeData);
                Bitmap qrImage = qrCode.GetGraphic(20);

                qrImage.Save(qrPath, System.Drawing.Imaging.ImageFormat.Png);

                if (picQR != null)
                    picQR.Image = qrImage;

                return qrPath;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في توليد QR code: {ex.Message}");
                return string.Empty;
            }
        }
      

        private void txtbarcod_TextChanged(object sender, EventArgs e)
        {

           
            if (string.IsNullOrWhiteSpace(txtbarcod.Text))
                return;

            DataTable tblitems = db.readData("select * from Products where Pro_Name=N'" + txtbarcod.Text + "'", "");

            if (tblitems.Rows.Count < 1)
                return;

            try
            {
                cbxitem.SelectedValue = Convert.ToDecimal(tblitems.Rows[0][0]);
            }
            catch { }

            try
            {
                string productid = tblitems.Rows[0]["Pro_ID"].ToString();
                string productname = tblitems.Rows[0]["Pro_Name"].ToString();
                string unit = tblitems.Rows[0]["Sale_Unitname"].ToString();
                decimal taxRate = Convert.ToDecimal(tblitems.Rows[0]["Tax_value"]);

                decimal priceBeforeTax = Properties.Settings.Default.ItemSalePrice;
                decimal discount = Properties.Settings.Default.ItemDiscount;
                decimal qty = Properties.Settings.Default.ItemQty;

                if (rbtnzero.Checked)
                    taxRate = 0.000m;

                decimal taxPerUnit = Math.Round(priceBeforeTax * taxRate / 100, 3);
                decimal taxTotal = Math.Round(taxPerUnit * qty, 3);
                decimal totalBeforeTax = Math.Round((priceBeforeTax - discount) * qty, 3);

                // تحقق إذا كان الصنف موجود مسبقًا
                bool itemExists = false;
                int existingRowIndex = -1;
                for (int i = 0; i < dgvSale.Rows.Count; i++)
                {
                    if (dgvSale.Rows[i].Cells[0].Value?.ToString() == productid)
                    {
                        itemExists = true;
                        existingRowIndex = i;
                        break;
                    }
                }

                if (itemExists)
                {
                    // تحديث الكمية والمجموع بدلًا من إضافة صف جديد
                    decimal currentQty = Convert.ToDecimal(dgvSale.Rows[existingRowIndex].Cells[3].Value);
                    dgvSale.Rows[existingRowIndex].Cells[3].Value = (currentQty + qty).ToString("0.000");

                    decimal totalBeforeTaxUpdated = Math.Round((priceBeforeTax - discount) * (currentQty + qty), 3);
                    dgvSale.Rows[existingRowIndex].Cells[6].Value = totalBeforeTaxUpdated.ToString("0.000");

                    decimal taxTotalUpdated = Math.Round(priceBeforeTax * taxRate / 100 * (currentQty + qty), 3);
                    dgvSale.Rows[existingRowIndex].Cells[8].Value = taxTotalUpdated.ToString("0.000");
                }
                else
                {
                    DataGridViewStyler.ApplySaleStyle(dgvSale);
                    // إضافة الصف الجديد
                    int rowindex = dgvSale.Rows.Add();
                    dgvSale.Rows[rowindex].Cells[0].Value = productid;
                    dgvSale.Rows[rowindex].Cells[1].Value = productname;
                    dgvSale.Rows[rowindex].Cells[2].Value = unit;
                    dgvSale.Rows[rowindex].Cells[3].Value = qty.ToString("0.000");
                    dgvSale.Rows[rowindex].Cells[4].Value = priceBeforeTax.ToString("0.000");
                    dgvSale.Rows[rowindex].Cells[5].Value = discount.ToString("0.000");
                    dgvSale.Rows[rowindex].Cells[6].Value = totalBeforeTax.ToString("0.000");
                    dgvSale.Rows[rowindex].Cells[7].Value = taxRate.ToString("0.000");
                    dgvSale.Rows[rowindex].Cells[8].Value = taxTotal.ToString("0.000");
                }

                //// تحديث الإجماليات
                //decimal totalBeforeSum = 0;
                //decimal totalDiscountSum = 0;
                //decimal totalWithTaxSum = 0;
                //decimal totalTaxSum = 0;

                //for (int row = 0; row < dgvSale.Rows.Count; row++)
                //{
                //    decimal rowQty = Convert.ToDecimal(dgvSale.Rows[row].Cells[3].Value);
                //    decimal rowPriceBeforeTax = Convert.ToDecimal(dgvSale.Rows[row].Cells[4].Value);
                //    decimal rowDiscount = Convert.ToDecimal(dgvSale.Rows[row].Cells[5].Value);
                //    decimal rowTaxRate = Convert.ToDecimal(dgvSale.Rows[row].Cells[7].Value);

                //    decimal rowTotalBeforeTax = (rowPriceBeforeTax - rowDiscount) * rowQty;
                //    decimal rowTaxTotal = Math.Round(rowPriceBeforeTax * rowTaxRate / 100 * rowQty, 3);
                //    decimal rowTotalWithTax = rowTotalBeforeTax + rowTaxTotal;

                //    totalBeforeSum += rowTotalBeforeTax;
                //    totalDiscountSum += rowDiscount * rowQty;

                //    totalTaxSum += rowTaxTotal;
                //    totalWithTaxSum += rowTotalWithTax;
                //}

                //txttotalbefore.Text = totalBeforeSum.ToString("0.000");
                //txtsumtax.Text = totalTaxSum.ToString("0.000");
                //txttotal.Text = totalWithTaxSum.ToString("0.000");
                // تحديث الإجماليات
                decimal totalBeforeSum = 0m;
                decimal totalDiscountSum = 0m;
                decimal totalWithTaxSum = 0m;
                decimal totalTaxSum = 0m;

                for (int row = 0; row < dgvSale.Rows.Count; row++)
                {
                    decimal rowQty = Convert.ToDecimal(dgvSale.Rows[row].Cells[3].Value);
                    decimal rowPrice = Convert.ToDecimal(dgvSale.Rows[row].Cells[4].Value);
                    decimal rowDiscount = Convert.ToDecimal(dgvSale.Rows[row].Cells[5].Value);
                    decimal rowTaxRate = Convert.ToDecimal(dgvSale.Rows[row].Cells[7].Value);

                    // السعر الصافي بعد الخصم
                    decimal netPrice = rowPrice - rowDiscount;

                    // الإجمالي قبل الضريبة
                    decimal rowTotalBeforeTax = netPrice * rowQty;

                    // الضريبة (تحسب على الصافي)
                    decimal rowTaxTotal = Math.Round(
                        rowTotalBeforeTax * rowTaxRate / 100m,
                        5, MidpointRounding.AwayFromZero
                    );

                    // الإجمالي مع الضريبة
                    decimal rowTotalWithTax = rowTotalBeforeTax + rowTaxTotal;

                    totalBeforeSum += rowTotalBeforeTax;
                    totalDiscountSum += rowDiscount * rowQty;
                    totalTaxSum += rowTaxTotal;
                    totalWithTaxSum += rowTotalWithTax;
                }

                // عرض القيم
                txttotalbefore.Text = totalBeforeSum.ToString("0.00000");
                txtsumtax.Text = totalTaxSum.ToString("0.00000");
                txttotal.Text = totalWithTaxSum.ToString("0.00000");

                BeginInvoke(new Action(() => {
                    txtbarcod.Clear();
                    txtbarcod.Focus();
                }));

            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء إضافة الصنف: " + ex.Message);
            }

            //txtbarcod.Clear();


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

        private void dgvSale_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            UpdatQty();
            try
            {
                int index = dgvSale.SelectedRows[0].Index;

                dgvSale.Rows[index].Cells[2].Value = Properties.Settings.Default.ItemUnit;
                dgvSale.Rows[index].Cells[3].Value = Properties.Settings.Default.ItemQty;
                dgvSale.Rows[index].Cells[4].Value = Properties.Settings.Default.ItemSalePrice;

                //dgvSale.Rows[index].Cells[4].Value = Properties.Settings.Default.ItemSalePriceTax;
                dgvSale.Rows[index].Cells[5].Value = Properties.Settings.Default.ItemDiscount;

                label7.Text = (dgvSale.Rows.Count).ToString();
            }
            catch (Exception) { }
        }

        //private void dgvSale_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        //{
       
        //}
        private void dgvSale_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {


          


            try
            {
                int index = e.RowIndex;
                if (index < 0 || index >= dgvSale.Rows.Count) return;

                int proID = Convert.ToInt32(dgvSale.Rows[index].Cells[0].Value);
                DataTable tblitems = db.readData("SELECT * FROM Products WHERE Pro_ID = " + proID, "");

                if (tblitems.Rows.Count == 0) return;

                decimal qty = Convert.ToDecimal(dgvSale.Rows[index].Cells[3].Value);
                decimal price = Convert.ToDecimal(dgvSale.Rows[index].Cells[4].Value);
                decimal discount = Convert.ToDecimal(dgvSale.Rows[index].Cells[5].Value);
                decimal taxRate = Convert.ToDecimal(tblitems.Rows[0]["Tax_value"]);

                // ✅ إذا كانت الفاتورة صفرية، اجعل الضريبة صفر
                if (rbtnzero.Checked)
                {
                    taxRate = 0.000m;
                }
                //المعلق هو الاصلي
                //decimal totalBeforeTax = (price - discount) * qty;

                //decimal taxValue = Math.Round(price * taxRate / 100 * qty, 3);

                //dgvSale.Rows[index].Cells[6].Value = totalBeforeTax.ToString("0.000");
                //dgvSale.Rows[index].Cells[7].Value = taxRate.ToString("0.000");
                //dgvSale.Rows[index].Cells[8].Value = taxValue.ToString("0.000");
                //هذه جديد اذا لم يزبط يحذف للعودة
                decimal netPrice = Math.Max(0, price - discount);

                decimal taxValue = Math.Round(
                    netPrice * qty * taxRate / 100m,
                    5, MidpointRounding.AwayFromZero
                );
                decimal totalBeforeTax = netPrice * qty;

                dgvSale.Rows[index].Cells[6].Value = totalBeforeTax.ToString("0.00000");
                dgvSale.Rows[index].Cells[7].Value = taxRate.ToString("0.00000");
                dgvSale.Rows[index].Cells[8].Value = taxValue.ToString("0.00000");

            }
            catch (Exception) { }

            try
            {
                decimal sumTotalBefore = 0, sumDiscount = 0, sumTax = 0;

                for (int i = 0; i < dgvSale.Rows.Count; i++)
                {
                    decimal qty = Convert.ToDecimal(dgvSale.Rows[i].Cells[3].Value);
                    decimal price = Convert.ToDecimal(dgvSale.Rows[i].Cells[4].Value);
                    decimal discount = Convert.ToDecimal(dgvSale.Rows[i].Cells[5].Value);
                    decimal taxRate = Convert.ToDecimal(dgvSale.Rows[i].Cells[7].Value);

                    if (rbtnzero.Checked)
                    {
                        taxRate = 0.000m;
                    }

                    decimal totalBefore = (price - discount) * qty;
                    //هاذا قديم يمكن ارجاعه
                    //decimal tax = Math.Round(price * taxRate / 100 * qty, 3);

                    //sumTotalBefore += totalBefore;
                    //sumDiscount += discount * qty;
                    //sumTax += tax;
                    // السعر الصافي بعد الخصم
                    decimal netPrice = price - discount;

                    // الضريبة تحسب على الصافي
                    decimal tax = Math.Round(
                        netPrice * qty * taxRate / 100m,
                        5,
                        MidpointRounding.AwayFromZero
                    );

                    sumTotalBefore += totalBefore;
                    sumDiscount += discount * qty;
                    sumTax += tax;


                }

                decimal totalWithTax = sumTotalBefore + sumTax;

                txttotalbefore.Text = sumTotalBefore.ToString("0.00000");
                txtsumtax.Text = sumTax.ToString("0.00000");
                txttotal.Text = totalWithTax.ToString("0.00000");
                label7.Text = dgvSale.Rows.Count.ToString();
            }
            catch (Exception) { }

        }


        private void UpdatQty()
        {

            if (dgvSale.Rows.Count >= 1)
            {



                int index = dgvSale.SelectedRows[0].Index;
                Properties.Settings.Default.ItemQty = Convert.ToDecimal(dgvSale.Rows[index].Cells[3].Value);
                Properties.Settings.Default.ItemSalePrice = Convert.ToDecimal(dgvSale.Rows[index].Cells[4].Value);
                //Properties.Settings.Default.ItemSalePriceTax = Convert.ToDecimal(dgvSale.Rows[index].Cells[4].Value);
                Properties.Settings.Default.ItemDiscount = Convert.ToDecimal(dgvSale.Rows[index].Cells[5].Value);

                Properties.Settings.Default.ItemUnit = Convert.ToString(dgvSale.Rows[index].Cells[2].Value);
                Properties.Settings.Default.Pro_ID = Convert.ToInt32(dgvSale.Rows[index].Cells[0].Value);


                Properties.Settings.Default.Save();
                frm_updateQtySale frm = new frm_updateQtySale();

                frm.ShowDialog();
            }
        }
        private void frm_Sale_KeyDownAsync(object sender, KeyEventArgs e)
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
                    int index = dgvSale.SelectedRows[0].Index;

                    dgvSale.Rows[index].Cells[2].Value = Properties.Settings.Default.ItemUnit;
                    dgvSale.Rows[index].Cells[3].Value = Properties.Settings.Default.ItemQty;
                    dgvSale.Rows[index].Cells[4].Value = Properties.Settings.Default.ItemSalePrice;
                    //dgvSale.Rows[index].Cells[4].Value = Properties.Settings.Default.ItemSalePriceTax;
                    dgvSale.Rows[index].Cells[5].Value = Properties.Settings.Default.ItemDiscount;



                }
                catch (Exception) { }
            }

        }
        private int GetCurrentOrderId()
        {
            if (txtId.Text != null && int.TryParse(txtId.Text, out int orderId))
                return orderId;

            return 0; // أو رمز خطأ مناسب
        }


        private void button1_Click(object sender, EventArgs e)
        {

        }

        private async Task BtnSave_Click(object sender, EventArgs e)
        {

        }

        private async Task btnSave_ClickAsync(object sender, EventArgs e)
        {



        }

        private void btnSave_Click(object sender, EventArgs e)
        {

        }
        private void DeleteInvoiceFromDatabase(int invoiceId)
        {
            try
            {
                string connectionString = "Data Source=.\\SQLEXPRESS;Initial Catalog=kenzy_system;Integrated Security=True";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // حذف التفاصيل أولاً لتجنب القيود
                    string deleteDetails = "DELETE FROM Sales_Details WHERE Order_ID = @InvoiceId";
                    using (SqlCommand cmd = new SqlCommand(deleteDetails, conn))
                    {
                        cmd.Parameters.AddWithValue("@InvoiceId", invoiceId);
                        cmd.ExecuteNonQuery();
                    }

                    // حذف من جدول الضريبة إن وجد
                    string deleteTaxes = "DELETE FROM Taxes_Report WHERE Order_ID = @InvoiceId";
                    using (SqlCommand cmd = new SqlCommand(deleteTaxes, conn))
                    {
                        cmd.Parameters.AddWithValue("@InvoiceId", invoiceId);
                        cmd.ExecuteNonQuery();
                    }

                    // ثم حذف الفاتورة نفسها
                    string deleteInvoice = "DELETE FROM Sales WHERE Order_ID = @InvoiceId";
                    using (SqlCommand cmd = new SqlCommand(deleteInvoice, conn))
                    {
                        cmd.Parameters.AddWithValue("@InvoiceId", invoiceId);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("🗑️ تم حذف الفاتورة من قاعدة البيانات.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("⚠️ خطأ أثناء حذف الفاتورة:\n" + ex.Message);
            }
        }
        //جديدة يمكن خذفها 
        private decimal GetInvoiceTax(int invoiceId)
        {
            decimal taxAmount = 0;
            database db = new database(); // استخدام الكلاس الموجود في مشروعك

            string query = "SELECT SUM(Tax_Value) FROM Sales_Details WHERE Sale_ID=@id";
            var parameters = new List<SqlParameter>()
    {
        new SqlParameter("@id", invoiceId)
    };

            object result = db.ExecuteScalar(query, parameters); // نفترض أن لديك دالة ExecuteScalar في كلاس database
            if (result != DBNull.Value && result != null)
                taxAmount = Convert.ToDecimal(result);

            return taxAmount;
        }

        private async void btnSendToERT_ClickAsync(object sender, EventArgs e)
        {
            try


            {
                MessageBox.Show("🚩 بداية تنفيذ الإرسال");

                int invoiceId = int.Parse(txtId.Text);

                //تحديد نوع الدفع (نقدي = 10، آجل = 42)
                string paymentMeansCode = rdbcash.Checked ? "10" :
                                           rdbagel.Checked ? "42" :
                                           rbtnzero.Checked ? "20" : "10"; // المعفى يعتبر نقدي


                //string paymentMeansCode = rdbcash.Checked ? "10" :
                //                         rdbagel.Checked ? "42" :
                //                         rbtnzero.Checked ? "10" : "10"; // المعفى يعتبر نقدي

                MessageBox.Show("📌 طريقة الدفع: " + paymentMeansCode);
                //توليد ملف XML بناءً على نوع الدفع
                string xmlPath = UBLXmlGenerator.GenerateUBLXmlFromDatabase(invoiceId, paymentMeansCode);
                //جديدة عند الحذف
                
                decimal totalOrder = decimal.Parse(txttotal.Text);
                Print(invoiceId, totalOrder);

                Autonumber();

                if (!File.Exists(xmlPath))
                {
                    MessageBox.Show("❌ الملف لم يتم إنشاؤه: " + xmlPath);
                    return;
                }

                MessageBox.Show("📄 تم توليد الملف: " + xmlPath);



                string xmlContent = File.ReadAllText(xmlPath);

                if (string.IsNullOrWhiteSpace(xmlContent))
                {
                    MessageBox.Show("⚠️ الملف فارغ!");
                    return;
                }

                MessageBox.Show("📤 جاري الإرسال...");
                //إرسال إلى نظام الفوترة
                var result = await ERTApiClient.SendXmlToERTAsync(xmlContent);

                //النتيجة
                if (result.status == "SUCCESS")
                {
                    MessageBox.Show("✅ تم إرسال الفاتورة بنجاح:\n" +
                                    $"رقم التتبع: {result.uuid}");
                    // 🔥🔥🔥 توليد TLV QR بعد النجاح فقط
                    string qrString = TLVHelper.GenerateTLV(
                        "اسم المحل",
                        "الرقم الضريبي",
                        DateTime.Now,
                        totalOrder,
                        GetInvoiceTax(invoiceId)   // نجلب الضريبة من قاعدة البيانات
                    );

                    // 🔥 توليد الصورة وحفظها في LocalAppData
                    string qrPath = QRHelper.GenerateQR(qrString, invoiceId);

                    // 🔥 تمريرها إلى الطباعة فورًا
                    Print(invoiceId, totalOrder);

                    Autonumber();
                }
                else
                {
                    string errors = string.Join("\n", result.validationMessages.Select(v =>
                        $"{v.field}: {v.message}"));

                    MessageBox.Show("❌ لم يتم قبول الفاتورة:\n" + result.message + "\n" + errors);

                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("❌ خطأ أثناء الإرسال:\n" + ex.Message);
            }

            //اختياري: طباعة / إعادة ترقيم / تهيئة النظام بعد الإرسال
          
            Fawtara();





        }





        private void dgvSale_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnReturnSaleInv_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("! يرجى تحديد فاتورة المبيعات المراد ارجاعها ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }

            DataTable dt_Sales = db.readData("select count(Order_ID) from Sales where Order_ID=" + txtId.Text + " and InvoiceType='Sales'", "");

            if (dt_Sales.Rows.Count == 0)
            {
                MessageBox.Show("! لم يتم العثور على فاتورة المبيعات ..يرجى التأكد من المعلومات المدخلة ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }

            DataTable dt_max = db.readData(@"Select isnull(max(Order_ID),0) + 1  as MaxOrder, 
                                            (SELECT 'EIN' + RIGHT('00000' + CAST(MAX(CAST(SUBSTRING(InvoiceReference, LEN('EIN') + 1, LEN(InvoiceReference)) AS INT)) AS VARCHAR), 5)  ) AS MaxInvoiceReference
                                            from Sales", "");

            string maxOrder = dt_max.Rows[0]["MaxOrder"].ToString();

            string maxReference = dt_max.Rows[0]["MaxInvoiceReference"].ToString();

            db.excutData(@"insert into Sales select " + maxOrder + " ,getdate(),Cust_ID,'" + maxReference + "' ,'Return Sales'," + txtId.Text + " as OrginalOrderID,'' as UUID from Sales where Order_ID =" + txtId.Text, "");

            db.excutData(@"insert into Sales_Detalies select " + maxOrder + " as Order_ID ,Cust_ID ,Pro_ID ,getdate() ,Qty ,User_Name ,Price,discount,total,Totalorder ,Unit,Tax_Value ,Price_Tax,stock_dd,deorder ,TaxNo from Sales_Detalies where Order_ID =" + txtId.Text, "");

            MessageBox.Show("تم انشاء فاتورة مرتجع مبيعات رقم " + maxOrder + " - " + maxReference, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private async void btnPostReturn_Click(object sender, EventArgs e)
        {
         
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void rbtnzero_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rtbConditions_Leave(object sender, EventArgs e)
        {
            bool show = !string.IsNullOrWhiteSpace(rtbConditions.Text);

            rtbConditions.Visible = show;
            lblConditions.Visible = show; // إن وجد
        }
    }
}
  
  
      
   


