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
            this.dgvReturnsList = new System.Windows.Forms.DataGridView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnShowBuyReturns = new System.Windows.Forms.Button();
            this.btnShowSaleReturns = new System.Windows.Forms.Button();
            this.simpleButton2 = new DevExpress.XtraEditors.SimpleButton();
            this.dtpto = new System.Windows.Forms.DateTimePicker();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.dtpfrom = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.dgvreturn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudqty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReturnsList)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label3.ForeColor = System.Drawing.Color.Blue;
            this.label3.Location = new System.Drawing.Point(432, 58);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(131, 33);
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
            this.label6.Size = new System.Drawing.Size(55, 33);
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
            this.rbtreturnbuy.Size = new System.Drawing.Size(136, 37);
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
            this.rbtreturnsale.Size = new System.Drawing.Size(125, 37);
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
            this.dgvreturn.Location = new System.Drawing.Point(18, 157);
            this.dgvreturn.Name = "dgvreturn";
            this.dgvreturn.ReadOnly = true;
            this.dgvreturn.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Blue;
            this.dgvreturn.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgvreturn.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Blue;
            this.dgvreturn.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvreturn.Size = new System.Drawing.Size(1120, 225);
            this.dgvreturn.TabIndex = 167;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label1.ForeColor = System.Drawing.Color.Blue;
            this.label1.Location = new System.Drawing.Point(1252, 154);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(117, 33);
            this.label1.TabIndex = 169;
            this.label1.Text = "اجمالي الفاتورة";
            // 
            // txtinvoic
            // 
            this.txtinvoic.Location = new System.Drawing.Point(1375, 154);
            this.txtinvoic.Name = "txtinvoic";
            this.txtinvoic.ReadOnly = true;
            this.txtinvoic.Size = new System.Drawing.Size(111, 36);
            this.txtinvoic.TabIndex = 168;
            this.txtinvoic.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label2.ForeColor = System.Drawing.Color.Blue;
            this.label2.Location = new System.Drawing.Point(1252, 196);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(113, 33);
            this.label2.TabIndex = 171;
            this.label2.Text = "اجمالي الضريبة";
            // 
            // txttaxinvoice
            // 
            this.txttaxinvoice.Location = new System.Drawing.Point(1375, 196);
            this.txttaxinvoice.Name = "txttaxinvoice";
            this.txttaxinvoice.ReadOnly = true;
            this.txttaxinvoice.Size = new System.Drawing.Size(111, 36);
            this.txttaxinvoice.TabIndex = 170;
            this.txttaxinvoice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label4.ForeColor = System.Drawing.Color.Blue;
            this.label4.Location = new System.Drawing.Point(1214, 240);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(151, 33);
            this.label4.TabIndex = 173;
            this.label4.Text = "الاجمالي بعد الضريبة";
            // 
            // txttotalaftertax
            // 
            this.txttotalaftertax.Location = new System.Drawing.Point(1371, 240);
            this.txttotalaftertax.Name = "txttotalaftertax";
            this.txttotalaftertax.ReadOnly = true;
            this.txttotalaftertax.Size = new System.Drawing.Size(115, 36);
            this.txttotalaftertax.TabIndex = 172;
            this.txttotalaftertax.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblname1
            // 
            this.lblname1.AutoSize = true;
            this.lblname1.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.lblname1.ForeColor = System.Drawing.Color.Blue;
            this.lblname1.Location = new System.Drawing.Point(1215, 373);
            this.lblname1.Name = "lblname1";
            this.lblname1.Size = new System.Drawing.Size(58, 33);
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
            this.btnreturnallinvoice.Location = new System.Drawing.Point(1279, 433);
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
            this.btnonlyselect.Location = new System.Drawing.Point(1279, 469);
            this.btnonlyselect.Name = "btnonlyselect";
            this.btnonlyselect.Size = new System.Drawing.Size(207, 30);
            this.btnonlyselect.TabIndex = 181;
            this.btnonlyselect.Text = "ارجاع الصنف المحدد فقط";
            this.btnonlyselect.Click += new System.EventHandler(this.btnonlyselect_Click_1);
            // 
            // nudqty
            // 
            this.nudqty.Location = new System.Drawing.Point(1371, 328);
            this.nudqty.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudqty.Name = "nudqty";
            this.nudqty.Size = new System.Drawing.Size(115, 36);
            this.nudqty.TabIndex = 182;
            this.nudqty.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Noto Kufi Arabic", 11.25F);
            this.label8.ForeColor = System.Drawing.Color.Blue;
            this.label8.Location = new System.Drawing.Point(589, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(141, 41);
            this.label8.TabIndex = 183;
            this.label8.Text = "ادارة المرتجعات";
            // 
            // cbxstore2
            // 
            this.cbxstore2.FormattingEnabled = true;
            this.cbxstore2.Location = new System.Drawing.Point(126, 713);
            this.cbxstore2.Name = "cbxstore2";
            this.cbxstore2.Size = new System.Drawing.Size(177, 41);
            this.cbxstore2.TabIndex = 184;
            this.cbxstore2.Visible = false;
            // 
            // cbxstore1
            // 
            this.cbxstore1.FormattingEnabled = true;
            this.cbxstore1.Location = new System.Drawing.Point(126, 675);
            this.cbxstore1.Name = "cbxstore1";
            this.cbxstore1.Size = new System.Drawing.Size(177, 41);
            this.cbxstore1.TabIndex = 185;
            this.cbxstore1.Visible = false;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label9.ForeColor = System.Drawing.Color.Blue;
            this.label9.Location = new System.Drawing.Point(12, 713);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(76, 33);
            this.label9.TabIndex = 186;
            this.label9.Text = "الى مخزن";
            this.label9.Visible = false;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label10.ForeColor = System.Drawing.Color.Blue;
            this.label10.Location = new System.Drawing.Point(12, 672);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(72, 33);
            this.label10.TabIndex = 187;
            this.label10.Text = "من مخزن";
            this.label10.Visible = false;
            // 
            // txtkenzy
            // 
            this.txtkenzy.Location = new System.Drawing.Point(323, 714);
            this.txtkenzy.Name = "txtkenzy";
            this.txtkenzy.Size = new System.Drawing.Size(43, 36);
            this.txtkenzy.TabIndex = 188;
            this.txtkenzy.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtkenzy.Visible = false;
            // 
            // cbxname1
            // 
            this.cbxname1.FormattingEnabled = true;
            this.cbxname1.Location = new System.Drawing.Point(1279, 370);
            this.cbxname1.Name = "cbxname1";
            this.cbxname1.Size = new System.Drawing.Size(207, 41);
            this.cbxname1.TabIndex = 189;
            this.cbxname1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cbxname1_KeyDown_1);
            // 
            // txtailla
            // 
            this.txtailla.Location = new System.Drawing.Point(372, 713);
            this.txtailla.Name = "txtailla";
            this.txtailla.Size = new System.Drawing.Size(43, 36);
            this.txtailla.TabIndex = 191;
            this.txtailla.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtailla.Visible = false;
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
            this.simpleButton1.Location = new System.Drawing.Point(1279, 508);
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
            this.label5.Location = new System.Drawing.Point(1188, 289);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(298, 33);
            this.label5.TabIndex = 195;
            this.label5.Text = "حدد الكمية المراد ارجاعها نت السطر المحدد";
            // 
            // txtkad
            // 
            this.txtkad.Location = new System.Drawing.Point(421, 717);
            this.txtkad.Name = "txtkad";
            this.txtkad.Size = new System.Drawing.Size(97, 36);
            this.txtkad.TabIndex = 196;
            this.txtkad.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtkad.Visible = false;
            // 
            // dgvReturnsList
            // 
            this.dgvReturnsList.AllowUserToAddRows = false;
            this.dgvReturnsList.AllowUserToDeleteRows = false;
            this.dgvReturnsList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReturnsList.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvReturnsList.BackgroundColor = System.Drawing.Color.White;
            this.dgvReturnsList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReturnsList.Location = new System.Drawing.Point(16, 388);
            this.dgvReturnsList.Name = "dgvReturnsList";
            this.dgvReturnsList.ReadOnly = true;
            this.dgvReturnsList.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Blue;
            this.dgvReturnsList.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgvReturnsList.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Blue;
            this.dgvReturnsList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReturnsList.Size = new System.Drawing.Size(1120, 358);
            this.dgvReturnsList.TabIndex = 198;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnBack);
            this.groupBox2.Controls.Add(this.btnShowBuyReturns);
            this.groupBox2.Controls.Add(this.btnShowSaleReturns);
            this.groupBox2.Controls.Add(this.simpleButton2);
            this.groupBox2.Controls.Add(this.dtpto);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.dtpfrom);
            this.groupBox2.ForeColor = System.Drawing.Color.Red;
            this.groupBox2.Location = new System.Drawing.Point(723, 27);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox2.Size = new System.Drawing.Size(531, 100);
            this.groupBox2.TabIndex = 202;
            this.groupBox2.TabStop = false;
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(127, 59);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(66, 36);
            this.btnBack.TabIndex = 205;
            this.btnBack.Text = "رجوع";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnShowBuyReturns
            // 
            this.btnShowBuyReturns.Location = new System.Drawing.Point(359, 58);
            this.btnShowBuyReturns.Name = "btnShowBuyReturns";
            this.btnShowBuyReturns.Size = new System.Drawing.Size(166, 35);
            this.btnShowBuyReturns.TabIndex = 204;
            this.btnShowBuyReturns.Text = "تقارير مرتجع مشتريات";
            this.btnShowBuyReturns.UseVisualStyleBackColor = true;
            this.btnShowBuyReturns.Click += new System.EventHandler(this.btnShowBuyReturns_Click);
            // 
            // btnShowSaleReturns
            // 
            this.btnShowSaleReturns.Location = new System.Drawing.Point(199, 59);
            this.btnShowSaleReturns.Name = "btnShowSaleReturns";
            this.btnShowSaleReturns.Size = new System.Drawing.Size(154, 34);
            this.btnShowSaleReturns.TabIndex = 203;
            this.btnShowSaleReturns.Text = "تقارير مرتجع مبيعات";
            this.btnShowSaleReturns.UseVisualStyleBackColor = true;
            this.btnShowSaleReturns.Click += new System.EventHandler(this.btnShowSaleReturns_Click);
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
            this.simpleButton2.Location = new System.Drawing.Point(-4, 17);
            this.simpleButton2.Name = "simpleButton2";
            this.simpleButton2.Size = new System.Drawing.Size(88, 33);
            this.simpleButton2.TabIndex = 202;
            this.simpleButton2.Text = "طباعة";
            // 
            // dtpto
            // 
            this.dtpto.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpto.Location = new System.Drawing.Point(98, 16);
            this.dtpto.Name = "dtpto";
            this.dtpto.Size = new System.Drawing.Size(117, 36);
            this.dtpto.TabIndex = 129;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label11.ForeColor = System.Drawing.Color.Teal;
            this.label11.Location = new System.Drawing.Point(221, 13);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(90, 37);
            this.label11.TabIndex = 131;
            this.label11.Text = "الى تاريخ";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label12.ForeColor = System.Drawing.Color.Teal;
            this.label12.Location = new System.Drawing.Point(448, 14);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(86, 37);
            this.label12.TabIndex = 130;
            this.label12.Text = "من تاريخ";
            // 
            // dtpfrom
            // 
            this.dtpfrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpfrom.Location = new System.Drawing.Point(317, 14);
            this.dtpfrom.Name = "dtpfrom";
            this.dtpfrom.Size = new System.Drawing.Size(112, 36);
            this.dtpfrom.TabIndex = 128;
            // 
            // frm_return
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1498, 770);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.dgvReturnsList);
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
            ((System.ComponentModel.ISupportInitialize)(this.dgvReturnsList)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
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
        public System.Windows.Forms.DataGridView dgvReturnsList;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnShowBuyReturns;
        private System.Windows.Forms.Button btnShowSaleReturns;
        private DevExpress.XtraEditors.SimpleButton simpleButton2;
        private System.Windows.Forms.DateTimePicker dtpto;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.DateTimePicker dtpfrom;
    }
}