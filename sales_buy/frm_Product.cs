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
    public partial class frm_Product : DevExpress.XtraEditors.XtraForm
    {
        public frm_Product()
        {
            InitializeComponent();
           
        }
        database db = new database();
        DataTable tbl = new DataTable();

        private void Autonumber()
        {
            tbl.Clear();
            tbl = db.readData("select max(Pro_ID) from Products", "");
            if (tbl.Rows[0][0].ToString() == DBNull.Value.ToString())
                Txt_ID.Text = "1";
            else
            {
                Txt_ID.Text = (Convert.ToInt32(tbl.Rows[0][0]) + 1).ToString();
            }
           
            txtbarcode.Clear();
            Txt_ProName.Clear();
            txtsearsh.Clear();
            nudqtystore.Value = 1;
            nudbuypricestore.Value = 1;
            nudqtyinmain.Value = 1;
            nudunitprice.Value = 1;
            nud_gomlaprice.Value = 1;
            nud_Discount.Value = 1;
            nud_salePrice.Value = 1;
          
            nud_minqty.Value = 0;
          
            try {
                dgvstore.Rows.Clear();
            } catch (Exception) { }
            try
            {
                dgvunit.Rows.Clear();
            }
            catch (Exception) { }
        }
        int row;
        private void show()
        {
            tbl.Clear();
            tbl = db.readData("select * from Products", "");
            if (tbl.Rows.Count <= 0)
            {
                MessageBox.Show("هذة الشاشة لا يوجد بها بيانات");
            }
            else
            {
                try
                {
                    Txt_ID.Text = tbl.Rows[row][0].ToString();
                    Txt_ProName.Text = tbl.Rows[row][1].ToString();
                    nudAllqty.Value = Convert.ToDecimal(tbl.Rows[row][2]);
                    //nud_gomlaprice.Value = Convert.ToDecimal(tbl.Rows[row][3]);

                    //nud_salePrice.Value = Convert.ToDecimal(tbl.Rows[row][4]);
                   nud_Tax.Value = Convert.ToDecimal(tbl.Rows[row][5]);
                    //txtsalepriceaftertax.Text = tbl.Rows[row][6].ToString();
                    txtbarcode.Text = tbl.Rows[row][7].ToString();
                    TXTUNIT.Text=tbl.Rows[row][12].ToString();
                    //nud_minqty.Value = Convert.ToDecimal(tbl.Rows[row][8]);
                    //nud_Discount.Value = Convert.ToDecimal(tbl.Rows[row][9]);
                    if (tbl.Rows[row][10].ToString() == "خاضع للضريبة")
                    {
                        checkTaxes.Checked = true;
                    }
                    else
                    {
                        checkTaxes.Checked = false;
                    }
                    //cbxgroup.SelectedValue = Convert.ToDecimal(tbl.Rows[row][11]);
                    //cbxsale.SelectedValue = Convert.ToDecimal(tbl.Rows[row][12]);
                    //cbx_unitbuy.SelectedValue = Convert.ToDecimal(tbl.Rows[row][15]);
                    //cbx_Unitsale.SelectedValue = Convert.ToDecimal(tbl.Rows[row][17]);
                }
                catch (Exception) { }
                //try {

                //    DataTable tblstore = new DataTable();
                //    tblstore.Clear();
                //    tblstore = db.readData("select * from product_qty where Pro_ID="+Txt_ID.Text+"", "");
                //    dgvstore.Rows.Clear();
                //    if (tblstore.Rows.Count >= 1)
                //    {
                //        foreach(DataRow row in tblstore.Rows)
                //        {
                //            dgvstore.Rows.Add(1);
                //            int indexrow = dgvstore.Rows.Count - 1;
                //            dgvstore.Rows[indexrow].Cells[0].Value = row[2];
                //            dgvstore.Rows[indexrow].Cells[1].Value = row[3];
                //            dgvstore.Rows[indexrow].Cells[2].Value = row[4];

                //        }
                //         }

                //    } catch (Exception) { }

                //try
                //{

                //    DataTable tblunit = new DataTable();
                //    tblunit.Clear();
                //    tblunit = db.readData("select * from Produts_Unit where Pro_ID=" + Txt_ID.Text + "", "");
                //   dgvunit.Rows.Clear();
                //    if (tblunit.Rows.Count >= 1)
                //    {
                //        foreach (DataRow row in tblunit.Rows)
                //        {
                //            dgvunit.Rows.Add(1);
                //            int indexrow = dgvunit.Rows.Count - 1;
                //            dgvunit.Rows[indexrow].Cells[0].Value = row[2];
                //            dgvunit.Rows[indexrow].Cells[1].Value = row[3];
                //            dgvunit.Rows[indexrow].Cells[2].Value = row[4];

                //        }
                //    }

                //}
                //catch (Exception) { }

            }
            btnAdd.Enabled = false;
            btnNew.Enabled = false;

            btnupdate.Enabled = true;
            btndelete.Enabled = true;
            btndeleteall.Enabled = true;
        }

        private void frm_Product_Load(object sender, EventArgs e)
        {
            try {

                Autonumber();
                fillpro();
                fillgroup();
                nud_Tax.Value = 16;
                txtbarcode.Text = Txt_ID.Text;
                cbx_unitbuy.SelectedValue = cbx_Unitsale.SelectedValue;
            } catch (Exception) { }
          
        }
        private void fillpro()
        {
            cbx_Unitsale.DataSource = db.readData("select * from Unit", "");
            cbx_Unitsale.DisplayMember = "Unit_Name";
            cbx_Unitsale.ValueMember = "Unit_ID";

            cbxsale.DataSource = db.readData("select * from Unit", "");
            cbxsale.DisplayMember = "Unit_Name";
            cbxsale.ValueMember = "Unit_ID";

            cbx_unitbuy.DataSource = db.readData("select * from Unit", "");
            cbx_unitbuy.DisplayMember = "Unit_Name";
            cbx_unitbuy.ValueMember = "Unit_ID";

            cbxunit.DataSource = db.readData("select * from Unit", "");
            cbxunit.DisplayMember = "Unit_Name";
            cbxunit.ValueMember = "Unit_ID";


        }
        private void fillgroup()
        {
            cbxgroup.DataSource = db.readData("select * from Products_Group", "");
            cbxgroup.DisplayMember = "Group_Name";
            cbxgroup.ValueMember = "Group_ID";

            cbx_store.DataSource = db.readData("select * from Store", "");
            cbx_store.DisplayMember = "Store_Name";
            cbx_store.ValueMember = "Store_ID";



        }
        private bool productvalidation()
        {
            //if (Txt_ProName.Text == "")
            //{
            //    MessageBox.Show("من فصلك ادخل اسم المنتج", "تاكيد "); return false;
            //}
            
            //if (nud_Discount.Value >= nud_salePrice.Value)
            //{
            //    MessageBox.Show("لا يمكن ان يكون الخضم اكبر من سعر البيع", "تاكيد "); return false;
            //}
            //if (txtbarcode.Text == "")
            //{
            //    MessageBox.Show("من فصلك ادخل الباركود", "تاكيد "); return false;
            //}
            //if (nud_gomlaprice.Value > Convert.ToDecimal(txtsalepriceaftertax.Text))
            //{
            //    MessageBox.Show("لا يمكن ان يكون سعر الجملة اكبر من سعر النجزئة", "تاكيد "); return false;
            //}
            return true;
        }
        private void Txt_ProName_TextChanged(object sender, EventArgs e)
        {
            // حفظ موقع المؤشر
            int selectionStart = Txt_ProName.SelectionStart;

            // الحصول على النص الأصلي
            string txt = Txt_ProName.Text;

            // إزالة المسافات الزائدة بين الكلمات، مع الاحتفاظ بمسافة واحدة
            txt = System.Text.RegularExpressions.Regex.Replace(txt, @"\s+", " ").Trim();

            // تحويل أول حرف من كل كلمة إلى كبير
            System.Globalization.TextInfo textInfo = System.Globalization.CultureInfo.CurrentCulture.TextInfo;
            txt = textInfo.ToTitleCase(txt.ToLower());

            // تحديث النص في TextBox
            Txt_ProName.Text = txt;

            // إعادة موقع المؤشر بعد التغيير
            Txt_ProName.SelectionStart = selectionStart;

        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            
            try
            {
                bool check = productvalidation();
                if (!check) return;

                string is_tax = checkTaxes.Checked ? "خاضع للضريبة" : "غير خاضع للضريبة";

                // التحقق إذا المادة موجودة مسبقًا
                tbl = db.readData("select * from Products where Pro_Name = N'" + Txt_ProName.Text + "'", "");
                if (tbl.Rows.Count > 0)
                {
                    MessageBox.Show("هذا السم مدخل مسبقا", "تأكيد");
                    return;
                }
                string unit = TXTUNIT.Text.Trim();
                // إضافة المادة
                string sql = @"
        insert into Products (
            Pro_ID, Pro_Name, Qty, Gomlaprice, Sale_Price, Tax_value, Sale_Pricetax,
            Parcode, Miniqty, Maxdiscount, Is_Tax, GroupID,
            Sale_Unitname, Sale_UnitID, Buy_UnitName, Buy_UnitID,
            Main_UnitName, Main_UnitID
        ) values (
            " + Txt_ID.Text + @",
            N'" + Txt_ProName.Text + @"',
            " + nudAllqty.Value + @",
            0,
            0,
            " + nud_Tax.Value + @",
            0,
            N'" + unit + @"',
            0,
            0,
            N'" + is_tax + @"',
            0,
            N'" + unit + @"',
            0,
            N'',
            0,
            N'',
            0
        )";

                db.excutData(sql, "");
                db.excutData("insert into Produts_Unit values(" + Txt_ID.Text + ",0,N'" + TXTUNIT.Text + "',0,0 )", "");

                MessageBox.Show("تم اضافة الصنف بنجاح", "تاكيد ", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // تحديث رقم المنتج تلقائيًا
                Autonumber();

                // تفريغ الحقول استعدادًا لإدخال المادة التالية
                Txt_ProName.Clear();
                nudAllqty.Value = 0;
                nud_Tax.Value = 0;
                txtbarcode.Clear();
                TXTUNIT.Clear();
                checkTaxes.Checked = false; // إعادة الـ CheckBox للوضع الافتراضي

                // وضع المؤشر في حقل اسم المادة مباشرة
                Txt_ProName.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ: " + ex.Message);
            }
        }

        private void nud_salePrice_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                decimal taxvalue = 0, saleprice = 0;
                saleprice = nud_salePrice.Value;
                taxvalue = (saleprice / 100) * nud_Tax.Value;
                if (checkTaxes.Checked == true)
                {
                    txtsalepriceaftertax.Text = (saleprice + taxvalue).ToString();
                }
                else
                {
                    txtsalepriceaftertax.Text = (saleprice).ToString();
                }
            }
            catch (Exception) { }
        }

        private void checkTaxes_CheckedChanged(object sender, EventArgs e)
        {
            if (checkTaxes.Checked == true)
            {
                nud_Tax.Value = 16;
            }
            else
            {
                nud_Tax.Value = 0;
            }
        }

        private void nud_Tax_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                decimal taxvalue = 0, saleprice = 0;
                saleprice = nud_salePrice.Value;
                taxvalue = (saleprice / 100) * nud_Tax.Value;
                if (checkTaxes.Checked == true)
                {
                    txtsalepriceaftertax.Text = (saleprice + taxvalue).ToString();
                }
                else
                {
                    txtsalepriceaftertax.Text = (saleprice).ToString();
                }
            }
            catch (Exception) { }
        }

        private void cbx_Unitsale_SelectedIndexChanged(object sender, EventArgs e)
        {
            //cbxsale.SelectedValue = cbx_Unitsale.SelectedValue;
            cbx_unitbuy.SelectedValue = cbx_Unitsale.SelectedValue;

        }

        private void btnaddqty_Click(object sender, EventArgs e)
        {
            if (cbx_store.Items.Count >= 1)
            {

                if (nudqtystore.Value < 0)
                {
                    MessageBox.Show("الرجاء ادخل الكمية", "تاكيد "); return;
                }
                if (nudbuypricestore.Value < 0)
                {
                    MessageBox.Show("الرجاء سعر الشراء", "تاكيد "); return;
                }
                dgvstore.Rows.Add(1);
                int indexrow = dgvstore.Rows.Count - 1;
                dgvstore.Rows[indexrow].Cells[0].Value = cbx_store.Text;
                dgvstore.Rows[indexrow].Cells[1].Value = nudqtystore.Value;
                dgvstore.Rows[indexrow].Cells[2].Value = nudbuypricestore.Value;

                decimal total = 0;
                for(int i = 0; i <= dgvstore.Rows.Count - 1; i++)
                {
                    total +=Convert.ToDecimal( dgvstore.Rows[i].Cells[1].Value);
                }
                nudAllqty.Value = total;
            }
        }

        private void btnremovestore_Click(object sender, EventArgs e)
        {
            if (cbx_store.Items.Count >= 1)
            {
                dgvstore.Rows.RemoveAt(dgvstore.CurrentCell.RowIndex);
                decimal total = 0;
                for (int i = 0; i <= dgvstore.Rows.Count - 1; i++)
                {
                    total += Convert.ToDecimal(dgvstore.Rows[i].Cells[1].Value);
                }
                nudAllqty.Value = total;

            }

        }

        private void btn_showgroup_Click(object sender, EventArgs e)
        {
           
           
        }

        private void btnaddunit_Click(object sender, EventArgs e)
        {
            if (cbxunit.Items.Count >= 1)
            {

                if (nudqtyinmain.Value < 0)
                {
                    MessageBox.Show("الرجاء ادخل العدد", "تاكيد "); return;
                }
                if (nudunitprice.Value < 0)
                {
                    MessageBox.Show("الرجاء سعر الوحدة", "تاكيد "); return;
                }
                //if (cbxunit.Text==cbx_Unitsale.Text)
                //{
                //    MessageBox.Show("لا يمكن اختيار الوحدة الصغرى مثل الوحدة الكبرى", "تاكيد "); return;
                //}
                string unit_name = cbxunit.Text;
                for(int i = 0; i <= dgvunit.Rows.Count - 1; i++)
                {
                    if (unit_name == dgvunit.Rows[i].Cells[0].Value.ToString())
                        {
                        MessageBox.Show("هذة الوحدة تم اضافتها من قبل", "تاكيد "); return;
                    }
                }
                dgvunit.Rows.Add(1);
                int indexrow = dgvunit.Rows.Count - 1;
                dgvunit.Rows[indexrow].Cells[0].Value = cbxunit.Text;
                dgvunit.Rows[indexrow].Cells[1].Value = nudqtyinmain.Value;
                dgvunit.Rows[indexrow].Cells[2].Value = nudunitprice.Value;

               
            }
        }

        private void btnremoveunit_Click(object sender, EventArgs e)
        {
            if (cbxunit.Items.Count >= 1)
            {
                dgvunit.Rows.RemoveAt(dgvunit.CurrentCell.RowIndex);
              

            }
        }

        private void nudqtyinmain_ValueChanged(object sender, EventArgs e)
        {
            try {
                
                nudunitprice.Value =Convert.ToDecimal( txtsalepriceaftertax.Text) / nudqtyinmain.Value;
            } catch (Exception) { }
        }

        private void btnlast_Click(object sender, EventArgs e)
        {
            tbl.Clear();
            tbl = db.readData("select count(Pro_ID) from Products", "");
            row = Convert.ToInt32(tbl.Rows[0][0]) - 1;
            show();
        }

        private void btnlaverse_Click(object sender, EventArgs e)
        {
            if (row == 0)
            {
                tbl.Clear();
                tbl = db.readData("select count(Pro_ID) from Products", "");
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
            tbl = db.readData("select count(Pro_ID) from Products", "");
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
            if (row == 0)
            {
                tbl.Clear();
                tbl = db.readData("select count(Pro_ID) from Products", "");
                row = Convert.ToInt32(tbl.Rows[0][0]) - 1;
                show();
            }
            else
            {
                row--;
                show();
            }
        }

        private void btnsearsh_Click(object sender, EventArgs e)
        {
            tbl.Clear();
            tbl = db.readData("select * from Products where Pro_Name like N'%"+txtsearsh.Text+"%'", "");
            if (tbl.Rows.Count <= 0)
            {
                MessageBox.Show("هذة الشاشة لا يوجد بها بيانات");
            }
            else
            {
                try
                {
                    Txt_ID.Text = tbl.Rows[row][0].ToString();
                    Txt_ProName.Text = tbl.Rows[row][1].ToString();
                    nudAllqty.Value = Convert.ToDecimal(tbl.Rows[row][2]);
                    nud_gomlaprice.Value = Convert.ToDecimal(tbl.Rows[row][3]);

                    nud_salePrice.Value = Convert.ToDecimal(tbl.Rows[row][4]);
                    nud_Tax.Value = Convert.ToDecimal(tbl.Rows[row][5]);
                    txtsalepriceaftertax.Text = tbl.Rows[row][6].ToString();
                    txtbarcode.Text = tbl.Rows[row][7].ToString();
                    nud_minqty.Value = Convert.ToDecimal(tbl.Rows[row][8]);
                    nud_Discount.Value = Convert.ToDecimal(tbl.Rows[row][9]);
                    if (tbl.Rows[row][10].ToString() == "خاضع للضريبة")
                    {
                        checkTaxes.Checked = true;
                    }
                    else
                    {
                        checkTaxes.Checked = false;
                    }
                    cbxgroup.SelectedValue = Convert.ToDecimal(tbl.Rows[row][11]);
                    cbxsale.SelectedValue = Convert.ToDecimal(tbl.Rows[row][13]);
                    cbx_unitbuy.SelectedValue = Convert.ToDecimal(tbl.Rows[row][15]);
                    cbx_Unitsale.SelectedValue = Convert.ToDecimal(tbl.Rows[row][17]);
                }
                catch (Exception) { }
                try
                {

                    DataTable tblstore = new DataTable();
                    tblstore.Clear();
                    tblstore = db.readData("select * from product_qty where Pro_ID=" + Txt_ID.Text + "", "");
                    dgvstore.Rows.Clear();
                    if (tblstore.Rows.Count >= 1)
                    {
                        foreach (DataRow row in tblstore.Rows)
                        {
                            dgvstore.Rows.Add(1);
                            int indexrow = dgvstore.Rows.Count - 1;
                            dgvstore.Rows[indexrow].Cells[0].Value = row[2];
                            dgvstore.Rows[indexrow].Cells[1].Value = row[3];
                            dgvstore.Rows[indexrow].Cells[2].Value = row[4];

                        }
                    }

                }
                catch (Exception) { }

                try
                {

                    DataTable tblunit = new DataTable();
                    tblunit.Clear();
                    tblunit = db.readData("select * from Produts_Unit where Pro_ID=" + Txt_ID.Text + "", "");
                    dgvunit.Rows.Clear();
                    if (tblunit.Rows.Count >= 1)
                    {
                        foreach (DataRow row in tblunit.Rows)
                        {
                            dgvunit.Rows.Add(1);
                            int indexrow = dgvunit.Rows.Count - 1;
                            dgvunit.Rows[indexrow].Cells[0].Value = row[2];
                            dgvunit.Rows[indexrow].Cells[1].Value = row[3];
                            dgvunit.Rows[indexrow].Cells[2].Value = row[4];

                        }
                    }

                }
                catch (Exception) { }
            }
        }

        private void txtsearshbarcode_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (txtsearshbarcode.Text != "")
                {

                    tbl.Clear();
                    tbl = db.readData("select * from Products where Parcode like N'%" + txtsearshbarcode.Text + "%'", "");
                    if (tbl.Rows.Count <= 0)
                    {
                       
                    }
                    else
                    {
                        try
                        {
                            Txt_ID.Text = tbl.Rows[row][0].ToString();
                            Txt_ProName.Text = tbl.Rows[row][1].ToString();
                            nudAllqty.Value = Convert.ToDecimal(tbl.Rows[row][2]);
                            nud_gomlaprice.Value = Convert.ToDecimal(tbl.Rows[row][3]);

                            nud_salePrice.Value = Convert.ToDecimal(tbl.Rows[row][4]);
                            nud_Tax.Value = Convert.ToDecimal(tbl.Rows[row][5]);
                            txtsalepriceaftertax.Text = tbl.Rows[row][6].ToString();
                            txtbarcode.Text = tbl.Rows[row][7].ToString();
                            nud_minqty.Value = Convert.ToDecimal(tbl.Rows[row][8]);
                            nud_Discount.Value = Convert.ToDecimal(tbl.Rows[row][9]);
                            if (tbl.Rows[row][10].ToString() == "خاضع للضريبة")
                            {
                                checkTaxes.Checked = true;
                            }
                            else
                            {
                                checkTaxes.Checked = false;
                            }
                            cbxgroup.SelectedValue = Convert.ToDecimal(tbl.Rows[row][11]);
                            cbxsale.SelectedValue = Convert.ToDecimal(tbl.Rows[row][13]);
                            cbx_unitbuy.SelectedValue = Convert.ToDecimal(tbl.Rows[row][15]);
                            cbx_Unitsale.SelectedValue = Convert.ToDecimal(tbl.Rows[row][17]);
                        }
                        catch (Exception) { }
                        try
                        {

                            DataTable tblstore = new DataTable();
                            tblstore.Clear();
                            tblstore = db.readData("select * from product_qty where Pro_ID=" + Txt_ID.Text + "", "");
                            dgvstore.Rows.Clear();
                            if (tblstore.Rows.Count >= 1)
                            {
                                foreach (DataRow row in tblstore.Rows)
                                {
                                    dgvstore.Rows.Add(1);
                                    int indexrow = dgvstore.Rows.Count - 1;
                                    dgvstore.Rows[indexrow].Cells[0].Value = row[2];
                                    dgvstore.Rows[indexrow].Cells[1].Value = row[3];
                                    dgvstore.Rows[indexrow].Cells[2].Value = row[4];

                                }
                            }

                        }
                        catch (Exception) { }

                        try
                        {

                            DataTable tblunit = new DataTable();
                            tblunit.Clear();
                            tblunit = db.readData("select * from Produts_Unit where Pro_ID=" + Txt_ID.Text + "", "");
                            dgvunit.Rows.Clear();
                            if (tblunit.Rows.Count >= 1)
                            {
                                foreach (DataRow row in tblunit.Rows)
                                {
                                    dgvunit.Rows.Add(1);
                                    int indexrow = dgvunit.Rows.Count - 1;
                                    dgvunit.Rows[indexrow].Cells[0].Value = row[2];
                                    dgvunit.Rows[indexrow].Cells[1].Value = row[3];
                                    dgvunit.Rows[indexrow].Cells[2].Value = row[4];

                                }
                               
                            }
                          
                        }
                        catch (Exception) { }
                        
                    }
                     e.Handled = true;
                }
               
            }
           
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            Autonumber();
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            //bool check = false;
            //check = productvalidation();
            //if (check == true)
            //{
                string is_tax = "";
                if (checkTaxes.Checked == true)
                {
                    is_tax = "خاضع للضريبة";
                }
                else
                {
                    is_tax = "غير خاضع للضريبة";
                }

                //db.excutData("update  Products set Pro_Name=N'" + Txt_ProName.Text + "',Qty=" + nudAllqty.Value + ",Gomlaprice=" + nud_gomlaprice.Value + ",Sale_Price=" + nud_salePrice.Value + ",Tax_value=" + nud_Tax.Value + ",Sale_Pricetax='" + txtsalepriceaftertax.Text + "',Parcode=N'" + txtbarcode.Text + "',Miniqty=" + nud_minqty.Value + ",Maxdiscount=" + nud_Discount.Value + ",Is_Tax=N'" + is_tax + "',GroupID=" + cbxgroup.SelectedValue + ",Sale_Unitname=N'" + cbxsale.Text + "',Sale_UnitID=" + cbxsale.SelectedValue + ",Buy_UnitName=N'" + cbx_unitbuy.Text + "',Buy_UnitID=" + cbx_unitbuy.SelectedValue + ",main_UnitName=N'" + cbx_Unitsale.Text + "',Main_UnitID=" + cbx_Unitsale.SelectedValue + "where Pro_ID= " + Txt_ID.Text + "","");
                db.excutData("update Products set Pro_Name=N'" + Txt_ProName.Text + "',Tax_value=" + nud_Tax.Value + ",Is_Tax=N'"+is_tax+"',Parcode=N'" + txtbarcode.Text + "',Qty=" + nudAllqty.Value + ",Sale_Unitname=N'"+TXTUNIT.Text+ "'where Pro_ID= " + Txt_ID.Text + "", "");
                //db.excutData("delete from product_qty where Pro_ID= " + Txt_ID.Text + "","");

                //for (int i = 0; i <= dgvstore.Rows.Count - 1; i++)
                //{
                //    try
                //    {
                //        int storeid = 0;
                //        storeid = Convert.ToInt32(db.readData("select * from Store where Store_Name=N'" + dgvstore.Rows[i].Cells[0].Value + "'", "").Rows[0][0]);

                //        db.excutData("insert into product_qty values(" + Txt_ID.Text + "," + storeid + ",N'" + dgvstore.Rows[i].Cells[0].Value + "'," + dgvstore.Rows[i].Cells[1].Value + "," + dgvstore.Rows[i].Cells[2].Value + "," + txtsalepriceaftertax.Text + " )","");
                //    }
                //    catch (Exception) { }



                //}
                //db.excutData("delete from Produts_Unit where Pro_ID= " + Txt_ID.Text + "","");
                //for (int i = 0; i <= dgvunit.Rows.Count - 1; i++)
                //{
                //    try
                //    {

                //        int unitid = 0;
                //        unitid = Convert.ToInt32(db.readData("select * from Unit where Unit_Name=N'" + dgvunit.Rows[i].Cells[0].Value + "'", "").Rows[0][0]);

                //        db.excutData("insert into Produts_Unit values(" + Txt_ID.Text + "," + unitid + ",N'" + dgvunit.Rows[i].Cells[0].Value + "'," + dgvunit.Rows[i].Cells[1].Value + "," + dgvunit.Rows[i].Cells[2].Value + "," + txtsalepriceaftertax.Text + " )","");

                //    }
                //    catch (Exception) { }
                //}
                //string unit_name = cbx_Unitsale.Text;
                //for (int i = 0; i <= dgvunit.Rows.Count - 1; i++)
                //{
                //    if (unit_name == dgvunit.Rows[i].Cells[0].Value.ToString())
                //    {
                //        MessageBox.Show("تم تعديل الصنف بنجاح", "تاكيد ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //        Autonumber();
                //         return;
                //    }
                //}
                //db.excutData("insert into Produts_Unit values(" + Txt_ID.Text + "," + cbx_Unitsale.SelectedValue + ",N'" + cbx_Unitsale.Text + "',1," + txtsalepriceaftertax.Text + "," + txtsalepriceaftertax.Text + " )","");

                MessageBox.Show("تم تعديل الصنف بنجاح", "تاكيد ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Autonumber();
          
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل انت متاكد من عملية مسح البانات", "تاكيد",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)==DialogResult.Yes)
            {
                db.readData("delete from product_qty where Pro_ID= " + Txt_ID.Text + "", "");
                //db.excutData("delete from Produts_Unit where Pro_ID= " + Txt_ID.Text + "","");
                //db.excutData("delete from Products where Pro_ID= " + Txt_ID.Text + "","");
                Autonumber();
            }
        }

        private void btndeleteall_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل انت متاكد من عملية مسح البانات", "تاكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                //db.readData("delete from product_qty ", "");
                //db.excutData("delete from Produts_Unit ","");
                db.excutData("delete from Products ","");
                Autonumber();
            }
        }

        private void frm_Product_FormClosing(object sender, FormClosingEventArgs e)
        {
            try {

                frm_Buy.GetformBuy.fillitem();



            } catch (Exception) { }
        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void txtsearsh_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                tbl.Clear();
                tbl = db.readData("select * from Products where Pro_Name like N'%" + txtsearsh.Text + "%'", "");

                if (tbl.Rows.Count > 0)
                {
                    try
                    {
                        Txt_ID.Text = tbl.Rows[row][0].ToString();
                        Txt_ProName.Text = tbl.Rows[row][1].ToString();
                        nud_Tax.Value = Convert.ToDecimal(tbl.Rows[row][5]);
                        txtbarcode.Text = tbl.Rows[row][7].ToString();
                        nud_minqty.Value = Convert.ToDecimal(tbl.Rows[row][8]);

                        checkTaxes.Checked = tbl.Rows[row][10].ToString() == "خاضع للضريبة";
                        TXTUNIT.Text = tbl.Rows[row][12].ToString();
                    }
                    catch (Exception)
                    {
                        // يمكن عرض رسالة أو تجاهل
                    }

                    // بعد تعبئة Txt_ID نقرأ الكمية
                    try
                    {
                        decimal qtty = 0;
                        DataTable tblsearch = new DataTable();
                        tblsearch = db.readData("select Qty from Products where Pro_ID = " + Txt_ID.Text, "");

                        if (tblsearch.Rows.Count > 0)
                        {
                            decimal.TryParse(tblsearch.Rows[0]["Qty"].ToString(), out qtty);
                            nudAllqty.Value = qtty;
                        }
                        else
                        {
                            nudAllqty.Value = 0;
                        }
                    }
                    catch (Exception)
                    {
                        nudAllqty.Value = 0;
                    }
                }
            }

        }

        private void Txt_ProName_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void TXTUNIT_TextChanged(object sender, EventArgs e)
        {
            string txt = Txt_ProName.Text;

            // إزالة المسافات الزائدة بين الكلمات، مع الاحتفاظ بمسافة واحدة
            txt = System.Text.RegularExpressions.Regex.Replace(txt, @"\s+", " ").Trim();

            // تحويل أول حرف من كل كلمة إلى كبير
            System.Globalization.TextInfo textInfo = System.Globalization.CultureInfo.CurrentCulture.TextInfo;
            txt = textInfo.ToTitleCase(txt.ToLower());

            // تحديث النص في TextBox
            Txt_ProName.Text = txt;
        }
    }
   
  
}