namespace sales_buy
{
    partial class frm_return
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_return));
            this.label3 = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.dtpdate = new System.Windows.Forms.DateTimePicker();
            this.rbtreturnbuy = new System.Windows.Forms.RadioButton();
            this.rbtreturnsale = new System.Windows.Forms.RadioButton();
            this.dgvreturn = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.txtinvoic = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txttaxinvoice = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txttotalaftertax = new System.Windows.Forms.TextBox();
            this.lblname1 = new System.Windows.Forms.Label();
            this.btnreturnallinvoice = new DevExpress.XtraEditors.SimpleButton();
            this.btnonlyselect = new DevExpress.XtraEditors.SimpleButton();
            this.nudqty = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.cbxstore2 = new System.Windows.Forms.ComboBox();
            this.cbxstore1 = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.txtkenzy = new System.Windows.Forms.TextBox();
            this.cbxname1 = new System.Windows.Forms.ComboBox();
            this.txtailla = new System.Windows.Forms.TextBox();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.label5 = new System.Windows.Forms.Label();
            this.txtkad = new System.Windows.Forms.TextBox();
            this.simpleButton2 = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvreturn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudqty)).BeginInit();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label3.ForeColor = System.Drawing.Color.Blue;
            this.label3.Location = new System.Drawing.Point(432, 58);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(128, 28);
            this.label3.TabIndex = 153;
            this.label3.Text = "بحث برقم الفاتورة";
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(557, 56);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(97, 36);
            this.txtId.TabIndex = 152;
            this.txtId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtId.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtId_KeyPress);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label6.ForeColor = System.Drawing.Color.Blue;
            this.label6.Location = new System.Drawing.Point(273, 56);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(52, 28);
            this.label6.TabIndex = 163;
            this.label6.Text = "التاريخ";
            // 
            // dtpdate
            // 
            this.dtpdate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpdate.Location = new System.Drawing.Point(327, 56);
            this.dtpdate.Name = "dtpdate";
            this.dtpdate.Size = new System.Drawing.Size(99, 36);
            this.dtpdate.TabIndex = 162;
            // 
            // rbtreturnbuy
            // 
            this.rbtreturnbuy.AutoSize = true;
            this.rbtreturnbuy.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.rbtreturnbuy.ForeColor = System.Drawing.Color.Blue;
            this.rbtreturnbuy.Location = new System.Drawing.Point(146, 54);
            this.rbtreturnbuy.Name = "rbtreturnbuy";
            this.rbtreturnbuy.Size = new System.Drawing.Size(133, 32);
            this.rbtreturnbuy.TabIndex = 166;
            this.rbtreturnbuy.Text = "مرتجع مشتريات";
            this.rbtreturnbuy.UseVisualStyleBackColor = true;
            this.rbtreturnbuy.CheckedChanged += new System.EventHandler(this.rbtreturnbuy_CheckedChanged);
            // 
            // rbtreturnsale
            // 
            this.rbtreturnsale.AutoSize = true;
            this.rbtreturnsale.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.rbtreturnsale.ForeColor = System.Drawing.Color.Blue;
            this.rbtreturnsale.Location = new System.Drawing.Point(16, 51);
            this.rbtreturnsale.Name = "rbtreturnsale";
            this.rbtreturnsale.Size = new System.Drawing.Size(122, 32);
            this.rbtreturnsale.TabIndex = 165;
            this.rbtreturnsale.Text = "مرتجع مبيعات";
            this.rbtreturnsale.UseVisualStyleBackColor = true;
            this.rbtreturnsale.CheckedChanged += new System.EventHandler(this.rbtreturnsale_CheckedChanged);
            // 
            // dgvreturn
            // 
            this.dgvreturn.AllowUserToAddRows = false;
            this.dgvreturn.AllowUserToDeleteRows = false;
            this.dgvreturn.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvreturn.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvreturn.BackgroundColor = System.Drawing.Color.White;
            this.dgvreturn.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvreturn.Location = new System.Drawing.Point(11, 114);
            this.dgvreturn.Name = "dgvreturn";
            this.dgvreturn.ReadOnly = true;
            this.dgvreturn.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Blue;
            this.dgvreturn.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgvreturn.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Blue;
            this.dgvreturn.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvreturn.Size = new System.Drawing.Size(1190, 369);
            this.dgvreturn.TabIndex = 167;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label1.ForeColor = System.Drawing.Color.Blue;
            this.label1.Location = new System.Drawing.Point(11, 491);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(114, 28);
            this.label1.TabIndex = 169;
            this.label1.Text = "اجمالي الفاتورة";
            // 
            // txtinvoic
            // 
            this.txtinvoic.Location = new System.Drawing.Point(126, 488);
            this.txtinvoic.Name = "txtinvoic";
            this.txtinvoic.ReadOnly = true;
            this.txtinvoic.Size = new System.Drawing.Size(177, 36);
            this.txtinvoic.TabIndex = 168;
            this.txtinvoic.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label2.ForeColor = System.Drawing.Color.Blue;
            this.label2.Location = new System.Drawing.Point(346, 495);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(110, 28);
            this.label2.TabIndex = 171;
            this.label2.Text = "اجمالي الضريبة";
            // 
            // txttaxinvoice
            // 
            this.txttaxinvoice.Location = new System.Drawing.Point(473, 491);
            this.txttaxinvoice.Name = "txttaxinvoice";
            this.txttaxinvoice.ReadOnly = true;
            this.txttaxinvoice.Size = new System.Drawing.Size(97, 36);
            this.txttaxinvoice.TabIndex = 170;
            this.txttaxinvoice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label4.ForeColor = System.Drawing.Color.Blue;
            this.label4.Location = new System.Drawing.Point(593, 493);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(148, 28);
            this.label4.TabIndex = 173;
            this.label4.Text = "الاجمالي بعد الضريبة";
            // 
            // txttotalaftertax
            // 
            this.txttotalaftertax.Location = new System.Drawing.Point(759, 488);
            this.txttotalaftertax.Name = "txttotalaftertax";
            this.txttotalaftertax.ReadOnly = true;
            this.txttotalaftertax.Size = new System.Drawing.Size(126, 36);
            this.txttotalaftertax.TabIndex = 172;
            this.txttotalaftertax.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblname1
            // 
            this.lblname1.AutoSize = true;
            this.lblname1.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.lblname1.ForeColor = System.Drawing.Color.Blue;
            this.lblname1.Location = new System.Drawing.Point(10, 524);
            this.lblname1.Name = "lblname1";
            this.lblname1.Size = new System.Drawing.Size(55, 28);
            this.lblname1.TabIndex = 175;
            this.lblname1.Text = "العميل";
            // 
            // btnreturnallinvoice
            // 
            this.btnreturnallinvoice.Appearance.BackColor = System.Drawing.Color.Green;
            this.btnreturnallinvoice.Appearance.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.249999F);
            this.btnreturnallinvoice.Appearance.Options.UseBackColor = true;
            this.btnreturnallinvoice.Appearance.Options.UseFont = true;
            this.btnreturnallinvoice.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnreturnallinvoice.ImageOptions.Image")));
            this.btnreturnallinvoice.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
            this.btnreturnallinvoice.Location = new System.Drawing.Point(994, 497);
            this.btnreturnallinvoice.Name = "btnreturnallinvoice";
            this.btnreturnallinvoice.Size = new System.Drawing.Size(207, 30);
            this.btnreturnallinvoice.TabIndex = 180;
            this.btnreturnallinvoice.Text = "ارجاع الفاتورة بالكامل";
            this.btnreturnallinvoice.Click += new System.EventHandler(this.btnreturnallinvoice_Click_1);
            // 
            // btnonlyselect
            // 
            this.btnonlyselect.Appearance.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnonlyselect.Appearance.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.249999F);
            this.btnonlyselect.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnonlyselect.Appearance.Options.UseBackColor = true;
            this.btnonlyselect.Appearance.Options.UseFont = true;
            this.btnonlyselect.Appearance.Options.UseForeColor = true;
            this.btnonlyselect.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnonlyselect.ImageOptions.Image")));
            this.btnonlyselect.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
            this.btnonlyselect.Location = new System.Drawing.Point(994, 533);
            this.btnonlyselect.Name = "btnonlyselect";
            this.btnonlyselect.Size = new System.Drawing.Size(207, 30);
            this.btnonlyselect.TabIndex = 181;
            this.btnonlyselect.Text = "ارجاع الصنف المحدد فقط";
            this.btnonlyselect.Click += new System.EventHandler(this.btnonlyselect_Click_1);
            // 
            // nudqty
            // 
            this.nudqty.Location = new System.Drawing.Point(351, 566);
            this.nudqty.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudqty.Name = "nudqty";
            this.nudqty.Size = new System.Drawing.Size(266, 36);
            this.nudqty.TabIndex = 182;
            this.nudqty.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Noto Kufi Arabic", 11.25F);
            this.label8.ForeColor = System.Drawing.Color.Blue;
            this.label8.Location = new System.Drawing.Point(395, 9);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(138, 36);
            this.label8.TabIndex = 183;
            this.label8.Text = "ادارة المرتجعات";
            // 
            // cbxstore2
            // 
            this.cbxstore2.FormattingEnabled = true;
            this.cbxstore2.Location = new System.Drawing.Point(126, 604);
            this.cbxstore2.Name = "cbxstore2";
            this.cbxstore2.Size = new System.Drawing.Size(177, 36);
            this.cbxstore2.TabIndex = 184;
            // 
            // cbxstore1
            // 
            this.cbxstore1.FormattingEnabled = true;
            this.cbxstore1.Location = new System.Drawing.Point(126, 566);
            this.cbxstore1.Name = "cbxstore1";
            this.cbxstore1.Size = new System.Drawing.Size(177, 36);
            this.cbxstore1.TabIndex = 185;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label9.ForeColor = System.Drawing.Color.Blue;
            this.label9.Location = new System.Drawing.Point(12, 604);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(73, 28);
            this.label9.TabIndex = 186;
            this.label9.Text = "الى مخزن";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label10.ForeColor = System.Drawing.Color.Blue;
            this.label10.Location = new System.Drawing.Point(12, 563);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(69, 28);
            this.label10.TabIndex = 187;
            this.label10.Text = "من مخزن";
            // 
            // txtkenzy
            // 
            this.txtkenzy.Location = new System.Drawing.Point(323, 605);
            this.txtkenzy.Name = "txtkenzy";
            this.txtkenzy.Size = new System.Drawing.Size(43, 36);
            this.txtkenzy.TabIndex = 188;
            this.txtkenzy.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // cbxname1
            // 
            this.cbxname1.FormattingEnabled = true;
            this.cbxname1.Location = new System.Drawing.Point(126, 523);
            this.cbxname1.Name = "cbxname1";
            this.cbxname1.Size = new System.Drawing.Size(177, 36);
            this.cbxname1.TabIndex = 189;
            this.cbxname1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cbxname1_KeyDown_1);
            // 
            // txtailla
            // 
            this.txtailla.Location = new System.Drawing.Point(372, 604);
            this.txtailla.Name = "txtailla";
            this.txtailla.Size = new System.Drawing.Size(43, 36);
            this.txtailla.TabIndex = 191;
            this.txtailla.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // simpleButton1
            // 
            this.simpleButton1.Appearance.BackColor = System.Drawing.SystemColors.ControlLight;
            this.simpleButton1.Appearance.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.249999F);
            this.simpleButton1.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.simpleButton1.Appearance.Options.UseBackColor = true;
            this.simpleButton1.Appearance.Options.UseFont = true;
            this.simpleButton1.Appearance.Options.UseForeColor = true;
            this.simpleButton1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.simpleButton1.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
            this.simpleButton1.Location = new System.Drawing.Point(994, 572);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(207, 30);
            this.simpleButton1.TabIndex = 194;
            this.simpleButton1.Text = "ارجاع جزء من المحدد";
            this.simpleButton1.Click += new System.EventHandler(this.simpleButton1_Click_1);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label5.ForeColor = System.Drawing.Color.Blue;
            this.label5.Location = new System.Drawing.Point(346, 533);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(295, 28);
            this.label5.TabIndex = 195;
            this.label5.Text = "حدد الكمية المراد ارجاعها نت السطر المحدد";
            // 
            // txtkad
            // 
            this.txtkad.Location = new System.Drawing.Point(421, 608);
            this.txtkad.Name = "txtkad";
            this.txtkad.Size = new System.Drawing.Size(97, 36);
            this.txtkad.TabIndex = 196;
            this.txtkad.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // simpleButton2
            // 
            this.simpleButton2.Appearance.BackColor = System.Drawing.SystemColors.ControlLight;
            this.simpleButton2.Appearance.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.249999F);
            this.simpleButton2.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.simpleButton2.Appearance.Options.UseBackColor = true;
            this.simpleButton2.Appearance.Options.UseFont = true;
            this.simpleButton2.Appearance.Options.UseForeColor = true;
            this.simpleButton2.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton2.ImageOptions.Image")));
            this.simpleButton2.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
            this.simpleButton2.Location = new System.Drawing.Point(660, 59);
            this.simpleButton2.Name = "simpleButton2";
            this.simpleButton2.Size = new System.Drawing.Size(124, 30);
            this.simpleButton2.TabIndex = 197;
            this.simpleButton2.Text = "طباعة";
            this.simpleButton2.Click += new System.EventHandler(this.simpleButton2_Click);
            // 
            // frm_return
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1254, 655);
            this.Controls.Add(this.simpleButton2);
            this.Controls.Add(this.txtkad);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.txtailla);
            this.Controls.Add(this.cbxname1);
            this.Controls.Add(this.txtkenzy);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.cbxstore1);
            this.Controls.Add(this.cbxstore2);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.nudqty);
            this.Controls.Add(this.btnonlyselect);
            this.Controls.Add(this.btnreturnallinvoice);
            this.Controls.Add(this.lblname1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txttotalaftertax);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txttaxinvoice);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtinvoic);
            this.Controls.Add(this.dgvreturn);
            this.Controls.Add(this.rbtreturnbuy);
            this.Controls.Add(this.rbtreturnsale);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.dtpdate);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtId);
            this.Font = new System.Drawing.Font("Noto Kufi Arabic", 9F);
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_return";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ادارة المرتجعات";
            this.Load += new System.EventHandler(this.frm_return_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvreturn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudqty)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DateTimePicker dtpdate;
        private System.Windows.Forms.RadioButton rbtreturnbuy;
        private System.Windows.Forms.RadioButton rbtreturnsale;
        public System.Windows.Forms.DataGridView dgvreturn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtinvoic;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txttaxinvoice;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txttotalaftertax;
        private System.Windows.Forms.Label lblname1;
        private DevExpress.XtraEditors.SimpleButton btnreturnallinvoice;
        private DevExpress.XtraEditors.SimpleButton btnonlyselect;
        private System.Windows.Forms.NumericUpDown nudqty;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cbxstore2;
        private System.Windows.Forms.ComboBox cbxstore1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtkenzy;
        private System.Windows.Forms.TextBox txtailla;
        public System.Windows.Forms.ComboBox cbxname1;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtkad;
        private DevExpress.XtraEditors.SimpleButton simpleButton2;
    }
}