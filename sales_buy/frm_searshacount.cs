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
    public partial class frm_searshacount : DevExpress.XtraEditors.XtraForm
    {
        public bool IsOk = false;
        public frm_searshacount()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();
        private void frm_searshacount_Load(object sender, EventArgs e)
        {
            tbl = db.readData("SELECT Acc_No,Acc_Aname FROM Tbl_Account  ", "");
            dgvBuy.DataSource = tbl;
           
        }

        private void txtsearsh_TextChanged(object sender, EventArgs e)
        {
           
            tbl = db.readData("SELECT Acc_No,Acc_Aname from Tbl_Account where Acc_Aname like N'%" + txtsearsh.Text+"%' ", "");
            dgvBuy.DataSource = tbl;
           
        }

        private void dgvBuy_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            IsOk = true;
           
            Close();
        }

        private void dgvBuy_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Enter)
            //{
            //    IsOk = true;
            //    e.SuppressKeyPress = true;
            //    Close();
            //}
        }
    }
}