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
    public partial class frm_updateQtySale : DevExpress.XtraEditors.XtraForm
    {
        public frm_updateQtySale()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();
        private void frm_updateQtySale_Load(object sender, EventArgs e)
        {

            if (Properties.Settings.Default.ItemDiscount != 0)
            {
                Properties.Settings.Default.ItemDiscount = 0;
                Properties.Settings.Default.Save();
            }

            txtqty.Text = (Properties.Settings.Default.ItemQty).ToString();
            txtprice.Text= Properties.Settings.Default.ItemSalePrice.ToString();
            //txtpricetax.Text =Properties.Settings.Default.ItemSalePriceTax.ToString();
            txtdiscount.Text = (Properties.Settings.Default.ItemDiscount).ToString();

            cbxunit.Text = (Properties.Settings.Default.ItemUnit).ToString();
          
          
            Properties.Settings.Default.Save();
            txtqty.Focus();
        }

        private void btnaddmoard_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.ItemQty = Convert.ToDecimal(txtqty.Text);
            Properties.Settings.Default.ItemSalePrice = Convert.ToDecimal(txtprice.Text);
            //Properties.Settings.Default.ItemSalePriceTax = Convert.ToDecimal(txtpricetax.Text);
            Properties.Settings.Default.ItemDiscount = Convert.ToDecimal(txtdiscount.Text);

            Properties.Settings.Default.ItemUnit = (cbxunit.Text).ToString();
          
            Properties.Settings.Default.Save();
            Close();
        }

        private void frm_updateQtySale_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Properties.Settings.Default.ItemQty = Convert.ToDecimal(txtqty.Text);
                Properties.Settings.Default.ItemSalePrice = Convert.ToDecimal(txtprice.Text);
                //Properties.Settings.Default.ItemSalePriceTax = Convert.ToDecimal(txtpricetax.Text);
                Properties.Settings.Default.ItemDiscount = Convert.ToDecimal(txtdiscount.Text);


                Properties.Settings.Default.ItemUnit = (cbxunit.Text).ToString();
               
                Properties.Settings.Default.Save();
                Close();

            }
        }

        private void frm_updateQtySale_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                int index = frm_Sale.GetformSale.dgvSale.SelectedRows[0].Index;

                frm_Sale.GetformSale.dgvSale.Rows[index].Cells[2].Value = Properties.Settings.Default.ItemUnit;
                frm_Sale.GetformSale.dgvSale.Rows[index].Cells[3].Value = Properties.Settings.Default.ItemQty;
                frm_Sale.GetformSale.dgvSale.Rows[index].Cells[4].Value = Properties.Settings.Default.ItemSalePrice;

                //frm_Sale.GetformSale.dgvSale.Rows[index].Cells[4].Value = Properties.Settings.Default.ItemSalePriceTax;
                frm_Sale.GetformSale.dgvSale.Rows[index].Cells[5].Value = Properties.Settings.Default.ItemDiscount;
              

            }
            catch (Exception) { }
        }

        private void txtprice_TextChanged(object sender, EventArgs e)
        {
            //    decimal tax = 0, proid = 0;
            //    try
            //    {
            //        // Assuming you're using an existing instance of frm_Buy
            //        frm_Sale frm = (frm_Sale)Application.OpenForms["frm_Sale"]; // Get an existing form instance

            //        if (frm != null && frm.dgvSale.CurrentRow != null)
            //        {
            //            // Get the product ID from the current row of the DataGridView
            //            proid = Convert.ToDecimal(frm.dgvSale.CurrentRow.Cells[0].Value);

            //            // SQL query to get tax value
            //            string query = "SELECT Tax_value FROM Products WHERE Pro_ID = " + proid;

            //            // Assuming db.readData returns a DataTable
            //            DataTable dt = db.readData(query, "");

            //            if (dt.Rows.Count > 0)
            //            {
            //                // Retrieve the tax value from the query result
            //                tax = Convert.ToDecimal(dt.Rows[0]["Tax_value"]);
            //            }

            //            // Check if txtprice has a valid decimal value
            //            if (decimal.TryParse(txtprice.Text, out decimal price))
            //            {
            //                // Calculate price with tax and update txtpricetax
            //                txtpricetax.Text = (price * (1 + tax / 100)).ToString();

            //            }
            //            else
            //            {
            //                txtpricetax.Text = "0"; // Set to 0 if txtprice is invalid
            //            }
            //        }
            //    }
            //    catch (Exception ex)
            //    {
            //        // Log the exception or show a message for debugging
            //        MessageBox.Show("An error occurred: " + ex.Message);
            //    }
            //}

            //private void cbxunit_SelectionChangeCommitted(object sender, EventArgs e)
            //{
            //    DataTable tblitems = new DataTable();
            //    tblitems.Clear();
            //    DataTable tblprice = new DataTable();
            //    tblprice.Clear();

            //    DataTable tblunite = new DataTable();
            //    tblunite.Clear();
            //    try
            //    {
            //        int countQty = 0;
            //        try
            //        {
            //            countQty = Convert.ToInt32(db.readData("select count(Pro_ID) from product_qty where Pro_ID=" + Properties.Settings.Default.Pro_ID + "", "").Rows[0][0]);
            //        }
            //        catch (Exception) { }

            //        tblprice = db.readData("select * from product_qty where Pro_ID=" + Properties.Settings.Default.Pro_ID + "", "");
            //        string saleprice = tblprice.Rows[countQty - 1][4].ToString();
            //        tblunite = db.readData("select * from Produts_Unit where Pro_ID=" + Properties.Settings.Default.Pro_ID + " and Unit_ID=" + cbxunit.SelectedValue + "", "");
            //        decimal realprice = 0;
            //        try
            //        {

            //            realprice = Convert.ToDecimal(saleprice) / Convert.ToDecimal(tblunite.Rows[0][3]);

            //        }
            //        catch (Exception) { }
            //        txtpricetax.Text = Math.Round(realprice, 2) + "";
            //    }
            //    catch (Exception) { }
        }
        private void cbxunit_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                int countQty = 0;
                DataTable tblprice = db.readData("select count(Pro_ID) from product_qty where Pro_ID=" + Properties.Settings.Default.Pro_ID, "");
                if (tblprice.Rows.Count > 0)
                    countQty = Convert.ToInt32(tblprice.Rows[0][0]);

                tblprice = db.readData("select * from product_qty where Pro_ID=" + Properties.Settings.Default.Pro_ID, "");

                // السعر قبل الضريبة من جدول product_qty
                string priceBeforeTaxStr = tblprice.Rows[countQty - 1][4].ToString();

                // حساب سعر الوحدة
                DataTable tblunite = db.readData("select * from Produts_Unit where Pro_ID=" + Properties.Settings.Default.Pro_ID + " and Unit_ID=" + cbxunit.SelectedValue, "");
                decimal realprice = 0;

                if (tblunite.Rows.Count > 0)
                {
                    decimal conversionQty = Convert.ToDecimal(tblunite.Rows[0][3]);
                    realprice = Convert.ToDecimal(priceBeforeTaxStr) / conversionQty;
                }

                // وضع السعر قبل الضريبة في TextBox الصحيح
                txtprice.Text = Math.Round(realprice, 3).ToString("0.###");
            }
            catch (Exception)
            {
                // تجاهل الخطأ أو يمكنك عرض رسالة
            }
        }

        private void txtpricetax_TextChanged(object sender, EventArgs e)
        {
            //decimal tax = 0, proid = 0;
            //try
            //{
            //    // الحصول على نموذج الفاتورة المفتوح
            //    frm_Sale frm = (frm_Sale)Application.OpenForms["frm_Sale"];

            //    if (frm != null && frm.dgvSale.CurrentRow != null)
            //    {
            //        // الحصول على معرف المنتج من الصف الحالي
            //        proid = Convert.ToDecimal(frm.dgvSale.CurrentRow.Cells[0].Value);

            //        // استعلام للحصول على نسبة الضريبة
            //        string query = "SELECT Tax_value FROM Products WHERE Pro_ID = " + proid;
            //        DataTable dt = db.readData(query, "");

            //        if (dt.Rows.Count > 0)
            //        {
            //            tax = Convert.ToDecimal(dt.Rows[0]["Tax_value"]);
            //        }

            //        // التحقق من أن txtpricetax يحتوي على قيمة عشرية صالحة
            //        if (decimal.TryParse(txtpricetax.Text, out decimal priceWithTax))
            //        {
            //            // حساب السعر قبل الضريبة
            //            decimal priceWithoutTax = priceWithTax / (1 + tax / 100);
            //            txtprice.Text = priceWithoutTax.ToString("N2"); // N2 لعرض منزلتين عشريتين
            //        }
            //        else
            //        {
            //            txtprice.Text = "0";
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("حدث خطأ: " + ex.Message);
            //}
        }
    }
   
}