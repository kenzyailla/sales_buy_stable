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
using System.Diagnostics;
using System.IO;
using System.Data.SqlClient;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace sales_buy
{
    public partial class frm_offer : DevExpress.XtraEditors.XtraForm
    {
        private DataTable offerItems = new DataTable();
        private database db; // استخدام database بدلاً من DB

        public frm_offer()
        {
            InitializeComponent();

            // تهيئة كائن database
            try
            {
                db = new database(); // استخدام database بدلاً من DB
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تهيئة قاعدة البيانات: {ex.Message}");
                db = null;
            }

            InitializeOfferTable();
            ConfigureGridView(dgvOffer);
        }

        private void InitializeOfferTable()
        {
            try
            {
                offerItems.Columns.Clear();
                offerItems.Columns.Add("اسم المادة", typeof(string));
                offerItems.Columns.Add("الكمية", typeof(decimal));
                offerItems.Columns.Add("السعر", typeof(decimal));
                offerItems.Columns.Add("الإجمالي", typeof(decimal));
                offerItems.Columns.Add("المنشأ", typeof(string));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تهيئة الجدول: {ex.Message}");
            }
        }

        private void ConfigureGridView(DataGridView gridView)
        {
            if (gridView == null) return;

            try
            {
                gridView.AutoGenerateColumns = true;
                gridView.ReadOnly = true;
                gridView.RowHeadersVisible = false;
                gridView.AllowUserToAddRows = false;
                gridView.AllowUserToDeleteRows = false;
                gridView.AllowUserToOrderColumns = false;
                gridView.AllowUserToResizeRows = false;

                gridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                gridView.MultiSelect = false;

                gridView.BackgroundColor = Color.White;
                gridView.GridColor = Color.LightGray;
                gridView.BorderStyle = BorderStyle.Fixed3D;

                gridView.DefaultCellStyle.Font = new Font("NOTO KUFI ARABIC", 10);
                gridView.ColumnHeadersDefaultCellStyle.Font = new Font("NOTO KUFI ARABIC", 11, FontStyle.Bold);
                gridView.RowTemplate.Height = 30;

                gridView.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 70, 130);
                gridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                gridView.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                gridView.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                gridView.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تنسيق الجدول: {ex.Message}");
            }
        }

        private void frm_offer_Load(object sender, EventArgs e)
        {
          
            try
            {
                LoadSavedOffers();
                LoadCustomers(); // تحميل العملاء في ComboBox
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل الفورم: {ex.Message}");
            }


        }
        private void LoadCustomers()
        {
            try
            {
                if (cbxmoard != null)
                {
                    cbxmoard.DataSource = db.readData("select * from Kolhom", "");
                    cbxmoard.DisplayMember = "Kol_Name";
                    cbxmoard.ValueMember = "Kol_ID";
                    cbxmoard.SelectedIndex = -1; // لا يوجد اختيار افتراضي
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل قائمة العملاء: {ex.Message}");
            }
        }
        private void btnAddItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtProductName == null || txtQuantity == null || txtPrice == null)
                {
                    MessageBox.Show("عناصر الإدخال غير مهيئة");
                    return;
                }

                if (string.IsNullOrEmpty(txtProductName.Text) ||
                    string.IsNullOrEmpty(txtQuantity.Text) ||
                    string.IsNullOrEmpty(txtPrice.Text))
                {
                    MessageBox.Show("يرجى ملء جميع الحقول المطلوبة");
                    return;
                }

                decimal quantity = Convert.ToDecimal(txtQuantity.Text);
                decimal price = Convert.ToDecimal(txtPrice.Text);
                decimal total = quantity * price;

                string productName = txtProductName.Text;
                string origin = txtOrigin != null ? txtOrigin.Text : "";

                offerItems.Rows.Add(
                    productName,
                    quantity,
                    price,
                    total,
                    origin
                );

                if (dgvOffer != null)
                {
                    dgvOffer.DataSource = offerItems;
                }

                CalculateTotal();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إضافة المادة: {ex.Message}");
            }
        }

        private void CalculateTotal()
        {
            try
            {
                decimal total = 0;
                foreach (DataRow row in offerItems.Rows)
                {
                    total += Convert.ToDecimal(row["الإجمالي"]);
                }

                if (lblTotal != null)
                {
                    lblTotal.Text = $"المجموع الكلي: {total:N2} دينار";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في حساب المجموع: {ex.Message}");
            }
        }

        private void ClearInputs()
        {
            try
            {
                if (txtProductName != null) txtProductName.Clear();
                if (txtQuantity != null) txtQuantity.Clear();
                if (txtPrice != null) txtPrice.Clear();
                if (txtOrigin != null) txtOrigin.Clear();
                if (txtProductName != null) txtProductName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في مسح الحقول: {ex.Message}");
            }
        }

        private void btnGenerateHTML_Click(object sender, EventArgs e)
        {
            try
            {
                if (offerItems.Rows.Count == 0)
                {
                    MessageBox.Show("لا توجد مواد لعرضها");
                    return;
                }

                string htmlContent = GenerateHTMLOffer();
                SaveAndShowHTML(htmlContent);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إنشاء العرض: {ex.Message}");
            }
        }

        private void btnShareWhatsApp_Click(object sender, EventArgs e)
        {
            try
            {
                if (offerItems.Rows.Count == 0)
                {
                    MessageBox.Show("لا توجد مواد للمشاركة");
                    return;
                }

                ShareOnWhatsApp();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في المشاركة: {ex.Message}");
            }
        }

        private void btnSaveOffer_Click(object sender, EventArgs e)
        {
            try
            {
                if (offerItems.Rows.Count == 0)
                {
                    MessageBox.Show("لا توجد مواد لحفظ العرض");
                    return;
                }

                SaveOfferToDatabase();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في حفظ العرض: {ex.Message}");
            }
        }

        private void btnLoadOffer_Click(object sender, EventArgs e)
        {
            try
            {
                LoadSavedOffersDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل العرض: {ex.Message}");
            }
        }

        private void btnDeleteItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvOffer != null && dgvOffer.CurrentRow != null && dgvOffer.CurrentRow.Index >= 0)
                {
                    int rowIndex = dgvOffer.CurrentRow.Index;
                    if (rowIndex < offerItems.Rows.Count)
                    {
                        offerItems.Rows.RemoveAt(rowIndex);
                        CalculateTotal();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في حذف المادة: {ex.Message}");
            }
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("هل تريد مسح جميع المواد؟", "تأكيد",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    offerItems.Clear();
                    CalculateTotal();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في مسح البيانات: {ex.Message}");
            }
        }

        private void btnDeleteSavedOffer_Click(object sender, EventArgs e)
        {
            try
            {
                DeleteSavedOffer();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في حذف العرض المحفوظ: {ex.Message}");
            }
        }

        private string GenerateHTMLOffer()
        {
           
                try
                {
                StringBuilder html = new StringBuilder();

                // جلب اسم العميل المختار مباشرة من Text
                string customerName = "";
                if (cbxmoard != null && !string.IsNullOrEmpty(cbxmoard.Text))
                {
                    customerName = cbxmoard.Text;
                }

                html.AppendLine("<!DOCTYPE html>");
                    html.AppendLine("<html lang='ar' dir='rtl'>");
                    html.AppendLine("<head>");
                    html.AppendLine("    <meta charset='UTF-8'>");
                    html.AppendLine("    <title>عرض سعر</title>");
                    html.AppendLine("    <style>");
                    html.AppendLine("        @media screen {");
                    html.AppendLine("            body { font-family: 'NOTO KUFI ARABIC', Arial, sans-serif; margin: 20px; background: #f5f5f5; color: #333; }");
                    html.AppendLine("            .container { max-width: 900px; margin: 0 auto; background: white; padding: 30px; border-radius: 15px; box-shadow: 0 10px 30px rgba(0,0,0,0.3); }");
                    html.AppendLine("            .buttons { display: block; text-align: center; margin: 20px 0; }");
                    html.AppendLine("        }");
                    html.AppendLine("        @media print {");
                    html.AppendLine("            body { font-family: 'NOTO KUFI ARABIC', Arial, sans-serif; margin: 0; padding: 0; background: white; color: black; font-size: 12pt; }");
                    html.AppendLine("            .container { width: 100%; margin: 0; padding: 15px; box-shadow: none; border-radius: 0; }");
                    html.AppendLine("            .buttons { display: none !important; }");
                    html.AppendLine("            .header { background: white !important; color: black !important; -webkit-print-color-adjust: exact; }");
                    html.AppendLine("            .offer-table th { background: #3498db !important; color: white !important; -webkit-print-color-adjust: exact; }");
                    html.AppendLine("            .total-section { background: #27ae60 !important; color: white !important; -webkit-print-color-adjust: exact; }");
                    html.AppendLine("            a { text-decoration: none; color: inherit; }");
                    html.AppendLine("        }");
                    html.AppendLine("        .header { height: 3cm; background: white; page-break-after: avoid; }");
                html.AppendLine("        .company-info {  margin-bottom: 25px; padding: 8px;  page-break-inside: avoid; background: #f8f9fa; }");
                html.AppendLine("        .company-title {text-align: Center; font-size: 24pt; font-weight: bold; color: #2c3e50; margin-bottom: 4px; }");
                html.AppendLine("        .company-subtitle {text-align: right; font-size: 16pt; color: #34495e; margin-bottom: 4px; }");
                html.AppendLine("        .company-date {text-align: right; font-size: 14pt; color: #7f8c8d; }");

                html.AppendLine("        .customer-name { font-size: 14pt; font-weight: bold; color: #e74c3c; margin: 5px 0; display: inline-block; padding: 5px 15px; background: #fff3cd; border-radius: 25px; border: 2px solid #ffeaa7; }");
                html.AppendLine("        .offer-table { width: 100%; border-collapse: collapse; margin: 8px 0; font-size: 11pt; border: 1px solid #000; page-break-inside: avoid; }");

                html.AppendLine("        .offer-table th { background: #3498db; color: white; padding: 8px; text-align: center; border: 1px solid #000; font-weight: bold; }");
                    html.AppendLine("        .offer-table td { padding: 6px; border: 1px solid #000; text-align: center; }");
                    html.AppendLine("        .offer-table tr:nth-child(even) { background-color: #f8f9fa; }");
                    html.AppendLine("        .total-section { text-align: left; margin-top: 15px; padding: 10px; background: #27ae60; color: white; border-radius: 5px; font-size: 14pt; font-weight: bold; page-break-before: avoid; }");
                    html.AppendLine("        .footer { margin-top: 25px; padding: 20px; border: 1px solid #bdc3c7; border-radius: 8px; background: #f8f9fa; page-break-before: avoid; font-size: 10pt; }");
                    html.AppendLine("        .footer-title { font-size: 14pt; font-weight: bold; color: #2c3e50; margin-bottom: 15px; text-align: center; }");
                    html.AppendLine("        .footer-content { line-height: 1.6; }");
                    html.AppendLine("        .footer-list { margin: 10px 0; padding-right: 20px; }");
                    html.AppendLine("        .footer-list li { margin-bottom: 8px; }");
                    html.AppendLine("        .whatsapp-btn { display: inline-block; background: #25D366; color: white; padding: 10px 20px; text-decoration: none; border-radius: 20px; margin: 5px; font-weight: bold; }");
                    html.AppendLine("        .print-btn { display: inline-block; background: #3498db; color: white; padding: 10px 20px; text-decoration: none; border-radius: 20px; margin: 5px; font-weight: bold; }");
                    html.AppendLine("        .page-break { page-break-before: always; }");
                    html.AppendLine("        @page {");
                    html.AppendLine("            size: A4;");
                    html.AppendLine("            margin: 1cm;");
                    html.AppendLine("        }");
                    html.AppendLine("    </style>");
                    html.AppendLine("</head>");
                    html.AppendLine("<body>");
                    html.AppendLine("    <div class='container'>");

                    // الهيدر الفارغ
                    html.AppendLine("        <div class='header'>");
                    html.AppendLine("            <!-- مساحة فارغة للترويسة الجاهزة -->");
                    html.AppendLine("        </div>");
                    html.AppendLine("        ");

                    // معلومات الشركة في المنتصف
                    html.AppendLine("        <div class='company-info'>");
                    html.AppendLine("            <div class='company-title'>عرض سعر</div>");
                    html.AppendLine("            <div class='company-subtitle'>السادة</div>");

                    // عرض اسم العميل بشكل أنيق إذا كان موجوداً
                    if (!string.IsNullOrEmpty(customerName))
                    {
                        html.AppendLine($"            <div class='customer-name'>📍 {customerName}</div>");
                    }
                    else
                    {
                        html.AppendLine("            <div class='customer-name'>📍 العميل</div>");
                    }

                    html.AppendLine("            <div class='company-date'>التاريخ: " + DateTime.Now.ToString("yyyy/MM/dd") + "</div>");
                    html.AppendLine("        </div>");
                    html.AppendLine("        ");

                    // باقي الكود يبقى كما هو...
                    html.AppendLine("        <table class='offer-table'>");
                    html.AppendLine("            <thead>");
                    html.AppendLine("                <tr>");
                    html.AppendLine("                    <th width='5%'>#</th>");
                    html.AppendLine("                    <th width='35%'>اسم المادة</th>");
                    html.AppendLine("                    <th width='10%'>الكمية</th>");
                    html.AppendLine("                    <th width='15%'>السعر</th>");
                    html.AppendLine("                    <th width='15%'>المنشأ</th>");
                    html.AppendLine("                    <th width='20%'>الإجمالي</th>");
                    html.AppendLine("                </tr>");
                    html.AppendLine("            </thead>");
                    html.AppendLine("            <tbody>");

                    decimal grandTotal = 0;
                    int rowCount = 0;
                    for (int i = 0; i < offerItems.Rows.Count; i++)
                    {
                        DataRow row = offerItems.Rows[i];
                        decimal total = Convert.ToDecimal(row["الإجمالي"]);
                        grandTotal += total;
                        rowCount++;

                        if (rowCount > 15 && i < offerItems.Rows.Count - 1)
                        {
                            html.AppendLine("        </tbody>");
                            html.AppendLine("        </table>");

                            // الفوتر في نهاية الصفحة الأولى
                            html.AppendLine("        <div class='footer'>");
                            html.AppendLine("            <div class='footer-title'>الملاحظات والشروط</div>");
                            html.AppendLine("            <div class='footer-content'>");
                            html.AppendLine("                <ul class='footer-list'>");
                            html.AppendLine("                    <li>الأسعار السابقة غير شاملة ضريبة المبيعات العامة.</li>");
                            html.AppendLine("                    <li>صلاحية العرض 30 يوم فقط.</li>");
                            html.AppendLine("                    <li>جميع البنود المذكورة متوفرة في مستودعات الشركة.</li>");
                            html.AppendLine("                </ul>");
                            html.AppendLine("            </div>");
                            html.AppendLine("        </div>");

                            html.AppendLine("        <div class='page-break'></div>");

                            // إعادة الهيدر الفارغ في الصفحة الثانية
                            html.AppendLine("        <div class='header'>");
                            html.AppendLine("            <!-- مساحة فارغة للترويسة الجاهزة -->");
                            html.AppendLine("        </div>");

                            // إعادة معلومات الشركة في الصفحة الثانية
                            html.AppendLine("        <div class='company-info'>");
                            html.AppendLine("            <div class='company-title'>عرض سعر - تابع</div>");
                            html.AppendLine("            <div class='company-subtitle'>السادة</div>");
                            if (!string.IsNullOrEmpty(customerName))
                            {
                                html.AppendLine($"            <div class='customer-name'>📍 {customerName}</div>");
                            }
                            else
                            {
                                html.AppendLine("            <div class='customer-name'>📍 العميل</div>");
                            }
                            html.AppendLine("            <div class='company-date'>التاريخ: " + DateTime.Now.ToString("yyyy/MM/dd") + "</div>");
                            html.AppendLine("        </div>");

                            html.AppendLine("        <table class='offer-table'>");
                            html.AppendLine("            <thead>");
                            html.AppendLine("                <tr>");
                            html.AppendLine("                    <th width='5%'>#</th>");
                            html.AppendLine("                    <th width='35%'>اسم المادة</th>");
                            html.AppendLine("                    <th width='10%'>الكمية</th>");
                            html.AppendLine("                    <th width='15%'>السعر</th>");
                            html.AppendLine("                    <th width='15%'>المنشأ</th>");
                            html.AppendLine("                    <th width='20%'>الإجمالي</th>");
                            html.AppendLine("                </tr>");
                            html.AppendLine("            </thead>");
                            html.AppendLine("            <tbody>");
                            rowCount = 0;
                        }

                        html.AppendLine("                <tr>");
                        html.AppendLine($"                    <td>{i + 1}</td>");
                        html.AppendLine($"                    <td style='text-align: right;'>{row["اسم المادة"]}</td>");
                        html.AppendLine($"                    <td>{Convert.ToDecimal(row["الكمية"]):N0}</td>");
                        html.AppendLine($"                    <td>{Convert.ToDecimal(row["السعر"]):N2} دينار</td>");
                        html.AppendLine($"                    <td>{row["المنشأ"]}</td>");
                        html.AppendLine($"                    <td style='font-weight: bold; color: #e74c3c;'>{total:N2} دينار</td>");
                        html.AppendLine("                </tr>");
                    }

                    html.AppendLine("            </tbody>");
                    html.AppendLine("        </table>");
                    html.AppendLine("        ");

                    // المجموع الكلي
                    html.AppendLine("        <div class='total-section'>");
                    html.AppendLine($"            💰 <strong>المجموع الكلي: {grandTotal:N2} دينار أردني</strong>");
                    html.AppendLine("        </div>");
                    html.AppendLine("        ");

                    // أزرار المشاركة (تظهر فقط على الشاشة)
                    html.AppendLine("        <div class='buttons'>");
                    html.AppendLine("            <a href='#' class='whatsapp-btn' onclick='shareOnWhatsApp()'>📱 مشاركة عبر واتساب</a>");
                    html.AppendLine("            <a href='#' class='print-btn' onclick='window.print()'>🖨️ طباعة العرض</a>");
                    html.AppendLine("        </div>");
                    html.AppendLine("        ");

                    // الفوتر بالشروط والملاحظات
                    html.AppendLine("        <div class='footer'>");
                    html.AppendLine("            <div class='footer-title'>الملاحظات والشروط</div>");
                    html.AppendLine("            <div class='footer-content'>");
                    html.AppendLine("                <ul class='footer-list'>");
                    html.AppendLine("                    <li><strong>الأسعار السابقة  شاملة ضريبة المبيعات العامة.</strong></li>");
                    html.AppendLine("                    <li><strong>صلاحية العرض 30 يوم فقط.</strong></li>");
                    html.AppendLine("                    <li><strong>جميع البنود المذكورة متوفرة في مستودعات الشركة.</strong></li>");
                    html.AppendLine("                    <li><strong>ترفق صورة من شهادات التحليل للمواد الكيماوية مع الفاتورة.</strong></li>");
                    html.AppendLine("                </ul>");
                    html.AppendLine("            </div>");
                    html.AppendLine("        </div>");
                    html.AppendLine("    </div>");
                    html.AppendLine("    ");
                    html.AppendLine("    <script>");
                    html.AppendLine("        function shareOnWhatsApp() {");
                    html.AppendLine("            const offerText = `عرض سعر\\n\\n");

                    foreach (DataRow row in offerItems.Rows)
                    {
                        html.AppendLine($"{row["اسم المادة"]} - {row["الكمية"]} × {Convert.ToDecimal(row["السعر"]):N2} = {Convert.ToDecimal(row["الإجمالي"]):N2} دينار\\n");
                    }

                    html.AppendLine($"\\nالمجموع الكلي: {grandTotal:N2} دينار`;");
                    html.AppendLine("            const encodedText = encodeURIComponent(offerText);");
                    html.AppendLine("            window.open('https://wa.me/?text=' + encodedText, '_blank');");
                    html.AppendLine("        }");
                    html.AppendLine("    </script>");
                    html.AppendLine("</body>");
                    html.AppendLine("</html>");

                    return html.ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"خطأ في إنشاء HTML: {ex.Message}");
                    return "<html><body><h1>خطأ في إنشاء العرض</h1></body></html>";
                }
           

        }

        private void SaveAndShowHTML(string htmlContent)
        {
            try
            {
                string filePath = Path.Combine(Path.GetTempPath(), $"PriceOffer_{DateTime.Now:yyyyMMdd_HHmmss}.html");
                File.WriteAllText(filePath, htmlContent, Encoding.UTF8);

                Process.Start(new ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });

                MessageBox.Show("تم إنشاء العرض بنجاح!", "تم",
                               MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في حفظ وعرض العرض: {ex.Message}", "خطأ",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShareOnWhatsApp()
        {
            try
            {
                StringBuilder message = new StringBuilder();
                message.AppendLine("📋 *عرض سعر*");
                message.AppendLine($"📅 التاريخ: {DateTime.Now:yyyy/MM/dd}");
                message.AppendLine("━━━━━━━━━━━━━━━━━━━━");

                decimal grandTotal = 0;
                foreach (DataRow row in offerItems.Rows)
                {
                    string product = row["اسم المادة"]?.ToString() ?? "";
                    decimal qty = row["الكمية"] != DBNull.Value ? Convert.ToDecimal(row["الكمية"]) : 0;
                    decimal price = row["السعر"] != DBNull.Value ? Convert.ToDecimal(row["السعر"]) : 0;
                    decimal total = row["الإجمالي"] != DBNull.Value ? Convert.ToDecimal(row["الإجمالي"]) : 0;
                    string origin = row["المنشأ"]?.ToString() ?? "";

                    message.AppendLine($"🔹 {product}");
                    message.AppendLine($"   الكمية: {qty:N0}");
                    message.AppendLine($"   السعر: {price:N2} دينار");
                    message.AppendLine($"   المنشأ: {origin}");
                    message.AppendLine($"   الإجمالي: {total:N2} دينار");
                    message.AppendLine("");

                    grandTotal += total;
                }

                message.AppendLine("━━━━━━━━━━━━━━━━━━━━");
                message.AppendLine($"💰 *المجموع الكلي: {grandTotal:N2} دينار*");
                message.AppendLine("");
                message.AppendLine("📞 للاستفسار: +962799812404");

                string encodedMessage = Uri.EscapeDataString(message.ToString());
                string whatsappUrl = $"https://wa.me/?text={encodedMessage}";

                Process.Start(new ProcessStartInfo
                {
                    FileName = whatsappUrl,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في المشاركة: {ex.Message}", "خطأ",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string ShowInputDialog(string text, string caption, string defaultValue = "")
        {
            try
            {
                Form prompt = new Form()
                {
                    Width = 400,
                    Height = 180,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    Text = caption,
                    StartPosition = FormStartPosition.CenterScreen,
                    MaximizeBox = false,
                    MinimizeBox = false
                };

                Label textLabel = new Label() { Left = 20, Top = 20, Text = text, Width = 350 };
                TextBox textBox = new TextBox() { Left = 20, Top = 50, Width = 350, Text = defaultValue };
                Button confirmation = new Button() { Text = "موافق", Left = 250, Width = 100, Top = 90, DialogResult = DialogResult.OK };
                Button cancel = new Button() { Text = "إلغاء", Left = 140, Width = 100, Top = 90, DialogResult = DialogResult.Cancel };

                confirmation.Click += (sender, e) => { prompt.Close(); };
                cancel.Click += (sender, e) => { prompt.Close(); };

                prompt.Controls.Add(textBox);
                prompt.Controls.Add(confirmation);
                prompt.Controls.Add(cancel);
                prompt.Controls.Add(textLabel);
                prompt.AcceptButton = confirmation;
                prompt.CancelButton = cancel;

                return prompt.ShowDialog() == DialogResult.OK ? textBox.Text : "";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في عرض نافذة الإدخال: {ex.Message}");
                return "";
            }
        }

        private void SaveOfferToDatabase()
        {
            try
            {
                if (db == null)
                {
                    MessageBox.Show("الاتصال بقاعدة البيانات غير متاح");
                    return;
                }

                string offerName = ShowInputDialog("أدخل اسم لحفظ العرض:", "حفظ العرض", $"عرض سعر {DateTime.Now:yyyyMMdd}");

                if (string.IsNullOrEmpty(offerName))
                    return;

                string offerData = DataTableToJson(offerItems);
                decimal totalAmount = CalculateTotalAmount();

                // تنظيف البيانات من الأحرف التي قد تسبب مشاكل في SQL
                string cleanOfferName = offerName.Replace("'", "''");
                string cleanOfferData = offerData.Replace("'", "''");

                string query = $@"
                    INSERT INTO SavedOffers (OfferName, OfferData, TotalAmount, CreatedDate) 
                    VALUES (N'{cleanOfferName}', N'{cleanOfferData}', {totalAmount}, GETDATE())";

                DataTable result = db.readData(query, "");

                if (result != null)
                {
                    MessageBox.Show("تم حفظ العرض بنجاح!", "تم",
                                   MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadSavedOffers();
                }
                else
                {
                    MessageBox.Show("حدث خطأ أثناء حفظ العرض", "خطأ",
                                   MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في حفظ العرض: {ex.Message}", "خطأ",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSavedOffers()
        {
            try
            {
                if (db == null)
                {
                    return;
                }

                string query = "SELECT OfferID, OfferName, TotalAmount, CreatedDate FROM SavedOffers ORDER BY CreatedDate DESC";
                DataTable dt = db.readData(query, "");

                if (dt != null && dt.Rows.Count > 0)
                {
                    if (cmbSavedOffers != null)
                    {
                        cmbSavedOffers.DataSource = dt;
                        cmbSavedOffers.DisplayMember = "OfferName";
                        cmbSavedOffers.ValueMember = "OfferID";
                        cmbSavedOffers.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ملاحظة: لا توجد عروض محفوظة أو جدول غير موجود - " + ex.Message);
            }
        }

        private void LoadSavedOffersDialog()
        {
            try
            {
                if (db == null)
                {
                    MessageBox.Show("الاتصال بقاعدة البيانات غير متاح");
                    return;
                }

                string query = "SELECT OfferID, OfferName, TotalAmount, CreatedDate FROM SavedOffers ORDER BY CreatedDate DESC";
                DataTable dt = db.readData(query, "");

                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("لا توجد عروض محفوظة", "معلومات",
                                   MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (Form selectForm = new Form())
                {
                    selectForm.Text = "اختر عرضاً محفوظاً";
                    selectForm.Size = new Size(500, 400);
                    selectForm.StartPosition = FormStartPosition.CenterScreen;
                    selectForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                    selectForm.MaximizeBox = false;
                    selectForm.MinimizeBox = false;

                    Label label = new Label()
                    {
                        Text = "اختر العرض الذي تريد تحميله:",
                        Location = new Point(20, 20),
                        Width = 450,
                        Font = new Font("Tahoma", 10, FontStyle.Bold)
                    };

                    DataGridView dgv = new DataGridView
                    {
                        Location = new Point(20, 50),
                        Size = new Size(440, 250),
                        ReadOnly = true,
                        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                        DataSource = dt,
                        Font = new Font("Tahoma", 9)
                    };

                    if (dgv.Columns.Contains("OfferID")) dgv.Columns["OfferID"].Visible = false;
                    if (dgv.Columns.Contains("OfferName"))
                    {
                        dgv.Columns["OfferName"].HeaderText = "اسم العرض";
                        dgv.Columns["OfferName"].Width = 200;
                    }
                    if (dgv.Columns.Contains("TotalAmount"))
                    {
                        dgv.Columns["TotalAmount"].HeaderText = "المجموع";
                        dgv.Columns["TotalAmount"].Width = 100;
                    }
                    if (dgv.Columns.Contains("CreatedDate"))
                    {
                        dgv.Columns["CreatedDate"].HeaderText = "تاريخ الإنشاء";
                        dgv.Columns["CreatedDate"].Width = 120;
                    }

                    Button btnSelect = new Button()
                    {
                        Text = "تحميل",
                        Size = new Size(100, 35),
                        Location = new Point(180, 310),
                        Font = new Font("Tahoma", 10)
                    };

                    Button btnCancel = new Button()
                    {
                        Text = "إلغاء",
                        Size = new Size(100, 35),
                        Location = new Point(290, 310),
                        Font = new Font("Tahoma", 10)
                    };

                    btnSelect.Click += (s, e) =>
                    {
                        if (dgv.CurrentRow != null && dgv.CurrentRow.Index >= 0)
                        {
                            if (dgv.CurrentRow.Cells["OfferID"] != null && dgv.CurrentRow.Cells["OfferID"].Value != null)
                            {
                                int offerId = Convert.ToInt32(dgv.CurrentRow.Cells["OfferID"].Value);
                                LoadOfferFromDatabase(offerId);
                                selectForm.DialogResult = DialogResult.OK;
                                selectForm.Close();
                            }
                        }
                        else
                        {
                            MessageBox.Show("يرجى اختيار عرض من القائمة", "تحذير",
                                           MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    };

                    btnCancel.Click += (s, e) =>
                    {
                        selectForm.DialogResult = DialogResult.Cancel;
                        selectForm.Close();
                    };

                    dgv.CellDoubleClick += (s, e) =>
                    {
                        if (e.RowIndex >= 0 && dgv.Rows[e.RowIndex].Cells["OfferID"] != null && dgv.Rows[e.RowIndex].Cells["OfferID"].Value != null)
                        {
                            int offerId = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["OfferID"].Value);
                            LoadOfferFromDatabase(offerId);
                            selectForm.DialogResult = DialogResult.OK;
                            selectForm.Close();
                        }
                    };

                    selectForm.Controls.Add(label);
                    selectForm.Controls.Add(dgv);
                    selectForm.Controls.Add(btnSelect);
                    selectForm.Controls.Add(btnCancel);

                    selectForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل العروض: {ex.Message}", "خطأ",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadOfferFromDatabase(int offerId)
        {
            try
            {
                if (db == null)
                {
                    MessageBox.Show("الاتصال بقاعدة البيانات غير متاح");
                    return;
                }

                string query = $"SELECT OfferData FROM SavedOffers WHERE OfferID = {offerId}";
                DataTable dt = db.readData(query, "");

                if (dt != null && dt.Rows.Count > 0)
                {
                    if (dt.Rows[0]["OfferData"] != null && dt.Rows[0]["OfferData"] != DBNull.Value)
                    {
                        string offerData = dt.Rows[0]["OfferData"].ToString();

                        if (!string.IsNullOrEmpty(offerData))
                        {
                            offerItems = JsonToDataTable(offerData);
                            if (dgvOffer != null)
                            {
                                dgvOffer.DataSource = offerItems;
                            }
                            CalculateTotal();

                            MessageBox.Show("تم تحميل العرض بنجاح!", "تم",
                                           MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("البيانات المحفوظة فارغة", "خطأ",
                                           MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("لم يتم العثور على العرض المطلوب", "خطأ",
                                   MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل العرض: {ex.Message}", "خطأ",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteSavedOffer()
        {
            try
            {
                if (db == null)
                {
                    MessageBox.Show("الاتصال بقاعدة البيانات غير متاح");
                    return;
                }

                string query = "SELECT OfferID, OfferName FROM SavedOffers ORDER BY CreatedDate DESC";
                DataTable dt = db.readData(query, "");

                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("لا توجد عروض محفوظة", "معلومات");
                    return;
                }

                using (Form deleteForm = new Form())
                {
                    deleteForm.Text = "حذف عرض محفوظ";
                    deleteForm.Size = new Size(400, 300);
                    deleteForm.StartPosition = FormStartPosition.CenterScreen;

                    ListBox listBox = new ListBox()
                    {
                        Location = new Point(20, 20),
                        Size = new Size(340, 180),
                        DataSource = dt,
                        DisplayMember = "OfferName",
                        ValueMember = "OfferID"
                    };

                    Button btnDelete = new Button() { Text = "حذف المحدد", Location = new Point(120, 210), Size = new Size(100, 30) };
                    Button btnCancel = new Button() { Text = "إلغاء", Location = new Point(230, 210), Size = new Size(100, 30) };

                    btnDelete.Click += (s, e2) =>
                    {
                        if (listBox.SelectedValue != null)
                        {
                            int offerId = (int)listBox.SelectedValue;
                            if (MessageBox.Show("هل أنت متأكد من حذف هذا العرض؟", "تأكيد الحذف",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                            {
                                string deleteQuery = $"DELETE FROM SavedOffers WHERE OfferID = {offerId}";
                                db.readData(deleteQuery, "");
                                MessageBox.Show("تم حذف العرض بنجاح", "تم");
                                deleteForm.Close();
                                LoadSavedOffers();
                            }
                        }
                    };

                    btnCancel.Click += (s, e2) => deleteForm.Close();

                    deleteForm.Controls.Add(listBox);
                    deleteForm.Controls.Add(btnDelete);
                    deleteForm.Controls.Add(btnCancel);
                    deleteForm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في حذف العرض: {ex.Message}");
            }
        }

        private string DataTableToJson(DataTable dt)
        {
            try
            {
                var list = new List<Dictionary<string, object>>();

                foreach (DataRow row in dt.Rows)
                {
                    var dict = new Dictionary<string, object>();

                    foreach (DataColumn col in dt.Columns)
                    {
                        dict[col.ColumnName] = row[col] == DBNull.Value ? null : row[col];
                    }

                    list.Add(dict);
                }

                return System.Text.Json.JsonSerializer.Serialize(list, new System.Text.Json.JsonSerializerOptions
                {
                    WriteIndented = false,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحويل البيانات: {ex.Message}");
                return "[]";
            }
        }

        private DataTable JsonToDataTable(string json)
        {
            DataTable dt = new DataTable();

            try
            {
                dt.Columns.Add("اسم المادة", typeof(string));
                dt.Columns.Add("الكمية", typeof(decimal));
                dt.Columns.Add("السعر", typeof(decimal));
                dt.Columns.Add("الإجمالي", typeof(decimal));
                dt.Columns.Add("المنشأ", typeof(string));

                if (!string.IsNullOrEmpty(json) && json != "[]")
                {
                    var list = System.Text.Json.JsonSerializer.Deserialize<List<Dictionary<string, object>>>(json);

                    if (list != null)
                    {
                        foreach (var item in list)
                        {
                            string name = item.ContainsKey("اسم المادة") ? item["اسم المادة"]?.ToString() ?? "" : "";
                            decimal qty = item.ContainsKey("الكمية") && item["الكمية"] != null ? Convert.ToDecimal(item["الكمية"]) : 0m;
                            decimal price = item.ContainsKey("السعر") && item["السعر"] != null ? Convert.ToDecimal(item["السعر"]) : 0m;
                            decimal total = item.ContainsKey("الإجمالي") && item["الإجمالي"] != null ? Convert.ToDecimal(item["الإجمالي"]) : 0m;
                            string origin = item.ContainsKey("المنشأ") ? item["المنشأ"]?.ToString() ?? "" : "";

                            dt.Rows.Add(name, qty, price, total, origin);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحويل JSON: {ex.Message}");
            }

            return dt;
        }

        private decimal CalculateTotalAmount()
        {
            decimal total = 0;
            foreach (DataRow row in offerItems.Rows)
            {
                if (row["الإجمالي"] != DBNull.Value)
                {
                    total += Convert.ToDecimal(row["الإجمالي"]);
                }
            }
            return total;
        }

        private void cbxmoard_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    // استخدام متغير مؤقت للبحث
                    DataTable searchTable = db.readData("SELECT Kol_ID, Kol_Name FROM Kolhom WHERE Kol_Name like N'%" + cbxmoard.Text + "%'", "");

                    if (searchTable.Rows.Count == 0)
                    {
                        MessageBox.Show("اسم المورد غير صحيح", "تأكيد");
                        cbxmoard.Focus();
                        return;
                    }
                    else if (searchTable.Rows.Count == 1)
                    {
                        // نتيجة واحدة - اختيارها مباشرة
                        cbxmoard.Text = searchTable.Rows[0]["Kol_Name"].ToString();

                        // تحديث الـ SelectedValue
                        foreach (DataRowView item in cbxmoard.Items)
                        {
                            if (item["Kol_Name"].ToString() == cbxmoard.Text)
                            {
                                cbxmoard.SelectedItem = item;
                                break;
                            }
                        }
                    }
                    else
                    {
                        // نتائج متعددة - فتح شاشة البحث
                        frm_Namesearsh frm = new frm_Namesearsh();
                        frm.txt_searsh.Text = cbxmoard.Text;
                        frm.ShowDialog();

                        if (frm.isok == true && frm.dgvsearsh?.CurrentRow != null)
                        {
                            string selectedName = frm.dgvsearsh.CurrentRow.Cells[0].Value?.ToString();
                            if (!string.IsNullOrEmpty(selectedName))
                            {
                                cbxmoard.Text = selectedName;

                                // تحديث الـ SelectedValue
                                foreach (DataRowView item in cbxmoard.Items)
                                {
                                    if (item["Kol_Name"].ToString() == selectedName)
                                    {
                                        cbxmoard.SelectedItem = item;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"خطأ في البحث عن المورد: {ex.Message}");
                }
            }

        }
    }
}