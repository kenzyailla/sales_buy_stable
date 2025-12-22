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
    public partial class frm_account : DevExpress.XtraEditors.XtraForm
    {
        public frm_account()
        {
            InitializeComponent();
          
        }
        database db = new database();
        DataTable tbl = new DataTable();
        private void fill()
        {
            cbxreport.DataSource = db.readData("select * from Tbl_Report", "");
            cbxreport.DisplayMember = "Acc_Report_Name";
            cbxreport.ValueMember = "Acc_Report";
        }

        private void filll()
        {
            cbxaccount.DataSource = db.readData("select * from Tbl_Account_Types", "");
            cbxaccount.DisplayMember = "Acc_Jtype_name";
            cbxaccount.ValueMember = "Acc_Type_No";
        }
        private void frm_account_Load(object sender, EventArgs e)
        {
            try {
                fill();
                filll();
                creatnode();
            } catch (Exception) { }
        }
        private void ethhar()
        {
            //tbl.Clear();
            //tbl = db.readData("select * from Tbl_Account", "");
        }
        private void creatnode()
        {
            TreeNode tn = new TreeNode();
            tv_account.Nodes.Clear();

            tbl = db.readData("select * from Tbl_Account where Acc_Parent_No=0", "");
            foreach (DataRow row in tbl.Rows)
            {
                tn = new TreeNode(row["Acc_No"].ToString() + "  " + row["Acc_Aname"].ToString());
                tn.Tag = row["Acc_No"].ToString();
                tv_account.Nodes.Add(tn);
            }
            foreach (TreeNode tnod in tv_account.Nodes)
            {
                node_child(tnod);
            }


        }
        void node_child(TreeNode nd)
        {
            TreeNode cn;
           tbl = db.readData("select * from Tbl_Account where Acc_Parent_No=" +  Convert.ToInt32(nd.Tag), "");
            foreach (DataRow row in tbl.Rows)
            {
                cn = new TreeNode(row["Acc_No"].ToString() + "  " + row["Acc_Aname"].ToString());
                cn.Tag = row["Acc_No"].ToString();
                nd.Nodes.Add(cn);
                node_child(cn);
            }


        }
        private void btndeleteall_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void tv_account_AfterSelect(object sender, TreeViewEventArgs e)
        {
            txt_tag.Text = tv_account.SelectedNode.Tag.ToString();
            btnsave.Enabled = false;
        }

        private void txtaccount_TextChanged(object sender, EventArgs e)
        {
            //DataTable cn = new DataTable();
            //cn.Clear();
            //decimal no__ = 0;
            //cn = db.readData("select isnull( max(Acc_No),0)+1 from Tbl_Account where Acc_Parent_No=1121", "");
            //no__ = Convert.ToDecimal(cn.Rows[0][0]);
            //if (Convert.ToDecimal(txtab.Text) == 1121)
            //{
            //    txtaccount.Text = cn.ToString();
            //}
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            foreach (var c in groupBox2.Controls)
            {
                if (c is TextBox)
                {
                    ((TextBox)c).Text = string.Empty;
                    ((TextBox)c).Enabled = true;
                }


            }

            if (rbtn1.Checked == true)
            {
                decimal no__ = 0;
                txtab.Text = "1121";
                tbl = db.readData("select isnull( max(Acc_No),0)+1 from Tbl_Account where Acc_Parent_No=1121", "");
                no__ = Convert.ToDecimal(tbl.Rows[0][0]);

                txtaccount.Text = no__.ToString();
                txtacountname.Text = "";
                txtacountlevel.Text = "5";
                cbxaccount.Text = "فرعي";

            }
            else if (rbtn2.Checked == true)
            {
                decimal no__ = 0;
                txtab.Text = "22101";
                tbl = db.readData("select isnull( max(Acc_No),0)+1 from Tbl_Account where Acc_Parent_No=22101", "");
                no__ = Convert.ToDecimal(tbl.Rows[0][0]);

                txtaccount.Text = no__.ToString();
                txtacountname.Text = "";
                txtacountlevel.Text = "6";
                cbxaccount.Text = "فرعي";
            }
            else if (rbtn3.Checked == true)
            {
                decimal no__ = 0;
                txtab.Text = "31202";
                tbl = db.readData("select isnull( max(Acc_No),0)+1 from Tbl_Account where Acc_Parent_No=31202", "");
                no__ = Convert.ToDecimal(tbl.Rows[0][0]);

                txtaccount.Text = no__.ToString();
                txtacountname.Text = "";
                txtacountlevel.Text = "6";
                cbxaccount.Text = "فرعي";
            }

            btnsave.Enabled = true;
          
         


        }

        private void txt_tag_TextChanged(object sender, EventArgs e)
        {
            tbl.Clear();
            tbl = db.readData("select * from Tbl_Account where Acc_No=" + txt_tag.Text + "", "");
            if (tbl.Rows.Count >= 1)
            {
                try
                {
                   
                 
                    txtaccount.Text = tbl.Rows[0][0].ToString();
                    txtab.Text = tbl.Rows[0][1].ToString();
                    txtacountname.Text = tbl.Rows[0][2].ToString();
                    txtacountlevel.Text = tbl.Rows[0][5].ToString();
                    txtcreadit.Text = tbl.Rows[0][7].ToString();
                    txtdebit.Text = tbl.Rows[0][6].ToString();
                    txtraseed.Text = tbl.Rows[0][8].ToString();
                    cbxaccount.SelectedValue = tbl.Rows[0][3];
                    cbxreport.SelectedValue = tbl.Rows[0][4];
                }
                catch (Exception) { }
            }

        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            tbl.Clear();
            if (txtaccount.Text == "" || txtab.Text == "")
            {
                MessageBox.Show("اكمل تعبئة البيانات", "تأكيد");return;
            }
            if (txtacountname.Text == "" || txtacountlevel.Text == "")
            {
                MessageBox.Show("اكمل تعبئة البيانات", "تأكيد"); return;
            }
            db.excutData("insert into Tbl_Account values(" + txtaccount.Text + "," + txtab.Text + ",N'" + txtacountname.Text+"',"+ cbxaccount.SelectedValue + ","+cbxreport.SelectedValue+","+txtacountlevel.Text+","+txtdebit.Text+","+txtcreadit.Text+","+txtraseed.Text+")","");
            frm_account_Load(null, null);
        }

        private void txtaccount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar >=48 && e.KeyChar <= 57)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        private void txtab_TextChanged(object sender, EventArgs e)
        {
          
        }
        private void إضافةالحساباتالمفقودة()
        {
            try
            {
                List<string> queries = new List<string>()
        {
            // الأصول المتداولة
            "INSERT INTO Tbl_Account VALUES (114, 11, N'أوراق قبض وشيكات تحت التحصيل', 1, 1, 3, 0, 0, 0)",
            "INSERT INTO Tbl_Account VALUES (115, 11, N'مقدمات للموردين', 1, 1, 3, 0, 0, 0)",
            "INSERT INTO Tbl_Account VALUES (116, 11, N'مصروفات مقدمة', 1, 1, 3, 0, 0, 0)",
            
            // الإيرادات
            "INSERT INTO Tbl_Account VALUES (43, 4, N'إيرادات الرسوم الدراسية', 1, 2, 2, 0, 0, 0)",
            "INSERT INTO Tbl_Account VALUES (44, 4, N'إيرادات الخدمات', 1, 2, 2, 0, 0, 0)",
            "INSERT INTO Tbl_Account VALUES (45, 4, N'إيرادات متنوعة', 1, 2, 2, 0, 0, 0)",
            "INSERT INTO Tbl_Account VALUES (46, 4, N'إيرادات الأنشطة الطلابية', 1, 2, 2, 0, 0, 0)",
            "INSERT INTO Tbl_Account VALUES (47, 4, N'إيرادات النقل المدرسي', 1, 2, 2, 0, 0, 0)",
            
            // المصروفات
            "INSERT INTO Tbl_Account VALUES (32, 3, N'مصروفات فوائد بنكية', 1, 2, 2, 0, 0, 0)",
            "INSERT INTO Tbl_Account VALUES (33, 3, N'مصروفات استهلاك', 1, 2, 2, 0, 0, 0)",
            "INSERT INTO Tbl_Account VALUES (34, 3, N'مخصص ديون مشكوك في تحصيلها', 1, 2, 2, 0, 0, 0)",
            "INSERT INTO Tbl_Account VALUES (35, 3, N'مصاريف المواد التعليمية', 1, 2, 2, 0, 0, 0)",
            "INSERT INTO Tbl_Account VALUES (36, 3, N'مصاريف الصيانة المدرسية', 1, 2, 2, 0, 0, 0)",
            
            // الخصوم المتداولة
            "INSERT INTO Tbl_Account VALUES (222, 22, N'ضرائب مستحقة', 1, 1, 3, 0, 0, 0)",
            "INSERT INTO Tbl_Account VALUES (223, 22, N'رواتب مستحقة', 1, 1, 3, 0, 0, 0)",
            "INSERT INTO Tbl_Account VALUES (224, 22, N'التزامات قصيرة الأجل', 1, 1, 3, 0, 0, 0)"
        };

                int successCount = 0;
                foreach (string query in queries)
                {
                    try
                    {
                        if (db.excutData(query, ""))
                            successCount++;
                    }
                    catch
                    {
                        // تجاهل الأخطاء (الحسابات الموجودة)
                    }
                }

                MessageBox.Show($"تم إضافة {successCount} حساب جديد", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في إضافة الحسابات: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnAddMissingAccounts_Click(object sender, EventArgs e)
        {
            إضافةالحساباتالمفقودة();
        }
    }
}