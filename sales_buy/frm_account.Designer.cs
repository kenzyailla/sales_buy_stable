namespace sales_buy
{
    partial class frm_account
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tv_account = new System.Windows.Forms.TreeView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rbtn3 = new System.Windows.Forms.RadioButton();
            this.rbtn2 = new System.Windows.Forms.RadioButton();
            this.rbtn1 = new System.Windows.Forms.RadioButton();
            this.txtraseed = new System.Windows.Forms.TextBox();
            this.txtdebit = new System.Windows.Forms.TextBox();
            this.txtcreadit = new System.Windows.Forms.TextBox();
            this.txtacountlevel = new System.Windows.Forms.TextBox();
            this.txtacountname = new System.Windows.Forms.TextBox();
            this.txtab = new System.Windows.Forms.TextBox();
            this.txtaccount = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txt_tag = new System.Windows.Forms.TextBox();
            this.cbxaccount = new System.Windows.Forms.ComboBox();
            this.cbxreport = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.btndeleteall = new System.Windows.Forms.Button();
            this.btnnew = new System.Windows.Forms.Button();
            this.btndelete = new System.Windows.Forms.Button();
            this.btnupdate = new System.Windows.Forms.Button();
            this.btnsave = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.btnAddMissingAccounts = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.tv_account);
            this.groupBox1.ForeColor = System.Drawing.Color.Red;
            this.groupBox1.Location = new System.Drawing.Point(23, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(340, 452);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "الدليل المحاسبي";
            // 
            // tv_account
            // 
            this.tv_account.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.tv_account.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tv_account.Location = new System.Drawing.Point(3, 31);
            this.tv_account.Name = "tv_account";
            this.tv_account.RightToLeftLayout = true;
            this.tv_account.Size = new System.Drawing.Size(334, 418);
            this.tv_account.TabIndex = 0;
            this.tv_account.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.tv_account_AfterSelect);
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Transparent;
            this.groupBox2.Controls.Add(this.rbtn3);
            this.groupBox2.Controls.Add(this.rbtn2);
            this.groupBox2.Controls.Add(this.rbtn1);
            this.groupBox2.Controls.Add(this.txtraseed);
            this.groupBox2.Controls.Add(this.txtdebit);
            this.groupBox2.Controls.Add(this.txtcreadit);
            this.groupBox2.Controls.Add(this.txtacountlevel);
            this.groupBox2.Controls.Add(this.txtacountname);
            this.groupBox2.Controls.Add(this.txtab);
            this.groupBox2.Controls.Add(this.txtaccount);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.ForeColor = System.Drawing.Color.Red;
            this.groupBox2.Location = new System.Drawing.Point(369, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(364, 326);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "المدخلات";
            // 
            // rbtn3
            // 
            this.rbtn3.AutoSize = true;
            this.rbtn3.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.150944F);
            this.rbtn3.Location = new System.Drawing.Point(191, 16);
            this.rbtn3.Name = "rbtn3";
            this.rbtn3.Size = new System.Drawing.Size(165, 31);
            this.rbtn3.TabIndex = 10;
            this.rbtn3.Text = "مصروفات ادارية دورية";
            this.rbtn3.UseVisualStyleBackColor = true;
            // 
            // rbtn2
            // 
            this.rbtn2.AutoSize = true;
            this.rbtn2.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.150944F);
            this.rbtn2.Location = new System.Drawing.Point(64, 16);
            this.rbtn2.Name = "rbtn2";
            this.rbtn2.Size = new System.Drawing.Size(61, 31);
            this.rbtn2.TabIndex = 9;
            this.rbtn2.Text = "مورد";
            this.rbtn2.UseVisualStyleBackColor = true;
            // 
            // rbtn1
            // 
            this.rbtn1.AutoSize = true;
            this.rbtn1.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.150944F);
            this.rbtn1.Location = new System.Drawing.Point(125, 16);
            this.rbtn1.Name = "rbtn1";
            this.rbtn1.Size = new System.Drawing.Size(63, 31);
            this.rbtn1.TabIndex = 8;
            this.rbtn1.Text = "عميل";
            this.rbtn1.UseVisualStyleBackColor = true;
            // 
            // txtraseed
            // 
            this.txtraseed.Location = new System.Drawing.Point(6, 276);
            this.txtraseed.Name = "txtraseed";
            this.txtraseed.Size = new System.Drawing.Size(244, 35);
            this.txtraseed.TabIndex = 7;
            this.txtraseed.Text = "0";
            this.txtraseed.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtdebit
            // 
            this.txtdebit.Location = new System.Drawing.Point(6, 238);
            this.txtdebit.Name = "txtdebit";
            this.txtdebit.Size = new System.Drawing.Size(244, 35);
            this.txtdebit.TabIndex = 6;
            this.txtdebit.Text = "0";
            this.txtdebit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtcreadit
            // 
            this.txtcreadit.Location = new System.Drawing.Point(6, 200);
            this.txtcreadit.Name = "txtcreadit";
            this.txtcreadit.Size = new System.Drawing.Size(244, 35);
            this.txtcreadit.TabIndex = 5;
            this.txtcreadit.Text = "0";
            this.txtcreadit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtacountlevel
            // 
            this.txtacountlevel.Location = new System.Drawing.Point(6, 162);
            this.txtacountlevel.Name = "txtacountlevel";
            this.txtacountlevel.Size = new System.Drawing.Size(244, 35);
            this.txtacountlevel.TabIndex = 4;
            // 
            // txtacountname
            // 
            this.txtacountname.Location = new System.Drawing.Point(6, 124);
            this.txtacountname.Name = "txtacountname";
            this.txtacountname.Size = new System.Drawing.Size(244, 35);
            this.txtacountname.TabIndex = 3;
            // 
            // txtab
            // 
            this.txtab.Location = new System.Drawing.Point(6, 86);
            this.txtab.Name = "txtab";
            this.txtab.Size = new System.Drawing.Size(244, 35);
            this.txtab.TabIndex = 2;
            this.txtab.TextChanged += new System.EventHandler(this.txtab_TextChanged);
            // 
            // txtaccount
            // 
            this.txtaccount.Location = new System.Drawing.Point(125, 48);
            this.txtaccount.Name = "txtaccount";
            this.txtaccount.Size = new System.Drawing.Size(125, 35);
            this.txtaccount.TabIndex = 1;
            this.txtaccount.TextChanged += new System.EventHandler(this.txtaccount_TextChanged);
            this.txtaccount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtaccount_KeyPress);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.ForeColor = System.Drawing.Color.Blue;
            this.label7.Location = new System.Drawing.Point(256, 276);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(44, 28);
            this.label7.TabIndex = 0;
            this.label7.Text = "رصيد";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.Blue;
            this.label6.Location = new System.Drawing.Point(256, 238);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(40, 28);
            this.label6.TabIndex = 0;
            this.label6.Text = "دائن";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.Blue;
            this.label5.Location = new System.Drawing.Point(256, 200);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(46, 28);
            this.label5.TabIndex = 0;
            this.label5.Text = "مدين";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.Blue;
            this.label4.Location = new System.Drawing.Point(256, 162);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(116, 28);
            this.label4.TabIndex = 0;
            this.label4.Text = "مستوى الحساب";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.Blue;
            this.label3.Location = new System.Drawing.Point(256, 124);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(93, 28);
            this.label3.TabIndex = 0;
            this.label3.Text = "اسم الحساب";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.Blue;
            this.label2.Location = new System.Drawing.Point(256, 86);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 28);
            this.label2.TabIndex = 0;
            this.label2.Text = "الحساب الاب";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Blue;
            this.label1.Location = new System.Drawing.Point(256, 51);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 28);
            this.label1.TabIndex = 0;
            this.label1.Text = "رقم الحساب";
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.Transparent;
            this.groupBox3.Controls.Add(this.txt_tag);
            this.groupBox3.Controls.Add(this.cbxaccount);
            this.groupBox3.Controls.Add(this.cbxreport);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.label10);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Location = new System.Drawing.Point(369, 344);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(364, 100);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            // 
            // txt_tag
            // 
            this.txt_tag.Location = new System.Drawing.Point(310, 17);
            this.txt_tag.Name = "txt_tag";
            this.txt_tag.Size = new System.Drawing.Size(54, 35);
            this.txt_tag.TabIndex = 2;
            this.txt_tag.Visible = false;
            this.txt_tag.TextChanged += new System.EventHandler(this.txt_tag_TextChanged);
            // 
            // cbxaccount
            // 
            this.cbxaccount.FormattingEnabled = true;
            this.cbxaccount.Location = new System.Drawing.Point(6, 53);
            this.cbxaccount.Name = "cbxaccount";
            this.cbxaccount.Size = new System.Drawing.Size(244, 36);
            this.cbxaccount.TabIndex = 9;
            // 
            // cbxreport
            // 
            this.cbxreport.FormattingEnabled = true;
            this.cbxreport.Location = new System.Drawing.Point(6, 17);
            this.cbxreport.Name = "cbxreport";
            this.cbxreport.Size = new System.Drawing.Size(244, 36);
            this.cbxreport.TabIndex = 8;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(285, -208);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(61, 28);
            this.label8.TabIndex = 0;
            this.label8.Text = "label1";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(256, 56);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(87, 28);
            this.label10.TabIndex = 0;
            this.label10.Text = "نوع الحساب";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(256, 17);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(52, 28);
            this.label9.TabIndex = 0;
            this.label9.Text = "التقرير";
            // 
            // groupBox4
            // 
            this.groupBox4.BackColor = System.Drawing.Color.Transparent;
            this.groupBox4.Controls.Add(this.btnAddMissingAccounts);
            this.groupBox4.Controls.Add(this.btndeleteall);
            this.groupBox4.Controls.Add(this.btnnew);
            this.groupBox4.Controls.Add(this.btndelete);
            this.groupBox4.Controls.Add(this.btnupdate);
            this.groupBox4.Controls.Add(this.btnsave);
            this.groupBox4.Location = new System.Drawing.Point(369, 450);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(364, 130);
            this.groupBox4.TabIndex = 3;
            this.groupBox4.TabStop = false;
            // 
            // btndeleteall
            // 
            this.btndeleteall.Location = new System.Drawing.Point(13, 34);
            this.btndeleteall.Name = "btndeleteall";
            this.btndeleteall.Size = new System.Drawing.Size(87, 33);
            this.btndeleteall.TabIndex = 14;
            this.btndeleteall.Text = "خروج";
            this.btndeleteall.UseVisualStyleBackColor = true;
            this.btndeleteall.Click += new System.EventHandler(this.btndeleteall_Click);
            // 
            // btnnew
            // 
            this.btnnew.Location = new System.Drawing.Point(294, 34);
            this.btnnew.Name = "btnnew";
            this.btnnew.Size = new System.Drawing.Size(58, 33);
            this.btnnew.TabIndex = 10;
            this.btnnew.Text = "جديد";
            this.btnnew.UseVisualStyleBackColor = true;
            this.btnnew.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btndelete
            // 
            this.btndelete.Location = new System.Drawing.Point(106, 34);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(54, 33);
            this.btndelete.TabIndex = 13;
            this.btndelete.Text = "حذف";
            this.btndelete.UseVisualStyleBackColor = true;
            // 
            // btnupdate
            // 
            this.btnupdate.Location = new System.Drawing.Point(166, 34);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(58, 33);
            this.btnupdate.TabIndex = 12;
            this.btnupdate.Text = "تعديل";
            this.btnupdate.UseVisualStyleBackColor = true;
            // 
            // btnsave
            // 
            this.btnsave.Location = new System.Drawing.Point(230, 34);
            this.btnsave.Name = "btnsave";
            this.btnsave.Size = new System.Drawing.Size(58, 33);
            this.btnsave.TabIndex = 11;
            this.btnsave.Text = "حفظ";
            this.btnsave.UseVisualStyleBackColor = true;
            this.btnsave.Click += new System.EventHandler(this.btnsave_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(26, 484);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(334, 33);
            this.button1.TabIndex = 12;
            this.button1.Text = "الدليل المحاسبي";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // btnAddMissingAccounts
            // 
            this.btnAddMissingAccounts.Location = new System.Drawing.Point(106, 73);
            this.btnAddMissingAccounts.Name = "btnAddMissingAccounts";
            this.btnAddMissingAccounts.Size = new System.Drawing.Size(246, 33);
            this.btnAddMissingAccounts.TabIndex = 15;
            this.btnAddMissingAccounts.Text = "اضافة الحسابات المفقودة";
            this.btnAddMissingAccounts.UseVisualStyleBackColor = true;
            this.btnAddMissingAccounts.Click += new System.EventHandler(this.btnAddMissingAccounts_Click);
            // 
            // frm_account
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(745, 592);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_account";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "  ";
            this.Load += new System.EventHandler(this.frm_account_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TreeView tv_account;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button btndeleteall;
        private System.Windows.Forms.Button btnnew;
        private System.Windows.Forms.Button btndelete;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.Button btnsave;
        private System.Windows.Forms.TextBox txt_tag;
        private System.Windows.Forms.Button button1;
        public System.Windows.Forms.RadioButton rbtn2;
        public System.Windows.Forms.RadioButton rbtn1;
        public System.Windows.Forms.TextBox txtraseed;
        public System.Windows.Forms.TextBox txtdebit;
        public System.Windows.Forms.TextBox txtcreadit;
        public System.Windows.Forms.TextBox txtacountname;
        public System.Windows.Forms.TextBox txtab;
        public System.Windows.Forms.TextBox txtaccount;
        public System.Windows.Forms.ComboBox cbxaccount;
        public System.Windows.Forms.ComboBox cbxreport;
        public System.Windows.Forms.TextBox txtacountlevel;
        public System.Windows.Forms.RadioButton rbtn3;
        private System.Windows.Forms.Button btnAddMissingAccounts;
    }
}