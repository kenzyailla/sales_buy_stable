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
using System.Diagnostics;

namespace sales_buy
{
    public partial class frm_updateQtyBuy : DevExpress.XtraEditors.XtraForm
    {
        public frm_updateQtyBuy()
        {
            InitializeComponent();
            this.KeyPreview = true;
        }
        database db = new database();
        DataTable tbl = new DataTable();

        // إضافة خاصية للإشارة إلى أن البيانات تم تحديثها
        public bool IsDataUpdated { get; private set; }
        private void frm_updateQtyBuy_Load(object sender, EventArgs e)
        {

            try
            {
                if (Properties.Settings.Default.ItemDiscount != 0)
                {
                    Properties.Settings.Default.ItemDiscount = 0;
                    Properties.Settings.Default.Save();
                }

                txtqty.Text = Properties.Settings.Default.ItemQty.ToString();

                // ✅ استخدام التنسيق الثابت مع 6 منازل عشرية
                txtpricetax.Text = FormatDecimal(Properties.Settings.Default.ItemBuyPriceTax);
                txtdiscount.Text = FormatDecimal(Properties.Settings.Default.ItemDiscount);
                cbxunit.Text = Properties.Settings.Default.ItemUnit;

                txtqty.KeyDown += (s, keyE) =>
                {
                    if (keyE.KeyCode == Keys.Enter)
                    {
                        keyE.Handled = true;
                        txtpricetax.Focus();
                        txtpricetax.SelectAll();
                    }
                };

                txtpricetax.KeyDown += (s, keyE) =>
                {
                    if (keyE.KeyCode == Keys.Enter)
                    {
                        keyE.Handled = true;
                        txtdiscount.Focus();
                        txtdiscount.SelectAll();
                    }
                };

                txtdiscount.KeyDown += (s, keyE) =>
                {
                    if (keyE.KeyCode == Keys.Enter)
                    {
                        keyE.Handled = true;
                        cbxunit.Focus();
                    }
                };

                cbxunit.KeyDown += (s, keyE) =>
                {
                    if (keyE.KeyCode == Keys.Enter)
                    {
                        keyE.Handled = true;
                        حفظوإغلاق(); // أو btnaddmoard_Click(null, null);
                    }
                };



                txtqty.Focus();
                txtqty.SelectAll();



            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل البيانات: {ex.Message}", "خطأ",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }




        private void Ctrl_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                e.IsInputKey = true; // يجعل Enter يُعتبر مفتاح عادي
        }


        private void btnaddmoard_Click(object sender, EventArgs e)
        {

            if (ValidateData())
            {
                Properties.Settings.Default.ItemQty = Convert.ToDecimal(txtqty.Text);

                // ✅ استخدام الدالة الموحدة للتحويل
                Properties.Settings.Default.ItemBuyPriceTax = ConvertToSixDecimal(txtpricetax.Text);
                Properties.Settings.Default.ItemDiscount = ConvertToSixDecimal(txtdiscount.Text);
                Properties.Settings.Default.ItemUnit = cbxunit.Text;

                Properties.Settings.Default.Save();

                // ✅ تحديث DataGridView بدقة
                UpdateMainFormData();
                Close();
            }
        }

        private void frm_updateQty_KeyDown(object sender, KeyEventArgs e)
        {


            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true; // يمنع الـ TextBox من إصدار صوت أو إدخال سطر جديد

                if (txtqty.Focused)
                {
                    if (ValidateField(txtqty, "الكمية"))
                    {
                        txtpricetax.Focus();
                        txtpricetax.SelectAll();
                    }
                }
                else if (txtpricetax.Focused)
                {
                    if (ValidateField(txtpricetax, "السعر"))
                    {
                        txtdiscount.Focus();
                        txtdiscount.SelectAll();
                    }
                }
                else if (txtdiscount.Focused)
                {
                    if (ValidateField(txtdiscount, "الخصم"))
                    {
                        cbxunit.Focus();
                    }
                }
                else if (cbxunit.Focused)
                {
                    حفظوإغلاق();
                }
            }
            else if (e.KeyCode == Keys.Escape)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }


        }
        // دالة مساعدة للتحقق من صحة الحقول الفردية
        private bool ValidateField(Control control, string fieldName)
        {
            try
            {
                if (control is TextBox textBox)
                {
                    if (string.IsNullOrWhiteSpace(textBox.Text))
                    {
                        MessageBox.Show($"يرجى إدخال {fieldName}", "تحذير",
                                      MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        textBox.Focus();
                        return false;
                    }

                    // التحقق من أن القيمة رقمية
                    decimal value = ConvertToSixDecimal(textBox.Text);
                    if (value < 0)
                    {
                        MessageBox.Show($"{fieldName} يجب أن تكون قيمة موجبة", "تحذير",
                                      MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        textBox.Focus();
                        textBox.SelectAll();
                        return false;
                    }
                }
                return true;
            }
            catch (FormatException)
            {
                MessageBox.Show($"قيمة {fieldName} غير صالحة", "خطأ",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                control.Focus();
                if (control is TextBox textBox) textBox.SelectAll();
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في التحقق من {fieldName}: {ex.Message}", "خطأ",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                control.Focus();
                return false;
            }
        }

        private void حفظوإغلاق()
        {
            try
            {
                if (ValidateData())
                {
                    Properties.Settings.Default.ItemQty = Convert.ToDecimal(txtqty.Text);
                    Properties.Settings.Default.ItemBuyPriceTax = ConvertToSixDecimal(txtpricetax.Text);
                    Properties.Settings.Default.ItemDiscount = ConvertToSixDecimal(txtdiscount.Text);
                    Properties.Settings.Default.ItemUnit = cbxunit.Text;
                    Properties.Settings.Default.Save();

                    UpdateMainFormData();
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في الحفظ: {ex.Message}", "خطأ",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void UpdateMainFormData()
        {
            try
            {
                frm_Buy mainForm = frm_Buy.GetformBuy;
                if (mainForm != null && mainForm.dgvBuy.SelectedRows.Count > 0)
                {
                    int index = mainForm.dgvBuy.SelectedRows[0].Index;

                    // قراءة القيم من Settings
                    string unit = Properties.Settings.Default.ItemUnit;
                    decimal qty = Properties.Settings.Default.ItemQty;
                    decimal priceAfterTax = Properties.Settings.Default.ItemBuyPriceTax;
                    decimal discount = Properties.Settings.Default.ItemDiscount;

                    // قراءة نسبة الضريبة من قاعدة البيانات (المخزنة لكل مادة)
                    // عمود نسبة الضريبة هو رقم (مثال: 16)
                    decimal taxPercent = 0m;
                    object taxCell = mainForm.dgvBuy.Rows[index].Cells[7].Value;

                    if (taxCell != null && decimal.TryParse(taxCell.ToString(), out decimal tx))
                        taxPercent = tx;   // تبقى كما هي % وليس كقيمة 0.16

                    // تحويل نسبة الضريبة إلى صيغة حسابية
                    decimal taxRate = taxPercent / 100m;

                    // حساب السعر قبل الضريبة
                    decimal priceBeforeTax = Math.Round(priceAfterTax / (1 + taxRate), 6);

                    // حساب الإجماليات
                    decimal totalBeforeTax = Math.Round(priceBeforeTax * qty, 6);
                    decimal taxAmount = Math.Round(totalBeforeTax * taxRate, 6);
                    decimal totalAfterTax = Math.Round(totalBeforeTax + taxAmount - discount, 6);

                    // تعبئة الداتاغريد
                    mainForm.dgvBuy.Rows[index].Cells[2].Value = unit;
                    mainForm.dgvBuy.Rows[index].Cells[3].Value = qty;
                    mainForm.dgvBuy.Rows[index].Cells[4].Value = priceAfterTax;
                    mainForm.dgvBuy.Rows[index].Cells[5].Value = discount;
                    mainForm.dgvBuy.Rows[index].Cells[6].Value = totalAfterTax;
                    mainForm.dgvBuy.Rows[index].Cells[7].Value = taxPercent; // %16 وليس 0.24

                    // تحديث الإجمالي السفلي
                    decimal grandTotal = 0;
                    foreach (DataGridViewRow row in mainForm.dgvBuy.Rows)
                    {
                        if (row.Cells[6].Value != null)
                        {
                            if (decimal.TryParse(row.Cells[6].Value.ToString(), out decimal rowTotal))
                                grandTotal += rowTotal;
                        }
                    }

                    mainForm.txttotal.Text = Math.Round(grandTotal, 3).ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحديث البيانات الرئيسية: " + ex.Message);
            }
        }



        //private void UpdateMainFormData()
        //{
        //    try
        //    {
        //        frm_Buy mainForm = frm_Buy.GetformBuy;
        //        if (mainForm != null && mainForm.dgvBuy.SelectedRows.Count > 0)
        //        {
        //            int index = mainForm.dgvBuy.SelectedRows[0].Index;

        //            // تحديث البيانات
        //            mainForm.dgvBuy.Rows[index].Cells[2].Value = Properties.Settings.Default.ItemUnit;
        //            mainForm.dgvBuy.Rows[index].Cells[3].Value = Properties.Settings.Default.ItemQty;
        //            mainForm.dgvBuy.Rows[index].Cells[4].Value = FormatDecimal(Properties.Settings.Default.ItemBuyPriceTax);
        //            mainForm.dgvBuy.Rows[index].Cells[5].Value = FormatDecimal(Properties.Settings.Default.ItemDiscount);

        //            // ✅ الحساب المباشر باستخدام الدوال الموحدة
        //            decimal qty = Properties.Settings.Default.ItemQty;
        //            decimal price = ConvertToSixDecimal(Properties.Settings.Default.ItemBuyPriceTax);
        //           decimal taxRate = 0.01m; // 1%

        //            decimal discount = ConvertToSixDecimal(Properties.Settings.Default.ItemDiscount);
        //            decimal totalBeforeTax = CalculateWithPrecision(qty * price) - discount;
        //            decimal taxAmount = CalculateWithPrecision(totalBeforeTax * taxRate);
        //            decimal totalAfterTax = CalculateWithPrecision(totalBeforeTax + taxAmount);

        //            //mainForm.dgvBuy.Rows[index].Cells[6].Value = FormatDecimal(totalBeforeTax);
        //            mainForm.dgvBuy.Rows[index].Cells[6].Value = FormatDecimal(totalAfterTax);
        //            mainForm.dgvBuy.Rows[index].Cells[7].Value = FormatDecimal(taxAmount);

        //            // ✅ تحديث الإجمالي مباشرة
        //            decimal grandTotal = 0;
        //            for (int i = 0; i < mainForm.dgvBuy.Rows.Count; i++)
        //            {
        //                if (mainForm.dgvBuy.Rows[i].Cells[6].Value != null)
        //                {
        //                    grandTotal += ConvertToSixDecimal(mainForm.dgvBuy.Rows[i].Cells[6].Value.ToString());
        //                }
        //            }
        //            mainForm.txttotal.Text = FormatDecimal(grandTotal);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("خطأ في تحديث البيانات الرئيسية: " + ex.Message, "خطأ",
        //                      MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}
        private decimal ConvertToSixDecimal(string value)
        {
            return Math.Round(Convert.ToDecimal(value), 6, MidpointRounding.AwayFromZero);
        }
        private decimal ConvertToSixDecimal(decimal value)
        {
            return Math.Round(value, 6, MidpointRounding.AwayFromZero);
        }
        private string FormatDecimal(decimal value)
        {
            return Math.Round(value, 6, MidpointRounding.AwayFromZero).ToString("0.######");
        }
        private decimal CalculateWithPrecision(decimal value)
        {
            return Math.Round(value, 6, MidpointRounding.AwayFromZero);
        }
        private void UpdateDataAndClose()
        {
            try
            {
                if (ValidateData())
                {
                    // حفظ البيانات في الإعدادات
                    Properties.Settings.Default.ItemQty = Convert.ToDecimal(txtqty.Text);
                    Properties.Settings.Default.ItemBuyPriceTax = ConvertToSixDecimal(txtpricetax.Text);
                    Properties.Settings.Default.ItemDiscount = ConvertToSixDecimal(txtdiscount.Text);
                    Properties.Settings.Default.ItemUnit = cbxunit.Text;
                    Properties.Settings.Default.Save();

                    IsDataUpdated = true;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في حفظ البيانات: {ex.Message}", "خطأ",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateData()
        {
            // التحقق من الكمية
            if (!decimal.TryParse(txtqty.Text, out decimal qty) || qty <= 0)
            {
                MessageBox.Show("يرجى إدخال كمية صحيحة أكبر من الصفر", "تحذير",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtqty.Focus();
                txtqty.SelectAll();
                return false;
            }

            // التحقق من السعر
            if (!decimal.TryParse(txtpricetax.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("يرجى إدخال سعر صحيح", "تحذير",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtpricetax.Focus();
                txtpricetax.SelectAll();
                return false;
            }

            // التحقق من الخصم
            if (!decimal.TryParse(txtdiscount.Text, out decimal discount) || discount < 0)
            {
                MessageBox.Show("يرجى إدخال خصم صحيح", "تحذير",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtdiscount.Focus();
                txtdiscount.SelectAll();
                return false;
            }

            // التحقق من أن الخصم ليس أكبر من الإجمالي
            decimal total = CalculateWithPrecision(qty * price);
            if (discount > total)
            {
                MessageBox.Show("الخصم لا يمكن أن يكون أكبر من الإجمالي", "تحذير",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtdiscount.Focus();
                txtdiscount.SelectAll();
                return false;
            }

            return true;
        }
        private void frm_updateQty_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                int index = frm_Buy.GetformBuy.dgvBuy.SelectedRows[0].Index;

                frm_Buy.GetformBuy.dgvBuy.Rows[index].Cells[2].Value = Properties.Settings.Default.ItemUnit;
                frm_Buy.GetformBuy.dgvBuy.Rows[index].Cells[3].Value = Properties.Settings.Default.ItemQty;

                frm_Buy.GetformBuy.dgvBuy.Rows[index].Cells[4].Value = Properties.Settings.Default.ItemBuyPriceTax;
                frm_Buy.GetformBuy.dgvBuy.Rows[index].Cells[5].Value = Properties.Settings.Default.ItemDiscount;



            }
            catch (Exception) { }

        }


        private void txtprice_TextChanged(object sender, EventArgs e)

        {


            decimal tax = 0, proid = 0;
            try
            {
                frm_Buy frm = (frm_Buy)Application.OpenForms["frm_Buy"];

                if (frm != null && frm.dgvBuy.CurrentRow != null)
                {
                    proid = Convert.ToDecimal(frm.dgvBuy.CurrentRow.Cells[0].Value);
                    string query = "SELECT Tax_value FROM Products WHERE Pro_ID = " + proid;
                    DataTable dt = db.readData(query, "");

                    if (dt.Rows.Count > 0)
                    {
                        tax = Convert.ToDecimal(dt.Rows[0]["Tax_value"]);
                    }

                    if (decimal.TryParse(txtprice.Text, out decimal price))
                    {
                        // ✅ استخدام الدوال الموحدة
                        decimal priceWithTax = CalculateWithPrecision(price * (1 + tax / 100));
                        txtpricetax.Text = FormatDecimal(priceWithTax);
                    }
                    else
                    {
                        txtpricetax.Text = "0";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في حساب السعر: " + ex.Message);
            }
        }

        private void txtpricetax_TextChanged(object sender, EventArgs e)
        {


        }

        private void cbxunit_SelectionChangeCommitted(object sender, EventArgs e)
        {

            try
            {
                int countQty = 0;
                try
                {
                    countQty = Convert.ToInt32(db.readData("select count(Pro_ID) from product_qty where Pro_ID=" + Properties.Settings.Default.Pro_ID + "", "").Rows[0][0]);
                }
                catch (Exception) { }

                DataTable tblprice = db.readData("select * from product_qty where Pro_ID=" + Properties.Settings.Default.Pro_ID + "", "");
                string saleprice = tblprice.Rows[countQty - 1][4].ToString();
                DataTable tblunite = db.readData("select * from Produts_Unit where Pro_ID=" + Properties.Settings.Default.Pro_ID + " and Unit_ID=" + cbxunit.SelectedValue + "", "");

                decimal realprice = 0;
                try
                {
                    realprice = Convert.ToDecimal(saleprice) / Convert.ToDecimal(tblunite.Rows[0][3]);
                }
                catch (Exception) { }

                // ✅ استخدام الدوال الموحدة
                txtpricetax.Text = FormatDecimal(realprice);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحويل الوحدة: " + ex.Message);
            }

        }

        private void txtqty_KeyPress(object sender, KeyPressEventArgs e)
        {
            ValidateNumericInput(sender, e);
        }

        private void txtpricetax_KeyPress(object sender, KeyPressEventArgs e)
        {
            ValidateNumericInput(sender, e);
        }

        private void txtdiscount_KeyPress(object sender, KeyPressEventArgs e)
        {
            ValidateNumericInput(sender, e);
        }
        private void ValidateNumericInput(object sender, KeyPressEventArgs e)
        {
            // السماح بالأرقام والنقطة ومفاتيح التحكم فقط
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // السماح بنقطة واحدة فقط
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void txtprice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                cbxunit.Focus();
            }
        }
    }
    }

