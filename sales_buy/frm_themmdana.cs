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
    public partial class frm_themmdana : DevExpress.XtraEditors.XtraForm
    {
        public frm_themmdana()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();

        public void kolhom()
        {
            cbxmoard.DataSource = db.readData("select * from Kolhom", "");
            cbxmoard.DisplayMember = "Kol_Name";
            cbxmoard.ValueMember = "Kol_ID";

        }
        private void frm_themmdana_Load(object sender, EventArgs e)
        {
            kolhom();
            try
            {
                tbl.Clear();
                tbl = db.readData(" select Kolhom.Kol_Name as'الاسم', ROUND( sum(debit)-sum(credit),2)as 'الرصيد المطلوب' from DEPARTMENT,Kolhom where DEPARTMENT.sup_id=Kolhom.Kol_ID group by Kolhom.Kol_Name ", "");
                dgvBuy.DataSource = tbl;
                decimal magmoh = 0;
                for (int i = 0; i <= dgvBuy.Rows.Count - 1; i++)
                {
                    magmoh += Convert.ToDecimal(dgvBuy.Rows[i].Cells[1].Value);
                }
                textBox1.Text = Math.Round(magmoh, 2).ToString();
            }
            catch (Exception) { }
        }
   
    }
}