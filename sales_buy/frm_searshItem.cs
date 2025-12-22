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
    public partial class frm_searshItem : DevExpress.XtraEditors.XtraForm
    {
        public frm_searshItem()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();
        public bool isok = false;
        private void frm_searshItem_Load(object sender, EventArgs e)
        {
            //tbl.Clear();
            //tbl = db.readData("select Pro_ID as'رقم المادة',Pro_Name as'اسم المادة' from Products", "");
            //dgvsearsh.DataSource = tbl;
        }

        private void txt_searsh_TextChanged(object sender, EventArgs e)
        {
           
        }
 private void textBox1_TextChanged(object sender, EventArgs e)
        {
          
                tbl = db.readData("select Pro_Name from Products where Pro_Name like N'%" + txtfind.Text + "%'", "");
                dgvsearsh.DataSource = tbl;
           
        }
        private void dgvsearsh_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            isok = true;
            Close();
        }

        private void dgvsearsh_Enter(object sender, EventArgs e)
        {
            //isok = true;
            //Close();
        }

        private void dgvsearsh_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                isok = true;
                e.SuppressKeyPress = true; // Suppresses the default behavior of Enter key
                Close();
            }

        }

        private void dgvsearsh_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (e.KeyChar == (char)Keys.Enter)
            //{
            //    isok = true;
            //    e.Handled = true; // This suppresses the default behavior
            //    Close();
            //}
        }
    }
    
}