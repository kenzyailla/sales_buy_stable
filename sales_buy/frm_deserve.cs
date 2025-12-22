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
    public partial class frm_deserve : DevExpress.XtraEditors.XtraForm
    {
        public frm_deserve()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();
        public void kolhom()
        {
            cbxtype.DataSource = db.readData("select * from Deserved_Type", "");
            cbxtype.DisplayMember = "Name";
            cbxtype.ValueMember = "Des_ID";



        }
        private void Autonumber()
        {
            tbl.Clear();
            tbl = db.readData("select max(Des_ID) from Deserved", "");
            if (tbl.Rows[0][0].ToString() == DBNull.Value.ToString())
                txt_ID.Text = "1";
            else
            {
                txt_ID.Text = (Convert.ToInt32(tbl.Rows[0][0]) + 1).ToString();
            }
            btnAdd.Enabled = true;
            btnNew.Enabled = true;

            btnupdate.Enabled = false;
            btndelete.Enabled = false;
            btndeleteall.Enabled = false;
            cbxtype.SelectedIndex=1;
            nudcheck.Value = 0;
            txt_Notes.Clear();


        }
        int row;
        private void show()
        {
            tbl.Clear();
            tbl = db.readData("select * from Deserved", "");
            if (tbl.Rows.Count <= 0)
            {
                MessageBox.Show("هذة الشاشة لا يوجد بها بيانات");
            }
            else
            {
                txt_ID.Text = tbl.Rows[row][0].ToString();
               nudcheck.Value =Convert.ToDecimal( tbl.Rows[row][1]);
                this.Text = tbl.Rows[0][2].ToString();
                DateTime dt = DateTime.ParseExact(this.Text, "yyyy/MM/dd", null);
                dtpdate.Value = dt;
                txt_Notes.Text= tbl.Rows[row][3].ToString();
                cbxtype.SelectedValue= Convert.ToDecimal(tbl.Rows[row][4]);
            }
            btnAdd.Enabled = false;
            btnNew.Enabled = false;

            btnupdate.Enabled = true;
            btndelete.Enabled = true;
            btndeleteall.Enabled = true;
           
        }string StockId = "";
        private void frm_deserve_Load(object sender, EventArgs e)
        {
            kolhom();
            try {
                Autonumber();
               
            } catch (Exception) { }
           StockId = "1";
        }
       
        private void btnlast_Click(object sender, EventArgs e)
        {
            tbl.Clear();
            tbl = db.readData("select count(Des_ID) from Deserved", "");
            row = Convert.ToInt32(tbl.Rows[0][0]) - 1;
            show();

        }
        public void SaveExpenseVoucher()
        {
            try
            {
                // 1. الحصول على رقم السند الجديد مرة واحدة
                DataTable tblkad = db.readData("SELECT ISNULL(MAX(J_No), 0) + 1 FROM Tbl_Jornal", "");
                decimal kadno = Convert.ToDecimal(tblkad.Rows[0][0]);
                txtkad.Text = kadno.ToString();

                string date = dtpdate.Value.ToString("yyyy/MM/dd");
                string note = $"سند قيد / {txt_ID.Text}";
                decimal amount = nudcheck.Value;

                // 2. الحصول على رقم حساب المصروفات
                string expenseName = GetExpenseAccountName(cbxtype.Text);
                DataTable expenseAccount = db.readData("SELECT Acc_No FROM Tbl_Account WHERE Acc_Aname = N'" + expenseName + "'", "");

                if (expenseAccount.Rows.Count == 0)
                {
                    MessageBox.Show("الحساب غير موجود: " + expenseName);
                    return;
                }

                decimal expenseAccNo = Convert.ToDecimal(expenseAccount.Rows[0][0]);

                // 3. الحصول على رقم حساب الصناديق
                DataTable cashAccount = db.readData("SELECT Acc_No FROM Tbl_Account WHERE Acc_Aname = N'الصناديق'", "");

                if (cashAccount.Rows.Count == 0)
                {
                    MessageBox.Show("حساب الصناديق غير موجود");
                    return;
                }

                decimal cashAccNo = Convert.ToDecimal(cashAccount.Rows[0][0]);

                // 4. إدخال السند الرئيسي بقيم صحيحة
                string journalQuery = $@"
            INSERT INTO Tbl_Jornal 
            (J_No, J_Date, J_Note, Sum_Credit, Sum_Debit, Acc_Balance) 
            VALUES ({kadno}, N'{date}', N'{note}', {amount}, {amount}, 0)";

                db.excutData(journalQuery, "");

                // 5. إدخال تفاصيل السند
                // المصروف (مدين)
                string detail1 = $@"
            INSERT INTO Tbl_Jornal_Detailes 
            (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) 
            VALUES ({kadno}, {expenseAccNo}, N'{expenseName}', {amount}, 0, N'{note}', {kadno})";

                // الصناديق (دائن)
                string detail2 = $@"
            INSERT INTO Tbl_Jornal_Detailes 
            (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) 
            VALUES ({kadno}, {cashAccNo}, N'الصناديق', 0, {amount}, N'{note}', {kadno})";

                db.excutData(detail1, "");
                db.excutData(detail2, "");

                MessageBox.Show("تم حفظ السند بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في حفظ السند: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetExpenseAccountName(string expenseType)
        {
            switch (expenseType)
            {
                case "اجار المحل": return "مصاريف الايجارات";
                case "كهرباء المحل": return "مصاريف فواتير كهرباء";
                case "صيانة محل": return "مصاريف الصيانة و الاصلاحات";
                case "نقليات": return "مصاريف النقل و الحمالة";
                case "بنزين مرسيدس": return "مصاريف الوقود و الزيوت";
                case "مصاريف فواتير مياه": return "مصاريف فواتير مياه";
                case "فواتير الهاتف": return "مصاريف فواتير هاتف";
                case "الانترنت": return "مصاريف الانترنت";
                case "قرطاسية واحبار": return "مصاريف القرطاسية و المطبوعات";
                case "مصاريف المعاملات": return "مصاريف المعاملات و التسهيلات";
                case "ضيافة محل": return "مصاريف ضيافة";
                default: return expenseType;
            }
        }
        private void btnlaverse_Click(object sender, EventArgs e)
        {
            if (row == 0)
            {
                tbl.Clear();
                tbl = db.readData("select count(Des_ID) from Deserved", "");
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
            tbl = db.readData("select count(Des_ID) from Deserved", "");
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
        string nam1 = "";
        private void btnAdd_Click(object sender, EventArgs e)
        {
            DataTable tblmony = new DataTable();
            tblmony.Clear();

            decimal StockMony = 0;
            tblmony = db.readData("select * from Stock where Stock_ID="+StockId+"", "");
            StockMony =Convert.ToDecimal( tblmony.Rows[0][1]);
            if (nudcheck.Value >=StockMony)
            {
                MessageBox.Show("هذا المبلغ اكبر من الموجود في الخزنة", "تأكيد"); return;
            }


            if (nudcheck.Value <= 0)
            {
                MessageBox.Show("لا يجوز ان يكون المبلغ اقل من واحد", "تأكيد");return;
            }
            string d = dtpdate.Value.ToString("yyyy/MM/dd");
            db.excutData("update Stock set money=money-"+nudcheck.Value+ "where Stock_ID="+StockId+"","");
            db.excutData("insert into Stock_Pull (Stock_ID,Money,Date,Name,Type)values(" + StockId + "," + nudcheck.Value + ",N'" + d + "',N'123',N'مصروفات')","");

            db.excutData("insert into Deserved values("+txt_ID.Text+","+nudcheck.Value+",N'"+d+"',N'"+txt_Notes.Text+"',"+cbxtype.SelectedValue+")","");
            حفظالشيكاتالمفصلة();
            SaveExpenseVoucher();
            Autonumber();
        }
      
        private void btnNew_Click(object sender, EventArgs e)
        {
            Autonumber();
        }
        private void deserv_()
        {
            //string chose_ = "";
            //chose_ = cbxtype.SelectedValue.ToString();
            //if(chose_== "اجار المحل")
            //{
            //    nam1 = "الايجارات";
            //}else if (chose_== "كهرباء المحل")
            //{
            //    nam1 = "مصاريف فواتير كهرباء";
            //}else if (chose_ == "صيانة محل")
            //{
            //    nam1 = "مصاريف الصيانة و الاصلاحات";
            //}else if (chose_ == "نقليات")
            //{
            //    nam1 = "مصاريف النقل و الحمالة";
            //}




        }
        private void btnupdate_Click(object sender, EventArgs e)
        {
            DataTable tblmony = new DataTable();
            tblmony.Clear();

            decimal StockMony = 0;
            tblmony = db.readData("select * from Stock where Stock_ID=" + StockId + "", "");
            StockMony = Convert.ToDecimal(tblmony.Rows[0][1]);
            if (nudcheck.Value >= StockMony)
            {
                MessageBox.Show("هذا المبلغ اكبر من الموجود في الخزنة", "تأكيد"); return;
            }


            if (nudcheck.Value <= 0)
            {
                MessageBox.Show("لا يجوز ان يكون المبلغ اقل من واحد", "تأكيد"); return;
            }
            string d = dtpdate.Value.ToString("yyyy/MM/dd");
            db.excutData("update Stock set money=money-" + nudcheck.Value + "where Stock_ID=" + StockId + "","");
            db.excutData("insert into Stock_Pull (Stock_ID,Money,Date,Name,Type)values(" + StockId + "," + nudcheck.Value + ",N'" + d + "',N'123',N'مصروفات')","");

            db.excutData("update Deserved set Price=" + nudcheck.Value + ",Date=N'" + d + "',Notes=N'" + txt_Notes.Text + "',Type_ID=" + cbxtype.SelectedValue + "where Des_ID=" + txt_ID.Text + "","");
            Autonumber();

        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل انت متاكد من عملية الحذف", "تاكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                db.excutData("delete from Deserved where Des_ID=" + txt_ID.Text + "","");
                Autonumber();
            }

        }

        private void btndeleteall_Click(object sender, EventArgs e)
        {

        }

        private void txtno_KeyPress(object sender, KeyPressEventArgs e)
        {
            string dd = dtpdate.Value.ToString("yyyy/MM/dd");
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
                dgvstore.Rows[rowindex].Cells[5].Value = 0;
                dgvstore.Rows[rowindex].Cells[6].Value = nudcheck.Value;
                dgvstore.Rows[rowindex].Cells[7].Value = txtkad.Text;

                txtkad.Text = txt_ID.Text;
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
                        int linkId = Convert.ToInt32(txtkad.Text);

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
    }
}