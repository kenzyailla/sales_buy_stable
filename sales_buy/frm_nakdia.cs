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
    public partial class frm_nakdia : DevExpress.XtraEditors.XtraForm
    {
        public frm_nakdia()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            frm_searshacount mj = new frm_searshacount();
            if (e.KeyCode == Keys.Enter)
            {
                mj.txtsearsh.Text = txt_acountNo.Text;
                mj.ShowDialog();
                if (mj.IsOk==true)
                {
                    txt_acountNo.Text = mj.dgvBuy.CurrentRow.Cells[0].Value.ToString();

                    txtname.Text = mj.dgvBuy.CurrentRow.Cells[1].Value.ToString();

                }
            }
        }

        private void frm_nakdia_Load(object sender, EventArgs e)
        {
            txt_acountNo.Enabled = false;
            txtname.Enabled = false;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            txt_acountNo.Text = string.Empty;
            txtname.Text = string.Empty;
            txt_acountNo.Enabled = true;
            txt_acountNo.Focus();
        }
    }
}