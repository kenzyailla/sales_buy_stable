namespace sales_buy
{
    partial class frm_login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_login));
            this.txtusername = new System.Windows.Forms.TextBox();
            this.txtpassword = new System.Windows.Forms.TextBox();
            this.rbtemp = new System.Windows.Forms.RadioButton();
            this.rbtmanger = new System.Windows.Forms.RadioButton();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnlogen = new DevExpress.XtraEditors.SimpleButton();
            this.btnexit = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtusername
            // 
            this.txtusername.Location = new System.Drawing.Point(272, 104);
            this.txtusername.Name = "txtusername";
            this.txtusername.Size = new System.Drawing.Size(201, 32);
            this.txtusername.TabIndex = 3;
            this.txtusername.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtusername.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtusername_KeyPress);
            // 
            // txtpassword
            // 
            this.txtpassword.Location = new System.Drawing.Point(272, 190);
            this.txtpassword.Name = "txtpassword";
            this.txtpassword.PasswordChar = '*';
            this.txtpassword.Size = new System.Drawing.Size(201, 32);
            this.txtpassword.TabIndex = 4;
            this.txtpassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtpassword.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtpassword_KeyPress);
            // 
            // rbtemp
            // 
            this.rbtemp.AutoSize = true;
            this.rbtemp.ForeColor = System.Drawing.Color.Red;
            this.rbtemp.Location = new System.Drawing.Point(340, 35);
            this.rbtemp.Name = "rbtemp";
            this.rbtemp.Size = new System.Drawing.Size(71, 31);
            this.rbtemp.TabIndex = 227;
            this.rbtemp.Text = "موظف";
            this.rbtemp.UseVisualStyleBackColor = true;
            // 
            // rbtmanger
            // 
            this.rbtmanger.AutoSize = true;
            this.rbtmanger.Checked = true;
            this.rbtmanger.ForeColor = System.Drawing.Color.Red;
            this.rbtmanger.Location = new System.Drawing.Point(417, 35);
            this.rbtmanger.Name = "rbtmanger";
            this.rbtmanger.Size = new System.Drawing.Size(56, 31);
            this.rbtmanger.TabIndex = 226;
            this.rbtmanger.TabStop = true;
            this.rbtmanger.Text = "مدير";
            this.rbtmanger.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            //this.pictureBox1.Image = global::sales_buy.Properties.Resources.thumbnail_image004;
            //this.pictureBox1.Location = new System.Drawing.Point(40, 35);
            //this.pictureBox1.Name = "pictureBox1";
            //this.pictureBox1.Size = new System.Drawing.Size(215, 211);
            //this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            //this.pictureBox1.TabIndex = 230;
            //this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Blue;
            this.label1.Location = new System.Drawing.Point(324, 69);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(136, 27);
            this.label1.TabIndex = 231;
            this.label1.Text = "ادخل اسم المستخدم";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.Blue;
            this.label2.Location = new System.Drawing.Point(354, 149);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(106, 27);
            this.label2.TabIndex = 232;
            this.label2.Text = "ادخل كلمة السر";
            // 
            // btnlogen
            // 
            this.btnlogen.Appearance.Font = new System.Drawing.Font("Noto Kufi Arabic", 10.18868F);
            this.btnlogen.Appearance.Options.UseFont = true;
            this.btnlogen.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.btnlogen.Location = new System.Drawing.Point(272, 257);
            this.btnlogen.Name = "btnlogen";
            this.btnlogen.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            this.btnlogen.Size = new System.Drawing.Size(201, 34);
            this.btnlogen.TabIndex = 233;
            this.btnlogen.Text = "دخول";
            this.btnlogen.Click += new System.EventHandler(this.btnlogen_Click);
            // 
            // btnexit
            // 
            this.btnexit.Appearance.Font = new System.Drawing.Font("Noto Kufi Arabic", 10.18868F);
            this.btnexit.Appearance.Options.UseFont = true;
            this.btnexit.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton2.ImageOptions.Image")));
            this.btnexit.Location = new System.Drawing.Point(40, 257);
            this.btnexit.Name = "btnexit";
            this.btnexit.PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light;
            this.btnexit.Size = new System.Drawing.Size(215, 34);
            this.btnexit.TabIndex = 234;
            this.btnexit.Text = "خروج";
            this.btnexit.Click += new System.EventHandler(this.simpleButton2_Click);
            // 
            // frm_login
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(495, 313);
            this.Controls.Add(this.btnexit);
            this.Controls.Add(this.btnlogen);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.rbtemp);
            this.Controls.Add(this.rbtmanger);
            this.Controls.Add(this.txtpassword);
            this.Controls.Add(this.txtusername);
            this.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.FormBorderEffect = DevExpress.XtraEditors.FormBorderEffect.Shadow;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_login";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "شاشة الدخول للنظام";
            this.Load += new System.EventHandler(this.frm_login_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtusername;
        private System.Windows.Forms.TextBox txtpassword;
        private System.Windows.Forms.RadioButton rbtemp;
        private System.Windows.Forms.RadioButton rbtmanger;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private DevExpress.XtraEditors.SimpleButton btnlogen;
        private DevExpress.XtraEditors.SimpleButton btnexit;
    }
}