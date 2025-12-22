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
using System.Threading;
using System.Management;

namespace sales_buy
{
    public partial class frm_codekeyy : DevExpress.XtraEditors.XtraForm
    {
        public frm_codekeyy()
        {
            InitializeComponent();
        }

        private string Identifier(string wmiClass, string wmiProperty)
        {
            try
            {
                string result = string.Empty;

                // Create ManagementClass for querying WMI
                System.Management.ManagementClass mc = new System.Management.ManagementClass(wmiClass);

                // Get collection of management objects
                System.Management.ManagementObjectCollection moc = mc.GetInstances();

                // Iterate through management objects
                foreach (System.Management.ManagementObject mo in moc)
                {
                    // Only retrieve the first instance with the property value
                    if (string.IsNullOrEmpty(result))
                    {
                        if (mo[wmiProperty] != null) // Avoid null reference
                        {
                            result = mo[wmiProperty].ToString();
                            break; // Exit after getting the first result
                        }
                    }
                }

                return result;
            }
            catch (ManagementException ex)
            {
                // Return or log the error message for debugging
                return $"Error: {ex.Message}";
            }
        }





        private void frm_codekeyy_Load(object sender, EventArgs e)
        {
            string signature = Identifier("Win32_DiskDrive", "Signature");
            label1.Text = signature;


        }
   }
}
