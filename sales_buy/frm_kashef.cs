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
    public partial class frm_kashef : DevExpress.XtraEditors.XtraForm
    {
        public frm_kashef()
        {
            InitializeComponent();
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

            // خطوط الصفوف
            dgv.RowTemplate.Height = 30;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#f0f8ff");
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.Black;
            dgv.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#ADD8E6");
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;

            // محاذاة الصفوف والأعمدة
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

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
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // لكل الأعمدة
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.DefaultCellStyle.Font = notoFont;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }
        public void kolhom()
        {
            cbxmoard.DataSource = db.readData("select * from Kolhom", "");
            cbxmoard.DisplayMember = "Kol_Name";
            cbxmoard.ValueMember = "Kol_ID";
            // Example of data binding



        }
        public void fillsup()
        {
            cbxmoard.DataSource = db.readData("select * from Supplierse", "");
            cbxmoard.DisplayMember = "Sup_Name";
            cbxmoard.ValueMember = "Sup_ID";


        }
        private void frm_kashef_Load(object sender, EventArgs e)
        {
            try
            {
                // تحديد التاريخ الافتراضي
                dtpdate.Text = "2023/01/01";

                // استدعاء دالة الموردين أو الأصناف
                kolhom();

                // قياس وقت جلب البيانات
                var sw = new System.Diagnostics.Stopwatch();
                sw.Start();

               
                sw.Stop();
                MessageBox.Show("وقت جلب البيانات + تعبئة الجدول: " + sw.ElapsedMilliseconds + " ms");
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message);
            }
           
        }
        //private void AddRowToTopOfDataTable()
        //{
          
        //}
        private void AddRowToDataGridViewDirectly()
        {
        }
        private void AddRowToTopOfDataTable()
        {
           
        }

        private void cbxmoard_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // فتح نافذة البحث
                frm_Namesearsh frm = new frm_Namesearsh();
                frm.txt_searsh.Text = cbxmoard.Text;
                frm.ShowDialog();

                if (frm.isok)
                {
                    // نحاول تعيين القيمة من العمود الأول للبحث
                    var val = frm.dgvsearsh.CurrentRow.Cells[0].Value;
                    int idVal;
                    if (val != null && int.TryParse(val.ToString(), out idVal))
                    {
                        try { cbxmoard.SelectedValue = idVal; }
                        catch { cbxmoard.Text = val.ToString(); }
                    }
                    else
                    {
                        cbxmoard.Text = val?.ToString();
                    }
                }

                string date1 = dtpdate.Value.ToString("yyyy/MM/dd");
                string date2 = dtpto.Value.ToString("yyyy/MM/dd");

                // استدعاء اسم الشخص بطريقة آمنة
                string nameEscaped = cbxmoard.Text.Replace("'", "''");

                //استعلام SQL لعرض جميع الحركات لأي شخص(عميل أو مورد)
                string query = $@"
                WITH CTE AS (
                    SELECT 

                        D.order_id,
                        D.order_type AS [نوع السند],
                        K.Kol_Name AS [العميل_أو_المورد],
                        D.[DATE] AS [التاريخ],
                        ISNULL(D.debit, 0) AS [مدين],
                        ISNULL(D.credit, 0) AS [دائن],
                        ROW_NUMBER() OVER (PARTITION BY D.order_id ORDER BY D.[DATE], D.order_id) AS rn
                    FROM dbo.DEPARTMENT D
                    JOIN Kolhom K 
                        ON (D.cust_id = K.Kol_ID OR D.sup_id = K.Kol_ID)
                    WHERE K.Kol_Name = N'{nameEscaped}'
                      AND CONVERT(date, D.[DATE], 111) BETWEEN '{date1}' AND '{date2}'
                      AND D.order_type NOT LIKE N'%شيك صرف%'
                )
                SELECT 
                    order_id,
                    [نوع السند],
                    [العميل_أو_المورد],
                    [التاريخ],
                    مدين,
                    دائن
                FROM CTE
                WHERE rn = 1
                ORDER BY [التاريخ], order_id;
                ";


                //جلب البيانات وعرضها في DataGridView
                tbl = db.readData(query, "");
                dgvBuy.DataSource = tbl;

                //ضبط أعمدة DataGridView
                if (dgvBuy.Columns.Count >= 6)
                {
                    dgvBuy.Columns[0].FillWeight = 80;   // رقم السند
                    dgvBuy.Columns[1].FillWeight = 200;  // نوع السند
                    dgvBuy.Columns[2].FillWeight = 150;  // العميل أو المورد
                    dgvBuy.Columns[3].FillWeight = 100;  // التاريخ
                    dgvBuy.Columns[4].FillWeight = 100;  // مدين
                    dgvBuy.Columns[5].FillWeight = 100;  // دائن
                }

                // محاذاة كل الأعمدة مركزية
                foreach (DataGridViewColumn col in dgvBuy.Columns)
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                // إخفاء عمود العميل/المورد
                if (dgvBuy.Columns.Contains("العميل_أو_المورد"))
                    dgvBuy.Columns["العميل_أو_المورد"].Visible = false;

                // حساب الإجماليات
                decimal debitTotal = 0m, creditTotal = 0m;
                foreach (DataGridViewRow row in dgvBuy.Rows)
                {
                    decimal d = 0m, c = 0m;
                    decimal.TryParse(row.Cells["مدين"].Value?.ToString(), out d);
                    decimal.TryParse(row.Cells["دائن"].Value?.ToString(), out c);
                    debitTotal += d;
                    creditTotal += c;
                }

                txtmadeen.Text = Math.Round(debitTotal, 2).ToString();
                txtdadn.Text = Math.Round(creditTotal, 2).ToString();
                txtraseed.Text = (debitTotal - creditTotal).ToString();
            }


        }

        private void rbtcust_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
           
                try
                {
                int id = Convert.ToInt32(cbxmoard.SelectedValue);
                    // التحقق من البيانات الأساسية
                    if (dgvBuy.Rows.Count == 0)
                    {
                        MessageBox.Show("لا توجد بيانات للطباعة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (cbxmoard.SelectedValue == null)
                    {
                        MessageBox.Show("يرجى اختيار المورد", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // التحقق من صحة الرصيد
                    if (!double.TryParse(txtraseed.Text, out double totalorder) || totalorder < 0)
                    {
                        MessageBox.Show("قيمة الرصيد غير صحيحة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // إعداد التواريخ
                   
                    string date1 = dtpdate.Value.ToString("yyyy/MM/dd");
                    string date2 = dtpto.Value.ToString("yyyy/MM/dd");

                  

                    // الحصول على اسم المورد المختار
                    string selectedSupplierName = cbxmoard.Text;

                // استعلام الرصيد السابق للمورد المختار


                // استعلام الحركات الحالية
                DataTable tblrpt = db.readData("SELECT DEPARTMENT.order_id, DEPARTMENT.order_type,Kolhom.Kol_ID,Kolhom.Kol_Name,DEPARTMENT.DATE, ISNULL(DEPARTMENT.debit, 0) AS debit,ISNULL(DEPARTMENT.credit, 0) AS credit, ISNULL(DEPARTMENT.balance, 0) AS balance FROM dbo.DEPARTMENT JOIN  Kolhom ON (DEPARTMENT.cust_id = Kolhom.Kol_ID OR DEPARTMENT.sup_id = Kolhom.Kol_ID) where Kolhom.Kol_ID="+id+" and CONVERT(DATE, DEPARTMENT.Date, 111) BETWEEN '" + date1 + "' AND '" + date2 + "'", "");
 


                    // التحقق من وجود بيانات
                    if (tblrpt.Rows.Count == 0)
                    {
                        MessageBox.Show("لا توجد حركات في الفترة المحددة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // إعداد التقرير
                    frm_printing frm = new frm_printing();
                    rpt_kashefhesab rpt = new rpt_kashefhesab();

                    // تحويل الرصيد إلى كلمات عربية
                    string ArabicWords = ConvertToArabicWordsFinal(totalorder);

                    // تعيين بيانات التقرير
                    rpt.SetDatabaseLogon("", "", ".\\SQLEXPRESS", "kenzy_system");
                    rpt.SetDataSource(tblrpt);

                // تعيين الباراميترات الأساسية فقط
                rpt.SetParameterValue("ID", id);
                rpt.SetParameterValue("from", date1);
                    rpt.SetParameterValue("to", date2);
                   
                    rpt.SetParameterValue("toto", totalorder);
                    rpt.SetParameterValue("ArabicWords", ArabicWords);

                    // إعداد العرض والطباعة
                    frm.crystalReportViewer1.ReportSource = rpt;
                    frm.crystalReportViewer1.RefreshReport();

                    // إعداد الطابعة
                    System.Drawing.Printing.PrintDocument printDocument = new System.Drawing.Printing.PrintDocument();
                    rpt.PrintOptions.PrinterName = printDocument.PrinterSettings.PrinterName;

                    frm.ShowDialog();

                    MessageBox.Show("تمت الطباعة بنجاح", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"حدث خطأ أثناء الطباعة: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            // دالة تحويل الأرقام إلى كلمات عربية
            private string ConvertToArabicWordsFinal(double number)
            {
                try
                {
                    if (number == 0) return "صفر دينار لاغير";
                    if (number < 0) return "سالب " + ConvertToArabicWordsFinal(Math.Abs(number));

                    string[] units = { "", "واحد", "اثنان", "ثلاثة", "أربعة", "خمسة", "ستة", "سبعة", "ثمانية", "تسعة" };
                    string[] teens = { "عشرة", "أحد عشر", "اثنا عشر", "ثلاثة عشر", "أربعة عشر", "خمسة عشر", "ستة عشر", "سبعة عشر", "ثمانية عشر", "تسعة عشر" };
                    string[] tens = { "", "عشرة", "عشرون", "ثلاثون", "أربعون", "خمسون", "ستون", "سبعون", "ثمانون", "تسعون" };
                    string[] hundreds = { "", "مائة", "مئتان", "ثلاثمائة", "أربعمائة", "خمسمائة", "ستمائة", "سبعمائة", "ثمانمائة", "تسعمائة" };

                    long integerPart = (long)number;
                    string result = "";

                    // الملايين
                    if (integerPart >= 1000000)
                    {
                        long millions = integerPart / 1000000;
                        if (millions == 1)
                            result += "مليون";
                        else if (millions == 2)
                            result += "مليونان";
                        else
                            result += ConvertNumberSection(millions, units, teens, tens, hundreds) + " مليون";

                        integerPart %= 1000000;
                        if (integerPart > 0) result += " و ";
                    }

                    // الآلاف
                    if (integerPart >= 1000)
                    {
                        long thousands = integerPart / 1000;
                        if (thousands == 1)
                            result += "ألف";
                        else if (thousands == 2)
                            result += "ألفان";
                        else
                            result += ConvertNumberSection(thousands, units, teens, tens, hundreds) + " ألف";

                        integerPart %= 1000;
                        if (integerPart > 0) result += " و ";
                    }

                    // الباقي
                    if (integerPart > 0)
                    {
                        result += ConvertNumberSection(integerPart, units, teens, tens, hundreds);
                    }

                    // الفلوس
                    double fractionalPart = number - (long)number;
                    if (fractionalPart > 0)
                    {
                        int fils = (int)Math.Round(fractionalPart * 100);
                        if (fils > 0)
                        {
                            result += " و " + ConvertNumberSection(fils, units, teens, tens, hundreds) + " فلس";
                        }
                    }

                    return result + " دينار لاغير";
                }
                catch
                {
                    return number.ToString("N2") + " دينار لاغير";
                }
            }

            // دالة مساعدة لتحويل الأقسام
            private string ConvertNumberSection(long number, string[] units, string[] teens, string[] tens, string[] hundreds)
            {
                if (number == 0) return "";

                string result = "";

                // المئات
                if (number >= 100)
                {
                    int hundred = (int)(number / 100);
                    result += hundreds[hundred];
                    number %= 100;
                    if (number > 0) result += " و ";
                }

                // العشرات والآحاد
                if (number > 0)
                {
                    if (number < 10)
                    {
                        result += units[number];
                    }
                    else if (number < 20)
                    {
                        result += teens[number - 10];
                    }
                    else
                    {
                        int ten = (int)(number / 10);
                        int unit = (int)(number % 10);

                        if (unit > 0)
                            result += units[unit] + " و " + tens[ten];
                        else
                            result += tens[ten];
                    }
                }

                return result;
            }


  private void cbxmoard_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void cbxmoard_SelectionChangeCommitted(object sender, EventArgs e)
        {
            }

        private void dtpbefore_ValueChanged(object sender, EventArgs e)
        {
            
           
        }

        private void dtpdate_ValueChanged(object sender, EventArgs e)
        {
            //decimal deb = 0, cred = 0;
            //tbl.Clear();
            //string date1;
            //string date2;
            //string date3;
            //date3 = dtpbefore.Value.ToString("yyyy/MM/dd");
            //date1 = dtpdate.Value.ToString("yyyy/MM/dd");
            //date2 = dtpto.Value.ToString("yyyy/MM/dd");
          
            //tbl = db.readData("SELECT DEPARTMENT.order_id as'رقم الفاتورة', DEPARTMENT.order_type as'النوع',DEPARTMENT.DATE as'التاريخ', ISNULL(DEPARTMENT.debit, 0) AS 'مدين',ISNULL(DEPARTMENT.credit, 0) AS 'دائن' FROM dbo.DEPARTMENT JOIN  Kolhom ON (DEPARTMENT.cust_id = Kolhom.Kol_ID OR DEPARTMENT.sup_id = Kolhom.Kol_ID)WHERE Kolhom.Kol_Name= N'" + cbxmoard.Text + "' and convert(date,Date, 111 )between '" + date3 + "' and '" + date1 + "' ", "");
            //dgvBuy.DataSource = tbl;
            //for (int i = 0; i <= dgvBuy.Rows.Count - 1; i++)
            //{
            //    cred += Convert.ToDecimal(dgvBuy.Rows[i].Cells[3].Value);
            //    deb += Convert.ToDecimal(dgvBuy.Rows[i].Cells[4].Value);
            //}

            //label7.Text = (cred - deb).ToString();
        }
    }
}