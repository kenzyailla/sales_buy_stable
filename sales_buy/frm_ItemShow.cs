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
    public partial class frm_ItemShow : DevExpress.XtraEditors.XtraForm
    {
        public frm_ItemShow()
        {
            InitializeComponent();
        }
        database db = new database();
        DataTable tbl = new DataTable();
        private void frm_ItemShow_Load(object sender, EventArgs e)
        {
            tbl.Clear();
            tbl = db.readData("SELECT [Pro_ID]as'رقم الصنف' ,[Pro_Name]as'اسم الصنف' ,[Qty]as'الكمية',[Sale_Price]as'السعر قبل الضريبة' ,[Tax_value]as'ضريبة' ,[Sale_Pricetax]as'السعر بعد الضريبة' ,[Parcode]as'الباركود' ,[Is_Tax]as'هل خاضع للضريبة' ,[Sale_Unitname]as'وحدة البيع' ,[Buy_UnitName]as'وحدة الشراء' FROM [dbo].[Products]", "");
            dgvBuy.DataSource = tbl;
            decimal befor = 0, tax = 0, aftertax = 0;
            for(int i = 0; i <= dgvBuy.Rows.Count - 1; i++)
            {
                befor +=Convert.ToDecimal( dgvBuy.Rows[i].Cells[3].Value)*Convert.ToDecimal(dgvBuy.Rows[i].Cells[2].Value);
                tax += Convert.ToDecimal(dgvBuy.Rows[i].Cells[4].Value) * Convert.ToDecimal(dgvBuy.Rows[i].Cells[2].Value);
                aftertax += Convert.ToDecimal(dgvBuy.Rows[i].Cells[5].Value) * Convert.ToDecimal(dgvBuy.Rows[i].Cells[2].Value);

            }
            txtbefor.Text = Math.Round(befor, 2).ToString();
            txttax.Text =(Math.Round(aftertax,2)-Math.Round(befor,2)).ToString();
            txtafter.Text= Math.Round(aftertax, 2).ToString();
        }
        private void Printall()
        {
            DataTable tblrpt = new DataTable();
            tblrpt.Clear();
            tblrpt = db.readData("SELECT [Pro_ID]as'رقم الصنف' ,[Pro_Name]as'اسم الصنف' ,[Qty]as'الكمية',([Sale_Price]*[Qty])as'السعر قبل الضريبة' ,[Tax_value]as'ضريبة' ,([Sale_Pricetax]*[Qty])as'السعر بعد الضريبة' ,[Parcode]as'الباركود' ,[Is_Tax]as'هل خاضع للضريبة' ,[Sale_Unitname]as'وحدة البيع'  FROM [dbo].[Products]", "");
            try
            {
                frm_printing frm = new frm_printing();
                rptshowitem rpt = new rptshowitem();
                frm.crystalReportViewer1.RefreshReport();
                rpt.SetDatabaseLogon("", "", ".\\SQLEXPRESS", "kenzy_system");
                rpt.SetDataSource(tblrpt);
                frm.crystalReportViewer1.ReportSource = rpt;
                System.Drawing.Printing.PrintDocument printDocument = new System.Drawing.Printing.PrintDocument();
                rpt.PrintOptions.PrinterName = printDocument.PrinterSettings.PrinterName;
                frm.ShowDialog();

            }
            catch (Exception) { }

        }
        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvBuy.Rows.Count >= 1)
            {
                Printall();
            }
        }
    }
}