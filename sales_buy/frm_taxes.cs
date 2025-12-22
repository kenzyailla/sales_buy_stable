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
using System.Drawing.Drawing2D;
using System.Data.SqlClient;

namespace sales_buy
{
    public partial class frm_taxes : DevExpress.XtraEditors.XtraForm
    {
        database db = new database();
        DataTable tbl = new DataTable();
        public frm_taxes()
        {
            InitializeComponent();
         ApplyModernStyle();
            dgvtax.DoubleClick += (s, e) => ExpandGrid(dgvtax);
            dataGridView1.DoubleClick += (s, e) => ExpandGrid(dataGridView1);
            dataGridView2.DoubleClick += (s, e) => ExpandGrid(dataGridView2);
            LoadTaxReport();
        }
        //database db = new database();
        //DataTable tbl = new DataTable();
        private void frm_taxes_Load(object sender, EventArgs e)
        {
            dtpfrom.Text = DateTime.Now.ToShortDateString();
            DtpTo.Text = DateTime.Now.ToShortDateString();
            LoadTaxReport();
        }

        private void HideSummaryControls(bool hide)
        {
            // عناصر البحث
            check4.Visible = !hide;
            checksalzero.Visible = !hide;

            // عناصر الضريبة والمجاميع
            checkSaleReturn.Visible = !hide;
            checksalereturn4.Visible = !hide;
            checksalereturnzero.Visible = !hide;
            checkBuy4.Visible = !hide;
            logoBox.Visible = !hide;

            checkBuy0.Visible = !hide;
            checkBuyReturn.Visible = !hide;
            checkbuyreturn4.Visible = !hide;
            checkbuyreturnzero.Visible = !hide;

            dtpfrom.Visible = !hide;
            DtpTo.Visible = !hide;
            btnsearsh.Visible = !hide;
            label7.Visible = !hide;
            logoBox.Visible = !hide;
            txtsearsh.Visible = !hide;
            btnPrint.Visible = !hide;
            btnallprint.Visible = !hide;
            label4.Visible = !hide;

            label5.Visible = !hide;
            label6.Visible = !hide;
            txttotal.Visible = !hide;
            label5.Visible = !hide;
            txttotaltax.Visible = !hide;
            txtaftertax.Visible = !hide;
           
        }
    private void RestoreLayout()
    {
        // إظهار كل عناصر المجاميع
        HideSummaryControls(false);

            // إعادة جميع الداتا جريد
            dgvtax.Visible = true;
            dataGridView1.Visible = true;
            dataGridView2.Visible = true;


            dgvtax.Dock = DockStyle.None;
            dataGridView1.Dock = DockStyle.None;
            dataGridView2.Dock = DockStyle.None;


            // إخفاء زر الرجوع
            btnBack.Visible = false;
        }

    private void ExpandGrid(DataGridView selectedGrid)
    {
            // إخفاء كل الـ DataGridView الأخرى
            dgvtax.Visible = false;
            dataGridView1.Visible = false;
            dataGridView2.Visible = false;
       

        // إخفاء بقية العناصر
        HideSummaryControls(true);

        // تكبير الداتا جريد المطلوبة
        selectedGrid.Visible = true;
        selectedGrid.Dock = DockStyle.Fill;
            // إظهار زر الرجوع
            btnBack.Visible = true;
        }



    private void ApplyModernStyle()
        {
            // ----- زوايا مستديرة للفورم -----
            this.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, this.Width, this.Height, 20, 20));

            // ----- خلفية Gradient -----
            this.Paint += (s, e) =>
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle,
                                                                           Color.LightBlue,
                                                                           Color.Navy,
                                                                           LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(brush, this.ClientRectangle);
                }
            };

            // ----- تنسيق DataGridViews -----
            FormatModernDGV(dataGridView1);
            FormatModernDGV(dataGridView2);
            FormatModernDGV(dgvtax);

            // ----- تنسيق الأزرار -----
            FormatButton(btnsearsh);
            FormatButton(btnPrint);
            FormatButton(btnallprint);
            AddFormLogo();

        }
        private PictureBox logoBox;

        private void AddFormLogo()
        {
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string logoPath = System.IO.Path.Combine(desktopPath, "الشعار.png");

            if (System.IO.File.Exists(logoPath))
            {
                //PictureBox logoBox = new PictureBox();
                logoBox = new PictureBox();
                logoBox.Image = Image.FromFile(logoPath);
                logoBox.SizeMode = PictureBoxSizeMode.Zoom;

                // حجم الشعار مضاعف
                logoBox.Width = 300;
                logoBox.Height = 300;

                logoBox.Top = this.ClientSize.Height - logoBox.Height - 10; // 10 بكسل مسافة من الأسفل
                logoBox.Left = this.ClientSize.Width - logoBox.Width - 10;  // 10 بكسل مسافة من اليمين

                logoBox.Anchor = AnchorStyles.Bottom | AnchorStyles.Right; // يبقى مثبتًا في أسفل يمين عند تغيير حجم الفورم


                this.Controls.Add(logoBox);
                logoBox.BringToFront(); // للتأكد أن الشعار ظاهر فوق كل العناصر
            }
            else
            {
                MessageBox.Show("لم يتم العثور على الشعار على سطح المكتب!", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void FormatButton(SimpleButton btn)
        {
            if (btn != null)
            {
                btn.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
                btn.Appearance.BackColor = Color.FromArgb(0, 120, 215);
                btn.Appearance.ForeColor = Color.White;


                btn.Font = new Font("Noto Kufi Arabic", 8.25f, FontStyle.Bold);
              

                // تأثير عند المرور بالمؤشر
                btn.MouseEnter += (s, e) => btn.Appearance.BackColor = Color.FromArgb(0, 150, 255);
                btn.MouseLeave += (s, e) => btn.Appearance.BackColor = Color.FromArgb(0, 120, 215);
            }
        }

        private void FormatModernDGV(DataGridView dgv)
        {
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.EnableHeadersVisualStyles = false;
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.RowHeadersVisible = false;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.GridColor = Color.LightGray;
        }

        // دالة لإنشاء زوايا مستديرة
        [System.Runtime.InteropServices.DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn
        (
            int nLeftRect,
            int nTopRect,
            int nRightRect,
            int nBottomRect,
            int nWidthEllipse,
            int nHeightEllipse
        );
        private void btnsearsh_Click(object sender, EventArgs e)
        {

            //string date1;
            //string date2;
            //date1 = dtpfrom.Value.ToString("yyyy-MM-dd");
            //date2 = DtpTo.Value.ToString("yyyy-MM-dd");
            //tbl.Clear();
            //string sale = "فاتورة مبيعات", sale4 = "4% مبيعات", salezero = "مبيعات صفرية", salereturn = "مرتجع مبيعات", Buy = "فاتورة مشتريات", Buyzero = "مشتريات صفرية ", Buy4 = "4% مشتريات", Buyreturn = "مرتجع مشتريات",salereturn4="مرتجع مبيعات 4",SaleReturnZero="مرتجع مبيعات صفرية",BuyReturn4="مرتجع مشتريات4",BuyZeroReturnZero="مرتجع مشتريات صفر";

            //if (checkSale.Checked == true)
            //{
            //    sale = "فاتورة مبيعات";
            //}
            //else
            //{
            //    sale = "";
            //}
            //if (checkSaleReturn.Checked == true)
            //{
            //    salereturn = "مرتجع مبيعات";
            //}
            //else
            //{
            //    salereturn = "";
            //}

            //if (check4.Checked == true)
            //{
            //    sale4 = "4% مبيعات";
            //}
            //else
            //{
            //    sale4 = "";
            //}
            //if (checksalzero.Checked == true)
            //{
            //    salezero = "مبيعات صفرية";
            //}
            //else
            //{
            //    salezero = "";
            //}
            //if (checkBuy.Checked == true)
            //{
            //    Buy = "فاتورة مشتريات";
            //}
            //else
            //{
            //    Buy = "";
            //}
            //if (checkBuyReturn.Checked == true)
            //{
            //    Buyreturn = "مرتجع مشتريات";
            //}
            //else
            //{
            //    Buyreturn = "";
            //}
            //if (checkBuy4.Checked == true)
            //{
            //    Buy4 = "4% مشتريات";
            //}
            //else
            //{
            //    Buy4 = "";
            //}
            //if (checkBuy0.Checked == true)
            //{
            //    Buyzero = "مشتريات صفرية ";
            //}
            //else
            //{
            //    Buyzero = "";
            //}
            //if (checksalereturn4.Checked == true)
            //{
            //    salereturn4 = "مرتجع مبيعات 4 ";
            //}
            //else
            //{
            //    salereturn4 = "";
            //}
            //if (checksalereturnzero.Checked == true)
            //{
            //    SaleReturnZero = "مرتجع مبيعات صفر ";
            //}
            //else
            //{
            //    SaleReturnZero = "";
            //}
            //if (checkbuyreturn4.Checked == true)
            //{
            //    BuyReturn4 = "مرتجع مشتريات4 ";
            //}
            //else
            //{
            //    BuyReturn4 = "";
            //}
            //if (checkbuyreturnzero.Checked == true)
            //{
            //    BuyZeroReturnZero = "مرتجع مشتريات صفر";
            //}
            //else
            //{
            //    BuyZeroReturnZero = "";
            //}

            //tbl = db.readData("SELECT [Order_Id]as'رقم العملية',[Order_Num]as'رقم الفاتورة',[Order_Type]as'نوع الفاتورة',[Order_Date]as'تاريخ الفاتورة',[Cust_Name]as'اسم العميل',[Sup_Name]as'اسم المورد',[Total_Order]as'الاجمالي قبل الفاتورة',[Total_Tax]as'اجمالي الضريبة',[Total_Aftertax]as'اجمالي الفاتورة',[TaxNo]as'نسبة الضريبة'  FROM [dbo].[Taxes_Report] where Order_Type in(N'" + sale + "',N'" + sale4 + "',N'" + salezero + "',N'" + salereturn + "',N'" + Buy + "',N'" + Buy4 + "',N'" + Buyreturn + "',N'" + Buyzero + "',N'"+ salereturn4 + "',N'"+ SaleReturnZero + "',N'"+BuyReturn4+"',N'"+BuyZeroReturnZero+"') and convert(date,[Order_Date], 102 )between '" + date1 + "'and '" + date2 + "'", "");
            //dgvtax.DataSource = tbl;
            //// تنسيق DataGridView2
            //dgvtax.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // ملء الأعمدة
            //dgvtax.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;   // ضبط الصفوف
            //dgvtax.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            //dgvtax.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            //dgvtax.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            //dgvtax.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            //dgvtax.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            //dgvtax.EnableHeadersVisualStyles = false; // ضروري لتفعيل ألوان الرؤوس

            //dgvtax.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            //dgvtax.DefaultCellStyle.BackColor = Color.White;
            //dgvtax.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;

            //dgvtax.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            //dgvtax.ReadOnly = true; // يمنع التعديل
            //dgvtax.AllowUserToAddRows = false;
            //dgvtax.AllowUserToDeleteRows = false;
            //dgvtax.AllowUserToResizeRows = false;

            //dgvtax.RowHeadersVisible = false; // إخفاء العمود الجانبي
            //dgvtax.BorderStyle = BorderStyle.FixedSingle;
            //dgvtax.GridColor = Color.LightGray;




            //try
            //{
            //    decimal beforetax = 0, taxes = 0, aftertax = 0;
            //    for (int i = 0; i <= dgvtax.Rows.Count - 1; i++)
            //    {
            //        beforetax += Convert.ToDecimal(dgvtax.Rows[i].Cells[6].Value);
            //        taxes += Convert.ToDecimal(dgvtax.Rows[i].Cells[7].Value);
            //        aftertax += Convert.ToDecimal(dgvtax.Rows[i].Cells[8].Value);

            //    }
            //    txttotal.Text = Math.Round(beforetax, 2).ToString();
            //    txttotaltax.Text = Math.Round(taxes, 2).ToString();
            //    txtaftertax.Text = Math.Round(aftertax, 2).ToString();

            //}
            //catch (Exception) { }
          
            string date1 = dtpfrom.Value.ToString("yyyy-MM-dd");
            string date2 = DtpTo.Value.ToString("yyyy-MM-dd");

            tbl.Clear();

            // بناء قائمة أنواع الفواتير
            string[] types = new string[]
            {
            checkSale.Checked ? "فاتورة مبيعات" : "",
            checkSaleReturn.Checked ? "مرتجع مبيعات" : "",
            check4.Checked ? "4% مبيعات" : "",
            checksalzero.Checked ? "مبيعات صفرية" : "",
            checkBuy.Checked ? "فاتورة مشتريات" : "",
            checkBuyReturn.Checked ? "مرتجع مشتريات" : "",
            checkBuy4.Checked ? "4% مشتريات" : "",
            checkBuy0.Checked ? "مشتريات صفرية" : "",
            checksalereturn4.Checked ? "مرتجع مبيعات 4 " : "",
            checksalereturnzero.Checked ? "مرتجع مبيعات صفر " : "",
            checkbuyreturn4.Checked ? "مرتجع مشتريات4 " : "",
            checkbuyreturnzero.Checked ? "مرتجع مشتريات صفر" : ""
            };

            // إزالة العناصر الفارغة
            types = Array.FindAll(types, t => !string.IsNullOrEmpty(t));

            if (types.Length == 0)
            {
                MessageBox.Show("اختر نوعًا واحدًا على الأقل من الفواتير.", "تنبيه");
                return;
            }

            // توليد استعلام ديناميكي باستخدام IN
            string inClause = string.Join(",", Array.ConvertAll(types, t => "N'" + t + "'"));

            string query = @"SELECT [Order_Id] as 'رقم العملية',
                                [Order_Num] as 'رقم الفاتورة',
                                [Order_Type] as 'نوع الفاتورة',
                                [Order_Date] as 'تاريخ الفاتورة',
                                [Cust_Name] as 'اسم العميل',
                                [Sup_Name] as 'اسم المورد',
                                [Total_Order] as 'الاجمالي قبل الفاتورة',
                                [Total_Tax] as 'اجمالي الضريبة',
                                [Total_Aftertax] as 'اجمالي الفاتورة',
                                [TaxNo] as 'نسبة الضريبة'
                         FROM [dbo].[Taxes_Report]
                         WHERE Order_Type IN (" + inClause + @")
                         AND CONVERT(date,[Order_Date], 102) BETWEEN '" + date1 + "' AND '" + date2 + "'";

            try
            {
                tbl = db.readData(query, "");
                dgvtax.DataSource = tbl;
                FormatModernDGV(dgvtax);

                // حساب المجاميع
                decimal beforetax = 0, taxes = 0, aftertax = 0;
                foreach (DataGridViewRow row in dgvtax.Rows)
                {
                    beforetax += Convert.ToDecimal(row.Cells["الاجمالي قبل الفاتورة"].Value);
                    taxes += Convert.ToDecimal(row.Cells["اجمالي الضريبة"].Value);
                    aftertax += Convert.ToDecimal(row.Cells["اجمالي الفاتورة"].Value);
                }

                txttotal.Text = Math.Round(beforetax, 3).ToString();
                txttotaltax.Text = Math.Round(taxes,3).ToString();
                txtaftertax.Text = Math.Round(aftertax, 3).ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء البحث: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Printall()
        {
            string date1;
            string date2;
            date1 = dtpfrom.Value.ToString("yyyy-MM-dd");
            date2 = DtpTo.Value.ToString("yyyy-MM-dd");
            DataTable tblrpt = new DataTable();
            string sale = "فاتورة مبيعات", sale4 = "4% مبيعات", salezero = "مبيعات صفرية", salereturn = "مرتجع مبيعات", Buy = "فاتورة مشتريات", Buyzero = "مشتريات صفرية ", Buy4 = "4% مشتريات", Buyreturn = "مرتجع مشتريات";

            if (checkSale.Checked == true)
            {
                sale = "فاتورة مبيعات";
            }
            else
            {
                sale = "";
            }
            if (checkSaleReturn.Checked == true)
            {
                salereturn = "مرتجع مبيعات";
            }
            else
            {
                salereturn = "";
            }

            if (check4.Checked == true)
            {
                sale4 = "4% مبيعات";
            }
            else
            {
                sale4 = "";
            }
            if (checksalzero.Checked == true)
            {
                salezero = "مبيعات صفرية";
            }
            else
            {
                salezero = "";
            }
            if (checkBuy.Checked == true)
            {
                Buy = "فاتورة مشتريات";
            }
            else
            {
                Buy = "";
            }
            if (checkBuyReturn.Checked == true)
            {
                Buyreturn = "مرتجع مشتريات";
            }
            else
            {
                Buyreturn = "";
            }
            if (checkBuy4.Checked == true)
            {
                Buy4 = "4% مشتريات";
            }
            else
            {
                Buy4 = "";
            }
            if (checkBuy0.Checked == true)
            {
                Buyzero = "مشتريات صفرية ";
            }
            else
            {
                Buyzero = "";
            }
            tblrpt.Clear();
            tblrpt = db.readData("SELECT [Order_Id]as'رقم العملية',[Order_Num]as'رقم الفاتورة',[Order_Type]as'نوع الفاتورة',[Order_Date]as'تاريخ الفاتورة',[Cust_Name]as'اسم العميل',[Sup_Name]as'اسم المورد',[Total_Order]as'الاجمالي قبل الفاتورة',[Total_Tax]as'اجمالي الضريبة',[Total_Aftertax]as'اجمالي الفاتورة',[TaxNo]as'نسبة الضريبة'  FROM [dbo].[Taxes_Report] where Order_Type in(N'" + sale + "',N'" + sale4 + "',N'" + salezero + "',N'" + salereturn + "',N'" + Buy + "',N'" + Buy4 + "',N'" + Buyreturn + "',N'" + Buyzero + "') and convert(date,[Order_Date], 102 )between '" + date1 + "'and '" + date2 + "'", "");
            try
            {
                frm_printing frm = new frm_printing();
                rpttax rpt = new rpttax();
                frm.crystalReportViewer1.RefreshReport();
                rpt.SetDatabaseLogon("", "", ".\\SQLEXPRESS", "kenzy_system");
                rpt.SetDataSource(tblrpt);
                rpt.SetParameterValue("from", date1);
                rpt.SetParameterValue("to", date2);
                frm.crystalReportViewer1.ReportSource = rpt;
                System.Drawing.Printing.PrintDocument printDocument = new System.Drawing.Printing.PrintDocument();
                rpt.PrintOptions.PrinterName = printDocument.PrinterSettings.PrinterName;
                frm.ShowDialog();

            }
            catch (Exception) { }

        }
        private void Printalltax()
        {
           







        }
        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvtax.Rows.Count >= 1)
            {
                Printall();
            }
        }

        private void btnallprint_Click(object sender, EventArgs e)
        {
            if (dgvtax.Rows.Count >= 1)
            {
                Printalltax();
            }
        }

        private void txtsearsh_KeyPress(object sender, KeyPressEventArgs e)
        {
           
        }

        private void txtsearsh_Click(object sender, EventArgs e)
        {

        }
        private void FormatDGV(DataGridView dgv)
        {
            // تعطيل إضافة صف جديد من قبل المستخدم
            dgv.AllowUserToAddRows = false;

            // إعادة تسمية الأعمدة وضبط العرض
            if (dgv.Columns.Contains("Order_Id"))
            {
                dgv.Columns["Order_Id"].HeaderText = "رقم السند";
                dgv.Columns["Order_Id"].Width = 80;
            }

            if (dgv.Columns.Contains("Order_Num"))
            {
                dgv.Columns["Order_Num"].HeaderText = "رقم الفاتورة";
                dgv.Columns["Order_Num"].Width = 90;
            }

            if (dgv.Columns.Contains("Order_Type"))
            {
                dgv.Columns["Order_Type"].HeaderText = "نوع الفاتورة";
                dgv.Columns["Order_Type"].Width = 120;
            }

            if (dgv.Columns.Contains("Order_Date"))
            {
                dgv.Columns["Order_Date"].HeaderText = "تاريخ الفاتورة";
                dgv.Columns["Order_Date"].Width = 100;
            }

            if (dgv.Columns.Contains("Cust_Name"))
            {
                dgv.Columns["Cust_Name"].HeaderText = "اسم العميل";
                dgv.Columns["Cust_Name"].Width = 150;
            }

            if (dgv.Columns.Contains("Sup_Name"))
            {
                dgv.Columns["Sup_Name"].HeaderText = "اسم المورد";
                dgv.Columns["Sup_Name"].Width = 150;
            }

            if (dgv.Columns.Contains("Total_Order"))
            {
                dgv.Columns["Total_Order"].HeaderText = "إجمالي الطلب";
                dgv.Columns["Total_Order"].Width = 100;
            }

            if (dgv.Columns.Contains("Total_Tax"))
            {
                dgv.Columns["Total_Tax"].HeaderText = "إجمالي الضريبة";
                dgv.Columns["Total_Tax"].Width = 100;
            }

            if (dgv.Columns.Contains("Total_Aftertax"))
            {
                dgv.Columns["Total_Aftertax"].HeaderText = "الإجمالي بعد الضريبة";
                dgv.Columns["Total_Aftertax"].Width = 120;
            }

            if (dgv.Columns.Contains("TaxNo"))
            {
                dgv.Columns["TaxNo"].HeaderText = "رقم الضريبة";
                dgv.Columns["TaxNo"].Width = 100;
            }

            //تنسيق ألوان الرأس والخلايا
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font(dgv.Font, FontStyle.Bold);
            dgv.DefaultCellStyle.BackColor = Color.Beige;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.LightYellow;
            //تنسيق DataGridView2


            // تفعيل فرز الأعمدة بالضغط على الرأس
            dgv.AllowUserToOrderColumns = true;
        }
        private void LoadTaxReport()
        {
            try
            {
                string sql = @"DECLARE @StartDate DATE = DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1);
                       DECLARE @EndDate DATE = EOMONTH(GETDATE());

                       ;WITH BuySum AS (
                           SELECT Order_ID, MIN(Date) AS BuyDate, MAX(Totalorder) AS BuyTotal
                           FROM Buy_Detalies
                           WHERE TRY_CAST(Date AS DATE) BETWEEN @StartDate AND @EndDate
                           GROUP BY Order_ID
                       ),
                       DeptFirst AS (
                           SELECT *
                           FROM (SELECT *, ROW_NUMBER() OVER (PARTITION BY order_id ORDER BY [DATE], order_type) AS rn
                                 FROM DEPARTMENT) t
                           WHERE rn = 1
                       ),
                       TaxFirst AS (
                           SELECT *
                           FROM (SELECT *, ROW_NUMBER() OVER (PARTITION BY Order_Num ORDER BY Order_Date, Order_Id) AS rn
                                 FROM Taxes_Report) t
                           WHERE rn = 1
                       )
                       SELECT 
                           B.Order_ID AS [رقم الفاتورة],
                           B.BuyDate AS [تاريخ الفاتورة],
                           B.BuyTotal AS [إجمالي الفاتورة],
                           D.order_id AS [رقم السند في اليومية],
                           D.order_type AS [نوع السند],
                           D.[DATE] AS [تاريخ الترحيل لليومية],
                           T.Order_Id AS [رقم السند في الضريبة],
                           T.Order_Num AS [رقم الفاتورة في الضريبة],
                           T.Order_Date AS [تاريخ الترحيل للضريبة],
                           CASE 
                               WHEN D.order_id IS NOT NULL AND T.Order_Id IS NOT NULL THEN N'مرحلة'
                               ELSE N'غير مرحلة'
                           END AS [حالة الترحيل]
                       FROM BuySum B
                       LEFT JOIN DeptFirst D ON B.Order_ID = D.order_id
                       LEFT JOIN TaxFirst T ON B.Order_ID = T.Order_Num
                       ORDER BY B.Order_ID;";

                DataTable dt = db.readData(sql, "");
                dataGridView1.DataSource = dt;

                // تنسيق DataGridView
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // ملء الأعمدة
                dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
                dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
                dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.EnableHeadersVisualStyles = false;

                dataGridView1.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dataGridView1.DefaultCellStyle.BackColor = Color.White;
                dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;

                dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridView1.ReadOnly = true;
                dataGridView1.AllowUserToAddRows = false;
                dataGridView1.AllowUserToDeleteRows = false;
                dataGridView1.AllowUserToResizeRows = false;
                dataGridView1.RowHeadersVisible = false;
                dataGridView1.BorderStyle = BorderStyle.FixedSingle;
                dataGridView1.GridColor = Color.LightGray;

                // تنسيق العمود الإجمالي للعملة
                dataGridView1.Columns["إجمالي الفاتورة"].DefaultCellStyle.Format = "N2";

            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تحميل البيانات: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtsearsh_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                tbl.Clear();

                if (string.IsNullOrWhiteSpace(txtsearsh.Text))
                    return;

                tbl = db.readData("SELECT * FROM Taxes_Report WHERE Order_Num = " + txtsearsh.Text, "");

                if (tbl.Rows.Count > 0)
                {
                    dataGridView2.DataSource = tbl;
                    // تنسيق DataGridView2
                    dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // ملء الأعمدة
                    dataGridView2.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;   // ضبط الصفوف
                    dataGridView2.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
                    dataGridView2.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                    dataGridView2.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
                    dataGridView2.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    dataGridView2.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dataGridView2.EnableHeadersVisualStyles = false; // ضروري لتفعيل ألوان الرؤوس

                    dataGridView2.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dataGridView2.DefaultCellStyle.BackColor = Color.White;
                    dataGridView2.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;

                    dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dataGridView2.ReadOnly = true; // يمنع التعديل
                    dataGridView2.AllowUserToAddRows = false;
                    dataGridView2.AllowUserToDeleteRows = false;
                    dataGridView2.AllowUserToResizeRows = false;

                    dataGridView2.RowHeadersVisible = false; // إخفاء العمود الجانبي
                    dataGridView2.BorderStyle = BorderStyle.FixedSingle;
                    dataGridView2.GridColor = Color.LightGray;



                    FormatDGV(dataGridView2);
                    MessageBox.Show("الفاتورة موجودة", "تأكيد");
                }
                else
                {
                    MessageBox.Show("الفاتورة غير موجودة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void dtpfrom_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            RestoreLayout();
        }
    }
}