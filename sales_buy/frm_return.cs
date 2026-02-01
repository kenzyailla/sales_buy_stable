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
    public partial class frm_return : DevExpress.XtraEditors.XtraForm
    {
        public frm_return()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();
        public void kolhom()
        {
            cbxname1.DataSource = db.readData("select * from Kolhom", "");
            cbxname1.DisplayMember = "Kol_Name";
            cbxname1.ValueMember = "Kol_ID";

          }
        private void frm_return_Load(object sender, EventArgs e)
        {
            //dgvreturn.Visible = true;
            //dgvReturnsList.Visible = false;
            //kolhom();
            dgvreturn.Visible = true;
            dgvReturnsList.Visible = false;
            btnBack.Visible = false;

            dtpfrom.Value = DateTime.Today.AddMonths(-1);
            dtpto.Value = DateTime.Today;

        }
        private void SaleReturn()
        {
            tbl.Clear();
            tbl = db.readData("SELECT [Order_ID]as'رقم الفاتورة',Kolhom.Kol_Name as'اسم العميل',Products.Pro_Name as'الصنف',[Date] as'التاريخ',[Sales_Detalies].[Qty] as'الكمية',[Unit]as'الوحدة',[price] as'السعر',Sales_Detalies.[Tax_Value]as'الضريبة',[Price_Tax]as'السعر بعد الضريبة',[discount] as'الخصم',[total] as'المجموع',[Totalorder] as'الاجمالي' ,[TaxNo]as'نسبة الضريبة' FROM [dbo].[Sales_Detalies],Kolhom,Products where Sales_Detalies.Cust_ID=Kolhom.Kol_ID and Sales_Detalies.Pro_ID=Products.Pro_ID and Order_ID=" + txtId.Text + "", "");

            dgvreturn.DataSource = tbl;
            decimal totalvoice = 0, totaltax = 0,aftertax=0;
            for(int i = 0; i <= dgvreturn.Rows.Count - 1; i++)
            {
                totalvoice +=Convert.ToDecimal( dgvreturn.Rows[i].Cells[6].Value)* Convert.ToDecimal(dgvreturn.Rows[i].Cells[4].Value);
                aftertax = Convert.ToDecimal(dgvreturn.Rows[i].Cells[11].Value);
                totaltax = aftertax-totalvoice;

            }

            txttaxinvoice.Text= Math.Round(totaltax, 2).ToString();
            txtinvoic.Text = Math.Round(totalvoice, 2).ToString();
            txttotalaftertax.Text =Math.Round(totalvoice+totaltax, 2).ToString();
        }
        private void buyreturn()
        {
            tbl.Clear();
            tbl = db.readData("SELECT [Order_ID]as'رقم الفاتورة',Kolhom.Kol_Name as'اسم المورد',Products.Pro_Name as'الصنف',[Date]as'التاريخ',[Buy_Detalies].[Qty]as'الكمية',[Unit_Name]as'الوحدة',[price]as'السعر',[Buy_Detalies].[tax_Value]as'الضريبة',[Price _Tax]as'السعر بعد الضريبة',[total]as'المجموع',[Totalorder]as'الاجمالي',[discount]as'الخصم',[User_Name]as'اسم المستخدم'FROM [dbo].[Buy_Detalies],Kolhom ,Products where Buy_Detalies.Pro_ID =Products.Pro_ID and Buy_Detalies.Sup_ID=Kolhom.Kol_ID and Order_ID=" + txtId.Text + "", "");

            dgvreturn.DataSource = tbl;
            decimal totalvoice = 0, totaltax = 0;
            for (int i = 0; i <= dgvreturn.Rows.Count - 1; i++)
            {
                totalvoice += Convert.ToDecimal(dgvreturn.Rows[i].Cells[9].Value);
                totaltax += Convert.ToDecimal(dgvreturn.Rows[i].Cells[7].Value);
            }
            txttotalaftertax.Text = Math.Round(totalvoice, 2).ToString();
            txttaxinvoice.Text = Math.Round(totaltax, 2).ToString();
            txtinvoic.Text =Math.Round ((totalvoice - totaltax),2).ToString();



        }
        private void txtId_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (txtId.Text == "")
                {
                    MessageBox.Show("من فضلك ادخل رقم الفاتورة", "تاكيد",MessageBoxButtons.OK,MessageBoxIcon.Information);return;
                }
                if (rbtreturnsale.Checked == true)
                {
                    SaleReturn();
                }
                else if (rbtreturnbuy.Checked == true)
                {
                    buyreturn();

                }
                txtkenzy.Text = txtId.Text;
            }
        }
        private void custsub()
        {

        }
        private void rbtreturnsale_CheckedChanged(object sender, EventArgs e)
        {
           
        }

        private void rbtreturnbuy_CheckedChanged(object sender, EventArgs e)
        {
           
        }
        public void not_()
        {
            int cash_ = 0;
           frm_Sale f = new frm_Sale();
          if(f.rdbcash.Checked == true)
            {
                cash_ = 1;
            }
            else
            {
                cash_ = 0;
            }
           







        }
        private void saleday2_()
        {

            decimal kadno = 0, accno = 0, accountabb = 0;
            DataTable tblkad = new DataTable();
            tblkad.Clear();
            DataTable tblcountno_ = new DataTable();
            tblcountno_.Clear();
            tblkad = db.readData("select max(J_No)+1 from Tbl_Jornal ", "");
            kadno = Convert.ToDecimal(tblkad.Rows[0][0]);

            string dd = dtpdate.Value.ToString("yyyy/MM/dd");

            string not = dtpdate.Text + " / " + "سند قيد";
            decimal cre = 0, deb = 0, diff = 0, kadd = 0, noo = 0;

            //الى حساب نقدا او اجل
            try
            {
                int cash_ = 0, agel_ = 0; string typ_ = "فاتورة مبيعات", nam1 = "";
                frm_kashef f = new frm_kashef();
                DataTable mg = new DataTable();
                mg = db.readData("select * from DEPARTMENT where order_id=" + txtId.Text + "and order_type=N'" + typ_ + "'", "");
                cash_ = Convert.ToInt32(mg.Rows[0][5]);
                agel_ = Convert.ToInt32(mg.Rows[0][6]);

                if (cash_ == agel_)
                {
                    nam1 = "الصناديق";
                }
                else
                {
                    nam1 = "العملاء";
                }


                //string nam1 = "";

                //nam1 = "الصناديق";
                not = "سند قيد" + " / " + Convert.ToString(txtId.Text);

                tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam1 + "'", "");
                accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

                for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
                {

                    db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam1 + "',0," + txttotalaftertax.Text + ",N'" + not + "',"+txtkad.Text+","+txtkad.Text+")","");
                }
                string nam3 = "";
                nam3 = "مصاريف الضرائب الحكومية";
                not = "سند قيد" + " / " + Convert.ToString(txtId.Text);

                tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam3 + "'", "");
                accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

                for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
                {

                    db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam3 + "'," + txttaxinvoice.Text + ",0,N'" + not + "'," + txtkad.Text + ")","");
                }


                string nam2 = "";

                nam2 = "مرتجع مبيعات";
                not = "سند قيد" + " / " + Convert.ToString(txtId.Text);


                tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam2 + "'", "");
                accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

                for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
                {

                    db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam2 + "'," + txtinvoic.Text + ",0,N'" + not + "'," + txtkad.Text + ")","");
                }
                MessageBox.Show("تمت العملية بنجاح", "تاكيد");
            }
            catch (Exception) { }




        }
        private void returnallSales()
        {
            DataTable tblsearsh = new DataTable();
            tblsearsh.Clear();


            string type = "";
            type = "مرتجعات مبيعات";
            if (cbxname1.Text == "")
            {
                MessageBox.Show("من فضلك ادخل اسم العميل", "نأكيد");return;
            }
            string d = dtpdate.Value.ToString("yyyy/MM/dd");
          
            db.excutData("insert into Returnes values(N'"+d+"',N'"+type+"')","");
            int id = 1;
            try {
                id = Convert.ToInt32(db.readData("select max(Order_ID)from Returnes", "").Rows[0][0]);

            }
            catch (Exception) { }
            decimal debit = 0, balance = 0, credit = 0, taxvalue = 0,total1=0,totalbefor1=0,tax1=0;
            string typeorder = "";
            typeorder = "مرتجعات مبيعات";


            debit = Convert.ToDecimal(txttotalaftertax.Text);
            balance = debit - credit;
            credit = 0;
            balance = 0;
            db.excutData("insert into DEPARTMENT (order_id,order_type,sup_id,cust_id,DATE,debit,credit,balance) values("+id+",N'" + typeorder + "',0," + cbxname1.SelectedValue + ",N'" + d + "'," + credit + "," + debit + "," + balance + ")","");
            for (int i = 0; i <= dgvreturn.Rows.Count - 1; i++)
            {
             db.excutData("insert into Returnes_Detalies(Order_ID,Sup_Name,Cust_Name,Pro_Name,Date,Qty,price,total,Totalorder,Unit_Name,tax_Value,Price_tax,kenzy) values(" + id+",N'',N'" + dgvreturn.Rows[i].Cells[1].Value + "',N'" + dgvreturn.Rows[i].Cells[2].Value + "',N'" + dgvreturn.Rows[i].Cells[3].Value + "'," + dgvreturn.Rows[i].Cells[4].Value + "," + dgvreturn.Rows[i].Cells[6].Value + "," + dgvreturn.Rows[i].Cells[10].Value + "," + dgvreturn.Rows[i].Cells[11].Value + ",N'"+dgvreturn.Rows[i].Cells[5].Value+ "'," + dgvreturn.Rows[i].Cells[7].Value + "," + dgvreturn.Rows[i].Cells[8].Value + ","+txtkenzy.Text+")","");
                int pro_id = 1;
                try {

                    pro_id =Convert.ToInt32( db.readData("select Pro_ID from Products where Pro_Name=N'"+ dgvreturn.Rows[i].Cells[2].Value + "'", "").Rows[0][0]);
                } catch (Exception) { }
                try {

                    tblsearsh =db.readData("select * from Products where Pro_ID=" +pro_id + "", "");
                    taxvalue =Convert.ToInt32( tblsearsh.Rows[0][5]);

                }
                catch (Exception) { }
                total1 = Convert.ToDecimal(dgvreturn.Rows[i].Cells[8].Value)* Convert.ToDecimal(dgvreturn.Rows[i].Cells[4].Value);
                totalbefor1 = Convert.ToDecimal(dgvreturn.Rows[i].Cells[6].Value)* Convert.ToDecimal(dgvreturn.Rows[i].Cells[4].Value);
                tax1 = Convert.ToDecimal(dgvreturn.Rows[i].Cells[7].Value) * Convert.ToDecimal(dgvreturn.Rows[i].Cells[4].Value); ;

                string sale = "";
                if (taxvalue == 16)
                {

                    sale = "مرتجع مبيعات";
                    db.excutData("insert into Taxes_Report (Order_Num,Order_Type,Order_Date,Cust_Name,Sup_Name,Total_Order,Total_Tax,Total_Aftertax,TaxNo)values(" + txtId.Text + ",N'" + sale + "',N'" + d + "',N'" + dgvreturn.Rows[i].Cells[1].Value + "',N'لا يوجد'," + totalbefor1 + "," + tax1 + "," + total1 + "," + taxvalue + ")","");


                }
                else if (taxvalue == 4)
                {
                    sale = "مرتجع مبيعات 4";
                    db.excutData("insert into Taxes_Report (Order_Num,Order_Type,Order_Date,Cust_Name,Sup_Name,Total_Order,Total_Tax,Total_Aftertax,TaxNo)values(" + txtId.Text + ",N'" + sale + "',N'" + d + "',N'" + dgvreturn.Rows[i].Cells[1].Value + "',N'لا يوجد'," + totalbefor1 + "," + tax1 + "," + total1 + "," + taxvalue + ")","");

                }
                else if (taxvalue == 0)
                {
                    sale = "مرتجع مبيعات صفر ";

                    db.excutData("insert into Taxes_Report (Order_Num,Order_Type,Order_Date,Cust_Name,Sup_Name,Total_Order,Total_Tax,Total_Aftertax,TaxNo)values(" + txtId.Text + ",N'" + sale + "',N'" + d + "',N'" + dgvreturn.Rows[i].Cells[1].Value + "',N'لا يوجد'," + totalbefor1 + "," + tax1 + "," + total1 + "," + taxvalue + ")","");

                }


                db.excutData
                    ("update Products set Qty=Qty+" + dgvreturn.Rows[i].Cells[4].Value + "where Pro_ID=" + pro_id + "","");
            }
            day1();
            saleday2_();
            MessageBox.Show("تمت العملية بنجاح", "تاكيد");


        }
        public void day1()
        {
            decimal kadno = 0, accno = 0, accountabb = 0;
            DataTable tblkad = new DataTable();
            tblkad.Clear();

            tblkad = db.readData("select isnull(max(J_No)+1,1)from Tbl_Jornal ", "");

            kadno = Convert.ToDecimal(tblkad.Rows[0][0]);

            string dd = dtpdate.Value.ToString("yyyy/MM/dd");
     txtkad.Text = kadno.ToString();
            string not =  "سند قيد" + " / " + Convert.ToString(txtId.Text);
            decimal cre = 0, deb = 0, diff = 0, kadd = 0, noo = 0;
            string type_ = "";



            db.excutData("insert into Tbl_Jornal (J_No,J_Date,J_Note,Sum_Credit,Sum_Debit,Acc_Balance) values(" + txtkad.Text + ",N'" + dd + "',N'" + not + "'," + cre + "," + deb + "," + diff + ")","");


        }
        public void day2()
        {
           

            decimal kadno = 0, accno = 0, accountabb = 0;
            DataTable tblkad = new DataTable();
            tblkad.Clear();
            DataTable tblcountno_ = new DataTable();
            tblcountno_.Clear();
            tblkad = db.readData("select max(J_No)+1 from Tbl_Jornal ", "");
            kadno = Convert.ToDecimal(tblkad.Rows[0][0]);

            string dd = dtpdate.Value.ToString("yyyy/MM/dd");

            string not = dtpdate.Text + " / " + "سند قيد";
            decimal cre = 0, deb = 0, diff = 0, kadd = 0, noo = 0;

            //الى حساب نقدا او اجل
            try
            {
                int cash_ = 0,agel_=0;string typ_ = "فاتورة مشتريات", nam1 = "";
                frm_kashef f = new frm_kashef();
                DataTable mg = new DataTable();
                mg = db.readData("select * from DEPARTMENT where order_id="+txtId.Text+ "and order_type=N'"+typ_+ "'", "");
                cash_ =Convert.ToInt32( mg.Rows[0][5]);
                agel_= Convert.ToInt32(mg.Rows[0][6]);

                if (cash_ == agel_)
                {
                nam1= "الصناديق";
                }
                else
                {
                 nam1 = "الموردون";
                }
                        
                
                //string nam1 = "";

                    //nam1 = "الصناديق";
                    not = "سند قيد" + " / " + Convert.ToString(txtId.Text);

                    tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam1 + "'", "");
                    accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

                    for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
                    {

                        db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam1 + "'," + txttotalaftertax.Text + ",0,N'" + not + "'," + txtkad.Text + ")","");
                    }
              string nam3 = "";
                nam3 = "مصاريف الضرائب الحكومية";
                not = "سند قيد" + " / " + Convert.ToString(txtId.Text);

                tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam3 + "'", "");
                accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

                for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
                {

                    db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam3 + "',0," + txttaxinvoice.Text + ",N'" + not + "'," + txtkad.Text + ")","");
                }


                string nam2 = "";
              
                    nam2 = "مرتجع مشتريات";
                    not =  "سند قيد" + " / " + Convert.ToString(txtId.Text);
               
              
                tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam2 + "'", "");
                accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

                for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
                {

                    db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam2 + "',0," + txtinvoic.Text + ",N'" + not + "'," + txtkad.Text + ")","");
                }
            }
            catch (Exception) { }
        }
      private void dayselect3()
        {
            decimal kadno = 0, accno = 0, accountabb = 0;
            DataTable tblkad = new DataTable();
            tblkad.Clear();
            DataTable tblcountno_ = new DataTable();
            tblcountno_.Clear();
            tblkad = db.readData("select max(J_No)+1 from Tbl_Jornal ", "");
            kadno = Convert.ToDecimal(tblkad.Rows[0][0]);

            string dd = dtpdate.Value.ToString("yyyy/MM/dd");

            string not = dtpdate.Text + " / " + "سند قيد";
            decimal cre = 0, deb = 0, diff = 0, kadd = 0, noo = 0;

            //الى حساب نقدا او اجل
            try
            {
                int cash_ = 0, agel_ = 0; string typ_ = "فاتورة مشتريات", nam1 = "";
                frm_kashef f = new frm_kashef();
                DataTable mg = new DataTable();
                mg = db.readData("select * from DEPARTMENT where order_id=" + txtId.Text + "and order_type=N'" + typ_ + "'", "");
                cash_ = Convert.ToInt32(mg.Rows[0][5]);
                agel_ = Convert.ToInt32(mg.Rows[0][6]);

                if (cash_ == agel_)
                {
                    nam1 = "الصناديق";
                }
                else
                {
                    nam1 = "الموردون";
                }


                //string nam1 = "";

                //nam1 = "الصناديق";
                not = "سند قيد" + " / " + Convert.ToString(txtId.Text);

                tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam1 + "'", "");
                accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
                decimal select1_ = 0, select2_ = 0, select3_ = 0;
                select1_ = Convert.ToDecimal(dgvreturn.CurrentRow.Cells[8].Value)*nudqty.Value;
                select3_ = Convert.ToDecimal(dgvreturn.CurrentRow.Cells[6].Value)*nudqty.Value;
                select2_ =Math.Round(select1_,2) -Math.Round(select3_,2);

                for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
                {

                    db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam1 + "'," + select1_ + ",0,N'" + not + "'," + txtkad.Text + ")","");
                }
                string nam3 = "";
                nam3 = "مصاريف الضرائب الحكومية";
                not = "سند قيد" + " / " + Convert.ToString(txtId.Text);

                tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam3 + "'", "");
                accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

                for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
                {

                    db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam3 + "',0," + select2_ + ",N'" + not + "'," + txtkad.Text + ")","");
                }


                string nam2 = "";

                nam2 = "مرتجع مشتريات";
                not = "سند قيد" + " / " + Convert.ToString(txtId.Text);


                tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam2 + "'", "");
                accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

                for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
                {

                    db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam2 + "',0," + select3_ + ",N'" + not + "'," + txtkad.Text + ")","");
                }
            }
            catch (Exception) { }



        }
        private void onlyday2sale()
        {
            decimal kadno = 0, accno = 0, accountabb = 0;
            DataTable tblkad = new DataTable();
            tblkad.Clear();
            DataTable tblcountno_ = new DataTable();
            tblcountno_.Clear();
            tblkad = db.readData("select max(J_No)+1 from Tbl_Jornal ", "");
            kadno = Convert.ToDecimal(tblkad.Rows[0][0]);

            string dd = dtpdate.Value.ToString("yyyy/MM/dd");

            string not = dtpdate.Text + " / " + "سند قيد";
            decimal cre = 0, deb = 0, diff = 0, kadd = 0, noo = 0;

            //الى حساب نقدا او اجل
            try
            {
                int cash_ = 0, agel_ = 0; string typ_ = "فاتورة مبيعات", nam1 = "";
                frm_kashef f = new frm_kashef();
                DataTable mg = new DataTable();
                mg = db.readData("select * from DEPARTMENT where order_id=" + txtId.Text + "and order_type=N'" + typ_ + "'", "");
                cash_ = Convert.ToInt32(mg.Rows[0][5]);
                agel_ = Convert.ToInt32(mg.Rows[0][6]);

                if (cash_ == agel_)
                {
                    nam1 = "الصناديق";
                }
                else
                {
                    nam1 = "العملاء";
                }


                //string nam1 = "";

                //nam1 = "الصناديق";
                not = "سند قيد" + " / " + Convert.ToString(txtId.Text);

                tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam1 + "'", "");
                accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
                decimal select1_ = 0, select2_ = 0, select3_ = 0;
                select1_ = Convert.ToDecimal(dgvreturn.CurrentRow.Cells[10].Value);
                select2_ = Convert.ToDecimal(dgvreturn.CurrentRow.Cells[7].Value);
                select3_ = select1_ - select2_;
                for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
                {

                    db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam1 + "'," + select1_ + ",0,N'" + not + "'," + txtkad.Text + ")","");
                }
                string nam3 = "";
                nam3 = "مصاريف الضرائب الحكومية";
                not = "سند قيد" + " / " + Convert.ToString(txtId.Text);

                tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam3 + "'", "");
                accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

                for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
                {

                    db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam3 + "',0," + select2_ + ",N'" + not + "'," + txtkad.Text + ")","");
                }


                string nam2 = "";

                nam2 = "مرتجع مبيعات";
                not = "سند قيد" + " / " + Convert.ToString(txtId.Text);


                tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam2 + "'", "");
                accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

                for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
                {

                    db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam2 + "',0," + select3_ + ",N'" + not + "'," + txtkad.Text + ")","");
                }
                MessageBox.Show("تمت العملية بنجاح", "تاكيد");
            }
            catch (Exception) { }


        }
        private void Dayselect2()
        {
            decimal kadno = 0, accno = 0, accountabb = 0;
            DataTable tblkad = new DataTable();
            tblkad.Clear();
            DataTable tblcountno_ = new DataTable();
            tblcountno_.Clear();
            tblkad = db.readData("select max(J_No)+1 from Tbl_Jornal ", "");
            kadno = Convert.ToDecimal(tblkad.Rows[0][0]);

            string dd = dtpdate.Value.ToString("yyyy/MM/dd");

            string not = dtpdate.Text + " / " + "سند قيد";
            decimal cre = 0, deb = 0, diff = 0, kadd = 0, noo = 0;

            //الى حساب نقدا او اجل
            try
            {
                int cash_ = 0, agel_ = 0; string typ_ = "فاتورة مشتريات", nam1 = "";
                frm_kashef f = new frm_kashef();
                DataTable mg = new DataTable();
                mg = db.readData("select * from DEPARTMENT where order_id=" + txtId.Text + "and order_type=N'" + typ_ + "'", "");
                cash_ = Convert.ToInt32(mg.Rows[0][5]);
                agel_ = Convert.ToInt32(mg.Rows[0][6]);

                if (cash_ == agel_)
                {
                    nam1 = "الصناديق";
                }
                else
                {
                    nam1 = "الموردون";
                }


                //string nam1 = "";

                //nam1 = "الصناديق";
                not = "سند قيد" + " / " + Convert.ToString(txtId.Text);

                tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam1 + "'", "");
                accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);
                decimal select1_ = 0, select2_ = 0, select3_ = 0;
                select1_ =Convert.ToDecimal( dgvreturn.CurrentRow.Cells[9].Value);
                select2_ = Convert.ToDecimal(dgvreturn.CurrentRow.Cells[7].Value);
                select3_ = select1_ - select2_;
                for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
                {

                    db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam1 + "'," + select1_ + ",0,N'" + not + "'," + txtkad.Text + ")","");
                }
                string nam3 = "";
                nam3 = "مصاريف الضرائب الحكومية";
                not = "سند قيد" + " / " + Convert.ToString(txtId.Text);

                tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam3 + "'", "");
                accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

                for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
                {

                    db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam3 + "',0," + select2_ + ",N'" + not + "'," + txtkad.Text + ")","");
                }


                string nam2 = "";

                nam2 = "مرتجع مشتريات";
                not = "سند قيد" + " / " + Convert.ToString(txtId.Text);


                tblcountno_ = db.readData("select Acc_No from Tbl_Account where Acc_Aname=N'" + nam2 + "'", "");
                accountabb = Convert.ToDecimal(tblcountno_.Rows[0][0]);

                for (int i = 0; i <= tblcountno_.Rows.Count - 1; i++)
                {

                    db.excutData("insert into Tbl_Jornal_Detailes (ID,Acc_No,Acc_Name,Acc_Debit,Acc_Credit,Acc_Note,J_No)values(" + txtkad.Text + "," + accountabb + ",N'" + nam2 + "',0," + select3_ + ",N'" + not + "'," + txtkad.Text + ")","");
                }
            }
            catch (Exception) { }



        }
        private void returnAllBuy()
        {
            DataTable tblsearsh = new DataTable();
            tblsearsh.Clear();



            string type = "";
            type = "مرتجعات مشتريات";
            if (cbxname1.Text == "")
            {
                MessageBox.Show("من فضلك ادخل اسم المورد", "نأكيد"); return;
            }
            string d = dtpdate.Value.ToString("yyyy/MM/dd");

            db.excutData("insert into Returnes values(N'" + d + "',N'" + type + "')","");
            int id = 1;
            try
            {
                id = Convert.ToInt32(db.readData("select max(Order_ID)from Returnes", "").Rows[0][0]);

            }
            catch (Exception) { }
            decimal debit = 0, balance = 0, credit = 0, total11=0, totalbefor11=0, tax11=0, taxvalue=0;
            string typeorder = "";
            typeorder = "مرتجعات مشتريات";


            debit = Convert.ToDecimal(txttotalaftertax.Text);
            balance = debit - credit;
            credit = 0;
            balance = 0;
            txtailla.Text = txtId.Text;
          
            db.excutData("insert into DEPARTMENT (order_id,order_type,sup_id,cust_id,DATE,debit,credit,balance) values(" + id + ",N'" + typeorder + "'," + cbxname1.SelectedValue + ",N'',N'" + d + "'," + debit + "," + credit + "," + balance + ")","");
            for (int i = 0; i <= dgvreturn.Rows.Count - 1; i++)
            {
                db.excutData("insert into Returnes_Detalies(Order_ID,Sup_Name,Cust_Name,Pro_Name,Date,Qty,price,total,Totalorder,Unit_Name,tax_Value,Price_tax,ailla) values(" + id + ",N'" + dgvreturn.Rows[i].Cells[1].Value + "',N'',N'" + dgvreturn.Rows[i].Cells[2].Value + "',N'" + dgvreturn.Rows[i].Cells[3].Value + "'," + dgvreturn.Rows[i].Cells[4].Value + "," + dgvreturn.Rows[i].Cells[6].Value + "," + dgvreturn.Rows[i].Cells[10].Value + "," + dgvreturn.Rows[i].Cells[11].Value + ",N'" + dgvreturn.Rows[i].Cells[5].Value + "'," + dgvreturn.Rows[i].Cells[7].Value + "," + dgvreturn.Rows[i].Cells[8].Value + "," + txtailla.Text + ")","");
                int pro_id = 1;
                try
                {

                    //pro_id = Convert.ToInt32(db.readData("select Pro_ID from Products where Pro_Name=N'" + dgvreturn.Rows[i].Cells[2].Value + "'" ).Rows[0][0]);
                }
                catch (Exception) { }
                try
                {

                    tblsearsh = db.readData("select * from Products where Pro_ID=" + pro_id + "", "");
                    taxvalue = Convert.ToInt32(tblsearsh.Rows[0][5]);

                }
                catch (Exception) { }
                total11 = Convert.ToDecimal(dgvreturn.Rows[i].Cells[9].Value);
                tax11 = Convert.ToDecimal(dgvreturn.Rows[i].Cells[7].Value);
                totalbefor11 = Convert.ToDecimal(dgvreturn.Rows[i].Cells[6].Value) * Convert.ToDecimal(dgvreturn.Rows[i].Cells[4].Value);

                string sale = "";
                if (taxvalue == 16)
                {

                    sale = "مرتجع مشتريات";
                    db.excutData("insert into Taxes_Report (Order_Num,Order_Type,Order_Date,Cust_Name,Sup_Name,Total_Order,Total_Tax,Total_Aftertax,TaxNo)values(" + txtId.Text + ",N'" + sale + "',N'" + d + "',N'لا يوجد',N'" + dgvreturn.Rows[i].Cells[1].Value + "'," + totalbefor11 + "," + tax11 + "," + total11 + "," + taxvalue + ")","");


                }
                else if (taxvalue == 4)
                {
                    sale = "مرتجع مشتريات4 ";
                    db.excutData("insert into Taxes_Report (Order_Num,Order_Type,Order_Date,Cust_Name,Sup_Name,Total_Order,Total_Tax,Total_Aftertax,TaxNo)values(" + txtId.Text + ",N'" + sale + "',N'" + d + "',N'لا يوجد',N'" + dgvreturn.Rows[i].Cells[1].Value + "'," + totalbefor11 + "," + tax11 + "," + total11 + "," + taxvalue + ")","");

                }
                else if (taxvalue == 0)
                {
                    sale = "مرتجع مشتريات صفر ";

                    db.excutData("insert into Taxes_Report (Order_Num,Order_Type,Order_Date,Cust_Name,Sup_Name,Total_Order,Total_Tax,Total_Aftertax,TaxNo)values(" + txtId.Text + ",N'" + sale + "',N'" + d + "',N'لا يوجد',N'" + dgvreturn.Rows[i].Cells[1].Value + "'," + totalbefor11 + "," + tax11 + "," + total11 + "," + taxvalue + ")","");

                }
               db.excutData("update Products set Qty=Qty-" + dgvreturn.Rows[i].Cells[4].Value + "where Pro_ID=" + pro_id + "","");
            }



            day1();
            day2();

            
         

            MessageBox.Show("تمت العملية بنجاح", "تاكيد");


        }
        private void btnreturnallinvoice_Click(object sender, EventArgs e)
        {
          
        }
        private void returnItemSaleOnly()
        {
            DataTable tblsearsh = new DataTable();
            tblsearsh.Clear();
            string type = "";
            type = "مرتجعات مبيعات";
            if (cbxname1.Text == "")
            {
                MessageBox.Show("من فضلك ادخل اسم العميل", "نأكيد"); return;
            }
            string d = dtpdate.Value.ToString("yyyy/MM/dd");
            int id = 1;
            try
            {
                id = Convert.ToInt32(db.readData("select max(Order_ID)from Returnes", "").Rows[0][0]);

            }
            catch (Exception) { }
            decimal debit = 0, balance = 0, credit = 0, total111=0, totalbefor111=0, tax111=0, taxvalue=0;
            string typeorder = "";
            typeorder = "مرتجعات مبيعات";


            debit = Convert.ToDecimal(dgvreturn.CurrentRow.Cells[10].Value);
            balance = debit - credit;
            credit = 0;
            balance = 0;
            db.excutData("insert into DEPARTMENT (order_id,order_type,sup_id,cust_id,DATE,debit,credit,balance) values(" + id + ",N'" + typeorder + "',0," + cbxname1.SelectedValue + ",N'" + d + "'," + credit + "," + debit + "," + balance + ")","");
           
          
                db.excutData("insert into Returnes_Detalies(Order_ID,Sup_Name,Cust_Name,Pro_Name,Date,Qty,price,total,Totalorder,Unit_Name,tax_Value,Price_tax,kenzy) values(" + id + ",N'',N'" + dgvreturn.CurrentRow.Cells[1].Value + "',N'" + dgvreturn.CurrentRow.Cells[2].Value + "',N'" + dgvreturn.CurrentRow.Cells[3].Value + "'," + dgvreturn.CurrentRow.Cells[4].Value + "," + dgvreturn.CurrentRow.Cells[6].Value + "," + dgvreturn.CurrentRow.Cells[10].Value + "," + dgvreturn.CurrentRow.Cells[11].Value + ",N'" + dgvreturn.CurrentRow.Cells[5].Value + "'," + dgvreturn.CurrentRow.Cells[7].Value + "," + dgvreturn.CurrentRow.Cells[8].Value + "," + txtkenzy.Text + ")","");
                int pro_id = 1;
                try
                {

                    pro_id = Convert.ToInt32(db.readData("select Pro_ID from Products where Pro_Name=N'" + dgvreturn.CurrentRow.Cells[2].Value + "'", "").Rows[0][0]);
                }
                catch (Exception) { }
           
                try
                {

                    tblsearsh = db.readData("select * from Products where Pro_ID=" + pro_id + "", "");
                    taxvalue = Convert.ToInt32(tblsearsh.Rows[0][5]);

                }
                catch (Exception) { }
           


            total111 = Convert.ToDecimal(dgvreturn.CurrentRow.Cells[8].Value)* Convert.ToDecimal(dgvreturn.CurrentRow.Cells[4].Value);
            totalbefor111 = Convert.ToDecimal(dgvreturn.CurrentRow.Cells[6].Value)* Convert.ToDecimal(dgvreturn.CurrentRow.Cells[4].Value);
            tax111 = Convert.ToDecimal(dgvreturn.CurrentRow.Cells[7].Value);

            string sale = "";
            if (taxvalue == 16)
            {

                sale = "مرتجع مبيعات";
                db.excutData("insert into Taxes_Report (Order_Num,Order_Type,Order_Date,Cust_Name,Sup_Name,Total_Order,Total_Tax,Total_Aftertax,TaxNo)values(" + txtId.Text + ",N'" + sale + "',N'" + d + "',N'" + dgvreturn.CurrentRow.Cells[1].Value + "',N'لا يوجد'," + totalbefor111 + "," + tax111 + "," + total111 + "," + taxvalue + ")","");


            }
            else if (taxvalue == 4)
            {
                sale = "مرتجع مبيعات 4";
                db.excutData("insert into Taxes_Report (Order_Num,Order_Type,Order_Date,Cust_Name,Sup_Name,Total_Order,Total_Tax,Total_Aftertax,TaxNo)values(" + txtId.Text + ",N'" + sale + "',N'" + d + "',N'" + dgvreturn.CurrentRow.Cells[1].Value + "',N'لا يوجد'," + totalbefor111 + "," + tax111 + "," + total111 + "," + taxvalue + ")","");

            }
            else if (taxvalue == 0)
            {
                sale = "مرتجع مبيعات صفر ";

                db.excutData("insert into Taxes_Report (Order_Num,Order_Type,Order_Date,Cust_Name,Sup_Name,Total_Order,Total_Tax,Total_Aftertax,TaxNo)values(" + txtId.Text + ",N'" + sale + "',N'" + d + "',N'" + dgvreturn.CurrentRow.Cells[1].Value + "',N'لا يوجد'," + totalbefor111 + "," + tax111 + "," + total111 + "," + taxvalue + ")","");

            }





            db.excutData("update Products set Qty=Qty+" + dgvreturn.CurrentRow.Cells[4].Value + "where Pro_ID=" + pro_id + "","");

            day1();
            onlyday2sale();




        }
        private void returnItemBuyOnly()
        {
            DataTable tblsearsh = new DataTable();
            tblsearsh.Clear();
            try
            {
                if (rbtreturnbuy.Checked == true)
                {

                    string type = "";
                    type = "مرتجعات مشتريات";
                    if (cbxname1.Text == "")
                    {
                        MessageBox.Show("من فضلك ادخل اسم المورد", "نأكيد"); return;
                    }
                    string d = dtpdate.Value.ToString("yyyy/MM/dd");

                    db.excutData("insert into Returnes values(N'" + d + "',N'" + type + "')","");
                    int id = 1;
                    try
                    {
                        id = Convert.ToInt32(db.readData("select max(Order_ID)from Returnes", "").Rows[0][0]);

                    }
                    catch (Exception) { }
                    decimal debit = 0, balance = 0, credit = 0, total1111 = 0, totalbefor1111 = 0, tax1111 = 0, taxvalue = 0;
                    string typeorder = "";
                    typeorder = "مرتجعات مشتريات";


                    debit = Convert.ToDecimal(dgvreturn.CurrentRow.Cells[9].Value)* Convert.ToDecimal(dgvreturn.CurrentRow.Cells[4].Value);
                    balance = debit - credit;
                    credit = 0;
                    balance = 0;
                    txtailla.Text = txtId.Text;
                    db.excutData("insert into DEPARTMENT (order_id,order_type,sup_id,cust_id,DATE,debit,credit,balance) values(" + id + ",N'" + typeorder + "'," + cbxname1.SelectedValue + ",N'',N'" + d + "'," + debit + "," + credit + "," + balance + ")","");
                    db.excutData("insert into Returnes_Detalies(Order_ID,Sup_Name,Cust_Name,Pro_Name,Date,Qty,price,total,Totalorder,Unit_Name,tax_Value,Price_tax,ailla) values(" + id + ",N'" + dgvreturn.CurrentRow.Cells[1].Value + "',N'',N'" + dgvreturn.CurrentRow.Cells[2].Value + "',N'" + dgvreturn.CurrentRow.Cells[3].Value + "'," + dgvreturn.CurrentRow.Cells[4].Value + "," + dgvreturn.CurrentRow.Cells[6].Value + "," + dgvreturn.CurrentRow.Cells[9].Value + "," + dgvreturn.CurrentRow.Cells[10].Value + ",N'" + dgvreturn.CurrentRow.Cells[5].Value + "'," + dgvreturn.CurrentRow.Cells[7].Value + "," + dgvreturn.CurrentRow.Cells[8].Value + "," + txtailla.Text + ")","");
                    int pro_id = 1;
                    try
                    {

                        pro_id = Convert.ToInt32(db.readData("select Pro_ID from Products where Pro_Name=N'" + dgvreturn.CurrentRow.Cells[2].Value + "'", "").Rows[0][0]);
                    }
                    catch (Exception) { }

                    try
                    {

                        tblsearsh = db.readData("select * from Products where Pro_ID=" + pro_id + "", "");
                        taxvalue = Convert.ToInt32(tblsearsh.Rows[0][5]);

                    }
                    catch (Exception) { }


                    total1111 = Convert.ToDecimal(dgvreturn.CurrentRow.Cells[8].Value) * Convert.ToDecimal(dgvreturn.CurrentRow.Cells[4].Value);
                    tax1111 = Convert.ToDecimal(dgvreturn.CurrentRow.Cells[7].Value);
                    totalbefor1111 = Convert.ToDecimal(dgvreturn.CurrentRow.Cells[6].Value) * Convert.ToDecimal(dgvreturn.CurrentRow.Cells[4].Value);

                    string sale = "";
                    if (taxvalue == 16)
                    {

                        sale = "مرتجع مشتريات";
                        db.excutData("insert into Taxes_Report (Order_Num,Order_Type,Order_Date,Cust_Name,Sup_Name,Total_Order,Total_Tax,Total_Aftertax,TaxNo)values(" + txtId.Text + ",N'" + sale + "',N'" + d + "',N'لا يوجد',N'" + dgvreturn.CurrentRow.Cells[1].Value + "'," + totalbefor1111 + "," + tax1111 + "," + total1111 + "," + taxvalue + ")","");


                    }
                    else if (taxvalue == 4)
                    {
                        sale = "مرتجع مشتريات4 ";
                        db.excutData("insert into Taxes_Report (Order_Num,Order_Type,Order_Date,Cust_Name,Sup_Name,Total_Order,Total_Tax,Total_Aftertax,TaxNo)values(" + txtId.Text + ",N'" + sale + "',N'" + d + "',N'لا يوجد',N'" + dgvreturn.CurrentRow.Cells[1].Value + "'," + totalbefor1111 + "," + tax1111 + "," + total1111 + "," + taxvalue + ")","");

                    }
                    else if (taxvalue == 0)
                    {
                        sale = "مرتجع مشتريات صفر ";

                        db.excutData("insert into Taxes_Report (Order_Num,Order_Type,Order_Date,Cust_Name,Sup_Name,Total_Order,Total_Tax,Total_Aftertax,TaxNo)values(" + txtId.Text + ",N'" + sale + "',N'" + d + "',N'لا يوجد',N'" + dgvreturn.CurrentRow.Cells[1].Value + "'," + totalbefor1111 + "," + tax1111 + "," + total1111 + "," + taxvalue + ")","");

                    }





                    db.excutData("update Products set Qty=Qty-" + dgvreturn.CurrentRow.Cells[4].Value + "where Pro_ID=" + pro_id + "","");

                }
                MessageBox.Show("تمت العملية بنجاح", "تاكيد");
            }
            catch (Exception) { }




        }
        private void btnonlyselect_Click(object sender, EventArgs e)
        {

           
        }

        private void cbxname1_KeyDown(object sender, KeyEventArgs e)
        {
          
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
           
        }

        private void cbxname1_KeyDown_1(object sender, KeyEventArgs e)
        {
            frm_Namesearsh frm = new frm_Namesearsh();
            if (e.KeyCode == Keys.Enter)
            {
                frm.txt_searsh.Text = cbxname1.Text;
                frm.ShowDialog();
                if (frm.isok == true)
                {
                    cbxname1.Text = frm.dgvsearsh.CurrentRow.Cells[0].Value.ToString();
                }
            }

        }

        private void btnreturnallinvoice_Click_1(object sender, EventArgs e)
        {
            if (dgvreturn.Rows.Count >= 1)
            {
                if (rbtreturnsale.Checked == true)
                {
                    returnallSales();
                }
                else if (rbtreturnbuy.Checked == true)
                {
                    returnAllBuy();

                }
            }
        }

        private void btnonlyselect_Click_1(object sender, EventArgs e)
        {
            if (rbtreturnbuy.Checked == true)
            {
                returnItemBuyOnly();
                day1();
                Dayselect2();

            }else if (rbtreturnsale.Checked == true)
            {

                returnItemSaleOnly();

            }



           
        }

        private void simpleButton1_Click_1(object sender, EventArgs e)
        {
            DataTable tblsearsh = new DataTable();
            tblsearsh.Clear();
            if (rbtreturnbuy.Checked == true)
            {
                string type = "";
                type = "مرتجعات مشتريات";
                if (cbxname1.Text == "")
                {
                    MessageBox.Show("من فضلك ادخل اسم المورد", "نأكيد"); return;
                }
                string d = dtpdate.Value.ToString("yyyy/MM/dd");

                db.excutData("insert into Returnes values(N'" + d + "',N'" + type + "')","");
                int id = 1;
                try
                {
                    id = Convert.ToInt32(db.readData("select max(Order_ID)from Returnes", "").Rows[0][0]);

                }
                catch (Exception) { }
                decimal debit = 0, balance = 0, credit = 0, total1111 = 0, totalbefor1111 = 0, tax1111 = 0, taxvalue = 0, qty_ = 0;
                string typeorder = "";
                typeorder = "مرتجعات مشتريات";
                qty_ = nudqty.Value;

                debit = Convert.ToDecimal(dgvreturn.CurrentRow.Cells[8].Value) * nudqty.Value;
                balance = debit - credit;
                credit = 0;
                balance = 0;
                txtailla.Text = txtId.Text;
                db.excutData("insert into DEPARTMENT (order_id,order_type,sup_id,cust_id,DATE,debit,credit,balance) values(" + id + ",N'" + typeorder + "'," + cbxname1.SelectedValue + ",N'',N'" + d + "'," + debit + "," + credit + "," + balance + ")","");
                db.excutData("insert into Returnes_Detalies(Order_ID,Sup_Name,Cust_Name,Pro_Name,Date,Qty,price,total,Totalorder,Unit_Name,tax_Value,Price_tax,ailla) values(" + id + ",N'" + dgvreturn.CurrentRow.Cells[1].Value + "',N'',N'" + dgvreturn.CurrentRow.Cells[2].Value + "',N'" + dgvreturn.CurrentRow.Cells[3].Value + "'," + qty_ + "," + dgvreturn.CurrentRow.Cells[6].Value + "," + debit + "," + dgvreturn.CurrentRow.Cells[10].Value + ",N'" + dgvreturn.CurrentRow.Cells[5].Value + "'," + dgvreturn.CurrentRow.Cells[7].Value + "," + dgvreturn.CurrentRow.Cells[8].Value + "," + txtailla.Text + ")","");
                int pro_id = 1;
                try
                {

                    pro_id = Convert.ToInt32(db.readData("select Pro_ID from Products where Pro_Name=N'" + dgvreturn.CurrentRow.Cells[2].Value + "'", "").Rows[0][0]);
                }
                catch (Exception) { }

                try
                {

                    tblsearsh = db.readData("select * from Products where Pro_ID=" + pro_id + "", "");
                    taxvalue = Convert.ToInt32(tblsearsh.Rows[0][5]);

                }
                catch (Exception) { }


                total1111 = Convert.ToDecimal(dgvreturn.CurrentRow.Cells[8].Value) * nudqty.Value;
                totalbefor1111 = Convert.ToDecimal(dgvreturn.CurrentRow.Cells[6].Value) * nudqty.Value;
                tax1111 = total1111 - totalbefor1111;

                string sale = "";
                if (taxvalue == 16)
                {

                    sale = "مرتجع مشتريات";
                    db.excutData("insert into Taxes_Report (Order_Num,Order_Type,Order_Date,Cust_Name,Sup_Name,Total_Order,Total_Tax,Total_Aftertax,TaxNo)values(" + txtId.Text + ",N'" + sale + "',N'" + d + "',N'لا يوجد',N'" + dgvreturn.CurrentRow.Cells[1].Value + "'," + totalbefor1111 + "," + tax1111 + "," + total1111 + "," + taxvalue + ")","");


                }
                else if (taxvalue == 4)
                {
                    sale = "مرتجع مشتريات4 ";
                    db.excutData("insert into Taxes_Report (Order_Num,Order_Type,Order_Date,Cust_Name,Sup_Name,Total_Order,Total_Tax,Total_Aftertax,TaxNo)values(" + txtId.Text + ",N'" + sale + "',N'" + d + "',N'لا يوجد',N'" + dgvreturn.CurrentRow.Cells[1].Value + "'," + totalbefor1111 + "," + tax1111 + "," + total1111 + "," + taxvalue + ")","");

                }
                else if (taxvalue == 0)
                {
                    sale = "مرتجع مشتريات صفر ";

                    db.excutData("insert into Taxes_Report (Order_Num,Order_Type,Order_Date,Cust_Name,Sup_Name,Total_Order,Total_Tax,Total_Aftertax,TaxNo)values(" + txtId.Text + ",N'" + sale + "',N'" + d + "',N'لا يوجد',N'" + dgvreturn.CurrentRow.Cells[1].Value + "'," + totalbefor1111 + "," + tax1111 + "," + total1111 + "," + taxvalue + ")","");

                }





                db.excutData("update Products set Qty=Qty-" + dgvreturn.CurrentRow.Cells[4].Value + "where Pro_ID=" + pro_id + "","");


                day1();
                dayselect3();

            }



        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            if (rbtreturnsale.Checked == true)
            {
                if (rbtreturnsale.Checked == true)
                {
                    DataTable tblrpt = new DataTable();
                    tblrpt.Clear();
                    int Id = Convert.ToInt32(txtId.Text);
                    tblrpt = db.readData("SELECT [Order_ID]as'رقم الفاتورة',Kolhom.Kol_Name as'اسم العميل',Products.Pro_Name as'الصنف',[Date] as'التاريخ',[Sales_Detalies].[Qty] as'الكمية',[Unit]as'الوحدة',[price] as'السعر',Sales_Detalies.[Tax_Value]as'الضريبة',[Price_Tax]as'السعر بعد الضريبة',[discount] as'الخصم',[total] as'المجموع',[Totalorder] as'الاجمالي' ,[TaxNo]as'نسبة الضريبة' FROM [dbo].[Sales_Detalies],Kolhom,Products where Sales_Detalies.Cust_ID=Kolhom.Kol_ID and Sales_Detalies.Pro_ID=Products.Pro_ID  and Order_ID=" + Id + " ", "");
                    try
                    {
                        frm_printing frm = new frm_printing();
                        rpt_returninvoic_ rpt = new rpt_returninvoic_();

                        frm.crystalReportViewer1.RefreshReport();
                        rpt.SetDatabaseLogon("", "", ".\\SQLEXPRESS", "kenzy_system");
                        rpt.SetDataSource(tblrpt);
                        rpt.SetParameterValue("id", Id);


                        double totalOrder = double.Parse(txttotalaftertax.Text);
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
            }
        }


    

  

     

        private void btnBack_Click(object sender, EventArgs e)
        {
            dgvReturnsList.Visible = false;
            dgvreturn.Visible = true;
            btnBack.Visible = false;
        }

        private void btnShowSaleReturns_Click_2(object sender, EventArgs e)
        {
            //dgvreturn.Visible = false;
            //dgvReturnsList.Visible = true;

            //btnBack.Visible = true;
            //string fromDate = dtpfrom.Value.ToString("yyyy/MM/dd");
            //string toDate = dtpto.Value.ToString("yyyy/MM/dd");

            //DataTable dt = new DataTable();

            //dt = db.readData($@"
            //SELECT 
            //    r.Order_ID        AS 'رقم العملية',
            //    r.Order_Date      AS 'تاريخ العملية',
            //    rd.Cust_Name      AS 'اسم العميل',
            //    rd.Pro_Name       AS 'الصنف',
            //    rd.Qty            AS 'الكمية',
            //    rd.Unit_Name      AS 'الوحدة',
            //    rd.price          AS 'السعر',
            //    rd.tax_Value      AS 'الضريبة',
            //    rd.Price_tax      AS 'السعر بعد الضريبة',
            //    rd.total          AS 'الإجمالي'
            //FROM Returnes r
            //INNER JOIN Returnes_Detalies rd ON r.Order_ID = rd.Order_ID
            //WHERE r.Order_Type = N'مرتجعات مبيعات'
            //AND CONVERT(date, r.Order_Date, 111) 
            //    BETWEEN CONVERT(date, '{fromDate}', 111)
            //    AND CONVERT(date, '{toDate}', 111)
            //ORDER BY r.Order_ID DESC
            //", "");

            //dgvReturnsList.DataSource = dt;
            LoadReturns("مرتجعات مبيعات");

        }
        private void LoadReturns(string returnType)
        {
            dgvreturn.Visible = false;
            dgvReturnsList.Visible = true;
            btnBack.Visible = true;

            string fromDate = dtpfrom.Value.ToString("yyyy/MM/dd");
            string toDate = dtpto.Value.ToString("yyyy/MM/dd");

            string sql;

            if (returnType == "مرتجعات مبيعات")
            {
                sql = $@"
SELECT 
    r.Order_ID        AS 'رقم العملية',
    r.Order_Date      AS 'تاريخ العملية',
    rd.Cust_Name      AS 'اسم العميل',
    rd.Pro_Name       AS 'الصنف',
    rd.Qty            AS 'الكمية',
    rd.Unit_Name      AS 'الوحدة',
    rd.price          AS 'السعر',
    rd.tax_Value      AS 'الضريبة',
    rd.Price_tax      AS 'السعر بعد الضريبة',
    rd.total          AS 'الإجمالي'
FROM Returnes r
INNER JOIN Returnes_Detalies rd ON r.Order_ID = rd.Order_ID
WHERE r.Order_Type = N'مرتجعات مبيعات'
AND CONVERT(date, r.Order_Date, 111) 
    BETWEEN CONVERT(date, '{fromDate}', 111)
    AND CONVERT(date, '{toDate}', 111)
ORDER BY r.Order_ID DESC";
            }
            else
            {
                sql = $@"
SELECT 
    r.Order_ID        AS 'رقم العملية',
    r.Order_Date      AS 'تاريخ العملية',
    rd.Sup_Name       AS 'اسم المورد',
    rd.Pro_Name       AS 'الصنف',
    rd.Qty            AS 'الكمية',
    rd.Unit_Name      AS 'الوحدة',
    rd.price          AS 'السعر',
    rd.tax_Value      AS 'الضريبة',
    rd.Price_tax      AS 'السعر بعد الضريبة',
    rd.total          AS 'الإجمالي'
FROM Returnes r
INNER JOIN Returnes_Detalies rd ON r.Order_ID = rd.Order_ID
WHERE r.Order_Type = N'مرتجعات مشتريات'
AND CONVERT(date, r.Order_Date, 111) 
    BETWEEN CONVERT(date, '{fromDate}', 111)
    AND CONVERT(date, '{toDate}', 111)
ORDER BY r.Order_ID DESC";
            }

            dgvReturnsList.DataSource = db.readData(sql, "");
        }

        private void btnShowSaleReturns_Click(object sender, EventArgs e)
        {
            LoadReturns("مرتجعات مبيعات");
        }

        private void btnShowBuyReturns_Click(object sender, EventArgs e)
        {
            LoadReturns("مرتجعات مشتريات");
        }
    }
}