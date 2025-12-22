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
            //Console.WriteLine("show() called at " + DateTime.Now);
            //tbl.Clear();
            //tbl = db.readData("select * from Buy where Order_ID=" + txtId.Text + "", "");
            //if (tbl.Rows.Count <= 0)
            //{
            //    MessageBox.Show("هذة الشاشة لا يوجد بها بيانات");

            //}
            //else
            //{
            //    try
            //    {
            //        dtpdate.Text = tbl.Rows[row][1].ToString();
            //        cbxmoard.SelectedValue = Convert.ToDecimal(tbl.Rows[row][2]);


            //    }
            //    catch (Exception) { }

            //}
            //try
            //{
            //    DataTable tbldetailes = new DataTable();
            //    tbldetailes.Clear();
            //    DataTable tblitems = new DataTable();
            //    tblitems.Clear();

            //    tbldetailes = db.readData("select * from Buy_Detalies where Order_ID=" + txtId.Text + "", "");
            //    //tbl.Rows.Clear();
            //    if (tbldetailes.Rows.Count >= 1)
            //    {

            //        foreach (DataRow row in tbldetailes.Rows)
            //        {
            //            // Add new row
            //            dgvSaleUpdate.Rows.Add();
            //            int indexrow = dgvSaleUpdate.Rows.Count - 1;

            //            // Assign values to the row cells before querying the database
            //            dgvSaleUpdate.Rows[indexrow].Cells[0].Value = row[2]; // Assuming row[2] is Pro_ID

            //            // Fetch data from database based on Pro_ID
            //            string productName = db.readData("select Pro_Name from Products where Pro_ID=" + dgvSaleUpdate.Rows[indexrow].Cells[0].Value + "", "").Rows[0][0].ToString();

            //            // Assign other values to the DataGridView cells
            //            dgvSaleUpdate.Rows[indexrow].Cells[1].Value = productName;

            //            dgvSaleUpdate.Rows[indexrow].Cells[2].Value = row[14];

            //            dgvSaleUpdate.Rows[indexrow].Cells[3].Value = row[4];
            //            dgvSaleUpdate.Rows[indexrow].Cells[4].Value = row[13];
            //            dgvSaleUpdate.Rows[indexrow].Cells[5].Value = row[7];
            //            dgvSaleUpdate.Rows[indexrow].Cells[6].Value = row[8];
            //            //dgvSaleUpdate.Rows[indexrow].Cells[7].Value = row[13];
            //        }
            //    }
            //    else
            //    {

            //    }
            //}
            //catch (Exception ex) { MessageBox.Show($"خطأ في عرض البيانات: {ex.Message}"); }
            dgvSaleUpdate.DataSource = null;
            dgvSaleUpdate.Rows.Clear();
            dgvSaleUpdate.Refresh();

            tbl = db.readData("select * from Buy where Order_ID=" + txtId.Text + "", "");

            if (tbl.Rows.Count == 0)
            {
                MessageBox.Show("هذة الشاشة لا يوجد بها بيانات");
                return;
            }

            try
            {
                // استخدم أول صف مباشرة
                dtpdate.Text = tbl.Rows[0][1].ToString();
                cbxmoard.SelectedValue = Convert.ToDecimal(tbl.Rows[0][2]);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل الرأس: " + ex.Message);
            }

            try
            {
                DataTable tbldetailes = db.readData("select * from Buy_Detalies where Order_ID=" + txtId.Text + "", "");
                dgvSaleUpdate.Rows.Clear();

                foreach (DataRow row in tbldetailes.Rows)
                {
                    int index = dgvSaleUpdate.Rows.Add();
                    dgvSaleUpdate.Rows[index].Cells[0].Value = row[2];

                    string productName = db.readData("select Pro_Name from Products where Pro_ID=" + row[2], "").Rows[0][0].ToString();
                    dgvSaleUpdate.Rows[index].Cells[1].Value = productName;
                    dgvSaleUpdate.Rows[index].Cells[2].Value = row[14];
                    dgvSaleUpdate.Rows[index].Cells[3].Value = row[4];
                    dgvSaleUpdate.Rows[index].Cells[4].Value = row[13];
                    dgvSaleUpdate.Rows[index].Cells[5].Value = row[7];
                    dgvSaleUpdate.Rows[index].Cells[6].Value = row[8];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في عرض التفاصيل: " + ex.Message);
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
                //dgvBuy.ClearSelection();
                //dgvBuy.FirstDisplayedScrollingRowIndex = dgvBuy.Rows.Count - 1;
                //dgvBuy.Rows[dgvBuy.Rows.Count - 1].Selected = true;
                txttotal.Text = Math.Round(Totalorder, 2).ToString();
                label7.Text = (dgvSaleUpdate.Rows.Count).ToString();


            }
            catch (Exception) { }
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






                        //txtbefortax.Text =Math.Round( magmoebefortax ,2).ToString();
                        //txt16.Text =Math.Round( magmoetaxx ,2).ToString();

                       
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

                    //dgvSaleUpdate.Rows[rowindex].Cells[7].Value = Convert.ToDecimal(notax);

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
                //dgvBuy.ClearSelection();
                //dgvBuy.FirstDisplayedScrollingRowIndex = dgvBuy.Rows.Count - 1;
                //dgvBuy.Rows[dgvBuy.Rows.Count - 1].Selected = true;
                txttotal.Text = Math.Round(Totalorder, 2).ToString();
                label7.Text = (dgvSaleUpdate.Rows.Count).ToString();

            }
            catch (Exception) { }
        }
        private void UpdatQty()
        {

            //if (dgvSaleUpdate.Rows.Count >= 1)
            //{



            //    int index = dgvSaleUpdate.SelectedRows[0].Index;
            //    Properties.Settings.Default.ItemQty = Convert.ToDecimal(dgvSaleUpdate.Rows[index].Cells[3].Value);
            //    Properties.Settings.Default.ItemSalePriceTax = Convert.ToDecimal(dgvSaleUpdate.Rows[index].Cells[4].Value);
            //    Properties.Settings.Default.ItemDiscount = Convert.ToDecimal(dgvSaleUpdate.Rows[index].Cells[5].Value);

            //    Properties.Settings.Default.ItemUnit = Convert.ToString(dgvSaleUpdate.Rows[index].Cells[2].Value);
            //    Properties.Settings.Default.Pro_ID = Convert.ToInt32(dgvSaleUpdate.Rows[index].Cells[0].Value);
            //    Properties.Settings.Default.Save();
            //    frm_updateQtyBuy frm = new frm_updateQtyBuy();
            //    frm.ShowDialog();
            //}

            if (dgvSaleUpdate.SelectedRows.Count == 0) return;

            int index = dgvSaleUpdate.SelectedRows[0].Index;

            // التحقق الآمن للكمية
            if (decimal.TryParse(dgvSaleUpdate.Rows[index].Cells[3].Value?.ToString(), out decimal qty))
            {
                Properties.Settings.Default.ItemQty = qty;
            }
            else
            {
                Properties.Settings.Default.ItemQty = 0;
            }

            // التحقق الآمن للسعر
            if (decimal.TryParse(dgvSaleUpdate.Rows[index].Cells[4].Value?.ToString(), out decimal price))
            {
                Properties.Settings.Default.ItemSalePriceTax = price;
            }
            else
            {
                Properties.Settings.Default.ItemSalePriceTax = 0;
            }

            // التحقق الآمن للخصم
            if (decimal.TryParse(dgvSaleUpdate.Rows[index].Cells[5].Value?.ToString(), out decimal discount))
            {
                Properties.Settings.Default.ItemDiscount = discount;
            }
            else
            {
                Properties.Settings.Default.ItemDiscount = 0;
            }

            // القيم النصية
            Properties.Settings.Default.ItemUnit = dgvSaleUpdate.Rows[index].Cells[2].Value?.ToString() ?? "";

            // التحقق الآمن لـ ID
            if (int.TryParse(dgvSaleUpdate.Rows[index].Cells[0].Value?.ToString(), out int proId))
            {
                Properties.Settings.Default.Pro_ID = proId;
            }
            else
            {
                Properties.Settings.Default.Pro_ID = 0;
            }

            Properties.Settings.Default.Save();
            frm_updateQtyBuy frm = new frm_updateQtyBuy();
            frm.ShowDialog();
        }

        private void frm_Update_Buy_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F12)
            {

                payorder();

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

    }
    }
