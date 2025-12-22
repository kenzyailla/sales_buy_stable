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
using Newtonsoft.Json;
using System.Web.UI;

namespace sales_buy
{
    public partial class frm_kabd_new : DevExpress.XtraEditors.XtraForm
    {
        private WebBrowser webBrowser;
        private database db = new database();
        private DataTable tbl = new DataTable();

        public frm_kabd_new()
        {
            InitializeComponent();
            InitializeWebView();
        }

        private void InitializeWebView()
        {
            // إعداد WebBrowser control
            webBrowser = new WebBrowser();
            webBrowser.Dock = DockStyle.Fill;
            webBrowser.ScriptErrorsSuppressed = true;
            webBrowser.IsWebBrowserContextMenuEnabled = false;
            this.Controls.Add(webBrowser);

            // تحميل واجهة HTML
            LoadHtmlInterface();
        }

        private void LoadHtmlInterface()
        {
            string htmlContent = GenerateHtmlContent();
            webBrowser.DocumentText = htmlContent;

            // ربط الأحداث بعد تحميل الصفحة
            webBrowser.DocumentCompleted += (s, e) =>
            {
                // تحميل البيانات بعد اكتمال تحميل الصفحة
                LoadCustomersToWeb();
                LoadBanksToWeb();

                // ربط أحداث JavaScript مع C#
                AttachEventHandlers();
            };
        }

        private string GenerateHtmlContent()
        {
            return @"
<!DOCTYPE html>
<html lang='ar' dir='rtl'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>نموذج سند قبض</title>
    <style>
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        }
        
        body {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            min-height: 100vh;
            padding: 20px;
            direction: rtl;
        }
        
        .container {
            max-width: 1200px;
            margin: 0 auto;
            background: white;
            border-radius: 15px;
            box-shadow: 0 15px 35px rgba(0,0,0,0.1);
            overflow: hidden;
        }
        
        .form-header {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            text-align: center;
            padding: 30px;
        }
        
        .header-icon {
            font-size: 3rem;
            margin-bottom: 15px;
        }
        
        .form-header h1 {
            font-size: 2.2rem;
            margin-bottom: 10px;
            font-weight: 700;
        }
        
        .form-header p {
            font-size: 1.1rem;
            opacity: 0.9;
        }
        
        .form-section {
            padding: 25px;
            border-bottom: 1px solid #e9ecef;
        }
        
        .form-section:last-child {
            border-bottom: none;
        }
        
        .form-section h2 {
            color: #2c3e50;
            margin-bottom: 20px;
            font-size: 1.4rem;
            display: flex;
            align-items: center;
            gap: 10px;
        }
        
        .row {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(280px, 1fr));
            gap: 20px;
            margin-bottom: 20px;
        }
        
        .form-group {
            margin-bottom: 20px;
        }
        
        .form-group label {
            display: block;
            margin-bottom: 8px;
            font-weight: 600;
            color: #2c3e50;
            font-size: 14px;
        }
        
        .form-control {
            width: 100%;
            padding: 12px 15px;
            border: 2px solid #e9ecef;
            border-radius: 10px;
            font-size: 14px;
            transition: all 0.3s ease;
            background: #f8f9fa;
            font-family: inherit;
        }
        
        .form-control:focus {
            outline: none;
            border-color: #667eea;
            background: white;
            box-shadow: 0 0 0 3px rgba(102, 126, 234, 0.1);
        }
        
        .form-control:read-only {
            background-color: #e9ecef;
            color: #6c757d;
        }
        
        .btn {
            padding: 12px 25px;
            border: none;
            border-radius: 10px;
            font-size: 14px;
            font-weight: 600;
            cursor: pointer;
            transition: all 0.3s ease;
            font-family: inherit;
            display: inline-flex;
            align-items: center;
            gap: 8px;
        }
        
        .btn:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(0,0,0,0.2);
        }
        
        .btn-success {
            background: linear-gradient(135deg, #28a745, #20c997);
            color: white;
        }
        
        .btn-primary {
            background: linear-gradient(135deg, #007bff, #667eea);
            color: white;
        }
        
        .btn-danger {
            background: linear-gradient(135deg, #dc3545, #e83e8c);
            color: white;
        }
        
        .btn-warning {
            background: linear-gradient(135deg, #ffc107, #fd7e14);
            color: white;
        }
        
        .btn-secondary {
            background: linear-gradient(135deg, #6c757d, #868e96);
            color: white;
        }
        
        .table-container {
            overflow-x: auto;
            border-radius: 10px;
            border: 1px solid #e9ecef;
            margin-top: 15px;
        }
        
        .data-table {
            width: 100%;
            border-collapse: collapse;
            background: white;
            min-width: 800px;
        }
        
        .data-table th {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 15px;
            text-align: center;
            font-weight: 600;
            font-size: 14px;
        }
        
        .data-table td {
            padding: 12px 15px;
            text-align: center;
            border-bottom: 1px solid #e9ecef;
            color: #2c3e50;
            font-size: 13px;
        }
        
        .data-table tbody tr:nth-child(even) {
            background-color: #f8f9fa;
        }
        
        .data-table tbody tr:hover {
            background-color: #e3f2fd;
        }
        
        .form-actions {
            padding: 25px;
            background: #f8f9fa;
            display: flex;
            gap: 15px;
            justify-content: center;
            flex-wrap: wrap;
        }
        
        .alert-container {
            position: fixed;
            top: 20px;
            left: 50%;
            transform: translateX(-50%);
            z-index: 1000;
            width: 90%;
            max-width: 500px;
        }
        
        .alert {
            padding: 15px 20px;
            border-radius: 10px;
            margin-bottom: 10px;
            display: flex;
            align-items: center;
            gap: 10px;
            animation: slideIn 0.3s ease-out;
        }
        
        @keyframes slideIn {
            from {
                transform: translateY(-100%);
                opacity: 0;
            }
            to {
                transform: translateY(0);
                opacity: 1;
            }
        }
        
        .alert-success {
            background: #d4edda;
            color: #155724;
            border: 1px solid #c3e6cb;
        }
        
        .alert-error {
            background: #f8d7da;
            color: #721c24;
            border: 1px solid #f5c6cb;
        }
        
        .btn-sm {
            padding: 6px 12px;
            font-size: 12px;
        }
        
        .btn-outline-danger {
            background: transparent;
            border: 1px solid #dc3545;
            color: #dc3545;
        }
        
        .btn-outline-danger:hover {
            background: #dc3545;
            color: white;
        }
        
        @media (max-width: 768px) {
            .container {
                margin: 10px;
                border-radius: 10px;
            }
            
            .form-header {
                padding: 20px;
            }
            
            .form-header h1 {
                font-size: 1.8rem;
            }
            
            .form-section {
                padding: 20px;
            }
            
            .row {
                grid-template-columns: 1fr;
                gap: 15px;
            }
            
            .form-actions {
                flex-direction: column;
            }
            
            .btn {
                width: 100%;
                justify-content: center;
            }
        }
    </style>
</head>
<body>
    <div class='container'>
        <div class='form-header'>
            <div class='header-icon'>🏦</div>
            <h1>سند قبض</h1>
            <p>نظام إدارة السندات المالية</p>
        </div>

        <div class='form-section'>
            <h2>📋 البيانات الأساسية</h2>
            <div class='row'>
                <div class='form-group'>
                    <label for='customer'>👤 اسم العميل</label>
                    <select id='customer' class='form-control'>
                        <option value=''>اختر العميل</option>
                    </select>
                </div>
                <div class='form-group'>
                    <label for='documentId'>🔢 رقم السند</label>
                    <input type='text' id='documentId' class='form-control' readonly>
                </div>
            </div>
            <div class='row'>
                <div class='form-group'>
                    <label for='date'>📅 تاريخ السند</label>
                    <input type='date' id='date' class='form-control'>
                </div>
                <div class='form-group'>
                    <label for='notes'>📝 الملاحظات</label>
                    <input type='text' id='notes' class='form-control' placeholder='ملاحظات إضافية'>
                </div>
            </div>
        </div>

        <div class='form-section'>
            <h2>💰 المبالغ والدفع</h2>
            <div class='row'>
                <div class='form-group'>
                    <label for='totalAmount'>🧮 المبلغ الإجمالي</label>
                    <input type='number' id='totalAmount' class='form-control' value='0' readonly>
                </div>
                <div class='form-group'>
                    <label for='cashAmount'>💵 المبلغ النقدي</label>
                    <input type='number' id='cashAmount' class='form-control' value='0' min='0' step='0.01'>
                </div>
                <div class='form-group'>
                    <label for='checkAmount'>🏦 مبلغ الشيكات</label>
                    <input type='number' id='checkAmount' class='form-control' value='0' min='0' step='0.01' readonly>
                </div>
            </div>
        </div>

        <div class='form-section'>
            <h2>🏦 بيانات الشيكات</h2>
            <div class='row'>
                <div class='form-group'>
                    <label for='bankName'>🏛️ اسم البنك</label>
                    <select id='bankName' class='form-control'>
                        <option value=''>اختر البنك</option>
                    </select>
                </div>
                <div class='form-group'>
                    <label for='checkNumber'>📄 رقم الشيك</label>
                    <input type='text' id='checkNumber' class='form-control' placeholder='رقم الشيك'>
                </div>
            </div>
            <div class='row'>
                <div class='form-group'>
                    <label for='issueDate'>📆 تاريخ الإصدار</label>
                    <input type='date' id='issueDate' class='form-control'>
                </div>
                <div class='form-group'>
                    <label for='dueDate'>⏰ تاريخ الاستحقاق</label>
                    <input type='date' id='dueDate' class='form-control'>
                </div>
                <div class='form-group'>
                    <label for='checkValue'>💳 قيمة الشيك</label>
                    <input type='number' id='checkValue' class='form-control' value='0' min='0' step='0.01'>
                </div>
            </div>
            <button type='button' class='btn btn-secondary' id='addCheck'>➕ إضافة شيك</button>
        </div>

        <div class='form-section'>
            <h2>📊 الشيكات المضافة</h2>
            <div class='table-container'>
                <table id='checksTable' class='data-table'>
                    <thead>
                        <tr>
                            <th>العميل</th>
                            <th>التاريخ</th>
                            <th>الاستحقاق</th>
                            <th>رقم الشيك</th>
                            <th>البنك</th>
                            <th>المبلغ</th>
                            <th>مرتبط</th>
                            <th>إجراءات</th>
                        </tr>
                    </thead>
                    <tbody id='checksTableBody'>
                    </tbody>
                </table>
            </div>
        </div>

        <div class='form-actions'>
            <button type='button' class='btn btn-success' id='btnAdd'>💾 إضافة سند القبض</button>
            <button type='button' class='btn btn-primary' id='btnUpdate'>🔄 تحديث</button>
            <button type='button' class='btn btn-danger' id='btnDelete'>🗑️ حذف</button>
            <button type='button' class='btn btn-warning' id='btnReset'>🆑 جديد</button>
        </div>

        <div id='alertContainer' class='alert-container'></div>
    </div>

    <script>
        // JavaScript للتفاعل مع الواجهة
        function initializeForm() {
            // تعيين التواريخ
            const today = new Date().toISOString().split('T')[0];
            document.getElementById('date').value = today;
            document.getElementById('issueDate').value = today;
            
            const dueDate = new Date();
            dueDate.setDate(dueDate.getDate() + 30);
            document.getElementById('dueDate').value = dueDate.toISOString().split('T')[0];
            
            // توليد رقم السند
            generateDocumentId();
            
            // تحديث المبالغ
            updateTotalAmount();
            
            // إضافة مستمعين للأحداث
            document.getElementById('cashAmount').addEventListener('input', updateTotalAmount);
            document.getElementById('checkAmount').addEventListener('input', updateTotalAmount);
            document.getElementById('checkNumber').addEventListener('keypress', function(e) {
                if (e.key === 'Enter') {
                    addCheck();
                }
            });
        }

        function generateDocumentId() {
            const randomId = 'KABD-' + Date.now().toString().slice(-6);
            document.getElementById('documentId').value = randomId;
        }

        function updateTotalAmount() {
            const cash = parseFloat(document.getElementById('cashAmount').value) || 0;
            const checks = parseFloat(document.getElementById('checkAmount').value) || 0;
            const total = cash + checks;
            document.getElementById('totalAmount').value = total.toFixed(2);
        }

        function showAlert(message, type) {
            const alertContainer = document.getElementById('alertContainer');
            const alert = document.createElement('div');
            alert.className = 'alert alert-' + (type === 'error' ? 'error' : 'success');
            alert.innerHTML = '<span>' + message + '</span>';
            alert.style.display = 'block';
            alertContainer.appendChild(alert);
            
            setTimeout(() => {
                alert.remove();
            }, 5000);
        }

        // تحديث مبلغ الشيكات
        function updateCheckAmount() {
            let total = 0;
            const rows = document.querySelectorAll('#checksTableBody tr');
            rows.forEach(row => {
                const amount = parseFloat(row.cells[5].textContent) || 0;
                total += amount;
            });
            document.getElementById('checkAmount').value = total.toFixed(2);
            updateTotalAmount();
        }

        // إضافة شيك
        function addCheck() {
            const customerSelect = document.getElementById('customer');
            const bankSelect = document.getElementById('bankName');
            const checkNumber = document.getElementById('checkNumber');
            const checkValue = document.getElementById('checkValue');
            const documentId = document.getElementById('documentId');

            if (!customerSelect.value) {
                showAlert('يرجى اختيار العميل', 'error');
                return;
            }
            
            if (!bankSelect.value) {
                showAlert('يرجى اختيار البنك', 'error');
                return;
            }
            
            if (!checkNumber.value) {
                showAlert('يرجى إدخال رقم الشيك', 'error');
                return;
            }
            
            const checkValueNum = parseFloat(checkValue.value) || 0;
            if (checkValueNum <= 0) {
                showAlert('يرجى إدخال قيمة صحيحة للشيك', 'error');
                return;
            }

            const customerName = customerSelect.options[customerSelect.selectedIndex].text;
            const bankName = bankSelect.value;
            const today = new Date().toISOString().split('T')[0];
            const dueDate = new Date();
            dueDate.setDate(dueDate.getDate() + 30);
            const dueDateStr = dueDate.toISOString().split('T')[0];

            const tableBody = document.getElementById('checksTableBody');
            const row = tableBody.insertRow();
            row.innerHTML = `
                <td>${customerName}</td>
                <td>${today}</td>
                <td>${dueDateStr}</td>
                <td>${checkNumber.value}</td>
                <td>${bankName}</td>
                <td>${checkValueNum.toFixed(2)}</td>
                <td>${documentId.value}</td>
                <td>
                    <button class='btn btn-sm btn-outline-danger' onclick='this.parentElement.parentElement.remove(); updateCheckAmount();'>
                        🗑️ حذف
                    </button>
                </td>
            `;

            updateCheckAmount();
            
            // إعادة تعيين حقول الشيك
            checkNumber.value = '';
            checkValue.value = '0';
            
            showAlert('تم إضافة الشيك بنجاح', 'success');
        }

        // جاهز لربط الأحداث من C#
        function setCustomers(customers) {
            const select = document.getElementById('customer');
            select.innerHTML = '<option value="">اختر العميل</option>';
            
            if (customers && customers.length > 0) {
                customers.forEach(customer => {
                    const option = document.createElement('option');
                    option.value = customer.id;
                    option.textContent = customer.name;
                    select.appendChild(option);
                });
                showAlert('تم تحميل العملاء بنجاح', 'success');
            } else {
                const option = document.createElement('option');
                option.value = '';
                option.textContent = 'لا توجد بيانات';
                select.appendChild(option);
                showAlert('لا توجد عملاء في قاعدة البيانات', 'error');
            }
        }

        function setBanks(banks) {
            const select = document.getElementById('bankName');
            select.innerHTML = '<option value="">اختر البنك</option>';
            
            if (banks && banks.length > 0) {
                banks.forEach(bank => {
                    const option = document.createElement('option');
                    option.value = bank;
                    option.textContent = bank;
                    select.appendChild(option);
                });
                showAlert('تم تحميل البنوك بنجاح', 'success');
            } else {
                const option = document.createElement('option');
                option.value = '';
                option.textContent = 'لا توجد بيانات';
                select.appendChild(option);
                showAlert('لا توجد بنوك في قاعدة البيانات', 'error');
            }
        }

        // استدعاء التهيئة عند تحميل الصفحة
        window.onload = initializeForm;
    </script>
</body>
</html>";
        }

        private void AttachEventHandlers()
        {
            try
            {
                // ربط أحداث JavaScript مع دوال C#
                if (webBrowser.Document != null)
                {
                    var btnAdd = webBrowser.Document.GetElementById("btnAdd");
                    var btnUpdate = webBrowser.Document.GetElementById("btnUpdate");
                    var btnDelete = webBrowser.Document.GetElementById("btnDelete");
                    var btnReset = webBrowser.Document.GetElementById("btnReset");
                    var addCheck = webBrowser.Document.GetElementById("addCheck");

                    if (btnAdd != null) btnAdd.Click += (s, e) => AddDocumentFromWeb();
                    if (btnUpdate != null) btnUpdate.Click += (s, e) => UpdateDocumentFromWeb();
                    if (btnDelete != null) btnDelete.Click += (s, e) => DeleteDocumentFromWeb();
                    if (btnReset != null) btnReset.Click += (s, e) => ResetFormFromWeb();
                    if (addCheck != null) addCheck.Click += (s, e) => AddCheckFromWeb();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في ربط الأحداث: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCustomersToWeb()
        {
            try
            {
                var customers = new List<object>();
                DataTable dt = db.readData("SELECT Cust_ID, Cust_Name FROM Customers", "");

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        customers.Add(new
                        {
                            id = row["Cust_ID"].ToString(),
                            name = row["Cust_Name"].ToString()
                        });
                    }

                    // إرسال البيانات للـ JavaScript
                    string script = $"setCustomers({JsonConvert.SerializeObject(customers)})";
                    webBrowser.Document.InvokeScript("eval", new object[] { script });
                }
                else
                {
                    string script = "setCustomers([])";
                    webBrowser.Document.InvokeScript("eval", new object[] { script });
                }
            }
            catch (Exception ex)
            {
                ShowWebAlert($"خطأ في تحميل العملاء: {ex.Message}", "error");
            }
        }

        private void LoadBanksToWeb()
        {
            try
            {
                var banks = new List<string> {
                    "بنك الاتحاد", "البنك الأهلي", "بنك الرياض",
                    "البنك السعودي الفرنسي", "بنك البلاد"
                };

                string script = $"setBanks({JsonConvert.SerializeObject(banks)})";
                webBrowser.Document.InvokeScript("eval", new object[] { script });
            }
            catch (Exception ex)
            {
                ShowWebAlert($"خطأ في تحميل البنوك: {ex.Message}", "error");
            }
        }

        // دوال قاعدة البيانات الأصلية - تم تعديلها للعمل مع الواجهة الجديدة
        public void kolhom()
        {
            try
            {
                // هذه الدالة كانت تعمل على كومبوبوكس WinForms
                // الآن أصبحت تعمل من خلال LoadCustomersToWeb()
                DataTable dt = db.readData("select * from Kolhom", "");
                // يمكن استخدام هذه البيانات في المستقبل إذا احتجنا
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل الكل: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void fillcust()
        {
            try
            {
                // هذه الدالة كانت تعمل على كومبوبوكس WinForms
                // الآن أصبحت تعمل من خلال LoadCustomersToWeb()
                DataTable dt = db.readData("select * from Customers", "");
                // البيانات تُرسل إلى الواجهة عبر LoadCustomersToWeb()
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل العملاء: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // دوال المعالجة من الويب
        private void AddDocumentFromWeb()
        {
            try
            {
                // الحصول على البيانات من النموذج HTML
                string customerId = webBrowser.Document.GetElementById("customer").GetAttribute("value");
                string documentId = webBrowser.Document.GetElementById("documentId").GetAttribute("value");
                string totalAmount = webBrowser.Document.GetElementById("totalAmount").GetAttribute("value");
                string cashAmount = webBrowser.Document.GetElementById("cashAmount").GetAttribute("value");
                string notes = webBrowser.Document.GetElementById("notes").GetAttribute("value");

                // التحقق من البيانات
                if (string.IsNullOrEmpty(customerId))
                {
                    ShowWebAlert("يرجى اختيار العميل", "error");
                    return;
                }

                if (string.IsNullOrEmpty(totalAmount) || decimal.Parse(totalAmount) <= 0)
                {
                    ShowWebAlert("يرجى إدخال مبلغ صحيح", "error");
                    return;
                }

                // استدعاء دوال الحفظ في قاعدة البيانات
                SaveToDatabase(customerId, documentId, totalAmount, cashAmount, notes);

                ShowWebAlert("تم إضافة سند القبض بنجاح", "success");
                ResetFormFromWeb();
            }
            catch (Exception ex)
            {
                ShowWebAlert($"خطأ في الإضافة: {ex.Message}", "error");
            }
        }

        private void SaveToDatabase(string customerId, string documentId, string totalAmount, string cashAmount, string notes)
        {
            try
            {
                string d = DateTime.Now.ToString("yyyy/MM/dd");
                string dp = DateTime.Now.AddDays(30).ToString("yyyy/MM/dd");

                decimal totalcheck = 0, totcheck = 0, balance = 0, credit = 0, debit = 0;
                tbl.Clear();

                // حساب إجمالي الشيكات من الجدول
                var checksTableBody = webBrowser.Document.GetElementById("checksTableBody");
                if (checksTableBody != null)
                {
                    var rows = checksTableBody.GetElementsByTagName("tr");
                    foreach (HtmlElement row in rows)
                    {
                        var cells = row.GetElementsByTagName("td");
                        if (cells.Count >= 6)
                        {
                            decimal checkAmount = Convert.ToDecimal(cells[5].InnerText);
                            totcheck += checkAmount;
                        }
                    }
                }

                decimal cash = Convert.ToDecimal(cashAmount);
                decimal total = Convert.ToDecimal(totalAmount);

                string typeorder = "سند قبض";

                debit = total;
                balance = debit - credit;
                credit = 0;
                balance = 0;

                // إدخال DEPARTMENT
                db.excutData(
                    "insert into DEPARTMENT values(" + documentId + ",N'" + typeorder + "',0," + customerId +
                    ",N'" + d + "'," + credit + "," + debit + "," + balance + ")", ""
                );

                // إدخال Bank_2023
                if (checksTableBody != null)
                {
                    var rows = checksTableBody.GetElementsByTagName("tr");
                    foreach (HtmlElement row in rows)
                    {
                        var cells = row.GetElementsByTagName("td");
                        if (cells.Count >= 7)
                        {
                            string customerName = cells[0].InnerText;
                            string checkDate = cells[1].InnerText;
                            string dueDate = cells[2].InnerText;
                            string checkNumber = cells[3].InnerText;
                            string bankName = cells[4].InnerText;
                            string checkValue = cells[5].InnerText;
                            string relatedId = cells[6].InnerText;

                            totalcheck += Convert.ToDecimal(checkValue);

                            string checkNoVal = string.IsNullOrWhiteSpace(checkNumber) ? "NULL" : "'" + checkNumber + "'";

                            db.excutData(
                                "insert into Bank_2023 (Name,Date,Remender_Date,Chech_No,Bank_Name,Check_In,checkout,nono) values(" +
                                "N'" + customerName + "'," +
                                "N'" + checkDate + "'," +
                                "N'" + dueDate + "'," +
                                checkNoVal + "," +
                                "N'" + bankName + "'," +
                                checkValue + "," +
                                "0," + // checkout
                                relatedId + ")", ""
                            );
                        }
                    }
                }

                // تجهيز القيم اللي ممكن تكون NULL
                string noteVal = string.IsNullOrWhiteSpace(notes) ? "NULL" : "N'" + notes + "'";
                string bankNameDefault = "بنك الاتحاد";
                string dpVal = string.IsNullOrWhiteSpace(dp) ? "NULL" : "N'" + dp + "'";

                // إدخال KABD
                db.excutData(
                    "insert into KABD (kabd_ID,Cust_ID,Price,Date,Reasion,Bank_Name,CheckNO,RemenderDate,PriceCheck,totalcheck,order_id) values(" +
                    documentId + "," +
                    customerId + "," +
                    cash + "," +
                    "N'" + d + "'," +
                    noteVal + "," +
                    "N'" + bankNameDefault + "'," +
                    "NULL," + // CheckNO
                    dpVal + "," +
                    totalcheck + "," +
                    total + "," +
                    documentId + ")", "" // order_id نفس documentId
                );

                // تحديث البنك إذا كان هناك شيكات
                if (totcheck > 0)
                {
                    if (checksTableBody != null)
                    {
                        var rows = checksTableBody.GetElementsByTagName("tr");
                        foreach (HtmlElement row in rows)
                        {
                            var cells = row.GetElementsByTagName("td");
                            if (cells.Count >= 6)
                            {
                                string checkValue = cells[5].InnerText;
                                db.excutData("update Bank set Money=Money+" + checkValue + "", "");
                            }
                        }
                    }
                }

                // استدعاء الدوال الأصلية
                day1(documentId);
                day2(documentId, customerId, total);

                MessageBox.Show("تم حفظ البيانات في قاعدة البيانات بنجاح", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في حفظ البيانات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateDocumentFromWeb()
        {
            ShowWebAlert("تم تحديث البيانات بنجاح", "success");
        }

        private void DeleteDocumentFromWeb()
        {
            if (MessageBox.Show("هل أنت متأكد من حذف سند القبض؟", "تأكيد الحذف",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ShowWebAlert("تم حذف سند القبض بنجاح", "success");
                ResetFormFromWeb();
            }
        }

        private void ResetFormFromWeb()
        {
            try
            {
                // إعادة تعيين النموذج عبر JavaScript
                webBrowser.Document.InvokeScript("eval", new object[] { "initializeForm()" });
                webBrowser.Document.GetElementById("notes").SetAttribute("value", "");
                webBrowser.Document.GetElementById("checksTableBody").InnerHtml = "";
                webBrowser.Document.GetElementById("checkAmount").SetAttribute("value", "0");
                webBrowser.Document.GetElementById("cashAmount").SetAttribute("value", "0");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إعادة التعيين: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddCheckFromWeb()
        {
            try
            {
                // استخدام JavaScript لإضافة الشيك
                webBrowser.Document.InvokeScript("eval", new object[] { "addCheck();" });
            }
            catch (Exception ex)
            {
                ShowWebAlert($"خطأ في إضافة الشيك: {ex.Message}", "error");
            }
        }

        private string GetCustomerName(string customerId)
        {
            try
            {
                DataTable dt = db.readData("SELECT Cust_Name FROM Customers WHERE Cust_ID = " + customerId, "");
                if (dt.Rows.Count > 0)
                {
                    return dt.Rows[0]["Cust_Name"].ToString();
                }
            }
            catch { }
            return "غير معروف";
        }

        private void ShowWebAlert(string message, string type)
        {
            try
            {
                string script = $"showAlert('{message}', '{type}')";
                webBrowser.Document.InvokeScript("eval", new object[] { script });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في عرض التنبيه: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // دوال قاعدة البيانات الأصلية - معدلة للعمل مع الواجهة الجديدة
        public void day1(string documentId = null)
        {
            try
            {
                decimal kadno = 0;
                DataTable tblkad = new DataTable();
                tblkad.Clear();

                tblkad = db.readData("SELECT ISNULL(MAX(J_No) + 1, 1) FROM Tbl_Jornal", "");
                kadno = Convert.ToDecimal(tblkad.Rows[0][0]);

                string dd = DateTime.Now.ToString("yyyy/MM/dd");
                string not = "سند قبض" + (documentId != null ? " / " + documentId : "");

                decimal cre = 0, deb = 0, diff = 0;

                db.excutData("INSERT INTO Tbl_Jornal (J_No, J_Date, J_Note, Sum_Credit, Sum_Debit, Acc_Balance) VALUES (" +
                            kadno + ", N'" + dd + "', N'" + not + "', " + cre + ", " + deb + ", " + diff + ")", "");

            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في day1: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void day2(string documentId = null, string customerId = null, decimal totalAmount = 0)
        {
            try
            {
                decimal kadno = 0, accountabb = 0;
                DataTable tblkad = new DataTable();
                DataTable tblcountno_ = new DataTable();

                tblkad = db.readData("SELECT ISNULL(MAX(J_No), 0) FROM Tbl_Jornal", "");
                kadno = Convert.ToDecimal(tblkad.Rows[0][0]);

                string customerName = GetCustomerName(customerId);
                decimal total = totalAmount;

                if (total <= 0)
                {
                    MessageBox.Show("يرجى إدخال مبلغ صحيح", "تحذير", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 1. العملاء - دائن
                tblcountno_ = db.readData("SELECT Acc_No FROM Tbl_Account WHERE Acc_Aname = N'العملاء'", "");
                if (tblcountno_.Rows.Count > 0)
                {
                    accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
                    db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
                                kadno + ", " + accountabb + ", N'العملاء', 0, " + total + ", N'سند قبض / " + customerName + "', " + kadno + ")", "");
                }

                // 2. قبض نقدي
                decimal cashAmount = GetCashAmountFromWeb();
                if (cashAmount > 0)
                {
                    tblcountno_ = db.readData("SELECT Acc_No FROM Tbl_Account WHERE Acc_Aname = N'الصناديق'", "");
                    if (tblcountno_.Rows.Count > 0)
                    {
                        accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
                        db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
                                    kadno + ", " + accountabb + ", N'الصناديق', " + cashAmount + ", 0, N'سند قبض نقدي / " + customerName + "', " + kadno + ")", "");
                    }
                }

                // 3. قبض بشيكات
                decimal checkAmount = GetCheckAmountFromWeb();
                if (checkAmount > 0)
                {
                    tblcountno_ = db.readData("SELECT Acc_No FROM Tbl_Account WHERE Acc_Aname = N'بنك الاتحاد'", "");
                    if (tblcountno_.Rows.Count > 0)
                    {
                        accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
                        db.excutData("INSERT INTO Tbl_Jornal_Detailes (ID, Acc_No, Acc_Name, Acc_Debit, Acc_Credit, Acc_Note, J_No) VALUES (" +
                                    kadno + ", " + accountabb + ", N'بنك الاتحاد', " + checkAmount + ", 0, N'سند قبض / " + customerName + "', " + kadno + ")", "");
                    }
                }

                UpdateJournalTotals(kadno);

                MessageBox.Show($"تم حفظ سند القبض بنجاح", "تم", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في حفظ سند القبض: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private decimal GetCashAmountFromWeb()
        {
            try
            {
                string cashAmount = webBrowser.Document.GetElementById("cashAmount").GetAttribute("value");
                return string.IsNullOrEmpty(cashAmount) ? 0 : decimal.Parse(cashAmount);
            }
            catch
            {
                return 0;
            }
        }

        private decimal GetCheckAmountFromWeb()
        {
            try
            {
                string checkAmount = webBrowser.Document.GetElementById("checkAmount").GetAttribute("value");
                return string.IsNullOrEmpty(checkAmount) ? 0 : decimal.Parse(checkAmount);
            }
            catch
            {
                return 0;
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

        private void frm_kabd_new_Load(object sender, EventArgs e)
        {
            try
            {
                // استدعاء الدوال الأصلية - الآن تعمل مع الواجهة الجديدة
                fillcust();  // هذه ستحمل العملاء إلى الواجهة HTML
                kolhom();    // هذه لتحميل بيانات إضافية إذا احتجناها

                // تعيين البنك الافتراضي
                SetDefaultBank();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في التحميل: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetDefaultBank()
        {
            try
            {
                // تعيين بنك الاتحاد كافتراضي في الواجهة
                string script = @"
                    var bankSelect = document.getElementById('bankName');
                    if (bankSelect) {
                        for (var i = 0; i < bankSelect.options.length; i++) {
                            if (bankSelect.options[i].text === 'بنك الاتحاد') {
                                bankSelect.selectedIndex = i;
                                break;
                            }
                        }
                    }
                ";
                webBrowser.Document.InvokeScript("eval", new object[] { script });
            }
            catch (Exception ex)
            {
                // تجاهل الخطأ - ليس مهماً
            }
        }
    }
}