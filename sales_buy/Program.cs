using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using DevExpress.UserSkins;
using DevExpress.Skins;
using System.Diagnostics;

namespace sales_buy
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // 🔸 تحقق إن كانت نسخة أخرى من البرنامج تعمل حالياً
            Process current = Process.GetCurrentProcess();
            Process[] sameName = Process.GetProcessesByName(current.ProcessName);

            foreach (Process p in sameName)
            {
                if (p.Id != current.Id)
                {
                    try
                    {
                        // أغلق النسخة القديمة
                        p.Kill();
                        p.WaitForExit(1000); // انتظر حتى تغلق تماماً
                    }
                    catch { }
                }
            }


            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frm_login());
        }
    }
}
