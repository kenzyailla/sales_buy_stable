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
    public partial class frm_permission : DevExpress.XtraEditors.XtraForm
    {
        public frm_permission()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();
        private void Autonumber()
        {
            DataTable tblgroup = new DataTable();
            tblgroup.Clear();

            tblgroup = db.readData("SELECT [User_Id]as'رقم المستخدم',[User_Name]as'اسم المستخدم' ,[User_Password]as'كلمة السر' ,[Type]as'نوعه',[Re7h]as'نسبة الربح'FROM [dbo].[Useres]", "");
            dgvSale.DataSource = tblgroup;


            tbl.Clear();
            tbl = db.readData("select max(User_Id) from Useres", "");
            if (tbl.Rows[0][0].ToString() == DBNull.Value.ToString())
                txt_ID.Text = "1";
            else
            {
                txt_ID.Text = (Convert.ToInt32(tbl.Rows[0][0]) + 1).ToString();
            }
            btnAdd.Enabled = true;
            btnNew.Enabled = true;
            txtpasword.Clear();
            txtusername.Clear();
            btnupdate.Enabled = false;
            btndelete.Enabled = false;
            btndeleteall.Enabled = false;
            try {   cbxtype.SelectedIndex =0;
            nudcheck.Value = 0;
            } catch (Exception) { }
          
          


        }
        private void fillStock()
        {
            cbxStock.DataSource = db.readData("select * from Stock_Data", "");
            cbxStock.DisplayMember = "Stock_Name";
            cbxStock.ValueMember = "Stock_Id";
          }
        private void fillUser()
        {
            cbxuser1.DataSource = db.readData("select * from Useres", "");
            cbxuser1.DisplayMember = "User_Name";
            cbxuser1.ValueMember = "User_Id";

            cbxuser2.DataSource = db.readData("select * from Useres", "");
            cbxuser2.DisplayMember = "User_Name";
            cbxuser2.ValueMember = "User_Id";


            cbxuser3.DataSource = db.readData("select * from Useres", "");
            cbxuser3.DisplayMember = "User_Name";
            cbxuser3.ValueMember = "User_Id";

            cbxuser4.DataSource = db.readData("select * from Useres", "");
            cbxuser4.DisplayMember = "User_Name";
            cbxuser4.ValueMember = "User_Id";

            cbxuser5.DataSource = db.readData("select * from Useres", "");
            cbxuser5.DisplayMember = "User_Name";
            cbxuser5.ValueMember = "User_Id";

            cbxuser6.DataSource = db.readData("select * from Useres", "");
            cbxuser6.DisplayMember = "User_Name";
            cbxuser6.ValueMember = "User_Id";

            cbxuser7.DataSource = db.readData("select * from Useres", "");
            cbxuser7.DisplayMember = "User_Name";
            cbxuser7.ValueMember = "User_Id";

            cbxuser8.DataSource = db.readData("select * from Useres", "");
            cbxuser8.DisplayMember = "User_Name";
            cbxuser8.ValueMember = "User_Id";

            cbxuser9.DataSource = db.readData("select * from Useres", "");
            cbxuser9.DisplayMember = "User_Name";
            cbxuser9.ValueMember = "User_Id";

            cbxuser10.DataSource = db.readData("select * from Useres", "");
            cbxuser10.DisplayMember = "User_Name";
            cbxuser10.ValueMember = "User_Id";



        }

        int row;
        private void show()
        {
            tbl.Clear();
            tbl = db.readData("select * from Useres", "");
            if (tbl.Rows.Count <= 0)
            {
                MessageBox.Show("هذة الشاشة لا يوجد بها بيانات");
            }
            else
            {
                txt_ID.Text = tbl.Rows[row][0].ToString();
                txtpasword.Text= tbl.Rows[row][1].ToString();
                txtusername.Text = tbl.Rows[row][2].ToString();
                cbxtype.Text = tbl.Rows[row][3].ToString();
                cbxStock.SelectedValue= Convert.ToDecimal(tbl.Rows[row][4]);
                nudcheck.Value = Convert.ToDecimal(tbl.Rows[row][5]);

           
        }
            btnAdd.Enabled = false;
            btnNew.Enabled = false;

            btnupdate.Enabled = true;
            btndelete.Enabled = true;
            btndeleteall.Enabled = true;

        }
       
        private void checkBox25_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void frm_permission_Load(object sender, EventArgs e)
        {
            fillUser();
            try {
                fillStock();
               
                Autonumber();
          
            } catch (Exception) { }
          
        }

        private void btnlast_Click(object sender, EventArgs e)
        {
            tbl.Clear();
            tbl = db.readData("select count(User_Id) from Useres", "");
            row = Convert.ToInt32(tbl.Rows[0][0]) - 1;
            show();

        }

        private void btnlaverse_Click(object sender, EventArgs e)
        {
            if (row == 0)
            {
                tbl.Clear();
                tbl = db.readData("select count(User_Id) from Useres", "");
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
            tbl = db.readData("select count(User_Id) from Useres", "");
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
            row = 0;
            show();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtpasword.Text == "")
            {
                MessageBox.Show("الرجاء ادخل كلمة السر", "تاكيد");return;
            }
            if (txtusername.Text == "")
            {
                MessageBox.Show("الرجاء ادخل كلمة اسم المستخدم", "تاكيد"); return;
            }
            db.excutData("insert into Useres values("+txt_ID.Text+",N'"+txtusername.Text+ "',N'" + txtpasword.Text + "','" + cbxtype.Text + "',"+cbxStock.SelectedValue+","+nudcheck.Value+")","");
            db.excutData("insert into User_Setting values("+txt_ID.Text+",0,0,0,0,0,0,0)","");
            db.excutData("insert into User_Customers values(" + txt_ID.Text + ",0,0)","");
            db.excutData("insert into User_Sale values(" + txt_ID.Text + ",0,0,0,0)","");
            db.excutData("insert into User_Buy values(" + txt_ID.Text + ",0,0,0)","");
            db.excutData("insert into User_Deserved values(" + txt_ID.Text + ",0,0,0,0,0,0,0)","");
            db.excutData("insert into User_StockBank values(" + txt_ID.Text + ",0,0,0,0,0,0,0,0)","");
            db.excutData("insert into User_Emp values(" + txt_ID.Text + ",0,0,0,0,0,0,0)","");
            db.excutData("insert into User_Report values(" + txt_ID.Text + ",0,0,0,0,0,0,0)","");
            db.excutData("insert into User_Return values(" + txt_ID.Text + ",0,0)","");

            Autonumber();

        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            Autonumber();
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            if (txtpasword.Text == "")
            {
                MessageBox.Show("الرجاء ادخل كلمة السر", "تاكيد"); return;
            }
            if (txtusername.Text == "")
            {
                MessageBox.Show("الرجاء ادخل كلمة اسم المستخدم", "تاكيد"); return;
            }
            db.excutData("update Useres set User_Name=N'" + txtusername.Text + "',User_Password=N'" + txtpasword.Text + "',Type='" + cbxtype.Text + "',Stock_Id=" + cbxStock.SelectedValue + ",Re7h=" + nudcheck.Value + "where User_Id=" + txt_ID.Text + "","");
            Autonumber();

        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل انت متاكد من عملية الحذف", "تاكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                db.excutData("delete from Useres where User_Id=" + txt_ID.Text + "","");
                DataTable tbluser = new DataTable();
                tbluser = db.readData("select * from Useres", "");
                if (tbluser.Rows.Count <= 0)
                  
                {
                    string name = "";
                    name = "مدير";
                    db.excutData("insert into Useres values(1,N'123',N'123',N'"+name+"',1,0)","");

                }  



                Autonumber();
            }

        }

        private void btndeleteall_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل انت متاكد من عملية الحذف", "تاكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                db.excutData("delete from Useres","");
                Autonumber();
            }

        }
        DataTable tblsearch = new DataTable();
        private void cbxuser1_SelectionChangeCommitted(object sender, EventArgs e)
        {
           

            try
            {
                tblsearch.Clear();
                tblsearch = db.readData("select * from User_Setting where User_ID=" + cbxuser1.SelectedValue+"", "");
                if (tblsearch.Rows.Count >= 1)
                {
                    if (Convert.ToInt32( tblsearch.Rows[0][1])==1)
                    {
                        checksetting.Checked = true;
                    }else if(Convert.ToInt32(tblsearch.Rows[0][1]) == 0)
                    {
                        checksetting.Checked = false;


                    }


                    if (Convert.ToInt32(tblsearch.Rows[0][2]) == 1)
                    {
                        checkpermissom.Checked = true;
                    }
                    else if (Convert.ToInt32(tblsearch.Rows[0][2]) == 0)
                    {
                        checkpermissom.Checked = false;


                    }


                    if (Convert.ToInt32(tblsearch.Rows[0][3]) == 1)
                    {
                       checkitemadd.Checked = true;
                    }
                    else if (Convert.ToInt32(tblsearch.Rows[0][3]) == 0)
                    {
                        checkitemadd.Checked = false;


                    }
                    if (Convert.ToInt32(tblsearch.Rows[0][4]) == 1)
                    {
                        checkitemshow.Checked = true;
                    }
                    else if (Convert.ToInt32(tblsearch.Rows[0][4]) == 0)
                    {
                        checkitemshow.Checked = false;


                    }
                    if (Convert.ToInt32(tblsearch.Rows[0][5]) == 1)
                    {
                        checkunitadd.Checked = true;
                    }
                    else if (Convert.ToInt32(tblsearch.Rows[0][5]) == 0)
                    {
                        checkunitadd.Checked = false;


                    }
                }
            }
            catch (Exception) { }
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            try {
                int setting = 0, promession = 0, additem = 0, itemview = 0, unit = 0;
                if (checksetting.Checked == true)
                {
                    setting = 1;
                }
                else
                {
                    setting = 0;
                }
                if (checkpermissom.Checked == true)
                {
                    promession = 1;
                }
                else
                {
                    promession = 0;
                }
                if (checkitemadd.Checked == true)
                {
                    additem = 1;
                }
                else
                {
                    additem = 0;
                }
                if (checkitemshow.Checked == true)
                {
                    itemview = 1;
                }
                else
                {
                    itemview = 0;
                }
                if (checkunitadd.Checked == true)
                {
                    unit = 1;
                }
                else
                {
                    unit = 0;
                }
                db.excutData("update User_Setting set Seting_ID="+setting+",Permission_ID="+promession+",Additem_ID="+additem+",Itemview_ID="+itemview+",Addunit_ID="+unit+" where User_ID="+cbxuser1.SelectedValue+"","");
                cbxuser1.SelectedIndex = 0;
            }
            catch (Exception) { }
            }

        private void cbxuser2_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try {
                tblsearch.Clear();
                    tblsearch = db.readData("select * from User_Customers where User_ID=" + cbxuser2.SelectedValue + "", "");
                    if (tblsearch.Rows.Count >= 1)
                    {
                    if (Convert.ToInt32(tblsearch.Rows[0][1])==1)
                    {
                        checkcust.Checked = true;
                    }
                    else
                    {
                        checkcust.Checked = false;
                    }
                    if (Convert.ToInt32(tblsearch.Rows[0][2]) == 1)
                    {
                        checksupplier.Checked = true;
                    }
                    else
                    {
                        checksupplier.Checked = false;
                    }


                }
            }
                catch (Exception) { }
        }

        private void simpleButton2_Click(object sender, EventArgs e)
        {
            try {
                int cust = 0, sup = 0;
                if (checkcust.Checked == true)
                {
                    cust = 1;
                }
                else
                {
                    cust = 0;
                }
                if (checksupplier.Checked == true)
                {
                    sup = 1;
                }
                else
                {
                    sup = 0;
                }
                db.excutData("update User_Customers set customer=" + cust + ",Customer_report=" + sup + "where User_ID=" + cbxuser2.SelectedValue + "","");
            }
            catch (Exception) { }
           }
        private void simpleButton4_Click(object sender, EventArgs e)
        {
            try
            {
                int invoice = 0, updatt = 0, reportt = 0;
                if (checksaleinvoic.Checked == true)
                {
                    invoice = 1;
                }
                else
                {
                    invoice = 0;
                }
                if (checkupdate.Checked == true)
                {
                    updatt = 1;
                }
                else
                {
                    updatt = 0;
                }
                if (checkreportsale.Checked == true)
                {
                    reportt = 1;
                }
                else
                {
                    reportt = 0;
                }
                db.excutData("update User_Sale set Sale=" + invoice + ",Sale_Report=" + reportt + ",Sale_Update="+updatt+"where User_ID=" + cbxuser3.SelectedValue + "","");
                cbxuser3.SelectedIndex = 0;
            }
            catch (Exception) { }
        }

        private void cbxuser3_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try {
                tblsearch.Clear();
                tblsearch = db.readData("select * from User_Sale where User_ID=" + cbxuser3.SelectedValue + "", "");
                if (tblsearch.Rows.Count >= 1)
                {
                    if (Convert.ToDecimal(tblsearch.Rows[0][1]) == 1)
                    {
                        checksaleinvoic.Checked = true;
                    }
                    else { checksaleinvoic.Checked = false; }

                    if (Convert.ToDecimal(tblsearch.Rows[0][2]) == 1)
                    {
                        checkupdate.Checked = true;
                    }
                    else { checkupdate.Checked = false; }

                    if (Convert.ToDecimal(tblsearch.Rows[0][3]) == 1)
                    {
                        checkreportsale.Checked = true;
                    }
                    else { checkreportsale.Checked = false; }

                }
                }
            catch (Exception) { }
        }

        private void cbxuser4_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try {
                tblsearch.Clear();
                tblsearch = db.readData("select * from User_Buy where User_Id="+cbxuser4.SelectedValue+"", "");
                if (tblsearch.Rows.Count >= 1)
                {
                    if (Convert.ToInt32(tblsearch.Rows[0][1]) == 1)
                    {
                        checkbuyinvoice.Checked = true;
                    }
                    else
                    {
                        checkbuyinvoice.Checked = false;

                    }

                    if (Convert.ToInt32(tblsearch.Rows[0][2]) == 1)
                    {
                        checkupdateinvoice.Checked = true;
                    }
                    else
                    {
                        checkupdateinvoice.Checked = false;

                    }

                    if (Convert.ToInt32(tblsearch.Rows[0][3]) == 1)
                    {
                        checkbuyreport.Checked = true;
                    }
                    else
                    {
                        checkbuyreport.Checked = false;

                    }


                }

            } catch (Exception) { }
        }

        private void simpleButton5_Click(object sender, EventArgs e)
        {
            try {
                int invoicbuy=0,upd=0,rep=0;
                if (checkbuyinvoice.Checked == true)
                {
                    invoicbuy = 1;
                }
                else{
                    invoicbuy = 0;
                }
                if (checkupdateinvoice.Checked == true)
                {
                    upd = 1;
                }
                else
                {
                    upd = 0;
                }
                if (checkbuyreport.Checked == true)
                {
                    rep = 1;
                }
                else
                {
                    rep = 0;
                }
                db.excutData("update User_Buy set Buy="+invoicbuy+ ",Buy_Report="+rep+ ",Buy_Update="+upd+ "where User_Id=" + cbxuser4.SelectedValue + "","");
                cbxuser4.SelectedIndex = 0;

            } catch (Exception) { }
        }

        private void cbxuser6_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                tblsearch.Clear();
                tblsearch = db.readData("select * from User_Deserved where User_Id=" + cbxuser6.SelectedValue + "", "");
                if (tblsearch.Rows.Count >= 1)
                {
                    if (Convert.ToInt32(tblsearch.Rows[0][1]) == 1)
                    {
                        checktype.Checked = true;
                    }
                    else
                    {
                        checktype.Checked = false;

                    }

                    if (Convert.ToInt32(tblsearch.Rows[0][2]) == 1)
                    {
                        checkdeserved.Checked = true;
                    }
                    else
                    {
                        checkdeserved.Checked = false;

                    }

                    if (Convert.ToInt32(tblsearch.Rows[0][3]) == 1)
                    {
                        checkrepot.Checked = true;
                    }
                    else
                    {
                        checkrepot.Checked = false;

                    }

                    if (Convert.ToInt32(tblsearch.Rows[0][4]) == 1)
                    {
                        checkkabd.Checked = true;
                    }
                    else
                    {
                        checkkabd.Checked = false;

                    }

                    if (Convert.ToInt32(tblsearch.Rows[0][5]) == 1)
                    {
                        checksurf.Checked = true;
                    }
                    else
                    {
                        checksurf.Checked = false;

                    }

                    if (Convert.ToInt32(tblsearch.Rows[0][6]) == 1)
                    {
                        checkkabdsurfreport.Checked = true;
                    }
                    else
                    {
                        checkkabdsurfreport.Checked = false;

                    }
                    if (Convert.ToInt32(tblsearch.Rows[0][7]) == 1)
                    {
                        checkreporttax.Checked = true;
                    }
                    else
                    {
                        checkreporttax.Checked = false;

                    }
                }

            }
            catch (Exception) { }

        }

        private void simpleButton7_Click(object sender, EventArgs e)
        {
            try
            {
                int typedeserved = 0, deserved = 0, desreport = 0, kabed = 0, surff = 0, kabdsurfreport = 0, taxes = 0;
                if (checktype.Checked == true)
                {
                    typedeserved = 1;
                }
                else
                {
                    typedeserved = 0;
                }
                if (checkdeserved.Checked == true)
                {
                    deserved = 1;
                }
                else
                {
                    deserved = 0;
                }
                if (checkrepot.Checked == true)
                {
                    desreport = 1;
                }
                else
                {
                    desreport = 0;
                }

                if (checkkabd.Checked == true)
                {
                    kabed = 1;
                }
                else
                {
                    kabed = 0;
                }
                if (checksurf.Checked == true)
                {
                    surff = 1;
                }
                else
                {
                    surff = 0;
                }
                if (checkkabdsurfreport.Checked == true)
                {
                    kabdsurfreport = 1;
                }
                else
                {
                    kabdsurfreport = 0;
                }
                if (checkreporttax.Checked == true)
                {
                    taxes = 1;
                }
                else
                {
                    taxes = 0;
                }
                db.excutData("update User_Deserved set typedeserv="+typedeserved+ ",deserv="+deserved+ ",deservreport="+ desreport + ",kabd="+ kabed + ",sarf="+surff+ ",kabdsarfreport="+ kabdsurfreport + ",tax="+taxes+" where User_Id=" + cbxuser6.SelectedValue + " ","");
                cbxuser6.SelectedIndex = 0;
            }
            catch (Exception) { }
        }

        private void cbxuser7_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                tblsearch.Clear();
                tblsearch = db.readData("select * from User_StockBank where User_Id=" + cbxuser7.SelectedValue + "", "");
                if (tblsearch.Rows.Count >= 1)
                {
                    if (Convert.ToInt32(tblsearch.Rows[0][1]) == 1)
                    {
                        checkaddstock.Checked = true;
                    }
                    else
                    {
                        checkaddstock.Checked = false;

                    }

                    if (Convert.ToInt32(tblsearch.Rows[0][2]) == 1)
                    {
                        checkinsertstock.Checked = true;
                    }
                    else
                    {
                        checkinsertstock.Checked = false;

                    }

                    if (Convert.ToInt32(tblsearch.Rows[0][3]) == 1)
                    {
                        checkaddbank.Checked = true;
                    }
                    else
                    {
                        checkaddbank.Checked = false;

                    }

                    if (Convert.ToInt32(tblsearch.Rows[0][4]) == 1)
                    {
                        checkpullstock.Checked = true;
                    }
                    else
                    {
                        checkpullstock.Checked = false;

                    }

                    if (Convert.ToInt32(tblsearch.Rows[0][5]) == 1)
                    {
                        checkpullbank.Checked = true;
                    }
                    else
                    {
                        checkpullbank.Checked = false;

                    }

                    if (Convert.ToInt32(tblsearch.Rows[0][6]) == 1)
                    {
                        checkconvertstock.Checked = true;
                    }
                    else
                    {
                        checkconvertstock.Checked = false;

                    }
                    if (Convert.ToInt32(tblsearch.Rows[0][7]) == 1)
                    {
                        checkconvertstockbank.Checked = true;
                    }
                    else
                    {
                        checkconvertstockbank.Checked = false;

                    }
                    if (Convert.ToInt32(tblsearch.Rows[0][8]) == 1)
                    {
                        checkrassedstockandbank.Checked = true;
                    }
                    else
                    {
                        checkrassedstockandbank.Checked = false;

                    }
                }

            }
            catch (Exception) { }
        }

        private void simpleButton8_Click(object sender, EventArgs e)
        {
            try
            {
                int addstock = 0, stockinsert = 0, bankinsert = 0, stockpull = 0, bankpull = 0, convertstock = 0, convertstockbank = 0,stockbankrassed=0;
                if (checkaddstock.Checked == true)
                {
                    addstock = 1;
                }
                else
                {
                    addstock = 0;
                }
                if (checkinsertstock.Checked == true)
                {
                    stockinsert = 1;
                }
                else
                {
                    stockinsert = 0;
                }
                if (checkaddbank.Checked == true)
                {
                    bankinsert = 1;
                }
                else
                {
                    bankinsert = 0;
                }

                if (checkpullstock.Checked == true)
                {
                    stockpull = 1;
                }
                else
                {
                    stockpull = 0;
                }
                if (checkpullbank.Checked == true)
                {
                    bankpull = 1;
                }
                else
                {
                    bankpull = 0;
                }
                if (checkconvertstock.Checked == true)
                {
                    convertstock = 1;
                }
                else
                {
                    convertstock = 0;
                }
                if (checkconvertstockbank.Checked == true)
                {
                    convertstockbank = 1;
                }
                else
                {
                    convertstockbank = 0;
                }
                if (checkrassedstockandbank.Checked == true)
                {
                    stockbankrassed = 1;
                }
                else
                {
                    stockbankrassed = 0;
                }
                db.excutData("update User_StockBank set Addstock=" + addstock + ",Stock_In=" + stockinsert + ",Bank_In=" + bankinsert + ",From_Stock=" + stockpull + ",From_Bank=" + bankpull + ",RaseedStockBank=" + stockbankrassed + ",Stock_Transfier=" + convertstock + ",StockBankTransfier="+ convertstockbank + " where User_Id=" + cbxuser7.SelectedValue + " ","");
                cbxuser7.SelectedIndex = 0;
            }
            catch (Exception) { }
        }

        private void checkaddbank_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cbxuser8_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                tblsearch.Clear();
                tblsearch = db.readData("select * from User_Emp where User_Id=" + cbxuser8.SelectedValue + "", "");
                if (tblsearch.Rows.Count >= 1)
                {
                    if (Convert.ToInt32(tblsearch.Rows[0][1]) == 1)
                    {
                        checkempinsert.Checked = true;
                    }
                    else
                    {
                        checkempinsert.Checked = false;

                    }

                    if (Convert.ToInt32(tblsearch.Rows[0][2]) == 1)
                    {
                        checkemppull.Checked = true;
                    }
                    else
                    {
                        checkemppull.Checked = false;

                    }

                    if (Convert.ToInt32(tblsearch.Rows[0][3]) == 1)
                    {
                        checkrateb.Checked = true;
                    }
                    else
                    {
                        checkrateb.Checked = false;

                    }

                    if (Convert.ToInt32(tblsearch.Rows[0][4]) == 1)
                    {
                        checksolfa.Checked = true;
                    }
                    else
                    {
                        checksolfa.Checked = false;

                    }

                    if (Convert.ToInt32(tblsearch.Rows[0][5]) == 1)
                    {
                        checkratebreport.Checked = true;
                    }
                    else
                    {
                        checkratebreport.Checked = false;

                    }

                    if (Convert.ToInt32(tblsearch.Rows[0][6]) == 1)
                    {
                        checksolfareport.Checked = true;
                    }
                    else
                    {
                        checksolfareport.Checked = false;

                    }
                    if (Convert.ToInt32(tblsearch.Rows[0][7]) == 1)
                    {
                        checkmashobatreport.Checked = true;
                    }
                    else
                    {
                        checkmashobatreport.Checked = false;

                    }
                  
                }

            }
            catch (Exception) { }
        }

        private void simpleButton9_Click(object sender, EventArgs e)
        {
            try
            {
                int emp = 0, sahebshahry = 0, moratab = 0, solfa = 0, moratabreport = 0, solfareport = 0, mashobatshahriareport = 0;
                if (checkempinsert.Checked == true)
                {
                    emp = 1;
                }
                else
                {
                    emp = 0;
                }
                if (checkemppull.Checked == true)
                {
                    sahebshahry = 1;
                }
                else
                {
                    sahebshahry = 0;
                }
                if (checkrateb.Checked == true)
                {
                    moratab = 1;
                }
                else
                {
                    moratab = 0;
                }

                if (checksolfa.Checked == true)
                {
                    solfa = 1;
                }
                else
                {
                    solfa = 0;
                }
                if (checkratebreport.Checked == true)
                {
                    moratabreport = 1;
                }
                else
                {
                    moratabreport = 0;
                }
                if (checksolfareport.Checked == true)
                {
                    solfareport = 1;
                }
                else
                {
                    solfareport = 0;
                }
                if (checkmashobatreport.Checked == true)
                {
                    mashobatshahriareport = 1;
                }
                else
                {
                    mashobatshahriareport = 0;
                }
             
                db.excutData("update User_Emp set Emp=" + emp + ",Empmashobatshaher=" + sahebshahry + ",Sarfrawatebmothaf=" + moratab + ",Report_mashobat=" + mashobatshahriareport + ",Emp_Salaryreport=" + moratabreport + ",Emp_Solaf=" + solfa + ",Emp_Solfareport=" + solfareport + " where User_Id=" + cbxuser8.SelectedValue + " ","");
                cbxuser8.SelectedIndex = 0;
            }
            catch (Exception) { }
        }

        private void cbxuser10_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                tblsearch.Clear();
                tblsearch = db.readData("select * from User_Return where User_Id=" + cbxuser10.SelectedValue + "", "");
                if (tblsearch.Rows.Count >= 1)
                {
                    if (Convert.ToInt32(tblsearch.Rows[0][1]) == 1)
                    {
                        checkrepstockinsert.Checked = true;
                    }
                    else
                    {
                        checkrepstockinsert.Checked = false;

                    }

                    if (Convert.ToInt32(tblsearch.Rows[0][2]) == 1)
                    {
                        checkrepstockpull.Checked = true;
                    }
                    else
                    {
                        checkrepstockpull.Checked = false;

                    }

                    if (Convert.ToInt32(tblsearch.Rows[0][3]) == 1)
                    {
                        checkrepstockinsert.Checked = true;
                    }
                    else
                    {
                        checkrepstockinsert.Checked = false;

                    }

                    if (Convert.ToInt32(tblsearch.Rows[0][4]) == 1)
                    {
                        checkrepbankpull.Checked = true;
                    }
                    else
                    {
                        checkrepbankpull.Checked = false;

                    }

                    if (Convert.ToInt32(tblsearch.Rows[0][5]) == 1)
                    {
                        checkrepstockbankpull.Checked = true;
                    }
                    else
                    {
                        checkrepstockbankpull.Checked = false;

                    }

                    if (Convert.ToInt32(tblsearch.Rows[0][6]) == 1)
                    {
                        checkrepstockpullbetween.Checked = true;
                    }
                    else
                    {
                        checkrepstockpullbetween.Checked = false;

                    }
                    if (Convert.ToInt32(tblsearch.Rows[0][7]) == 1)
                    {
                        checkstockbankraseed.Checked = true;
                    }
                    else
                    {
                        checkstockbankraseed.Checked = false;

                    }

                }

            }
            catch (Exception) { }
        }

        private void simpleButton11_Click(object sender, EventArgs e)
        {
            try
            {
                int rep1 = 0, rep2 = 0, rep3 = 0, rep4 = 0, rep5 = 0, rep6 = 0, rep7 = 0;
                if (checkrepstockinsert.Checked == true)
                {
                    rep1 = 1;
                }
                else
                {
                    rep1 = 0;
                }
                if (checkrepstockpull.Checked == true)
                {
                    rep2 = 1;
                }
                else
                {
                    rep2 = 0;
                }
                if (checkrepbankinsert.Checked == true)
                {
                    rep3 = 1;
                }
                else
                {
                    rep3 = 0;
                }

                if (checkrepbankpull.Checked == true)
                {
                    rep4 = 1;
                }
                else
                {
                    rep4 = 0;
                }
                if (checkrepstockbankpull.Checked == true)
                {
                    rep5 = 1;
                }
                else
                {
                    rep5 = 0;
                }
                if (checkrepstockpullbetween.Checked == true)
                {
                    rep6 = 1;
                }
                else
                {
                    rep6 = 0;
                }
                if (checkstockbankraseed.Checked == true)
                {
                    rep7 = 1;
                }
                else
                {
                    rep7 = 0;
                }

                db.excutData("update User_Report set rep_pullstock=" + rep2 + ",rep_insertstock=" + rep1 + ",rep_insertbank=" + rep3 + ",rep_pullbank=" + rep4 + ",rep_transfierstockbank=" + rep5 + ",rep_pullkolstock=" + rep6 + ",rep_accountstatment=" + rep7 + " where User_Id=" + cbxuser10.SelectedValue + " ","");
                cbxuser10.SelectedIndex = 0;
            }
            catch (Exception) { }
        }

        private void cbxuser5_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                tblsearch.Clear();
                tblsearch = db.readData("select * from User_Return where User_Id=" + cbxuser5.SelectedValue + "", "");
                if (tblsearch.Rows.Count >= 1)
                {
                    if (Convert.ToInt32(tblsearch.Rows[0][1]) == 1)
                    {
                        check1.Checked = true;
                    }
                    else
                    {
                        check1.Checked = false;

                    }

                

             

              

                }

            }
            catch (Exception) { }
        }

        private void simpleButton6_Click(object sender, EventArgs e)
        {
            try
            {
                int rep1 = 0;
                if (check1.Checked == true)
                {
                    rep1 = 1;
                }
                else
                {
                    rep1 = 0;
                }
                      
            

                db.excutData("update User_Return set Retrn=" + rep1 + " where User_Id=" + cbxuser5.SelectedValue + " ","");
                cbxuser5.SelectedIndex = 0;
            }
            catch (Exception) { }
        }
    }
}