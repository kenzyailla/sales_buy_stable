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
    public partial class frm_Update_Buy : DevExpress.XtraEditors.XtraForm
    {
        public frm_Update_Buy()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();
        public int Number_sale_ = 0;
        public void fillitem()
        {
            cbxitem.DataSource = db.readData("select * from Products", "");
            cbxitem.DisplayMember = "Pro_Name";
            cbxitem.ValueMember = "Pro_ID";

        }
        public void kolhom()
        {
            cbxmoard.DataSource = db.readData("select * from Kolhom", "");
            cbxmoard.DisplayMember = "Kol_Name";
            cbxmoard.ValueMember = "Kol_ID";


        }
        public void fillcust()
        {
            cbxmoard.DataSource = db.readData("select * from Customers", "");
            cbxmoard.DisplayMember = "Cust_Name";
            cbxmoard.ValueMember = "Cust_ID";


        }

        private void frm_Update_Buy_Load(object sender, EventArgs e)
        {
            fillcust();
            kolhom();
            fillitem();

            try
            {


            }
            catch (Exception) { }
            dtpdate.Text = DateTime.Now.ToLongDateString();
            dtpangel.Text = DateTime.Now.ToLongDateString();
            rdbagel.Checked = true;
        }

        private void cbxmoard_KeyDown(object sender, KeyEventArgs e)
        {
            frm_Namesearsh frm = new frm_Namesearsh();
            if (e.KeyCode == Keys.Enter)
            {
                frm.txt_searsh.Text = cbxmoard.Text;
                frm.ShowDialog();
                if (frm.isok == true)
                {
                    cbxmoard.Text = frm.dgvsearsh.CurrentRow.Cells[1].Value.ToString();
                }
            }
        }
     
        private void txtId_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
               
                try
                {
                    show();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطأ في تحميل البيانات: " + ex.Message);
                }
              

            }
        }
        public void show()
        {
            dgvSaleUpdate.DataSource = null;
            dgvSaleUpdate.Rows.Clear();
            dgvSaleUpdate.Refresh();

            // =========================
            // 1) جلب رأس الفاتورة
            // =========================
            DataTable tblHead = db.readData(
                "SELECT Order_ID, [Date], Sup_ID FROM Buy WHERE Order_ID = " + txtId.Text,
                ""
            );

            if (tblHead.Rows.Count == 0)
            {
                MessageBox.Show("لا توجد فاتورة بهذا الرقم");
                return;
            }

            try
            {
                dtpdate.Text = tblHead.Rows[0]["Date"].ToString();
                cbxmoard.SelectedValue = tblHead.Rows[0]["Sup_ID"];
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل رأس الفاتورة: " + ex.Message);
                return;
            }

            // =========================
            // 2) جلب التفاصيل + اسم الصنف مرة واحدة
            // =========================
            DataTable tblDetails = db.readData(@"
        SELECT
            d.Pro_ID,
            p.Pro_Name,
            d.Unit_Name,
            d.Qty,
            d.[Price _Tax],
            d.discount,
            d.total
        FROM Buy_Detalies d
        INNER JOIN Products p ON p.Pro_ID = d.Pro_ID
        WHERE d.Order_ID = " + txtId.Text,
                ""
            );

            dgvSaleUpdate.Rows.Clear();

            foreach (DataRow row in tblDetails.Rows)
            {
                int index = dgvSaleUpdate.Rows.Add();

                dgvSaleUpdate.Rows[index].Cells[0].Value = row["Pro_ID"];
                dgvSaleUpdate.Rows[index].Cells[1].Value = row["Pro_Name"];
                dgvSaleUpdate.Rows[index].Cells[2].Value = row["Unit_Name"];
                dgvSaleUpdate.Rows[index].Cells[3].Value = row["Qty"];
                dgvSaleUpdate.Rows[index].Cells[4].Value = row["Price _Tax"];
                dgvSaleUpdate.Rows[index].Cells[5].Value = row["discount"];

                decimal qty = Convert.ToDecimal(row["Qty"]);
                decimal priceTax = Convert.ToDecimal(row["Price _Tax"]);
                decimal discount = Convert.ToDecimal(row["discount"]);

                decimal lineTotal = (qty * priceTax) - discount;
                dgvSaleUpdate.Rows[index].Cells[6].Value = Math.Round(lineTotal, 3);

            }

            // =========================
            // 3) تحديث الإجمالي
            // =========================
            try
            {
                decimal total = 0;
                foreach (DataGridViewRow r in dgvSaleUpdate.Rows)
                {
                    if (r.IsNewRow) continue;
                    if (r.Cells[6].Value == null) continue;

                    total += Convert.ToDecimal(r.Cells[6].Value);
                }

                txttotal.Text = Math.Round(total, 2).ToString();
                label7.Text = dgvSaleUpdate.Rows.Count.ToString();
            }
            catch { }
            RecalculateTotals();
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

        private void dgvSaleUpdate_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            UpdatQty();
            try
            {
                int index = dgvSaleUpdate.SelectedRows[0].Index;

                dgvSaleUpdate.Rows[index].Cells[2].Value = Properties.Settings.Default.ItemUnit;
                dgvSaleUpdate.Rows[index].Cells[3].Value = Properties.Settings.Default.ItemQty;

                dgvSaleUpdate.Rows[index].Cells[4].Value = Properties.Settings.Default.ItemSalePriceTax;
                dgvSaleUpdate.Rows[index].Cells[5].Value = Properties.Settings.Default.ItemDiscount;


            }
            catch (Exception) { }
            try
            {
                decimal Totalorder = 0, disc = 0, totbefor = 0;
                for (int i = 0; i <= dgvSaleUpdate.Rows.Count - 1; i++)
                {
                    Totalorder += Convert.ToDecimal(dgvSaleUpdate.Rows[i].Cells[6].Value);
                    disc += Convert.ToDecimal(dgvSaleUpdate.Rows[i].Cells[5].Value);
                    totbefor += Convert.ToDecimal(dgvSaleUpdate.Rows[i].Cells[4].Value) * Convert.ToDecimal(dgvSaleUpdate.Rows[i].Cells[3].Value);
                }
               
                txttotal.Text = Math.Round(Totalorder, 2).ToString();
                label7.Text = (dgvSaleUpdate.Rows.Count).ToString();


            }
            catch (Exception) { }
            RecalculateTotals();
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            if (dgvSaleUpdate.Rows.Count >= 1)
            {
                int index = dgvSaleUpdate.SelectedRows[0].Index;
                dgvSaleUpdate.Rows.RemoveAt(index);
                if (dgvSaleUpdate.Rows.Count <= 0)
                {
                    txttotal.Text = "0";
                }

                try
                {
                    decimal mag = 0;
                    for (int i = 0; i <= dgvSaleUpdate.Rows.Count - 1; i++)
                    {
                        mag += Convert.ToDecimal(dgvSaleUpdate.Rows[i].Cells[6].Value);
                        dgvSaleUpdate.ClearSelection();
                        dgvSaleUpdate.FirstDisplayedScrollingRowIndex = dgvSaleUpdate.Rows.Count - 1;
                        dgvSaleUpdate.Rows[dgvSaleUpdate.Rows.Count - 1].Selected = true;
                    }
                    txttotal.Text = Math.Round(mag, 2).ToString();
                    label7.Text = (dgvSaleUpdate.Rows.Count).ToString();
                }
                catch (Exception) { }
            }
        }
        private void payorder()
        {
            DataTable tbluint = new DataTable();
            tbluint.Clear();

            DataTable tblqty = new DataTable();
            tblqty.Clear();
            db.excutData("delete from DEPARTMENT where order_id=" + txtId.Text + "", "");
            db.excutData("delete from Buy_Detalies where order_id=" + txtId.Text + "", "");
            db.excutData("delete from Taxes_Report where Order_Num=" + txtId.Text + "", "");
            if (dgvSaleUpdate.Rows.Count >= 1)
            {
                if (cbxmoard.Items.Count <= 0)
                {
                    MessageBox.Show("من فضلك اختر مورد"); return;
                }
              
                try
                {
                    if (dgvSaleUpdate.Rows.Count >= 1)
                    {
                        Properties.Settings.Default.Total_Order = Convert.ToDecimal(txttotal.Text);
                        Properties.Settings.Default.Save();

                        frm_PayBuy frm = new frm_PayBuy();
                        frm.ShowDialog();
                    }
                    if (Properties.Settings.Default.checkbutton == true)
                    {

                       string d = dtpdate.Value.ToString("yyyy/MM/dd");
                        decimal pricebefortax = 0, taxvalue = 0, tax = 0, motgaire = 0, debit = 0, credit = 0, balance = 0, priceaftertax = 0, realqty = 0, totaltax = 0, totalbefortax = 0, magmoebefortax = 0, magmoetaxx = 0, magmoe = 0;


                        db.excutData("insert into Buy values(" + txtId.Text + ",N'" + d + "'," + cbxmoard.SelectedValue + ")", "");


                        string typeorder = "";
                        typeorder = "فاتورة مشتريات";

                        debit = Convert.ToDecimal(txttotal.Text);
                        balance = debit - credit;
                        credit = 0;
                        balance = 0;
                        if (rdbcash.Checked == true)
                        {
                            credit = Convert.ToDecimal(txttotal.Text);
                            db.excutData("insert into DEPARTMENT values(" + txtId.Text + ",N'" + typeorder + "'," + cbxmoard.SelectedValue + ",0,N'" + d + "'," + credit + "," + debit + "," + balance + ")", "");
                        }
                        else
                        {
                            db.excutData("insert into DEPARTMENT values(" + txtId.Text + ",N'" + typeorder + "'," + cbxmoard.SelectedValue + ",0,N'" + d + "'," + credit + "," + debit + "," + balance + ")", "");

                        }
                        for (int i = 0; i <= dgvSaleUpdate.Rows.Count - 1; i++)
                        {
                            taxvalue = Convert.ToDecimal(db.readData("select * from Products where Pro_ID=" + dgvSaleUpdate.Rows[i].Cells[0].Value + "", "").Rows[0][5]);
                            magmoe = Convert.ToDecimal(dgvSaleUpdate.Rows[i].Cells[6].Value);
                            motgaire = 1;
                            pricebefortax = Math.Round(Convert.ToDecimal(dgvSaleUpdate.Rows[i].Cells[4].Value), 3, MidpointRounding.AwayFromZero) / (motgaire + (taxvalue / 100));
                            tax = ((Math.Round(Convert.ToDecimal(dgvSaleUpdate.Rows[i].Cells[4].Value), 3, MidpointRounding.AwayFromZero)) - pricebefortax) * Convert.ToDecimal(dgvSaleUpdate.Rows[i].Cells[3].Value);

                            totaltax = Math.Round(tax, 3, MidpointRounding.AwayFromZero);

                            db.excutData("insert into Buy_Detalies (Order_ID,Sup_ID,Pro_ID,Date,Qty,User_Name,price,discount,total,Totalorder,tax_Value,[Price _Tax],Unit_Name) values(" + txtId.Text + "," + cbxmoard.SelectedValue + "," + dgvSaleUpdate.Rows[i].Cells[0].Value + ",N'" + d + "'," + dgvSaleUpdate.Rows[i].Cells[3].Value + ",'123'," + pricebefortax + "," + dgvSaleUpdate.Rows[i].Cells[5].Value + "," + pricebefortax + "," + txttotal.Text + "," + tax + "," + dgvSaleUpdate.Rows[i].Cells[4].Value + ",N'" + dgvSaleUpdate.Rows[i].Cells[2].Value + "')", "");
                            realqty = Convert.ToDecimal(dgvSaleUpdate.Rows[i].Cells[3].Value);
                            db.excutData("update Products set Qty=Qty+" + realqty + " where Pro_ID=" + dgvSaleUpdate.Rows[i].Cells[0].Value + "", "");

                            totalbefortax = pricebefortax * Convert.ToDecimal(dgvSaleUpdate.Rows[i].Cells[3].Value);
                            magmoebefortax = totalbefortax;
                            magmoetaxx += tax;
                            string buy = "";
                            if (taxvalue == 16)
                            {


                                buy = "فاتورة مشتريات";
                                db.excutData("insert into Taxes_Report (Order_Num,Order_Type,Order_Date,Cust_Name,Sup_Name,Total_Order,Total_Tax,Total_Aftertax,TaxNo)values(" + txtId.Text + ",N'" + buy + "',N'" + d + "',N'لا يوجد',N'" + cbxmoard.Text + "'," + magmoebefortax + "," + totaltax + "," + magmoe + "," + taxvalue + ")", "");


                            }
                            else if (taxvalue == 4)
                            {
                                buy = "4% مشتريات";
                                db.excutData("insert into Taxes_Report (Order_Num,Order_Type,Order_Date,Cust_Name,Sup_Name,Total_Order,Total_Tax,Total_Aftertax,TaxNo)values(" + txtId.Text + ",N'" + buy + "',N'" + d + "',N'لا يوجد',N'" + cbxmoard.Text + "'," + magmoebefortax + "," + totaltax + "," + magmoe + "," + taxvalue + ")", "");


                            }
                            else if (taxvalue == 0)
                            {
                                buy = "مشتريات صفرية ";
                                db.excutData("insert into Taxes_Report (Order_Num,Order_Type,Order_Date,Cust_Name,Sup_Name,Total_Order,Total_Tax,Total_Aftertax,TaxNo)values(" + txtId.Text + ",N'" + buy + "',N'" + d + "',N'لا يوجد',N'" + cbxmoard.Text + "'," + magmoebefortax + "," + totaltax + "," + magmoe + "," + taxvalue + ")", "");

                            }
                        }






                     
                       
                    }
                   

                }
                catch (Exception) { }
              
            }
            txtbarcod.Clear();
            txtId.Clear();
            txttotal.Clear();
            dgvSaleUpdate.Rows.Clear();
        }

        private void txtbarcod_TextChanged(object sender, EventArgs e)
        {
            DataTable tblitems = new DataTable();
            tblitems.Clear();

            DataTable tblPrice = new DataTable();
            tblPrice.Clear();

            DataTable tblunit = new DataTable();
            tblunit.Clear();
            DataTable tblpro = new DataTable();
            tblpro.Clear();

            tblitems = db.readData("select * from Products where Pro_Name=N'" + txtbarcod.Text + "'", "");


            if (tblitems.Rows.Count >= 1)
            {
                try
                {

                    cbxitem.SelectedValue = Convert.ToDecimal(tblitems.Rows[0][0]);

                }
                catch (Exception) { }

                int countqty = 0;
                try
                {
                    countqty = Convert.ToInt32(db.readData("select count(Pro_ID) from Product_Qty where Pro_ID=" + cbxitem.SelectedValue + "", "").Rows[0][0]);
                }
                catch (Exception) { }
                tblPrice = db.readData("select * from Product_Qty where Pro_ID=" + cbxitem.SelectedValue + "", "");

                tblpro = db.readData("select * from Products where Pro_ID=" + cbxitem.SelectedValue + "", "");

                try
                {
                    string roductid = tblitems.Rows[0][0].ToString();
                    string productname = tblitems.Rows[0][1].ToString();
                    string productqty = "1";
                    string unit = tblitems.Rows[0][14].ToString();

                    string saleprice = tblPrice.Rows[countqty - 1][4].ToString();
                    decimal discount = 0;
                    //string notax = tblpro.Rows[0][5].ToString();

                    dgvSaleUpdate.Rows.Add(1);
                    int rowindex = dgvSaleUpdate.Rows.Count - 1;
                    dgvSaleUpdate.Rows[rowindex].Cells[0].Value = roductid;
                    dgvSaleUpdate.Rows[rowindex].Cells[1].Value = productname;
                    dgvSaleUpdate.Rows[rowindex].Cells[2].Value = unit;
                    dgvSaleUpdate.Rows[rowindex].Cells[3].Value = productqty;
                    tblunit = db.readData("select * from Produts_Unit where Pro_ID=" + dgvSaleUpdate.CurrentRow.Cells[0].Value + " and Unit_Name=N'" + dgvSaleUpdate.CurrentRow.Cells[2].Value + "'", "");
                    decimal realprice = 0;
                    try
                    {
                        realprice = Convert.ToDecimal(saleprice) / Convert.ToDecimal(tblunit.Rows[0][3]);
                    }
                    catch (Exception) { }
                    decimal total = Convert.ToDecimal(productqty) * Convert.ToDecimal(saleprice);

                    dgvSaleUpdate.Rows[rowindex].Cells[4].Value = Math.Round(realprice, 2).ToString();

                    dgvSaleUpdate.Rows[rowindex].Cells[5].Value = discount;
                    dgvSaleUpdate.Rows[rowindex].Cells[6].Value = Math.Round(total, 2).ToString();

                 

                }
                catch (Exception) { }
                try
                {
                    decimal mag = 0;
                    for (int i = 0; i <= dgvSaleUpdate.Rows.Count - 1; i++)
                    {
                        mag += Convert.ToDecimal(dgvSaleUpdate.Rows[i].Cells[6].Value);
                    }
                    txttotal.Text = Math.Round(mag, 2).ToString();
                    label7.Text = (dgvSaleUpdate.Rows.Count).ToString();
                }
                catch (Exception) { }
                txtbarcod.Clear();
            }
        }

        private void dgvSaleUpdate_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                decimal item_Qty = 0, Item_discount = 0, Itempricetax = 0, total = 0;
                int index = dgvSaleUpdate.SelectedRows[0].Index;

                item_Qty = Convert.ToDecimal(dgvSaleUpdate.Rows[index].Cells[3].Value);
                Item_discount = Convert.ToDecimal(dgvSaleUpdate.Rows[index].Cells[5].Value);
                Itempricetax = Convert.ToDecimal(dgvSaleUpdate.Rows[index].Cells[4].Value);
                total = (item_Qty * Itempricetax) - (Item_discount);
                dgvSaleUpdate.Rows[index].Cells[6].Value = total;
            }
            catch (Exception) { }
            try
            {
                decimal Totalorder = 0;
                for (int i = 0; i <= dgvSaleUpdate.Rows.Count - 1; i++)
                {
                    Totalorder += Convert.ToDecimal(dgvSaleUpdate.Rows[i].Cells[6].Value);

                }
               
                txttotal.Text = Math.Round(Totalorder, 2).ToString();
                label7.Text = (dgvSaleUpdate.Rows.Count).ToString();

            }
            catch (Exception) { }
        }
        private void UpdatQty()
        {
            if (dgvSaleUpdate.SelectedRows.Count == 0) return;

            int index = dgvSaleUpdate.SelectedRows[0].Index;

            // ===== 1) تمرير القيم الحالية للفورم =====
            decimal.TryParse(dgvSaleUpdate.Rows[index].Cells[3].Value?.ToString(), out decimal qty);
            decimal.TryParse(dgvSaleUpdate.Rows[index].Cells[4].Value?.ToString(), out decimal price);
            decimal.TryParse(dgvSaleUpdate.Rows[index].Cells[5].Value?.ToString(), out decimal discount);
            int.TryParse(dgvSaleUpdate.Rows[index].Cells[0].Value?.ToString(), out int proId);

            Properties.Settings.Default.ItemQty = qty;
            Properties.Settings.Default.ItemSalePriceTax = price;
            Properties.Settings.Default.ItemDiscount = discount;
            Properties.Settings.Default.ItemUnit = dgvSaleUpdate.Rows[index].Cells[2].Value?.ToString() ?? "";
            Properties.Settings.Default.Pro_ID = proId;
            Properties.Settings.Default.Save();

            // ===== 2) فتح فورم التعديل =====
            frm_updateQtyBuy frm = new frm_updateQtyBuy();
            frm.ShowDialog();

            // 🔴 إذا أغلق بدون حفظ (إن وجد عندك هذا العلم)
            if (!Properties.Settings.Default.checkbutton)
                return;

            // ===== 3) إعادة القيم المعدلة إلى السطر =====
            dgvSaleUpdate.Rows[index].Cells[2].Value = Properties.Settings.Default.ItemUnit;
            dgvSaleUpdate.Rows[index].Cells[3].Value = Properties.Settings.Default.ItemQty;
            dgvSaleUpdate.Rows[index].Cells[4].Value = Properties.Settings.Default.ItemSalePriceTax;
            dgvSaleUpdate.Rows[index].Cells[5].Value = Properties.Settings.Default.ItemDiscount;

            // ===== 4) إعادة حساب مجموع السطر =====
            decimal newQty = Properties.Settings.Default.ItemQty;
            decimal newPrice = Properties.Settings.Default.ItemSalePriceTax;
            decimal newDiscount = Properties.Settings.Default.ItemDiscount;

            decimal lineTotal = (newQty * newPrice) - newDiscount;
            dgvSaleUpdate.Rows[index].Cells[6].Value = Math.Round(lineTotal, 3);

            // ===== 5) إعادة حساب إجمالي الفاتورة =====
            RecalculateTotals();
        }


        private void frm_Update_Buy_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F12)
            {
                RebuildAccounting(Convert.ToInt32(txtId.Text));
                MessageBox.Show("تم حفظ التعديلات وترحيلها بنجاح ✅");
              

            }
            else if (e.KeyCode == Keys.F11)
            {
                UpdatQty();
                try
                {
                    int index = dgvSaleUpdate.SelectedRows[0].Index;

                    dgvSaleUpdate.Rows[index].Cells[2].Value = Properties.Settings.Default.ItemUnit;
                    dgvSaleUpdate.Rows[index].Cells[3].Value = Properties.Settings.Default.ItemQty;

                    dgvSaleUpdate.Rows[index].Cells[4].Value = Properties.Settings.Default.ItemSalePriceTax;
                    dgvSaleUpdate.Rows[index].Cells[5].Value = Properties.Settings.Default.ItemDiscount;


                }
                catch (Exception) { }
            }
        }

        private void dgvSaleUpdate_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                int rowIndex = e.RowIndex;

                int orderId = Convert.ToInt32(txtId.Text);
                int proId = Convert.ToInt32(dgvSaleUpdate.Rows[rowIndex].Cells[0].Value);

                decimal qty = Convert.ToDecimal(dgvSaleUpdate.Rows[rowIndex].Cells[3].Value);
                decimal priceTax = Convert.ToDecimal(dgvSaleUpdate.Rows[rowIndex].Cells[4].Value);
                decimal discount = Convert.ToDecimal(dgvSaleUpdate.Rows[rowIndex].Cells[5].Value);

                // حساب الإجمالي للسطر
                decimal total = (qty * priceTax) - discount;
                dgvSaleUpdate.Rows[rowIndex].Cells[6].Value = Math.Round(total, 3);

                // تحديث السطر في قاعدة البيانات
                db.excutData(@"
            UPDATE Buy_Detalies
            SET 
                Qty = " + qty + @",
                [Price _Tax] = " + priceTax + @",
                discount = " + discount + @",
                total = " + total + @"
            WHERE Order_ID = " + orderId + @" 
              AND Pro_ID = " + proId, ""
                );

                // إعادة حساب الإجمالي العام
                RecalculateTotals();

            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء تعديل السطر: " + ex.Message);
            }
        }

        private void RecalculateTotals()
        {
            decimal sum = 0;

            foreach (DataGridViewRow r in dgvSaleUpdate.Rows)
            {
                if (r.IsNewRow) continue;
                sum += Convert.ToDecimal(r.Cells[6].Value);
            }

            txttotal.Text = Math.Round(sum, 3).ToString();
            label7.Text = dgvSaleUpdate.Rows.Count.ToString();
        }
        private void RebuildAccounting(int orderId)
        {
            // حذف القديم
            db.excutData("DELETE FROM DEPARTMENT WHERE Order_ID = " + orderId, "");
            db.excutData("DELETE FROM Taxes_Report WHERE Order_Num = " + orderId, "");

            // إعادة حساب من Buy_Detalies
            DataTable dt = db.readData(@"
        SELECT 
            SUM(total) AS TotalInvoice,
            SUM(tax_Value) AS TotalTax
        FROM Buy_Detalies
        WHERE Order_ID = " + orderId, ""
            );

            decimal total = Convert.ToDecimal(dt.Rows[0]["TotalInvoice"]);
            decimal tax = Convert.ToDecimal(dt.Rows[0]["TotalTax"]);

            string d = dtpdate.Value.ToString("yyyy/MM/dd");
            string type = "فاتورة مشتريات";

            // Department
            db.excutData(@"
        INSERT INTO DEPARTMENT
        (Order_ID, Order_Type, Sup_ID, Cust_ID, Date, Credit, Debit, Balance)
        VALUES
        (" + orderId + @", N'" + type + @"', " + cbxmoard.SelectedValue + @", 0,
         N'" + d + @"', " + total + ", 0, 0) ", "");
        
    // Taxes
            db.excutData(@"
        INSERT INTO Taxes_Report
        (Order_Num, Order_Type, Order_Date, Sup_Name, Total_Order, Total_Tax, Total_Aftertax)
        VALUES
        (" + orderId + @", N'" + type + @"', N'" + d + @"',
         N'" + cbxmoard.Text + @"', " + (total - tax) + ", " + tax + ", " + total + ") ", "");
}

    }
}
