namespace sales_buy
{
    partial class FRM_StOCK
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FRM_StOCK));
            this.label6 = new System.Windows.Forms.Label();
            this.txtID = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnlaverse = new DevExpress.XtraEditors.SimpleButton();
            this.btnlast = new DevExpress.XtraEditors.SimpleButton();
            this.btnnext = new DevExpress.XtraEditors.SimpleButton();
            this.btnfierst = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButton3 = new DevExpress.XtraEditors.SimpleButton();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btndeleteall = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btndelete = new System.Windows.Forms.Button();
            this.btnupdate = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label6.Location = new System.Drawing.Point(22, 45);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(73, 27);
            this.label6.TabIndex = 4;
            this.label6.Text = "رقم الخزنة";
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(98, 42);
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(292, 33);
            this.txtID.TabIndex = 3;
            this.txtID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(396, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 27);
            this.label1.TabIndex = 6;
            this.label1.Text = "اسم الخزنة";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(472, 45);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(256, 33);
            this.txtName.TabIndex = 5;
            this.txtName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnlaverse);
            this.groupBox2.Controls.Add(this.btnlast);
            this.groupBox2.Controls.Add(this.btnnext);
            this.groupBox2.Controls.Add(this.btnfierst);
            this.groupBox2.Controls.Add(this.simpleButton3);
            this.groupBox2.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.249999F, System.Drawing.FontStyle.Bold);
            this.groupBox2.ForeColor = System.Drawing.Color.Red;
            this.groupBox2.Location = new System.Drawing.Point(26, 97);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(715, 89);
            this.groupBox2.TabIndex = 8;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "اسهم التنقل";
            // 
            // btnlaverse
            // 
            this.btnlaverse.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnlaverse.ImageOptions.Image")));
            this.btnlaverse.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.TopCenter;
            this.btnlaverse.Location = new System.Drawing.Point(185, 27);
            this.btnlaverse.Name = "btnlaverse";
            this.btnlaverse.Size = new System.Drawing.Size(160, 32);
            this.btnlaverse.TabIndex = 5;
            this.btnlaverse.Click += new System.EventHandler(this.btnlaverse_Click_1);
            // 
            // btnlast
            // 
            this.btnlast.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnlast.ImageOptions.Image")));
            this.btnlast.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.TopCenter;
            this.btnlast.Location = new System.Drawing.Point(17, 27);
            this.btnlast.Name = "btnlast";
            this.btnlast.Size = new System.Drawing.Size(162, 32);
            this.btnlast.TabIndex = 5;
            this.btnlast.Click += new System.EventHandler(this.btnlast_Click_1);
            // 
            // btnnext
            // 
            this.btnnext.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnnext.ImageOptions.Image")));
            this.btnnext.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.TopCenter;
            this.btnnext.Location = new System.Drawing.Point(351, 27);
            this.btnnext.Name = "btnnext";
            this.btnnext.Size = new System.Drawing.Size(175, 32);
            this.btnnext.TabIndex = 5;
            this.btnnext.Click += new System.EventHandler(this.btnnext_Click_1);
            // 
            // btnfierst
            // 
            this.btnfierst.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnfierst.ImageOptions.Image")));
            this.btnfierst.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.TopCenter;
            this.btnfierst.Location = new System.Drawing.Point(532, 27);
            this.btnfierst.Name = "btnfierst";
            this.btnfierst.Size = new System.Drawing.Size(178, 32);
            this.btnfierst.TabIndex = 5;
            this.btnfierst.Click += new System.EventHandler(this.btnfierst_Click_1);
            // 
            // simpleButton3
            // 
            this.simpleButton3.Location = new System.Drawing.Point(635, 27);
            this.simpleButton3.Name = "simpleButton3";
            this.simpleButton3.Size = new System.Drawing.Size(75, 32);
            this.simpleButton3.TabIndex = 5;
            this.simpleButton3.Text = "simpleButton2";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btndeleteall);
            this.groupBox3.Controls.Add(this.btnAdd);
            this.groupBox3.Controls.Add(this.btndelete);
            this.groupBox3.Controls.Add(this.btnupdate);
            this.groupBox3.Controls.Add(this.btnNew);
            this.groupBox3.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.249999F, System.Drawing.FontStyle.Bold);
            this.groupBox3.ForeColor = System.Drawing.Color.Blue;
            this.groupBox3.Location = new System.Drawing.Point(26, 212);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(715, 89);
            this.groupBox3.TabIndex = 9;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "تنفيذ العمليات";
            // 
            // btndeleteall
            // 
            this.btndeleteall.Location = new System.Drawing.Point(52, 27);
            this.btndeleteall.Name = "btndeleteall";
            this.btndeleteall.Size = new System.Drawing.Size(114, 33);
            this.btndeleteall.TabIndex = 5;
            this.btndeleteall.Text = "حذف الكل";
            this.btndeleteall.UseVisualStyleBackColor = true;
            this.btndeleteall.Click += new System.EventHandler(this.btndeleteall_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(532, 27);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(114, 33);
            this.btnAdd.TabIndex = 5;
            this.btnAdd.Text = "اضافة";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btndelete
            // 
            this.btndelete.Location = new System.Drawing.Point(172, 27);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(114, 33);
            this.btndelete.TabIndex = 5;
            this.btndelete.Text = "حذف";
            this.btndelete.UseVisualStyleBackColor = true;
            this.btndelete.Click += new System.EventHandler(this.btndelete_Click);
            // 
            // btnupdate
            // 
            this.btnupdate.Location = new System.Drawing.Point(292, 27);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(114, 33);
            this.btnupdate.TabIndex = 5;
            this.btnupdate.Text = "تعديل";
            this.btnupdate.UseVisualStyleBackColor = true;
            this.btnupdate.Click += new System.EventHandler(this.btnupdate_Click);
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(412, 27);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(114, 33);
            this.btnNew.TabIndex = 5;
            this.btnNew.Text = "جديد";
            this.btnNew.UseVisualStyleBackColor = true;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // FRM_StOCK
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(753, 328);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtID);
            this.Font = new System.Drawing.Font("Noto Kufi Arabic", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FRM_StOCK";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "اضافة خزنة";
            this.Load += new System.EventHandler(this.FRM_StOCK_Load);
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.GroupBox groupBox2;
        private DevExpress.XtraEditors.SimpleButton btnlaverse;
        private DevExpress.XtraEditors.SimpleButton btnlast;
        private DevExpress.XtraEditors.SimpleButton btnnext;
        private DevExpress.XtraEditors.SimpleButton btnfierst;
        private DevExpress.XtraEditors.SimpleButton simpleButton3;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btndeleteall;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btndelete;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.Button btnNew;
    }
}