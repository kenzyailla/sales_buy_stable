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
    public partial class frm_login : DevExpress.XtraEditors.XtraForm
    {
        public frm_login()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();

        private void frm_login_Load(object sender, EventArgs e)
        {
            txtusername.Clear();
            txtusername.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Close();
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtusername_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                txtpassword.Focus();
            }
        }

        private void txtpassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                btnlogen_Click(null,null);
            }
        }

        private void btnlogen_Click(object sender, EventArgs e)
        {
            tbl.Clear();

            string user = txtusername.Text.Trim();
            string pass = txtpassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("أدخل اسم المستخدم وكلمة المرور", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // إنشاء البيانات الافتراضية فقط إذا لا يوجد أي مستخدمين
            EnsureDefaultDataIfNoUsers();

            // تحديد نوع المستخدم
            string type;
            if (rbtmanger.Checked)
                type = "مدير";
            else if (rbtemp.Checked)
                type = "مستخدم عادي";
            else
            {
                MessageBox.Show("اختر نوع المستخدم (مدير / مستخدم عادي)", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 1️⃣ جلب المستخدم بالاسم + النوع فقط
            string q = @"
SELECT TOP 1 *
FROM Useres
WHERE User_Name = @u
  AND Type = @t;";

            var prms = new List<SqlParameter>
    {
        new SqlParameter("@u", SqlDbType.NVarChar, 250) { Value = user },
        new SqlParameter("@t", SqlDbType.NVarChar, 50)  { Value = type }
    };

            tbl = db.ReadDataSafe(q, prms);

            if (tbl.Rows.Count == 0)
            {
                MessageBox.Show("اسم المستخدم غير موجود", "تأكيد",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2️⃣ التحقق من كلمة المرور
            DataRow row = tbl.Rows[0];
            string dbPassword = row["User_Password"].ToString();
            bool isHashed = Convert.ToBoolean(row["PasswordIsHashed"]);

            bool loginOk = false;

            if (isHashed)
            {
                // مستخدم حديث (Hash)
                loginOk = PasswordHasher.Verify(pass, dbPassword);
            }
            else
            {
                // مستخدم قديم (Plain Text)
                loginOk = (pass == dbPassword);

                // 3️⃣ تحويل تلقائي إلى Hash بعد أول دخول ناجح
                if (loginOk)
                {
                    string newHash = PasswordHasher.Hash(pass);
                    int userId = Convert.ToInt32(row["User_ID"]); // عدّل الاسم إذا مختلف

                    db.ExecuteSafe(
                        "UPDATE Useres SET User_Password=@p, PasswordIsHashed=1 WHERE User_ID=@id",
                        new List<SqlParameter>
                        {
                    new SqlParameter("@p", SqlDbType.NVarChar, 500) { Value = newHash },
                    new SqlParameter("@id", SqlDbType.Int) { Value = userId }
                        }
                    );
                }
            }

            if (!loginOk)
            {
                MessageBox.Show("كلمة المرور غير صحيحة", "تأكيد",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 4️⃣ دخول ناجح
            Properties.Settings.Default.user_name = user;
            Properties.Settings.Default.Stock_Id = Convert.ToInt32(row[4]);
            Properties.Settings.Default.Save();

            this.Hide();
            Form1 frm = new Form1();
            frm.ShowDialog();


        }
        private void EnsureDefaultDataIfNoUsers()
        {
            // هل يوجد أي مستخدمين أصلاً؟
            DataTable chk = db.readData("SELECT TOP 1 1 FROM Useres", "");
            if (chk.Rows.Count > 0) return; // يوجد مستخدمون => لا تنشئ شيئًا

            // Stock
            DataTable tblstock = db.readData("SELECT TOP 1 1 FROM Stock_Data", "");
            if (tblstock.Rows.Count == 0)
                db.excutData("INSERT INTO Stock_Data VALUES(1, N'الخزنة الرئيسية')", "");

            // Default admin 123/123 (تقدر تغيّرها لاحقًا)
            db.excutData("INSERT INTO Useres VALUES(1, N'123', N'123', N'مدير', 1, 0)", "");

            // صلاحيات افتراضية
            db.excutData("INSERT INTO User_Setting VALUES(1,1,1,1,1,1,1,1)", "");
            db.excutData("INSERT INTO User_Customers VALUES(1,1,1)", "");
            db.excutData("INSERT INTO User_Sale VALUES(1,1,1,1,1)", "");
            db.excutData("INSERT INTO User_Buy VALUES(1,1,1,1)", "");
            db.excutData("INSERT INTO User_Deserved VALUES(1,1,1,1,1,1,1,1)", "");
            db.excutData("INSERT INTO User_StockBank VALUES(1,1,1,1,1,1,1,1,1)", "");
            db.excutData("INSERT INTO User_Emp VALUES(1,1,1,1,1,1,1,1)", "");
            db.excutData("INSERT INTO User_Report VALUES(1,1,1,1,1,1,1,1)", "");
            db.excutData("INSERT INTO User_Return VALUES(1,1,1)", "");
        }

    }
}