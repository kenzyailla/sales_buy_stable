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
    public partial class frm_EmployeBorrowItems : DevExpress.XtraEditors.XtraForm
    {
        public frm_EmployeBorrowItems()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();
        public void fillitem()
        {
           cbxname .DataSource = db.readData("select * from Products", "");
            cbxname.DisplayMember = "Pro_Name";
            cbxname.ValueMember = "Pro_ID";

        }
        public void kolhom()
        {
            cbxemployee.DataSource = db.readData("select * from Employee", "");
            cbxemployee.DisplayMember = "Emp_Name";
            cbxemployee.ValueMember = "Emp_ID";

         

        }
        private void Autonumber()
        {
            tbl.Clear();
            tbl = db.readData("select max(Order_ID) from Employy_BrowsItem", "");
            if (tbl.Rows[0][0].ToString() == DBNull.Value.ToString())
                txt_ID.Text = "1";
            else
            {
                txt_ID.Text = (Convert.ToInt32(tbl.Rows[0][0]) + 1).ToString();
            }
           
            cbxname.Text = "";

          

        }

        private void frm_EmployeBorrowItems_Load(object sender, EventArgs e)
        {
            try {

                fillitem();
                kolhom();
                Autonumber();

            } catch (Exception) { }
        }

        private void cbxname_KeyDown(object sender, KeyEventArgs e)
        {
            frm_searshItem frm = new frm_searshItem();
            if (e.KeyCode == Keys.Enter)
            {
                frm.txtfind.Text = cbxname.Text;
                frm.ShowDialog();
                if (frm.isok == true)
                {
                    cbxname.Text = frm.dgvsearsh.CurrentRow.Cells[0].Value.ToString();
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cbxemployee.Items.Count <= 0 || cbxname.Items.Count <= 0)
            {
                MessageBox.Show("تأكد من اكمال البيانات", "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Warning);return;
            }
            if (nudcheck.Value <= 0)
            {
                MessageBox.Show("لايمكن ان تكون الكمية المسحوبة اقل من واحد", "تأكيد", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;

            }
            //decimal price_ = 0,totalprice=0;
            //try
            //{

            //    price_ =Convert.ToDecimal( db.readData("select  [Price _Tax] from Buy_Detalies where Pro_ID=" + cbxname.SelectedValue + "", "").Rows[0][0]);

            //}
            //catch (Exception) { }
            decimal price_ = 0, totalprice = 0;
            try
            {
                string query = @"
        SELECT [Price _Tax] 
        FROM (
            SELECT 
                [Price _Tax],
                ROW_NUMBER() OVER (ORDER BY [Date] DESC) as RowNum
            FROM Buy_Detalies 
            WHERE Pro_ID = " + cbxname.SelectedValue + @"
        ) AS Ranked
        WHERE RowNum = 1";

                DataTable result = db.readData(query, "");
                if (result.Rows.Count > 0)
                {
                    price_ = Convert.ToDecimal(result.Rows[0][0]);
                }
            }
            catch (Exception ex)
            {
                // معالجة الخطأ
            }
            totalprice = price_ * nudcheck.Value;
            string d = dtpestehkak.Value.ToString("yyyy/MM/dd");
            db.excutData("insert into Employee_salaryMines(Emp_ID,Emp_Name,Date,Price,Pay)values("+cbxemployee.SelectedValue+",N'"+cbxemployee.Text+"',N'"+d+"',"+ totalprice + ",'No')","");
            db.excutData("update  Products set Qty=Qty-" + nudcheck.Value+ "where Pro_ID=" + cbxname.SelectedValue+"","");
            db.excutData("insert into Employy_BrowsItem values("+txt_ID.Text+","+cbxname.SelectedValue+","+cbxemployee.SelectedValue+",N'"+d+"',"+nudcheck.Value+")","");
            Autonumber();
        }
    }
}