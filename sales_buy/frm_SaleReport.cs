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
using QRCoder;
using System.Data.SqlClient;
using System.Reflection;
using System.Drawing.Imaging;

namespace sales_buy
{
    public partial class frm_SaleReport : DevExpress.XtraEditors.XtraForm
    {
        public frm_SaleReport()
        {
            InitializeComponent();
            CustomizeDataGridView(dgv16);
            CustomizeDataGridView(dgv4);
            CustomizeDataGridView(dgv1);
            CustomizeDataGridView(dgv0);
            FormatTotalTextBoxes();


            dgv1.DoubleClick += (s, e) => ExpandGrid(dgv1);
            dgv16.DoubleClick += (s, e) => ExpandGrid(dgv16);
            dgv0.DoubleClick += (s, e) => ExpandGrid(dgv0);
            dgv4.DoubleClick += (s, e) => ExpandGrid(dgv4);

         

        }
        database db = new database();
        DataTable tbl = new DataTable();
        void FormatTotalTextBoxes()
        {
          
            TextBox[] boxes = { txtdgAll, txtdgtAll, txtdgafterAll,
                        txtdg16, txtdgt16, txtdgafter16,
                        txtdg4, txtdgt4, txtdgafter4,
                        txtdg1, txtdgt1, txtdgafter1,
                        txtdg0, txtdgt0, txtdgafter0 };

            Color[] bgColors = { Color.LightGreen, Color.LightYellow, Color.LightBlue };
            Color[] fgColors = { Color.DarkGreen, Color.DarkGoldenrod, Color.DarkBlue };

            for (int i = 0; i < boxes.Length; i++)
            {
                boxes[i].Font = new Font("Noto Kufi Arabic", 12, FontStyle.Bold);
                boxes[i].BackColor = bgColors[i % bgColors.Length];
                boxes[i].ForeColor = fgColors[i % fgColors.Length];
                boxes[i].TextAlign = HorizontalAlignment.Right;
                boxes[i].ReadOnly = true;
                boxes[i].BorderStyle = BorderStyle.FixedSingle;
            }

        }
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

        public void fillitem()
        {
            cbxsup.DataSource = db.readData("select * from Products", "");
            cbxsup.DisplayMember = "Pro_Name";
            cbxsup.ValueMember = "Pro_ID";

        }
        public void kolhom()
        {
            cbxsup.DataSource = db.readData("select * from Kolhom", "");
            cbxsup.DisplayMember = "Kol_Name";
            cbxsup.ValueMember = "Kol_ID";

        }
        public void fillCust()
        {
            cbxsup.DataSource = db.readData("select * from Customers", "");
            cbxsup.DisplayMember = "Cust_Name";
            cbxsup.ValueMember = "Cust_ID";


        }
        private void frm_SaleReport_Load(object sender, EventArgs e)
        {
          
            try
            {
                // تحديد التاريخ الافتراضي
                dtpangel.Text = "2023-01-01";

                // استعلام البيانات (مثلاً سنة 2023)
                string query = @"
        SELECT 
            SD.[Order_ID] as 'رقم الفاتورة',
            K.Kol_Name as 'اسم العميل',
            P.Pro_Name as 'الصنف',
            SD.[Date] as 'التاريخ',
            SD.[Qty] as 'الكمية',
            SD.[Unit] as 'الوحدة',
            SD.[price] as 'السعر',
            SD.[Tax_Value] as 'الضريبة',
            SD.[Price_Tax] as 'السعر بعد الضريبة',
            SD.[total] as 'المجموع',
            SD.[Totalorder] as 'الاجمالي',
            SD.[discount] as 'الخصم',
            SD.[User_Name] as 'اسم المستخدم'
        FROM [dbo].[Sales_Detalies] SD
        INNER JOIN Kolhom K ON SD.Cust_ID = K.Kol_ID
        INNER JOIN Products P ON SD.Pro_ID = P.Pro_ID
        WHERE [Date] >= '2023-01-01' AND [Date] <= '2023-12-31'";

                // قياس وقت الجلب
                var sw = new System.Diagnostics.Stopwatch();
                sw.Start();

                tbl = db.readData(query, "");
                dgv16.DataSource = tbl;
                dgv16.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // ضبط FillWeight للأعمدة حسب ترتيبها في الاستعلام
                dgv16.Columns["رقم الفاتورة"].FillWeight = 80;      // رقم الفاتورة
                dgv16.Columns["اسم العميل"].FillWeight = 300;       // اسم العميل مضاعف
                dgv16.Columns["الصنف"].FillWeight = 250;           // الصنف
                dgv16.Columns["التاريخ"].FillWeight = 100;         // التاريخ
                dgv16.Columns["الكمية"].FillWeight = 80;          // الكمية مضاعف
                dgv16.Columns["الوحدة"].FillWeight = 80;           // الوحدة
                dgv16.Columns["السعر"].FillWeight = 90;           // السعر
                dgv16.Columns["الضريبة"].FillWeight = 80;          // الضريبة
                dgv16.Columns["السعر بعد الضريبة"].FillWeight = 100; // السعر بعد الضريبة
                dgv16.Columns["المجموع"].FillWeight = 90;        // المجموع
                dgv16.Columns["الاجمالي"].FillWeight = 90;       // الاجمالي
                dgv16.Columns["الخصم"].FillWeight = 80;           // الخصم
                

                // تحسين مظهر DataGridView
                dgv16.EnableHeadersVisualStyles = false;
                dgv16.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#0078D7");
                dgv16.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgv16.ColumnHeadersDefaultCellStyle.Font = new Font("Noto Kufi Arabic", 10, FontStyle.Bold);
                dgv16.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgv16.RowTemplate.Height = 30;
                dgv16.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#f0f8ff");
                dgv16.DefaultCellStyle.BackColor = Color.White;
                dgv16.DefaultCellStyle.ForeColor = Color.Black;
                dgv16.DefaultCellStyle.Font = new Font("Noto Kufi Arabic", 10);
                dgv16.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#ADD8E6");
                dgv16.DefaultCellStyle.SelectionForeColor = Color.Black;
                dgv16.RowHeadersVisible = false;
                dgv16.MultiSelect = false;
                dgv16.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgv16.GridColor = ColorTranslator.FromHtml("#e0e0e0");

                // محاذاة كل الأعمدة مركزية
                foreach (DataGridViewColumn col in dgv16.Columns)
                {
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                sw.Stop();
                MessageBox.Show("وقت جلب البيانات + تعبئة الجدول: " + sw.ElapsedMilliseconds + " ms");

                // حساب الإجمالي مباشرة من SQL
                DataTable tblTotal = db.readData(
                    "SELECT ISNULL(SUM([Totalorder]),0) FROM [dbo].[Sales_Detalies] WHERE [Date] >= '2023-01-01' AND [Date] <= '2023-12-31'",
                    "");

                if (tblTotal.Rows.Count > 0)
                {
                    txtdgafter16.Text = Math.Round(Convert.ToDecimal(tblTotal.Rows[0][0]), 2).ToString();
                }

                // استدعاء أي دوال مساعدة
                fillitem();
                kolhom();
                fillCust();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message);
            }
        }
        private void HideSummaryControls(bool hide)
        {
            // عناصر البحث
            txtsearsh.Visible = !hide;
          

            // عناصر الضريبة والمجاميع
            L16.Visible = !hide;
            txtdgAll.Visible = !hide;
            txtdgtAll.Visible = !hide;
            txtdgafterAll.Visible = !hide;

            L4.Visible = !hide;
            txtdg16.Visible = !hide;
            txtdgt16.Visible = !hide;
            txtdgafter16.Visible = !hide;

            L1.Visible = !hide;
            txtdg4.Visible = !hide;
            txtdgt4.Visible = !hide;
            txtdgafter4.Visible = !hide;

            L0.Visible = !hide;
            txtdg1.Visible = !hide;
            txtdgt1.Visible = !hide;
            txtdgafter1.Visible = !hide;

            txtdg0.Visible = !hide;
            txtdgt0.Visible = !hide;
            txtdgafter0.Visible = !hide;
           
            button1.Visible = !hide;
            btnAdd.Visible = !hide;
           
        }
        private void RestoreLayout()
        {
            // إظهار كل عناصر المجاميع
            HideSummaryControls(false);

            // إعادة جميع الداتا جريد
            dgv1.Visible = true;
            dgv16.Visible = true;
            dgv0.Visible = true;
            dgv4.Visible = true;

            dgv1.Dock = DockStyle.None;
            dgv16.Dock = DockStyle.None;
            dgv0.Dock = DockStyle.None;
            dgv4.Dock = DockStyle.None;

            // إخفاء زر الرجوع
            btnBack.Visible = false;
        }

        private void ExpandGrid(DataGridView selectedGrid)
        {
            // إخفاء كل الـ DataGridView الأخرى
            dgv1.Visible = false;
            dgv16.Visible = false;
            dgv0.Visible = false;
            dgv4.Visible = false;

            // إخفاء بقية العناصر
            HideSummaryControls(true);

            // تكبير الداتا جريد المطلوبة
            selectedGrid.Visible = true;
            selectedGrid.Dock = DockStyle.Fill;
            // إظهار زر الرجوع
            btnBack.Visible = true;
        }
        private void cbxsup_KeyDown(object sender, KeyEventArgs e)
        {
            frm_Namesearsh frm = new frm_Namesearsh();
            if (e.KeyCode == Keys.Enter)
            {
                frm.txt_searsh.Text = cbxsup.Text;
                frm.ShowDialog();
                if (frm.isok == true)
                {
                    cbxsup.Text = frm.dgvsearsh.CurrentRow.Cells[0].Value.ToString();
                }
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

        private void txtbarcod_TextChanged(object sender, EventArgs e)
        {
            string date1;
            string date2;
            date1 = dtpangel.Value.ToString("yyyy/MM/dd");
            date2 = dtpto.Value.ToString("yyyy/MM/dd");
            tbl.Clear();
            tbl = db.readData("SELECT [Order_ID]as'رقم الفاتورة',Kolhom.Kol_Name as'اسم العميل',Products.Pro_Name as'الصنف',[Date] as'التاريخ',[Sales_Detalies].[Qty] as'الكمية',[Unit]as'الوحدة',[price] as'السعر',[Sales_Detalies].[Tax_Value]as'الضريبة',[Price_Tax]as'السعر بعد الضريبة',[discount] as'الخصم',[total] as'المجموع',[Totalorder] as'الاجمالي'  FROM [dbo].[Sales_Detalies],Kolhom,Products where Sales_Detalies.Cust_ID=Kolhom.Kol_ID and Sales_Detalies.Pro_ID=Products.Pro_ID and Products.Pro_Name=N'" + txtbarcod.Text + "'and  convert(date,Date, 111)between '" + date1 + "' and '" + date2 + "' ", "");
            dgv16.DataSource = tbl;

        }

        private void cbxsup_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbxsup_SelectedIndexChanged(object sender, EventArgs e)
        {
            string date1;
            string date2;
            date1 = dtpangel.Value.ToString("yyyy-MM-dd");
            date2 = dtpto.Value.ToString("yyyy-MM-dd");
            tbl.Clear();

            tbl = db.readData("SELECT [Order_ID]as'رقم الفاتورة',Kolhom.Kol_Name as'اسم العميل',Products.Pro_Name as'الصنف',[Date] as'التاريخ',[Sales_Detalies].[Qty] as'الكمية',[Unit]as'الوحدة',[price] as'السعر',[Sales_Detalies].[Tax_Value]as'الضريبة',[Price_Tax]as'السعر بعد الضريبة',[discount] as'الخصم',[total] as'المجموع',[Totalorder] as'الاجمالي'  FROM [dbo].[Sales_Detalies],Kolhom,Products where Sales_Detalies.Cust_ID=Kolhom.Kol_ID and Sales_Detalies.Pro_ID=Products.Pro_ID and Kolhom.Kol_Name=N'" + cbxsup.Text + "'and  convert(date,Date, 111 )between '" + date1 + "' and '" + date2 + "' ", "");
            dgv16.DataSource = tbl;

        }

        private void dgvSale_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //frm_Sale frm = new frm_Sale();
            //frm.ShowDialog();
        }

        private void txtsearsh_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (e.KeyChar == 13)
            //{
            //    tbl.Clear();
            //    tbl = db.readData("SELECT [Order_ID]as'رقم الفاتورة',Kolhom.Kol_Name as'اسم العميل',Products.Pro_Name as'الصنف',[Date] as'التاريخ',[Sales_Detalies].[Qty] as'الكمية',[Unit]as'الوحدة',[price] as'السعر',[Sales_Detalies].[Tax_Value] as'الضريبة',[Price_Tax]as'السعر بعد الضريبة',[discount] as'الخصم',[total] as'المجموع',[Totalorder] as'الاجمالي' FROM [dbo].[Sales_Detalies],Kolhom,Products where Sales_Detalies.Cust_ID=Kolhom.Kol_ID and Sales_Detalies.Pro_ID=Products.Pro_ID and Order_ID =" + txtsearsh.Text + "", "");
            //    dgvSale.DataSource = tbl;
            //    decimal total = 0;
            //    for(int i = 0; i <= dgvSale.Rows.Count-1;i++)
            //    {
            //        total +=Convert.ToDecimal( dgvSale.Rows[i].Cells[10].Value);
            //    }
            //    textBox1.Text=Math.Round(total,2).ToString();
            //}
            if (e.KeyChar == 13)
            {
                // بدء قياس الوقت
                var sw = new System.Diagnostics.Stopwatch();
                sw.Start();

                // مسح البيانات القديمة
                tbl.Clear();

                // جلب البيانات من قاعدة البيانات
                string query = @"
            SELECT 
                SD.[Order_ID] as 'رقم الفاتورة',
                K.Kol_Name as 'اسم العميل',
                P.Pro_Name as 'الصنف',
                SD.[Date] as 'التاريخ',
                SD.[Qty] as 'الكمية',
                SD.[Unit] as 'الوحدة',
                SD.[price] as 'السعر',
                SD.[Tax_Value] as 'الضريبة',
                SD.[Price_Tax] as 'السعر بعد الضريبة',
                SD.[discount] as 'الخصم',
                SD.[total] as 'المجموع',
                SD.[Totalorder] as 'الاجمالي'
            FROM [dbo].[Sales_Detalies] SD
            INNER JOIN Kolhom K ON SD.Cust_ID = K.Kol_ID
            INNER JOIN Products P ON SD.Pro_ID = P.Pro_ID
            WHERE SD.Order_ID = " + txtsearsh.Text;

                tbl = db.readData(query, "");
                dgv16.DataSource = tbl;

                // حساب الإجمالي باستخدام LINQ لتسريع العملية
                decimal total = 0;
                if (tbl.Rows.Count > 0)
                {
                    total = tbl.AsEnumerable()
                               .Sum(row => row.Field<decimal>("الاجمالي"));
                }
                txtdgafter16.Text = Math.Round(total, 2).ToString();

                // إيقاف Stopwatch وعرض الوقت
                sw.Stop();
                Console.WriteLine("وقت تنفيذ الاستعلام والحساب: " + sw.ElapsedMilliseconds + " مللي ثانية");
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            //            int Id = Convert.ToInt32(txtsearsh.Text);
            //            decimal totalOrder = Convert.ToDecimal(dgv16.CurrentRow.Cells[11].Value);
            //            DataTable tblrpt = db.readData(@"
            //       SELECT 
            //    [Order_ID] AS 'رقم الفاتورة',
            //    Kolhom.Kol_Name AS 'اسم العميل',
            //    Products.Pro_Name AS 'اسم الصنف',
            //    [Date] AS 'التاريخ',
            //    CAST([Sales_Detalies].[Qty] AS decimal(18,3)) AS 'الكمية',
            //    CAST([price] AS decimal(18,3)) AS 'السعر',
            //    CAST([discount] AS decimal(18,3)) AS 'الخصم',
            //    CAST([total] AS decimal(18,3)) AS 'المجموع',
            //    [Unit] AS 'الوحدة',
            //    CAST([Sales_Detalies].[Tax_Value] * [Sales_Detalies].[Qty] AS decimal(18,3)) AS 'الضريبة',
            //    CAST([Price_Tax] AS decimal(18,3)) AS 'السعر بعد الضريبة',
            //    CAST([TaxNo] AS decimal(18,3)) AS 'نسبة الضريبة'
            //FROM 
            //    [dbo].[Sales_Detalies]
            //INNER JOIN 
            //    Products ON Sales_Detalies.Pro_ID = Products.Pro_ID
            //INNER JOIN 
            //    Kolhom ON Kolhom.Kol_ID = Sales_Detalies.Cust_ID
            //WHERE 
            //            Order_ID = " + Id, "");

            //            if (tblrpt.Rows.Count == 0)
            //            {
            //                MessageBox.Show("لم يتم العثور على بيانات للفاتورة.");
            //                return;
            //            }

            //            //-------------------------------------

            //            Clipboard.Clear();

            //            DataTable dt_Qr = new DataTable();
            //            bool IsPosted = false;

            //            dt_Qr = db.readData(@"select QrCode from Sales where Order_ID=" + Id, "");

            //            string xQrCode = string.Empty;

            //            if (dt_Qr.Rows.Count > 0)
            //            {
            //                xQrCode = dt_Qr.Rows[0]["QrCode"].ToString();

            //                if (xQrCode.Trim().Length > 0)
            //                {
            //                    IsPosted = true;
            //                }

            //                generateQrCode(xQrCode);
            //            }

            //            string filename = @Environment.CurrentDirectory + @"\QR\QRCODE" + ".jpg";



            //            //-------------------------------------
            //            MonyToString mn = new MonyToString();

            //            string Taf = mn.NumToStr((double)totalOrder) + " لاغير";


            //            //إعداد التقرير
            //            frm_printing frm = new frm_printing();
            //            rptsalesnewprint rpt = new rptsalesnewprint();

            //            rpt.SetDatabaseLogon("", "", ".\\SQLEXPRESS", "kenzy_system");
            //            rpt.SetDataSource(tblrpt);
            //            rpt.SetParameterValue("ID", Id);
            //            rpt.SetParameterValue("toto", totalOrder);
            //            rpt.SetParameterValue("ArabicWords", Taf);
            //            rpt.SetParameterValue("QRCode", filename);
            //            rpt.SetParameterValue("IsPosted", IsPosted);


            //            rpt.SetParameterValue("Type","فاتورة");

            //            string qrPath = $@"C:\InvoicesImages\QRCode_{Id}.png";


            //            frm.crystalReportViewer1.ReportSource = rpt;

            //            // الطباعة
            //            System.Drawing.Printing.PrintDocument printDocument = new System.Drawing.Printing.PrintDocument();
            //            rpt.PrintOptions.PrinterName = printDocument.PrinterSettings.PrinterName;
            //            frm.ShowDialog();

            int Id = Convert.ToInt32(txtsearsh.Text);
            decimal totalOrder = Convert.ToDecimal(dgv16.CurrentRow.Cells[11].Value);

            DataTable tblrpt = db.readData(@"
SELECT 
    [Order_ID] AS 'رقم الفاتورة',
    Kolhom.Kol_Name AS 'اسم العميل',
    Products.Pro_Name AS 'اسم الصنف',
    [Date] AS 'التاريخ',
    CAST(Sales_Detalies.Qty AS decimal(18,3)) AS 'الكمية',
    CAST(price AS decimal(18,3)) AS 'السعر',
    CAST(discount AS decimal(18,3)) AS 'الخصم',
    CAST(total AS decimal(18,3)) AS 'المجموع',
    [Unit] AS 'الوحدة',
    CAST(Sales_Detalies.Tax_Value * Sales_Detalies.Qty AS decimal(18,3)) AS 'الضريبة',
    CAST(Price_Tax AS decimal(18,3)) AS 'السعر بعد الضريبة',
    CAST(TaxNo AS decimal(18,3)) AS 'نسبة الضريبة'
FROM Sales_Detalies
INNER JOIN Products ON Sales_Detalies.Pro_ID = Products.Pro_ID
INNER JOIN Kolhom ON Kolhom.Kol_ID = Sales_Detalies.Cust_ID
WHERE Order_ID = " + Id, "");

            if (tblrpt.Rows.Count == 0)
            {
                MessageBox.Show("لم يتم العثور على بيانات للفاتورة.");
                return;
            }

            // ================= QR =================
            bool IsPosted = false;
            string xQrCode = "";

            DataTable dt_Qr = db.readData(
                @"SELECT QrCode FROM Sales WHERE Order_ID=" + Id, "");

            if (dt_Qr.Rows.Count > 0)
                xQrCode = dt_Qr.Rows[0]["QrCode"].ToString();

            string qrPath = $@"C:\InvoicesImages\QRCode_{Id}.jpg";

            if (!string.IsNullOrWhiteSpace(xQrCode))
            {

                IsPosted = true;
                GenerateQrCode(xQrCode, qrPath);
            }

            // ================= المبلغ كتابة =================
            MonyToString mn = new MonyToString();
            string Taf = mn.NumToStr((double)totalOrder) + " لاغير";

            // ================= التقرير =================
            rptsalesnewprint rpt = new rptsalesnewprint();
            rpt.SetDatabaseLogon("", "", @".\SQLEXPRESS", "kenzy_system");
            rpt.SetDataSource(tblrpt);

            rpt.SetParameterValue("ID", Id);
            rpt.SetParameterValue("toto", totalOrder);
            rpt.SetParameterValue("ArabicWords", Taf);
            rpt.SetParameterValue("QRCode", qrPath);
            rpt.SetParameterValue("IsPosted", IsPosted);
            rpt.SetParameterValue("Type", "فاتورة");

            frm_printing frm = new frm_printing();
            frm.crystalReportViewer1.ReportSource = rpt;
            frm.ShowDialog();

        }

        //public byte[] generateQrCode(string qrText, string filePath)
        //{
            private void GenerateQrCode(string qrText, string filePath)
            {
                try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(filePath));

                using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
                using (QRCodeData qrCodeData =
                       qrGenerator.CreateQrCode(qrText, QRCodeGenerator.ECCLevel.Q))
                using (QRCode qrCode = new QRCode(qrCodeData))
                using (Bitmap bmp = qrCode.GetGraphic(20))
                {
                    bmp.Save(filePath, ImageFormat.Jpeg);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "خطأ أثناء إنشاء QR Code:\n" + ex.Message,
                    "QR Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }





        }
        private void dgvSale_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }
        private void FormatAllDataGrids()
        {
            // مصفوفة DataGridView مع أسمائهم
            var grids = new (DataGridView dgv, string name)[]
            {
        (dgv16, "16%"),
        (dgv4, "4%"),
        (dgv1, "1%"),
        (dgv0, "0%")
            };

            foreach (var (dgv, name) in grids)
            {
                // تأكد أن هناك أعمدة قبل التنسيق
                if (dgv.Columns.Count == 0) continue;

                dgv.Columns["Order_Id"].HeaderText = "رقم الفاتورة";
                dgv.Columns["Order_Id"].Width = 80;

                dgv.Columns["Cust_Name"].HeaderText = "اسم العميل";
                dgv.Columns["Cust_Name"].Width = 150;

                dgv.Columns["Order_Date"].HeaderText = "التاريخ";
                dgv.Columns["Order_Date"].Width = 100;

                dgv.Columns["Total_Order"].HeaderText = "المجموع قبل الضريبة";
                dgv.Columns["Total_Order"].Width = 120;
                dgv.Columns["Total_Order"].DefaultCellStyle.Format = "N2";
                dgv.Columns["Total_Order"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                dgv.Columns["Total_Tax"].HeaderText = "الضريبة";
                dgv.Columns["Total_Tax"].Width = 80;
                dgv.Columns["Total_Tax"].DefaultCellStyle.Format = "N2";
                dgv.Columns["Total_Tax"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                dgv.Columns["Total_Aftertax"].HeaderText = "المجموع بعد الضريبة";
                dgv.Columns["Total_Aftertax"].Width = 120;
                dgv.Columns["Total_Aftertax"].DefaultCellStyle.Format = "N2";
                dgv.Columns["Total_Aftertax"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                // تنسيق النصوص والخطوط
                dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Noto Kufi Arabic", 9, FontStyle.Bold);
                dgv.DefaultCellStyle.Font = new Font("Noto Kufi Arabic", 9, FontStyle.Regular);
                dgv.DefaultCellStyle.BackColor = Color.White;
                dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);

                // تعطيل إضافة صفوف جديدة والتعديل
                dgv.AllowUserToAddRows = false;
                dgv.ReadOnly = true;

                // إظهار اسم النسبة أعلى GridView (اختياري)
                // إذا أردت يمكن وضع Label فوق كل Grid باسم النسبة
                // Example: lbl16.Text = "ضريبة 16%";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            string date1 = dtpangel.Value.ToString("yyyy-MM-dd");
            string date2 = dtpto.Value.ToString("yyyy-MM-dd");

            // جلب جميع البيانات مرة واحدة
            tbl.Clear();
            tbl = db.readData(@"
                SELECT 
                    Order_Id,
                    Cust_Name,
                    Order_Date,
                    Total_Order,
                    Total_Tax,
                    Total_Aftertax,
                    TaxNo
                FROM Taxes_Report
                WHERE CONVERT(date, Order_Date, 111) BETWEEN '" + date1 + "' AND '" + date2 + @"'
            ", "");

            // إنشاء DataTables لكل نسبة
            DataTable dt16 = tbl.Clone();
            DataTable dt4 = tbl.Clone();
            DataTable dt1 = tbl.Clone();
            DataTable dt0 = tbl.Clone();

            // مجاميع لكل نسبة
            decimal order16 = 0, tax16 = 0, after16 = 0;
            decimal order4 = 0, tax4 = 0, after4 = 0;
            decimal order1 = 0, tax1 = 0, after1 = 0;
            decimal order0 = 0, tax0 = 0, after0 = 0;

            // تقسيم الصفوف حسب النسبة والتأكد من Cust_Name
            foreach (DataRow row in tbl.Rows)
            {
                if (row["Cust_Name"].ToString() == "لا يوجد") continue;

                decimal taxRate = Convert.ToDecimal(row["TaxNo"]);
                decimal totalOrder = Math.Round(Convert.ToDecimal(row["Total_Order"]), 2);
                decimal totalTax = Math.Round(Convert.ToDecimal(row["Total_Tax"]), 2);
                decimal totalAfter = Math.Round(Convert.ToDecimal(row["Total_Aftertax"]), 2);

                if (taxRate == 16m)
                {
                    dt16.ImportRow(row);
                    order16 += totalOrder;
                    tax16 += totalTax;
                    after16 += totalAfter;
                }
                else if (taxRate == 4m)
                {
                    dt4.ImportRow(row);
                    order4 += totalOrder;
                    tax4 += totalTax;
                    after4 += totalAfter;
                }
                else if (taxRate == 1m)
                {
                    dt1.ImportRow(row);
                    order1 += totalOrder;
                    tax1 += totalTax;
                    after1 += totalAfter;
                }
                else if (taxRate == 0m)
                {
                    dt0.ImportRow(row);
                    order0 += totalOrder;
                    tax0 += totalTax;
                    after0 += totalAfter;
                }
            }

            // ربط DataGridViews
            dgv16.DataSource = dt16.DefaultView;
            FormatAllDataGrids();
            dgv4.DataSource = dt4.DefaultView;
            FormatAllDataGrids();
            dgv1.DataSource = dt1.DefaultView;
            FormatAllDataGrids();
            dgv0.DataSource = dt0.DefaultView;
            FormatAllDataGrids();
            // عرض المجاميع في TextBoxes لكل نسبة
            txtdg16.Text = order16.ToString("N2");
            txtdgt16.Text = tax16.ToString("N2");
            txtdgafter16.Text = after16.ToString("N2");

            txtdg4.Text = order4.ToString("N2");
            txtdgt4.Text = tax4.ToString("N2");
            txtdgafter4.Text = after4.ToString("N2");

            txtdg1.Text = order1.ToString("N2");
            txtdgt1.Text = tax1.ToString("N2");
            txtdgafter1.Text = after1.ToString("N2");

            txtdg0.Text = order0.ToString("N2");
            txtdgt0.Text = tax0.ToString("N2");
            txtdgafter0.Text = after0.ToString("N2");




            //===================================
            // حساب المجاميع الكلية لجميع النسب الأربع
            decimal totalOrderAll = order16 + order4 + order1 + order0;
            decimal totalTaxAll = tax16 + tax4 + tax1 + tax0;
            decimal totalAfterAll = after16 + after4 + after1 + after0;

            // عرضها في TextBoxes العامة
            txtdgAll.Text = totalOrderAll.ToString("N2");
            txtdgtAll.Text = totalTaxAll.ToString("N2");
            txtdgafterAll.Text = totalAfterAll.ToString("N2");
            FormatTotalTextBoxes();

        }

        // دالة لتنسيق كل DataGridView
        private void FormatDataGrid(DataGridView dgv)
        {
            if (dgv.Columns.Count == 0) return;

            dgv.Columns["Order_Id"].HeaderText = "رقم الفاتورة";
            dgv.Columns["Order_Id"].Width = 80;

            dgv.Columns["Cust_Name"].HeaderText = "اسم العميل";
            dgv.Columns["Cust_Name"].Width = 150;

            dgv.Columns["Order_Date"].HeaderText = "التاريخ";
            dgv.Columns["Order_Date"].Width = 100;

            dgv.Columns["Total_Order"].HeaderText = "المجموع قبل الضريبة";
            dgv.Columns["Total_Order"].Width = 120;
            dgv.Columns["Total_Order"].DefaultCellStyle.Format = "N2";
            dgv.Columns["Total_Order"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            dgv.Columns["Total_Tax"].HeaderText = "الضريبة";
            dgv.Columns["Total_Tax"].Width = 80;
            dgv.Columns["Total_Tax"].DefaultCellStyle.Format = "N2";
            dgv.Columns["Total_Tax"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            dgv.Columns["Total_Aftertax"].HeaderText = "المجموع بعد الضريبة";
            dgv.Columns["Total_Aftertax"].Width = 120;
            dgv.Columns["Total_Aftertax"].DefaultCellStyle.Format = "N2";
            dgv.Columns["Total_Aftertax"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Noto Kufi Arabic", 9, FontStyle.Bold);
            dgv.DefaultCellStyle.Font = new Font("Noto Kufi Arabic", 9, FontStyle.Regular);
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);

            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            RestoreLayout();
        }
    }
}