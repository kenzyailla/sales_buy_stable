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
using System.Data.SqlClient;
using System.Xml.Linq;

namespace sales_buy
{
    public partial class frm_SaleUpdate : DevExpress.XtraEditors.XtraForm
    {
        public frm_SaleUpdate()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();
        public int Number_sale_ = 0;
        private void Autonumber()
        {
            tbl.Clear();
            tbl = db.readData("select max(Order_ID) from Sales", "");
            if (tbl.Rows[0][0].ToString() == DBNull.Value.ToString())
                txtId.Text = "1";
            else
            {
                txtId.Text = (Convert.ToInt32(tbl.Rows[0][0]) + 1).ToString();
            }
            cbxitem.Text = "اختر الصنف";
            txtdeorder.Text = txtId.Text;
            dgvSaleUpdate.Rows.Clear();
            cbxstore.SelectedIndex = 0;
        }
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

            cbxcustomer.DataSource = db.readData("select * from Kolhom", "");
            cbxcustomer.DisplayMember = "Kol_Name";
            cbxcustomer.ValueMember = "Kol_ID";

        }
        public void fillcust()
        {
            cbxmoard.DataSource = db.readData("select * from Customers", "");
            cbxmoard.DisplayMember = "Cust_Name";
            cbxmoard.ValueMember = "Cust_ID";


        }
        public void fillstor()
        {
            cbxstore.DataSource = db.readData("select * from Store", "");
            cbxstore.DisplayMember = "Store_Name";
            cbxstore.ValueMember = "Store_ID";


        }
        private void frm_SaleUpdate_Load(object sender, EventArgs e)
        {
            fillcust();
            kolhom();
            fillitem();
            fillstor();
            try
            {
               
               
            }
            catch (Exception) { }
            dtpdate.Text = DateTime.Now.ToLongDateString();
            dtpangel.Text = DateTime.Now.ToLongDateString();
            rdbcash.Checked = true;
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
        int row = 0;
        private void txtId_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                try
                {
                    show();
                }
                catch (Exception) { }
                txtdeorder.Text = txtId.Text;
            }
        }
        public void show()
        {
            tbl.Clear();
            tbl = db.readData("select * from Sales where Order_ID=" + txtId.Text + "", "");
            if (tbl.Rows.Count <= 0)
            {
                MessageBox.Show("هذة الشاشة لا يوجد بها بيانات");
            }
            else
            {
                try
                {
                    dtpdate.Text = tbl.Rows[row][1].ToString();
                    cbxmoard.SelectedValue = Convert.ToDecimal(tbl.Rows[row][2]);


                }
                catch (Exception) { }

            }
            try
            {
                DataTable tbldetailes = new DataTable();
                tbldetailes.Clear();
                DataTable tblitems = new DataTable();
                tblitems.Clear();
                tbldetailes = db.readData("select * from Sales_Detalies where Order_ID=" + txtId.Text + "", "");
                tbl.Rows.Clear();
                if (tbldetailes.Rows.Count >= 1)
                {

                    foreach (DataRow row in tbldetailes.Rows)
                    {
                        // Add new row
                        dgvSaleUpdate.Rows.Add();
                        int indexrow = dgvSaleUpdate.Rows.Count - 1;

                        // Assign values to the row cells before querying the database
                       dgvSaleUpdate.Rows[indexrow].Cells[0].Value = row[2]; // Assuming row[2] is Pro_ID
                       

                        // Fetch data from database based on Pro_ID
                        string productName = db.readData("select Pro_Name from Products where Pro_ID=" + dgvSaleUpdate.Rows[indexrow].Cells[0].Value + "", "").Rows[0][0].ToString();

                        // Assign other values to the DataGridView cells
                        dgvSaleUpdate.Rows[indexrow].Cells[1].Value = productName;
                        //dgvSaleUpdate.Rows[indexrow].Cells[2].Value = row[12];
                        dgvSaleUpdate.Rows[indexrow].Cells[2].Value = row[10];
                        dgvSaleUpdate.Rows[indexrow].Cells[3].Value = row[4];
                        dgvSaleUpdate.Rows[indexrow].Cells[4].Value = row[6];
                        dgvSaleUpdate.Rows[indexrow].Cells[5].Value = row[7];
                        dgvSaleUpdate.Rows[indexrow].Cells[6].Value = row[8];
                        dgvSaleUpdate.Rows[indexrow].Cells[7].Value = row[15];
                    }
                }

            }
            catch (Exception) { }
        }
        private void day1()
        {
            decimal kadno = 0, accno = 0, accountabb = 0;
            DataTable tblkad = new DataTable();
            tblkad.Clear();

            tblkad = db.readData("select isnull(max(J_No)+1,1)from Tbl_Jornal ", "");

            kadno = Convert.ToDecimal(tblkad.Rows[0][0]);

            string dd = dtpdate.Value.ToString("yyyy/MM/dd");
            txtkad.Text = kadno.ToString();
            string not = rdbcash.Text + " / " + "سند قيد" + " / " + Convert.ToString(txtId.Text);
            decimal cre = 0, deb = 0, diff = 0, kadd = 0, noo = 0;
            string type_ = "";



            db.excutData("insert into Tbl_Jornal (J_No,J_Date,J_Note,Sum_Credit,Sum_Debit,Acc_Balance) values(" + txtkad.Text + ",N'" + dd + "',N'" + not + "'," + cre + "," + deb + "," + diff + ")","");


        }
        private void day2()
        {
            decimal kadno = 0, accno = 0, accountabb = 0;
            DataTable tblkad = new DataTable();
            tblkad.Clear();
            DataTable tblcountno_ = new DataTable();
            tblcountno_.Clear();
            tblkad = db.readData("select max(J_No)+1 from Tbl_Jornal ", "");
            kadno = Convert.ToDecimal(tblkad.Rows[0][0]);

            string dd = dtpangel.Value.ToString("yyyy/MM/dd");

            string not = rdbcash.Text + " / " + "سند قيد";
            decimal cre = 0, deb = 0, diff = 0, kadd = 0, noo = 0;

            //الى حساب نقدا او اجل
            try
            {

                string nam1 = "", nam2 = "", nam3 = "", nam4 = "", nam5 = "";
                if (rdbcash.Checked == true)
                {
                    nam1 = "الصناديق";
                    not = rdbcash.Text + " / " + "سند قيد" + " / " + Convert.ToString(txtId.Text);

                    tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam1 + "'", "");
                    accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

                    for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
                    {

                        db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam1 + "'," + txttotal.Text + ",0,N'" + not + "'," + txtkad.Text + ")","");
                    }
                    //===================================================================================
                    nam2 = "المبيعات";
                    not = rdbcash.Text + " / " + "سند قيد" + " / " + Convert.ToString(txtId.Text);
                    tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam2 + "'", "");
                    accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

                    for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
                    {

                        db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam2 + "',0," + txttotalbefore.Text + ",N'" + not + "'," + txtkad.Text + ")","");
                    }
                    //===================================================================================

                    nam3 = "مصاريف الضرائب الحكومية";
                    not = rdbcash.Text + " / " + "سند قيد" + " / " + Convert.ToString(txtId.Text);
                    tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam3 + "'", "");
                    accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

                    for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
                    {

                        db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam3 + "',0," + txttaxx.Text + ",N'" + not + "'," + txtkad.Text + ")","");
                    }

                    //===================================================================================
                    nam4 = "حسم مسموح به";
                    not = rdbcash.Text + " / " + "سند قيد" + " / " + Convert.ToString(txtId.Text);
                    tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam4 + "'", "");
                    accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

                    for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
                    {

                        db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam4 + "'," + txtdiscount.Text + ",0,N'" + not + "'," + txtkad.Text + ")","");
                    }

                    //===================================================================================



                }
                else if (rdbagel.Checked == true)
                {

                    nam1 = "العملاء";
                    not = rdbcash.Text + " / " + "سند قيد" + " / " + Convert.ToString(txtId.Text);

                    tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam1 + "'", "");
                    accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

                    for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
                    {

                        db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam1 + "'," + txttotal.Text + ",0,N'" + not + "'," + txtkad.Text + ")","");
                    }
                    //===================================================================================
                    nam2 = "المبيعات";
                    not = rdbcash.Text + " / " + "سند قيد" + " / " + Convert.ToString(txtId.Text);


                    tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam2 + "'", "");
                    accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

                    for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
                    {

                        db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam2 + "',0," + txttotalbefore.Text + ",N'" + not + "'," + txtkad.Text + ")","");
                    }
                    //===================================================================================
                    nam3 = "مصاريف الضرائب الحكومية";
                    not = rdbcash.Text + " / " + "سند قيد" + " / " + Convert.ToString(txtId.Text);


                    tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam3 + "'", "");
                    accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

                    for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
                    {

                        db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam3 + "',0," + txttaxx.Text + ",N'" + not + "'," + txtkad.Text + ")","");
                    }
                    //===================================================================================
                    nam4 = "حسم مسموح به";
                    not = rdbcash.Text + " / " + "سند قيد" + " / " + Convert.ToString(txtId.Text);


                    tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam4 + "'", "");
                    accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

                    for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
                    {

                        db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam4 + "'," + txtdiscount.Text + ",0,N'" + not + "'," + txtkad.Text + ")","");
                    }


                    MessageBox.Show("تم الحفظ بنجاح", "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception) { }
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
                txtdiscount.Text = Math.Round(disc, 2).ToString();
                txttotalbefore.Text = Math.Round(totbefor, 2).ToString();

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
            db.excutData("delete from DEPARTMENT where order_id=" + txtId.Text + "","");
            db.excutData("delete from Sales_Detalies where order_id=" + txtId.Text + "","");
            db.excutData("delete from Taxes_Report where Order_Num=" + txtId.Text + "","");
            if (dgvSaleUpdate.Rows.Count >= 1)
            {
                if (cbxmoard.Items.Count <= 0)
                {
                    MessageBox.Show("من فضلك اختر عميل"); return;
                }
                if (cbxstore.Items.Count <= 0)
                {
                    MessageBox.Show("من فضلك اختر مخزن"); return;
                }
                try
                {


                    Properties.Settings.Default.Total_Order = Convert.ToDecimal(txttotal.Text);
                    Properties.Settings.Default.Save();

                    frm_PayBuy frm = new frm_PayBuy();
                    frm.ShowDialog();

                    if (Properties.Settings.Default.checkbutton == true)
                    {

                        string d = dtpdate.Value.ToString("yyyy/MM/dd");
                        decimal pricebefortax = 0, taxvalue = 0, tax = 0, motgaire = 0, debit = 0, credit = 0, balance = 0, Qtyinmain = 0, realqty = 0, totaltax = 0, totalbefortax = 0;


                        db.excutData("insert into Sales values(" + txtId.Text + ",N'" + d + "'," + cbxmoard.SelectedValue + ")","");

                        for (int i = 0; i <= dgvSaleUpdate.Rows.Count - 1; i++)
                        {
                            taxvalue = Convert.ToDecimal(db.readData("select * from Products where Pro_ID=" + dgvSaleUpdate.Rows[i].Cells[0].Value + "", "").Rows[0][5]);


                            motgaire = 1;
                            pricebefortax = (Convert.ToDecimal(dgvSaleUpdate.Rows[i].Cells[4].Value) / (motgaire + (taxvalue / 100)));
                            tax = Convert.ToDecimal(dgvSaleUpdate.Rows[i].Cells[4].Value) - pricebefortax;
                            //totaltax = Convert.ToDecimal(dgvSaleUpdate.Rows[i].Cells[3].Value) * tax;
                            totaltax = ((Convert.ToDecimal(dgvSaleUpdate.Rows[i].Cells[4].Value) - pricebefortax)) * Convert.ToDecimal(dgvSaleUpdate.Rows[i].Cells[3].Value);

                            db.excutData("insert into Sales_Detalies (Order_ID,Cust_ID,Pro_ID,Date,Qty,User_Name,price,discount,total,Totalorder,Unit,Tax_Value,Price_Tax) values(" + txtId.Text + "," + cbxmoard.SelectedValue + "," + dgvSaleUpdate.Rows[i].Cells[0].Value + ",N'" + d + "'," + dgvSaleUpdate.Rows[i].Cells[3].Value + ",'123'," + pricebefortax + "," + dgvSaleUpdate.Rows[i].Cells[5].Value + "," + dgvSaleUpdate.Rows[i].Cells[6].Value + "," + txttotal.Text + ",N'" + dgvSaleUpdate.Rows[i].Cells[2].Value + "'," + tax + "," + dgvSaleUpdate.Rows[i].Cells[4].Value + ")","");
                            tbluint = db.readData("select * from Produts_Unit where Pro_ID=" + dgvSaleUpdate.Rows[i].Cells[0].Value + " and Unit_Name=N'" + dgvSaleUpdate.Rows[i].Cells[2].Value + "'", "");
                            Qtyinmain = Convert.ToDecimal(tbluint.Rows[0][3]);
                            realqty = Convert.ToDecimal(dgvSaleUpdate.Rows[i].Cells[3].Value) / Qtyinmain;

                            db.excutData("update Products set Qty=Qty-" + realqty + " where Pro_ID=" + dgvSaleUpdate.Rows[i].Cells[0].Value + "","");
                            tblqty = db.readData("select * from Product_Qty where Pro_ID=" + dgvSaleUpdate.Rows[i].Cells[0].Value + "and Store_ID=" + cbxstore.SelectedValue + "and  Buy_Price=" + dgvSaleUpdate.Rows[i].Cells[4].Value + "", "");

                            totalbefortax = pricebefortax * Convert.ToDecimal(dgvSaleUpdate.Rows[i].Cells[3].Value);
                            if (tblqty.Rows.Count >= 1)
                            {
                                db.excutData("update Product_Qty set Qty=" + realqty + " where Pro_ID=" + dgvSaleUpdate.Rows[i].Cells[0].Value + "and Store_ID=" + cbxstore.SelectedValue + "and  Buy_Price=" + dgvSaleUpdate.Rows[i].Cells[4].Value + " ","");
                            }
                            else
                            {
                                decimal saleprice = 0;

                                saleprice = Convert.ToDecimal(db.readData("select * from Products where Pro_ID=" + dgvSaleUpdate.Rows[i].Cells[0].Value + "", "").Rows[0][6]);
                                db.excutData("insert into Product_Qty values(" + dgvSaleUpdate.Rows[i].Cells[0].Value + "," + cbxstore.SelectedValue + ",N'" + cbxstore.Text + "'," + realqty + "," + dgvSaleUpdate.Rows[i].Cells[4].Value + "," + saleprice + ")","");
                            }
                            string buy = "";
                            if (taxvalue == 16)
                            {
                                buy = "فاتورة مبيعات";
                                db.excutData("insert into Taxes_Report (Order_Num,Order_Type,Order_Date,Cust_Name,Sup_Name,Total_Order,Total_Tax,Total_Aftertax,TaxNo)values(" + txtId.Text + ",N'" + buy + "',N'" + d + "',N'" + cbxmoard.Text + "',N'لا يوجد'," + totalbefortax + "," + totaltax + "," + dgvSaleUpdate.Rows[i].Cells[6].Value + "," + taxvalue + ")","");


                            }
                            else if (taxvalue == 4)
                            {
                                buy = "4% مبيعات";
                                db.excutData("insert into Taxes_Report (Order_Num,Order_Type,Order_Date,Cust_Name,Sup_Name,Total_Order,Total_Tax,Total_Aftertax,TaxNo)values(" + txtId.Text + ",N'" + buy + "',N'" + d + "',N'لا يوجد',N'" + cbxmoard.Text + "'," + totalbefortax + "," + totaltax + "," + dgvSaleUpdate.Rows[i].Cells[6].Value + "," + taxvalue + ")","");

                            }
                            else if (taxvalue == 0)
                            {
                                buy = "مبيعات صفرية ";
                                db.excutData("insert into Taxes_Report (Order_Num,Order_Type,Order_Date,Cust_Name,Sup_Name,Total_Order,Total_Tax,Total_Aftertax,TaxNo)values(" + txtId.Text + ",N'" + buy + "',N'" + d + "',N'لا يوجد',N'" + cbxmoard.Text + "'," + totalbefortax + "," + totaltax + "," + dgvSaleUpdate.Rows[i].Cells[6].Value + "," + taxvalue + ")","");

                            }
                        }
                        string typeorder = "";
                        typeorder = "فاتورة مبيعات";

                        credit = Convert.ToDecimal(txttotal.Text);
                        balance = debit - credit;
                        debit = 0;
                        balance = 0;
                        db.excutData("insert into DEPARTMENT values(" + txtId.Text + ",N'" + typeorder + "',0," + cbxmoard.SelectedValue + ",N'" + d + "'," + credit + "," + debit + "," + balance + ")","");
                    }

                }
                catch (Exception) { }
                Print();
                Autonumber();
            }
        }
        private void Print()
        {
            DataTable tblrpt = new DataTable();
            tblrpt.Clear();
            int Id = Convert.ToInt32(txtId.Text);
            tblrpt = db.readData("SELECT [Order_ID]as'رقم الفاتورة'  ,Kolhom.Kol_Name as'الاسم'  ,Products.Pro_Name as'الصنف'  ,[Date]as'التاريخ'  ,[Sales_Detalies].[Qty]as'الكمية' ,[Unit]as'الوحدة' ,[price]as'السعر قبل الضلريبة'  ,[Sales_Detalies].[Tax_Value]as'الضريبة' ,[Price_Tax]as'السعر بعد الضريبة'   ,[discount]as'الخصم'   ,[total]as'المجموع'   ,[Totalorder]as'الاجمالي',TaxNo as'نسبة الضريبة' FROM [dbo].[Sales_Detalies],Products,Kolhom where Kolhom.Kol_ID=Sales_Detalies.Cust_ID and Sales_Detalies.Pro_ID=Products.Pro_ID   and Order_ID=" + Id + " ", "");
            try
            {
                frm_printing frm = new frm_printing();
                rptinvoicesaleprint rpt = new rptinvoicesaleprint();

                frm.crystalReportViewer1.RefreshReport();
                rpt.SetDatabaseLogon("", "", ".\\SQLEXPRESS", "kenzy_system");
                rpt.SetDataSource(tblrpt);
                rpt.SetParameterValue("ID", Id);
                if (rdbcash.Checked == true)
                {
                    rpt.SetParameterValue("Type", "فاتورة نقدية");

                }
                else
                {
                    rpt.SetParameterValue("Type", "فاتورة ذمم");


                }

                double totalOrder = double.Parse(txttotal.Text);
                rpt.SetParameterValue("toto", totalOrder);

                string ArabicWords = NumberConverter.ConvertToArabicWords(totalOrder);
                rpt.SetParameterValue("ArabicWords", ArabicWords);


                frm.crystalReportViewer1.ReportSource = rpt;


                System.Drawing.Printing.PrintDocument printDocument = new System.Drawing.Printing.PrintDocument();
                rpt.PrintOptions.PrinterName = printDocument.PrinterSettings.PrinterName;
                frm.ShowDialog();

            }
            catch (Exception) { }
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

            if (dgvSaleUpdate.Rows.Count >= 1)
            {



                int index = dgvSaleUpdate.SelectedRows[0].Index;
                Properties.Settings.Default.ItemQty = Convert.ToDecimal(dgvSaleUpdate.Rows[index].Cells[3].Value);
                Properties.Settings.Default.ItemSalePriceTax = Convert.ToDecimal(dgvSaleUpdate.Rows[index].Cells[4].Value);
                Properties.Settings.Default.ItemDiscount = Convert.ToDecimal(dgvSaleUpdate.Rows[index].Cells[5].Value);

                Properties.Settings.Default.ItemUnit = Convert.ToString(dgvSaleUpdate.Rows[index].Cells[2].Value);
                Properties.Settings.Default.Pro_ID = Convert.ToInt32(dgvSaleUpdate.Rows[index].Cells[0].Value);
                Properties.Settings.Default.Save();
                frm_updateQtySale frm = new frm_updateQtySale();
                frm.ShowDialog();
            }
        }

        private void frm_SaleUpdate_KeyDown(object sender, KeyEventArgs e)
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

        private void btnReturnSaleInv_Click(object sender, EventArgs e)
        {

           
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("! يرجى تحديد فاتورة المبيعات المراد ارجاعها ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int originalInvoiceId = Convert.ToInt32(txtId.Text);

            // التحقق من الفاتورة الأصلية
            DataTable dt_Sales = db.readData($@"
        SELECT InvoiceType, COUNT(d.Pro_ID) as ItemCount
        FROM Sales s
        LEFT JOIN Sales_Detalies d ON s.Order_ID = d.Order_ID
        WHERE s.Order_ID = {originalInvoiceId}
        GROUP BY s.InvoiceType", "");

            if (dt_Sales.Rows.Count == 0)
            {
                MessageBox.Show("الفاتورة غير موجودة.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (dt_Sales.Rows[0]["InvoiceType"].ToString() != "Sales")
            {
                MessageBox.Show("هذه ليست فاتورة مبيعات ولا يمكن إرجاعها.", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int itemCount = Convert.ToInt32(dt_Sales.Rows[0]["ItemCount"]);
            if (itemCount == 0)
            {
                MessageBox.Show("الفاتورة الأصلية لا تحتوي على عناصر!", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // التحقق من عدم وجود إرجاع مسبق
            DataTable dt_RtSales = db.readData($@"
        SELECT COUNT(*) as orderCount 
        FROM Sales 
        WHERE InvoiceType = 'Return Sales' 
        AND OrginalOrderID = {originalInvoiceId}", "");

            if (Convert.ToInt32(dt_RtSales.Rows[0]["orderCount"]) > 0)
            {
                MessageBox.Show("! الفاتورة تم ارجاعها مسبقا ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // الحصول على الأرقام الجديدة
            DataTable dt_max = db.readData(@"
        SELECT 
            ISNULL(MAX(Order_ID), 0) + 1 AS MaxOrder,
            'EIN' + RIGHT('00000' + CAST(ISNULL(MAX(CAST(SUBSTRING(InvoiceReference, 4, LEN(InvoiceReference)) AS INT)), 0) + 1 AS VARCHAR(10)), 5) AS MaxInvoiceReference
        FROM Sales", "");

            string maxOrder = dt_max.Rows[0]["MaxOrder"].ToString();
            string maxReference = dt_max.Rows[0]["MaxInvoiceReference"].ToString();

            // إنشاء فاتورة الإرجاع
            db.excutData($@"
        INSERT INTO Sales (Order_ID, Date, Cust_ID, InvoiceReference, InvoiceType, OrginalOrderID, UUID, QrCode)
        SELECT {maxOrder}, GETDATE(), Cust_ID, '{maxReference}', 'Return Sales', {originalInvoiceId}, NEWID(), ''
        FROM Sales WHERE Order_ID = {originalInvoiceId}", "");

            // نسخ تفاصيل الفاتورة
            db.excutData($@"
        INSERT INTO Sales_Detalies 
        SELECT 
            {maxOrder} AS Order_ID,
            Cust_ID,
            Pro_ID,
            GETDATE(),
            Qty,
            User_Name,
            Price,
            Discount,    -- الاحتفاظ بقيمة الخصم الأصلية
            Total,       -- الاحتفاظ بالقيمة الإجمالية الأصلية
            TotalOrder,
            Unit,
            Tax_Value,
            Price_Tax,
            stock_dd,
            deorder,
            TaxNo
        FROM Sales_Detalies
        WHERE Order_ID = {originalInvoiceId}", "");

            txtId.Text = maxOrder;

            MessageBox.Show($"✅ تم إنشاء فاتورة مرتجع مبيعات رقم {maxOrder}\nالمرجع: {maxReference}\nالعناصر: {itemCount}",
                "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

    
        private async void btnPostReturn_Click(object sender, EventArgs e)
        {


            try
            {
                // 🔹 جمع كميات المرتجع من DataGridView
                Dictionary<int, decimal> returnQuantities = new Dictionary<int, decimal>();

                foreach (DataGridViewRow row in dgvSaleUpdate.Rows)
                {
                    if (row.IsNewRow) continue;

                    int proId = Convert.ToInt32(row.Cells[0].Value);      // Pro_ID
                    decimal qty = Convert.ToDecimal(row.Cells[3].Value); // Qty المرتجعة

                    if (qty <= 0) continue;

                    returnQuantities[proId] = qty;
                }

                if (returnQuantities.Count == 0)
                {
                    MessageBox.Show("❌ لم يتم إدخال أي كميات مرتجعة");
                    return;
                }





                MessageBox.Show("🚩 بدء إنشاء وإرسال فاتورة المرتجع");

                int invoiceId = int.Parse(txtId.Text);

                string paymentMeansCode = rdbcash.Checked ? "10" :
                                           rdbagel.Checked ? "42" :
                                           rbtnzero.Checked ? "20" : "10";

                MessageBox.Show("📌 طريقة الدفع: " + paymentMeansCode);


                XDocument doc = UBLXmlGenerator.GenerateReturnInvoiceXML(
    invoiceId,
    paymentMeansCode, returnQuantities

);
                string xmlContent = doc.ToString(SaveOptions.DisableFormatting);




                if (string.IsNullOrWhiteSpace(xmlContent))
                {
                    MessageBox.Show("❌ لم يتم إنشاء XML للمرتجع");
                    return;
                }

                // 🔹 2) تنظيف النص
                xmlContent = xmlContent.Replace("\uFEFF", "").Trim();

                if (!xmlContent.StartsWith("<?xml"))
                {
                    xmlContent = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" + xmlContent;
                }

                // 🔹 3) حفظ الملف في مكان واضح
                string folder = @"C:\InvoicesXML";
                Directory.CreateDirectory(folder);

                string filePath = Path.Combine(folder, $"Return_{invoiceId}_{DateTime.Now:yyyyMMdd_HHmmss}.xml");
                File.WriteAllText(filePath, xmlContent, Encoding.UTF8);

                MessageBox.Show("📁 تم حفظ XML في:\n" + filePath +
                                "\n\n📌 أرسله لي الآن لتحليله.");

                // 🔹 4) إرسال XML للمنصة
                var result = await ERTApiClient.SendXmlToERTAsync(xmlContent);

                if (result.status == "SUCCESS")
                {
                    MessageBox.Show("✅ تم قبول فاتورة المرتجع\nUUID: " + result.uuid);

                    database db = new database();
                    db.excutData($"UPDATE Sales SET UUID = '{result.uuid}' WHERE Order_ID = {invoiceId}", "");
                }
                else
                {
                    string errors = "";

                    if (result.validationMessages != null && result.validationMessages.Any())
                    {
                        errors = string.Join("\n", result.validationMessages.Select(v =>
                            $"▪ {v.field}: {v.message}"));
                    }

                    MessageBox.Show("❌ لم يتم قبول فاتورة المرتجع:\n" +
                                    result.message + "\n" + errors);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ خطأ أثناء عملية الإرسال:\n" + ex.Message);
            }


        }

        private void btnReturnSalesList_Click(object sender, EventArgs e)
        {
            frm_ReturnDialog xfrm_ReturnDialog = new frm_ReturnDialog();

            xfrm_ReturnDialog.ShowDialog();

        }
    }
}

            


            

        

    