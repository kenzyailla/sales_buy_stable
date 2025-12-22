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
    public partial class frm_Namesearsh : DevExpress.XtraEditors.XtraForm
    {
        public frm_Namesearsh()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();
        public bool isok = false;
        private void frm_Namesearsh_Load(object sender, EventArgs e)
        {
           
            //tbl.Clear();
            //tbl = db.readData("select Kol_Name as'الاسم' from Kolhom", "");
            //dgvsearsh.DataSource = tbl;
        }

        private void txt_searsh_TextChanged(object sender, EventArgs e)
        {
            decimal sershh = 0;
        tbl= db.readData("select  Kol_Name  from Kolhom where Kol_Name like N'%" + txt_searsh.Text+"%'", "");
          
            dgvsearsh.DataSource = tbl;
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

        private void dgvsearsh_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //isok = true;
            //Close();
        }
    }
}