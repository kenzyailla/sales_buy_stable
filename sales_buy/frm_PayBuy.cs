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
    public partial class frm_PayBuy : DevExpress.XtraEditors.XtraForm
    {
        public frm_PayBuy()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();
        private void frm_PayBuy_Load(object sender, EventArgs e)
        {
            try {

                txtmatlob.Text = (Properties.Settings.Default.Total_Order).ToString();
            } catch (Exception) { }
            txtmatlob.Focus();
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.Total_Order =Convert.ToDecimal( txtmatlob.Text);
            Properties.Settings.Default.checkbutton = true;
            Properties.Settings.Default.Save();
            Close();
        }

        private void frm_PayBuy_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                Properties.Settings.Default.Total_Order = Convert.ToDecimal(txtmatlob.Text);
                Properties.Settings.Default.checkbutton = true;
                Properties.Settings.Default.Save();
                Close();
            }else if (e.KeyCode == Keys.F12)
            {
                Properties.Settings.Default.checkbutton = false;
                Properties.Settings.Default.Save();

                Close();
            }
        }

        private void frm_PayBuy_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        private void btnregoh_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.checkbutton = false;
            Properties.Settings.Default.Save();

            Close();
        }
    }
}