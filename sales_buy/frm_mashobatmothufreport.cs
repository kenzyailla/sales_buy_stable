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
    public partial class frm_mashobatmothufreport : DevExpress.XtraEditors.XtraForm
    {
        SqlConnection con = new SqlConnection("Data Source=.\\SQLEXPRESS;Initial Catalog=kenzy_system;Integrated Security=True");
        public frm_mashobatmothufreport()
        {
            InitializeComponent();
            CustomizeDataGridView(dgvBuy);
            CustomizeDataGridView(dgvsalaryy);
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
            comboBox1.DataSource = db.readData("select * from Employee", "");
            comboBox1.DisplayMember = "Emp_Name";
            comboBox1.ValueMember = "Emp_ID";



        }
        private void frm_mashobatmothufreport_Load(object sender, EventArgs e)
        {
            dtpangel.Text = DateTime.Now.ToShortTimeString();
            dtpto.Text = DateTime.Now.ToShortTimeString();
            kolhom();
            try
            {
                // أي إعدادات أولية
                comboBox1.SelectedIndex = -1;
                txtbarcod.Text = "0";

                // وضع التركيز على dtpangel بعد تحميل الفورم
                this.BeginInvoke(new Action(() =>
                {
                    dtpangel.Text = "1/01/2025";
                    dtpangel.Focus();
                }));
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تهيئة الفورم:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            LoadEmployees();
            this.ActiveControl = dtpangel; // التركيز عند فتح الفورم
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            
          
        }

        private void comboBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                tbl = db.readData("SELECT * FROM Kolhom WHERE Kol_Name like N'%" + comboBox1.Text + "%'", "");

                if (tbl.Rows.Count == 0)
                {
                    MessageBox.Show("اسم المورد غير صحيح ", "تاكيد");
                    return;
                }
                else
                {


                    // إذا موجود يفتح شاشة البحث
                    frm_Namesearsh frm = new frm_Namesearsh();
                    frm.txt_searsh.Text = comboBox1.Text;

                    frm.ShowDialog();
                    if (frm.isok == true)
                    {
                        comboBox1.Text = frm.dgvsearsh.CurrentRow.Cells[0].Value.ToString();
                    }
                }
            }
         

            
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            decimal totalSum = 0;

            try
            {
                // التحقق من وجود قيمة محددة
                if (comboBox1.SelectedValue == null) return;

                int empID = 0;

                // استخراج القيمة الصحيحة من ComboBox
                if (comboBox1.SelectedValue is DataRowView drv)
                    empID = Convert.ToInt32(drv["Emp_ID"]); // ضع اسم العمود الصحيح لقيمة الموظف
                else
                    empID = Convert.ToInt32(comboBox1.SelectedValue);

                string dateFrom = dtpangel.Value.ToString("yyyy/MM/dd");
                string dateTo = dtpto.Value.ToString("yyyy/MM/dd");

                // تنظيف DataGridView قبل التعبئة
                dgvBuy.DataSource = null;
                dgvBuy.Rows.Clear();
                dgvBuy.Columns.Clear();
                txtbarcod.Text = "0";

                // استعلام لجلب آخر سعر لكل مادة بدون تكرار، والتأكد من توافق مع SQL Server القديم
                string sql = $@"
            SELECT 
                eb.[Date] AS [التاريخ],
                p.Pro_Name AS [اسم المادة],
                eb.Qty AS [الكمية],
                bd.[Price _Tax] AS [سعر الوحدة],
                (eb.Qty * bd.[Price _Tax]) AS [الإجمالي]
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

                DataTable dt = db.readData(sql, "");

                if (dt != null && dt.Rows.Count > 0)
                {
                    dgvBuy.DataSource = dt;

                    // حساب الإجمالي الكلي
                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["الإجمالي"] != DBNull.Value)
                            totalSum += Convert.ToDecimal(row["الإجمالي"]);
                    }

                    txtbarcod.Text = Math.Round(totalSum, 2).ToString();

                    // تنسيق الأعمدة
                    if (dgvBuy.Columns.Count >= 5)
                    {
                        // جعل عمود التاريخ أول شيء
                        dgvBuy.Columns["التاريخ"].DisplayIndex = 0;
                        dgvBuy.Columns["التاريخ"].Width = 80;

                        dgvBuy.Columns["اسم المادة"].Width = 300;
                        dgvBuy.Columns["الكمية"].Width = 80;
                        dgvBuy.Columns["سعر الوحدة"].Width = 100;
                        dgvBuy.Columns["الإجمالي"].Width = 120;

                        // محاذاة الأرقام إلى الوسط
                        dgvBuy.Columns["الكمية"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        dgvBuy.Columns["سعر الوحدة"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        dgvBuy.Columns["الإجمالي"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                }
                else
                {
                    txtbarcod.Text = "0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل مشتريات الموظف:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            dgvsalaryy.DataSource = null;
            dgvsalaryy.Rows.Clear();
            dgvsalaryy.Columns.Clear();
            string date1;
            string date2;
            date1 = dtpangel.Value.ToString("yyyy/MM/dd");
            date2 = dtpto.Value.ToString("yyyy/MM/dd");
            DataTable tbll = new DataTable();
            tbll.Clear();
            tbll = db.readData("SELECT  [Borowto]as'الاسم',[date]as'التاريخ',[price]as'المبلغ'FROM [dbo].[Salary] where Borowto=N'" + comboBox1.Text + "'and  convert(date,Date, 111)between '" + date1 + "' and '" + date2 + "'", "");
            dgvsalaryy.DataSource = tbll;
            decimal moj = 0;
            for (int i = 0; i <= dgvsalaryy.Rows.Count - 1; i++)
            {
                moj += Convert.ToDecimal(dgvsalaryy.Rows[i].Cells[2].Value);

            }
            txtsal.Text = Math.Round(moj, 2).ToString();
            //dgvsalaryy.Columns["notes"].Visible = false;
            //dgvsalaryy.Columns["Borowfrom"].Visible = false;
            //dgvsalaryy.Columns["Order_ID"].Visible = false;
            //dgvsalaryy.Columns["date_Remender"].Visible = false;

            if (dgvsalaryy.Columns.Count >= 3)
            {
                // جعل عمود التاريخ أول شيء
                dgvsalaryy.Columns["التاريخ"].DisplayIndex = 0;
                dgvsalaryy.Columns["التاريخ"].Width = 60;

                dgvsalaryy.Columns["الاسم"].Width = 120;
                dgvsalaryy.Columns["المبلغ"].Width = 60;

                txtkol.Text = (Convert.ToDecimal(txtbarcod.Text) + Convert.ToDecimal(txtsal.Text)).ToString();


            }
        }
        private void LoadEmployees()
        {
            using (SqlDataAdapter da = new SqlDataAdapter("SELECT Emp_ID, Emp_Name FROM Employee", con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                comboBox1.DataSource = dt;
                comboBox1.DisplayMember = "Emp_Name";
                comboBox1.ValueMember = "Emp_ID";
                comboBox1.SelectedIndex = -1;
            }

        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null || comboBox1.SelectedValue is DataRowView)
            {
                MessageBox.Show("يرجى اختيار الموظف أولاً.");
                return;
            }

            int empId = Convert.ToInt32(comboBox1.SelectedValue);
            LoadEmployeeData(empId);
        }

        private void LoadEmployeeData(int empId)
        {
            try
            {
                // ✅ تحميل المشتريات
                string queryPurchases = @"
                    SELECT 
                        eb.[Date] AS [التاريخ],
                        p.Pro_Name AS [البيان],
                        eb.Qty AS [الكمية],
                        bd.[Price _Tax] AS [سعر الوحدة],
                        (eb.Qty * bd.[Price _Tax]) AS [المبلغ],
                        N'مشتريات' AS [النوع]
                    FROM Employy_BrowsItem eb
                    INNER JOIN Products p ON eb.Item_ID = p.Pro_ID
                    OUTER APPLY (
                        SELECT TOP 1 [Price _Tax]
                        FROM Buy_Detalies bd2
                        WHERE bd2.Pro_ID = eb.Item_ID
                        ORDER BY bd2.Order_ID DESC
                    ) AS bd
                    WHERE eb.Emp_ID = @EmpID
                ";

                // ✅ تحميل السلف
                string queryLoans = @"
                    SELECT 
                        LoanDate AS [التاريخ],
                        N'سلفة مالية' AS [البيان],
                        NULL AS [الكمية],
                        NULL AS [سعر الوحدة],
                        LoanAmount AS [المبلغ],
                        N'سلف' AS [النوع]
                    FROM Employee_Loans
                    WHERE Emp_ID = @EmpID
                ";

                using (SqlCommand cmd1 = new SqlCommand(queryPurchases, con))
                using (SqlCommand cmd2 = new SqlCommand(queryLoans, con))
                {
                    cmd1.Parameters.AddWithValue("@EmpID", empId);
                    cmd2.Parameters.AddWithValue("@EmpID", empId);

                    SqlDataAdapter da1 = new SqlDataAdapter(cmd1);
                    SqlDataAdapter da2 = new SqlDataAdapter(cmd2);

                    DataTable dtPurchases = new DataTable();
                    DataTable dtLoans = new DataTable();

                    da1.Fill(dtPurchases);
                    da2.Fill(dtLoans);

                    // ✅ دمج المشتريات والسلف في DataTable واحد
                    DataTable merged = dtPurchases.Clone(); // نفس الأعمدة
                    foreach (DataRow row in dtPurchases.Rows)
                        merged.ImportRow(row);
                    foreach (DataRow row in dtLoans.Rows)
                        merged.ImportRow(row);

                    // ترتيب حسب التاريخ
                    merged.DefaultView.Sort = "[التاريخ] DESC";
                    dgvBuy.DataSource = merged;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل البيانات: " + ex.Message);
            }
        }
    }
}
  
   
