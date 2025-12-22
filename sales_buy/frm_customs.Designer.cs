namespace sales_buy
{
    partial class frm_customs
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_customs));
            this.txt_ID = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_CustName = new System.Windows.Forms.TextBox();
            this.txt_CustAdrrese = new System.Windows.Forms.TextBox();
            this.txt_CustPhone = new System.Windows.Forms.TextBox();
            this.txt_Notes = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txttaxno = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btndeleteall = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btndelete = new System.Windows.Forms.Button();
            this.btnupdate = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.simpleButton3 = new DevExpress.XtraEditors.SimpleButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnlaverse = new DevExpress.XtraEditors.SimpleButton();
            this.btnlast = new DevExpress.XtraEditors.SimpleButton();
            this.btnnext = new DevExpress.XtraEditors.SimpleButton();
            this.btnfierst = new DevExpress.XtraEditors.SimpleButton();
            this.txtsearsh = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.txtNationalIDNumber = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // txt_ID
            // 
            this.txt_ID.Location = new System.Drawing.Point(384, 30);
            this.txt_ID.Name = "txt_ID";
            this.txt_ID.ReadOnly = true;
            this.txt_ID.Size = new System.Drawing.Size(241, 31);
            this.txt_ID.TabIndex = 0;
            this.txt_ID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(631, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 25);
            this.label1.TabIndex = 1;
            this.label1.Text = "رقم العميل";
            // 
            // txt_CustName
            // 
            this.txt_CustName.Location = new System.Drawing.Point(384, 66);
            this.txt_CustName.Name = "txt_CustName";
            this.txt_CustName.Size = new System.Drawing.Size(241, 31);
            this.txt_CustName.TabIndex = 0;
            this.txt_CustName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_CustAdrrese
            // 
            this.txt_CustAdrrese.Location = new System.Drawing.Point(6, 26);
            this.txt_CustAdrrese.Name = "txt_CustAdrrese";
            this.txt_CustAdrrese.Size = new System.Drawing.Size(241, 31);
            this.txt_CustAdrrese.TabIndex = 0;
            this.txt_CustAdrrese.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_CustPhone
            // 
            this.txt_CustPhone.Location = new System.Drawing.Point(6, 62);
            this.txt_CustPhone.Name = "txt_CustPhone";
            this.txt_CustPhone.Size = new System.Drawing.Size(241, 31);
            this.txt_CustPhone.TabIndex = 0;
            this.txt_CustPhone.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Notes
            // 
            this.txt_Notes.Location = new System.Drawing.Point(6, 96);
            this.txt_Notes.Name = "txt_Notes";
            this.txt_Notes.Size = new System.Drawing.Size(241, 31);
            this.txt_Notes.TabIndex = 0;
            this.txt_Notes.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(262, 29);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(87, 25);
            this.label3.TabIndex = 1;
            this.label3.Text = "تلفون العميل";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(264, 65);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(85, 25);
            this.label4.TabIndex = 1;
            this.label4.Text = "عنوان العميل";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(264, 99);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(61, 25);
            this.label5.TabIndex = 1;
            this.label5.Text = "ملاحظات";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.txtNationalIDNumber);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.txttaxno);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txt_CustAdrrese);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txt_ID);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txt_CustName);
            this.groupBox1.Controls.Add(this.txt_CustPhone);
            this.groupBox1.Controls.Add(this.txt_Notes);
            this.groupBox1.ForeColor = System.Drawing.Color.Red;
            this.groupBox1.Location = new System.Drawing.Point(36, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox1.Size = new System.Drawing.Size(724, 241);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "بيانات العملاء";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(584, 102);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(134, 25);
            this.label7.TabIndex = 4;
            this.label7.Text = "الرقم الضريبي للعميل";
            // 
            // txttaxno
            // 
            this.txttaxno.Location = new System.Drawing.Point(384, 103);
            this.txttaxno.Name = "txttaxno";
            this.txttaxno.Size = new System.Drawing.Size(191, 31);
            this.txttaxno.TabIndex = 3;
            this.txttaxno.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(631, 66);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(78, 25);
            this.label6.TabIndex = 2;
            this.label6.Text = "اسم العميل";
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
            this.groupBox3.Location = new System.Drawing.Point(36, 461);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(724, 89);
            this.groupBox3.TabIndex = 4;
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
            this.btnAdd.Click += new System.EventHandler(this.btnsave_Click);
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
            // simpleButton3
            // 
            this.simpleButton3.Location = new System.Drawing.Point(635, 27);
            this.simpleButton3.Name = "simpleButton3";
            this.simpleButton3.Size = new System.Drawing.Size(75, 32);
            this.simpleButton3.TabIndex = 5;
            this.simpleButton3.Text = "simpleButton2";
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
            this.groupBox2.Location = new System.Drawing.Point(36, 328);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(724, 89);
            this.groupBox2.TabIndex = 7;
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
            this.btnlaverse.Click += new System.EventHandler(this.btnlaverse_Click);
            // 
            // btnlast
            // 
            this.btnlast.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnlast.ImageOptions.Image")));
            this.btnlast.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.TopCenter;
            this.btnlast.Location = new System.Drawing.Point(17, 27);
            this.btnlast.Name = "btnlast";
            this.btnlast.Size = new System.Drawing.Size(162, 32);
            this.btnlast.TabIndex = 5;
            this.btnlast.Click += new System.EventHandler(this.btnlast_Click);
            // 
            // btnnext
            // 
            this.btnnext.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnnext.ImageOptions.Image")));
            this.btnnext.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.TopCenter;
            this.btnnext.Location = new System.Drawing.Point(351, 27);
            this.btnnext.Name = "btnnext";
            this.btnnext.Size = new System.Drawing.Size(175, 32);
            this.btnnext.TabIndex = 5;
            this.btnnext.Click += new System.EventHandler(this.btnnext_Click);
            // 
            // btnfierst
            // 
            this.btnfierst.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnfierst.ImageOptions.Image")));
            this.btnfierst.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.TopCenter;
            this.btnfierst.Location = new System.Drawing.Point(532, 27);
            this.btnfierst.Name = "btnfierst";
            this.btnfierst.Size = new System.Drawing.Size(178, 32);
            this.btnfierst.TabIndex = 5;
            this.btnfierst.Click += new System.EventHandler(this.btnfierst_Click);
            // 
            // txtsearsh
            // 
            this.txtsearsh.Location = new System.Drawing.Point(336, 290);
            this.txtsearsh.Multiline = true;
            this.txtsearsh.Name = "txtsearsh";
            this.txtsearsh.Size = new System.Drawing.Size(222, 32);
            this.txtsearsh.TabIndex = 6;
            this.txtsearsh.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(79, 290);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(251, 28);
            this.label2.TabIndex = 8;
            this.label2.Text = "البحث عن اسم العميل او جزء منه";
            // 
            // simpleButton1
            // 
            this.simpleButton1.Appearance.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.simpleButton1.Appearance.ForeColor = System.Drawing.Color.Red;
            this.simpleButton1.Appearance.Options.UseFont = true;
            this.simpleButton1.Appearance.Options.UseForeColor = true;
            this.simpleButton1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.simpleButton1.Location = new System.Drawing.Point(564, 291);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(111, 31);
            this.simpleButton1.TabIndex = 9;
            this.simpleButton1.Text = "بحث";
            this.simpleButton1.Click += new System.EventHandler(this.simpleButton1_Click);
            // 
            // txtNationalIDNumber
            // 
            this.txtNationalIDNumber.Location = new System.Drawing.Point(384, 150);
            this.txtNationalIDNumber.Name = "txtNationalIDNumber";
            this.txtNationalIDNumber.Size = new System.Drawing.Size(191, 31);
            this.txtNationalIDNumber.TabIndex = 5;
            this.txtNationalIDNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(584, 156);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(130, 25);
            this.label8.TabIndex = 6;
            this.label8.Text = "الرقم الوطني للعميل";
            // 
            // frm_customs
            // 
            this.Appearance.ForeColor = System.Drawing.Color.Blue;
            this.Appearance.Options.UseFont = true;
            this.Appearance.Options.UseForeColor = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(820, 570);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtsearsh);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.249999F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_customs";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "اادخال العملاء";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frm_customs_FormClosing);
            this.Load += new System.EventHandler(this.frm_customs_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_ID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_CustName;
        private System.Windows.Forms.TextBox txt_CustAdrrese;
        private System.Windows.Forms.TextBox txt_CustPhone;
        private System.Windows.Forms.TextBox txt_Notes;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btndeleteall;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btndelete;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Label label6;
        private DevExpress.XtraEditors.SimpleButton simpleButton3;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtsearsh;
        private DevExpress.XtraEditors.SimpleButton btnlaverse;
        private DevExpress.XtraEditors.SimpleButton btnlast;
        private DevExpress.XtraEditors.SimpleButton btnnext;
        private DevExpress.XtraEditors.SimpleButton btnfierst;
        private System.Windows.Forms.Label label2;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txttaxno;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtNationalIDNumber;
    }
}