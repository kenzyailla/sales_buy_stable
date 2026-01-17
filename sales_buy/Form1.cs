using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.SqlServer.Management.Smo;
using System.Drawing.Imaging;
namespace sales_buy
{
    public partial class Form1 : DevExpress.XtraBars.FluentDesignSystem.FluentDesignForm
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void barButtonItem8_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
        }

        private void barButtonItem50_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_codekeyy frm = new frm_codekeyy();
            frm.ShowDialog();
        }

        private void barButtonItem9_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void barButtonItem3_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void barButtonItem4_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            //frm_Namesearsh frm = new frm_Namesearsh();
            //frm.ShowDialog();
        }

        private void barButtonItem13_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
        }

        private void barButtonItem51_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_Namesearsh frm = new frm_Namesearsh();
            frm.ShowDialog();

        }

        private void barButtonItem52_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_searshItem frm = new frm_searshItem();
            frm.ShowDialog();
        }

        private void barButtonItem46_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void barButtonItem14_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
        }

        private void barButtonItem23_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void barButtonItem15_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
        }

        private void barButtonItem10_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            //frm_Sale frm = new frm_Sale();
            //frm.ShowDialog();
        }

        private void barButtonItem21_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void barButtonItem20_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void barButtonItem12_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
        }

        private void barButtonItem11_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
        }

        private void barButtonItem49_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void fluentDesignFormContainer1_Click(object sender, EventArgs e)
        {

        }
        int User_ID = 0;
        private Timer gradientTimer;
        private float angle = 45f;
        private void Form1_Load(object sender, EventArgs e)
        {
            try {

                User_ID =Convert.ToInt32( db.readData("select * from Useres where User_Name=N'"+Properties.Settings.Default.user_name+"'", "").Rows[0][0]);
            } catch (Exception) { }
            // 1️⃣ خلفية الحاوية

            // 1️⃣ خلفية ناعمة
            fluentDesignFormContainer1.BackColor = Color.WhiteSmoke;

            // 2️⃣ خط فاصل أعلى الصفحة
            Panel line = new Panel();
            line.Height = 2;
            line.Dock = DockStyle.Top;
            line.BackColor = Color.LightGray;
            fluentDesignFormContainer1.Controls.Add(line);

            // 3️⃣ رسالة ترحيب باسمك
            Label lblWelcome = new Label();
            lblWelcome.Text = "مرحباً بك في مؤسسة يزن للتجهيزات العلمية ✨";
            lblWelcome.Font = new Font("Noto Kufi Arabic", 14, FontStyle.Bold);
            lblWelcome.ForeColor = Color.DarkSlateBlue;
            lblWelcome.Dock = DockStyle.Top;
            lblWelcome.Height = 50;
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            fluentDesignFormContainer1.Controls.Add(lblWelcome);

            // 4️⃣ ساعة رقمية
            Label lblClock = new Label();
            lblClock.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblClock.ForeColor = Color.FromArgb(0, 120, 215);
            lblClock.Dock = DockStyle.Top;
            lblClock.Height = 40;
            lblClock.TextAlign = ContentAlignment.MiddleCenter;
            fluentDesignFormContainer1.Controls.Add(lblClock);

            Timer clockTimer = new Timer();
            clockTimer.Interval = 1000;
            clockTimer.Tick += (s, ev) =>
            {
                lblClock.Text = DateTime.Now.ToString("hh:mm:ss tt | dddd dd MMMM yyyy");
            };
            clockTimer.Start();


            // 6️⃣ رسالة حب (مع Fade In)
            Label lblLove = new Label();
            lblLove.Text = "💖 كنزي و إيلا 💖\nيا زينة أيامي وبهجة قلبي\nأنتم أجمل ما في حياتي";
            lblLove.Font = new Font("Noto Kufi Arabic", 13, FontStyle.Regular);
            lblLove.ForeColor = Color.FromArgb(255, 255, 255, 255); // مؤقتاً شفاف
            lblLove.BackColor = Color.Transparent;
            lblLove.AutoSize = true;
            lblLove.TextAlign = ContentAlignment.MiddleCenter;

            // أضفها أولاً
            fluentDesignFormContainer1.Controls.Add(lblLove);
            lblLove.BringToFront();

            // وضعها في المنتصف
            lblLove.Left = (fluentDesignFormContainer1.Width - lblLove.Width) / 2;
            lblLove.Top = (fluentDesignFormContainer1.Height - lblLove.Height) / 2;

            // تحديث مكانها عند تغيير حجم الفورم
            fluentDesignFormContainer1.Resize += (s, Resize) =>
            {
                lblLove.Left = (fluentDesignFormContainer1.Width - lblLove.Width) / 2;
                lblLove.Top = (fluentDesignFormContainer1.Height - lblLove.Height) / 2;
            };

            // 7️⃣ مؤقت للـ Fade In
            int alpha = 0;
            Timer fadeTimer = new Timer();
            fadeTimer.Interval = 50; // سرعة التدرج (أسرع = رقم أصغر)
            fadeTimer.Tick += (s, ev) =>
            {
                if (alpha < 255)
                {
                    alpha += 5;
                    lblLove.ForeColor = Color.FromArgb(alpha, Color.MediumVioletRed);
                }
                else
                {
                    fadeTimer.Stop();
                }
            };
            fadeTimer.Start();

        }
        private bool Usercheck(string filed,string table)
        {
            DataTable tblsearch = new DataTable();
            tblsearch = db.readData("select "+filed+" from "+table+" where User_ID=" + User_ID + "", "");
            if (Convert.ToDecimal(tblsearch.Rows[0][0]) == 0)
            {
                MessageBox.Show("انتا لا تملك الدخول الى هذه الشاشة", "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Warning); return false;
            }
            return true;
        }
        private void barButtonItem53_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void ribbonControl1_Click(object sender, EventArgs e)
        {

        }

        private void barButtonItem54_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_Sale frm = new frm_Sale();
            frm.ShowDialog();

        }

        private void barButtonItem55_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_SaleUpdate frm = new frm_SaleUpdate();
            frm.ShowDialog();

        }

        private void barButtonItem56_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_SaleReport frm = new frm_SaleReport();
            frm.ShowDialog();

        }

        private void barButtonItem57_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_Buy frm = new frm_Buy();
            frm.ShowDialog();

        }

        private void barButtonItem58_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_Update_Buy frm = new frm_Update_Buy();
            frm.ShowDialog();

        }

        private void barButtonItem59_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_BuyReport frm = new frm_BuyReport();
            frm.ShowDialog();

        }

        private void barButtonItem60_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_customs frm = new frm_customs();
            frm.ShowDialog();

        }

        private void barButtonItem61_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_suplier frm = new frm_suplier();
            frm.ShowDialog();
        }

        private void barButtonItem63_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            bool check = Usercheck("Permission_ID", " User_Setting");
            if (check == true)
            {
                frm_permission frm = new frm_permission();
                frm.ShowDialog();
            }
        }

        private void barButtonItem65_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            bool check = Usercheck("Itemview_ID", " User_Setting");
            if (check == true)
            {
                frm_ItemShow frm = new frm_ItemShow();
                frm.ShowDialog();
            }
        }

        private void barButtonItem70_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_kabd frm = new frm_kabd();
            frm.ShowDialog();
        }

        private void barButtonItem71_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_sarf frm = new frm_sarf();
            frm.ShowDialog();
        }

        private void barButtonItem73_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_taxes frm = new frm_taxes();
            frm.ShowDialog();
        }

        private void barButtonItem74_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_kashef frm = new frm_kashef();
            frm.ShowDialog();
        }

        private void barButtonItem77_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_Bank frm = new frm_Bank();
            frm.ShowDialog();
        }

        private void barButtonItem64_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            bool check = Usercheck("Additem_ID", " User_Setting");
            if (check == true)
            {
                frm_Product frm = new frm_Product();
                frm.ShowDialog();
            }
        }

        private void barButtonItem84_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_return frm = new frm_return();
            frm.ShowDialog();
        }

        private void barButtonItem85_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            FRM_StOCK FRM = new FRM_StOCK();
            FRM.ShowDialog();
        }

        private void barButtonItem86_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            FRM_ADDRASEED FRM = new FRM_ADDRASEED();
            FRM.ShowDialog();
        }

        private void barButtonItem87_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_addraseedbank frm = new frm_addraseedbank();
            frm.ShowDialog();
        }

        private void barButtonItem88_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_sahebrassedkhazna frm = new frm_sahebrassedkhazna();
            frm.ShowDialog();
        }

        private void barButtonItem89_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_bankPull frm = new frm_bankPull();
            frm.ShowDialog();
        }

        private void barButtonItem90_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_transfierStock frm = new frm_transfierStock();
            frm.ShowDialog();
        }

        private void barButtonItem91_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_Transferring_a_balance_from_the_safe_to_the_bank_and_vice_versa frm = new frm_Transferring_a_balance_from_the_safe_to_the_bank_and_vice_versa();
            frm.ShowDialog();
        }

        private void barButtonItem92_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_BankAndStock frm = new frm_BankAndStock();
            frm.ShowDialog();
        }

        private void barButtonItem78_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void barButtonItem79_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void barButtonItem99_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_reportSaheb frm = new frm_reportSaheb();
            frm.ShowDialog();
        }

        private void barButtonItem93_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_StockInsertReport frm = new frm_StockInsertReport();
            frm.ShowDialog();
        }

        private void barButtonItem106_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_EmployeSalary frm = new frm_EmployeSalary();
            frm.ShowDialog();
        }

        private void barButtonItem104_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_employe frm = new frm_employe();
            frm.ShowDialog();
        }

        private void barButtonItem105_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_EmployeBorrowItems frm = new frm_EmployeBorrowItems();
            frm.ShowDialog();
        }

        private void barButtonItem107_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_solfa frm = new frm_solfa();
            frm.ShowDialog();
        }

        private void barButtonItem108_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_mortbatreport frm = new frm_mortbatreport();
            frm.ShowDialog();
        }

        private void barButtonItem110_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_mashobatmothufreport frm = new frm_mashobatmothufreport();
            frm.ShowDialog();
        }

        private void barButtonItem109_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_solfareport frm = new frm_solfareport();
            frm.ShowDialog();
        }

        private void barButtonItem67_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_deservetype frm = new frm_deservetype();
            frm.ShowDialog();
        }

        private void barButtonItem68_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_deserve frm = new frm_deserve();
            frm.ShowDialog();
        }

        private void barButtonItem69_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_deservedReport frm = new frm_deservedReport();
            frm.ShowDialog();
        }

        private void barButtonItem75_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_themmmadena frm = new frm_themmmadena();
            frm.ShowDialog();
        }
        database db = new database();
        private void barButtonItem112_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            //try
            //{

            //    string d = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");

            //    SaveFileDialog open = new SaveFileDialog();
            //    open.Filter = "BackUp files(*.bak)|*.bak";
            //    open.FileName = "Sales_Backup_" + d;

            //    if (open.ShowDialog() == DialogResult.OK)
            //    {
            //        //db.excutData("backup database kenzy_system To Disk='" + open.FileName + "'", "");
            //        db.excutData($"backup database kenzy_system To Disk='{open.FileName}'", "");

            //    }

            //}
            //catch (Exception ex) { MessageBox.Show("حدث خطأ أثناء أخذ النسخة الاحتياطية: " + ex.Message); }
            try
            {
                // تحديد مجلد النسخ الاحتياطي
                string backupFolder = @"D:\Backups_Sales";
                if (!System.IO.Directory.Exists(backupFolder))
                {
                    System.IO.Directory.CreateDirectory(backupFolder);
                }

                // إنشاء اسم الملف بالتاريخ والوقت
                string fileName = $"Sales_Backup_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.bak";
                string fullPath = System.IO.Path.Combine(backupFolder, fileName);

                // تنفيذ النسخ الاحتياطي
                db.excutData($"BACKUP DATABASE kenzy_system TO DISK='{fullPath}' WITH INIT, FORMAT", "");

                MessageBox.Show($"تم إنشاء النسخة الاحتياطية بنجاح:\n{fullPath}", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء النسخ الاحتياطي:\n" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void barButtonItem113_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            // Server server = new Server(@".\SQLEXPRESS");
            // Microsoft.SqlServer.Management.Smo.Database db = server.Databases["kenzy_system"];
            // if (db != null)
            // {
            //     server.KillAllProcesses(db.Name);
            // }
            // Restore restore = new Restore();
            // restore.Database = db.Name;
            // restore.Action = RestoreActionType.Database;

            //OpenFileDialog open = new OpenFileDialog();
            // open.Filter = "BackUp files(*.bak)|*.bak";
            // if (open.ShowDialog() == DialogResult.OK)
            // {
            //     restore.Devices.AddDevice(open.FileName, DeviceType.File);
            //     restore.ReplaceDatabase = true;
            //     restore.NoRecovery = false;
            //     restore.SqlRestore(server);
            //     MessageBox.Show("تم استرجاع النسخة الاحتياطية بنجاح", "تأكيد");

            // }

            try
            {
                // 1. إنشاء نسخة احتياطية سريعة قبل الاستعادة
                string tempBackupPath = Path.Combine(Path.GetTempPath(), $"Emergency_Backup_{DateTime.Now:yyyyMMdd_HHmmss}.bak");

                DialogResult backupConfirm = MessageBox.Show(
                    "هل تريد إنشاء نسخة احتياطية سريعة من البيانات الحالية قبل الاستعادة؟\n\nهذا موصى به للحفاظ على بياناتك الحالية.",
                    "نسخة احتياطية طارئة",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (backupConfirm == DialogResult.Yes)
                {
                    db.excutData($"BACKUP DATABASE kenzy_system TO DISK='{tempBackupPath}' WITH INIT", "");
                }
                else if (backupConfirm == DialogResult.Cancel)
                {
                    return;
                }

                // 2. اختيار ملف الاستعادة
                using (OpenFileDialog open = new OpenFileDialog())
                {
                    open.Filter = "BackUp files (*.bak)|*.bak";
                    open.Title = "اختر ملف النسخة الاحتياطية للاستعادة";
                    open.InitialDirectory = @"D:\Backups_Sales";

                    if (open.ShowDialog() == DialogResult.OK)
                    {
                        // 3. التحقق البسيط - تخطي التحقق المعقد
                        FileInfo fileInfo = new FileInfo(open.FileName);
                        if (fileInfo.Length == 0)
                        {
                            MessageBox.Show("ملف النسخة الاحتياطية فارغ أو تالف", "ملف غير صالح", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        // 4. تأكيد نهائي
                        DialogResult finalConfirm = MessageBox.Show(
                            $"⚠️ تحذير: سيتم استعادة النسخة الاحتياطية التالية:\n" +
                            $"المسار: {open.FileName}\n" +
                            $"الحجم: {fileInfo.Length / 1024 / 1024} MB\n\n" +
                            $"سيتم حذف جميع البيانات الحالية واستبدالها بهذه النسخة.\n\n" +
                            $"هل تريد المتابعة؟",
                            "تأكيد نهائي للاستعادة",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning);

                        if (finalConfirm != DialogResult.Yes)
                            return;

                        // 5. تنفيذ الاستعادة باستخدام SQL Command مباشرة
                        Cursor.Current = Cursors.WaitCursor;

                        try
                        {
                            // قتل العمليات النشطة على قاعدة البيانات
                            db.excutData(@"
                        ALTER DATABASE kenzy_system SET SINGLE_USER WITH ROLLBACK IMMEDIATE", "");

                            // تنفيذ استعادة قاعدة البيانات
                            string restoreQuery = $@"
                        RESTORE DATABASE kenzy_system 
                        FROM DISK = '{open.FileName.Replace("'", "''")}'
                        WITH REPLACE, RECOVERY";

                            db.excutData(restoreQuery, "");

                            // إعادة قاعدة البيانات إلى الوضع متعدد المستخدمين
                            db.excutData(@"ALTER DATABASE kenzy_system SET MULTI_USER", "");

                            Cursor.Current = Cursors.Default;

                            // 6. رسالة نجاح
                            MessageBox.Show(
                                $"✅ تم استرجاع النسخة الاحتياطية بنجاح\n\n" +
                                $"يجب إعادة تشغيل التطبيق لتطبيق التغييرات.",
                                "استعادة ناجحة",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            Application.Restart();
                        }
                        catch (Exception restoreEx)
                        {
                            // محاولة إعادة قاعدة البيانات إلى الوضع الطبيعي في حالة الخطأ
                            try
                            {
                                db.excutData(@"ALTER DATABASE kenzy_system SET MULTI_USER", "");
                            }
                            catch { }

                            Cursor.Current = Cursors.Default;
                            MessageBox.Show(
                                $"❌ فشل في عملية الاستعادة:\n{restoreEx.Message}",
                                "خطأ في الاستعادة",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Cursor.Current = Cursors.Default;
                MessageBox.Show(
                    $"❌ فشل في عملية الاستعادة:\n{ex.Message}",
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void barButtonItem118_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_account frm = new frm_account();
            frm.ShowDialog();
        }

        private void barButtonItem119_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_login frm = new frm_login();
            frm.ShowDialog();
        }

        private void barButtonItem120_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_mezanmoraga frm = new frm_mezanmoraga();
            frm.ShowDialog();
        }

        private void barButtonItem124_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_searshacount frm = new frm_searshacount();
            frm.ShowDialog();
        }

        private void barButtonItem121_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_sanadkad frm = new frm_sanadkad();
            frm.ShowDialog();
        }

        private void barButtonItem122_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
           
           
            
            

        }

        private void barButtonItem66_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            bool check = Usercheck("Addunit_ID", " User_Setting");
                if (check == true) {
                frm_Unit frm = new frm_Unit();
                frm.ShowDialog();
            }
        }

        private void barButtonItem62_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void barButtonItem76_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_themmdana frm = new frm_themmdana();

            frm.ShowDialog();
        }

        private void barButtonItem125_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_barcod frm = new frm_barcod();

            frm.ShowDialog();
        }

        private void fluentDesignFormControl1_Click(object sender, EventArgs e)
        {

        }

        private void barButtonItem128_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_offer frm = new frm_offer();
            frm.ShowDialog();
        }

        private void barButtonItem129_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_budget frm = new frm_budget();
            frm.ShowDialog();
        }

        private void barButtonItem123_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_IncomeStatement frm = new frm_IncomeStatement();
            frm.ShowDialog();
        }

        private void barButtonItem130_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_kabd_new frm = new frm_kabd_new();
            frm.ShowDialog();
        }

        private void barButtonItem131_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            frm_Qty frm = new frm_Qty();
            frm.ShowDialog();

        }
    }
   }
