namespace sales_buy
{
    partial class frm_Buy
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_Buy));
            this.label3 = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.btnaddmoard = new DevExpress.XtraEditors.SimpleButton();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnadditem = new DevExpress.XtraEditors.SimpleButton();
            this.btnchoseitem = new DevExpress.XtraEditors.SimpleButton();
            this.dtpdate = new System.Windows.Forms.DateTimePicker();
            this.btndelete = new DevExpress.XtraEditors.SimpleButton();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txttotal = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.dtpangel = new System.Windows.Forms.DateTimePicker();
            this.label10 = new System.Windows.Forms.Label();
            this.rdbcash = new System.Windows.Forms.RadioButton();
            this.rdbagel = new System.Windows.Forms.RadioButton();
            this.cbxmoard = new System.Windows.Forms.ComboBox();
            this.cbxitem = new System.Windows.Forms.ComboBox();
            this.dgvBuy = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cbxcustomer = new System.Windows.Forms.ComboBox();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.txtdeorder = new System.Windows.Forms.TextBox();
            this.txtbarcod = new System.Windows.Forms.TextBox();
            this.simpleButton2 = new DevExpress.XtraEditors.SimpleButton();
            this.cbxstore = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtkad = new System.Windows.Forms.TextBox();
            this.txtdiscount = new System.Windows.Forms.TextBox();
            this.txtbefortax = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.txt16 = new System.Windows.Forms.TextBox();
            this.btnSendOldInvoicesToDepartment = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBuy)).BeginInit();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Teal;
            this.label3.Location = new System.Drawing.Point(123, 5);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(117, 32);
            this.label3.TabIndex = 24;
            this.label3.Text = "رقم الفاتورة";
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(272, 10);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(133, 36);
            this.txtId.TabIndex = 2;
            this.txtId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtId.TextChanged += new System.EventHandler(this.txtId_TextChanged);
            this.txtId.Validating += new System.ComponentModel.CancelEventHandler(this.txtId_Validating);
            // 
            // btnaddmoard
            // 
            this.btnaddmoard.Appearance.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.249999F);
            this.btnaddmoard.Appearance.Options.UseFont = true;
            this.btnaddmoard.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnaddmoard.ImageOptions.Image")));
            this.btnaddmoard.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
            this.btnaddmoard.Location = new System.Drawing.Point(806, 10);
            this.btnaddmoard.Name = "btnaddmoard";
            this.btnaddmoard.Size = new System.Drawing.Size(131, 34);
            this.btnaddmoard.TabIndex = 81;
            this.btnaddmoard.Text = "اضف مورد";
            this.btnaddmoard.Click += new System.EventHandler(this.btnaddmoard_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.150944F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Teal;
            this.label1.Location = new System.Drawing.Point(1192, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(306, 27);
            this.label1.TabIndex = 82;
            this.label1.Text = "لدفع و حفظ وطباعة الفاتورة استخدم F12";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.249999F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Teal;
            this.label2.Location = new System.Drawing.Point(1192, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(271, 27);
            this.label2.TabIndex = 83;
            this.label2.Text = "لتعديل الكمية او الخصم استخدم F11";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Teal;
            this.label4.Location = new System.Drawing.Point(125, 56);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(115, 32);
            this.label4.TabIndex = 85;
            this.label4.Text = "ادخل الصنف";
            // 
            // btnadditem
            // 
            this.btnadditem.Appearance.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.249999F);
            this.btnadditem.Appearance.Options.UseFont = true;
            this.btnadditem.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnadditem.ImageOptions.Image")));
            this.btnadditem.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
            this.btnadditem.Location = new System.Drawing.Point(806, 62);
            this.btnadditem.Name = "btnadditem";
            this.btnadditem.Size = new System.Drawing.Size(131, 30);
            this.btnadditem.TabIndex = 87;
            this.btnadditem.Text = "اضف صنف";
            this.btnadditem.Click += new System.EventHandler(this.btnadditem_Click);
            // 
            // btnchoseitem
            // 
            this.btnchoseitem.Appearance.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.249999F);
            this.btnchoseitem.Appearance.Options.UseFont = true;
            this.btnchoseitem.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnchoseitem.ImageOptions.Image")));
            this.btnchoseitem.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
            this.btnchoseitem.Location = new System.Drawing.Point(881, 610);
            this.btnchoseitem.Name = "btnchoseitem";
            this.btnchoseitem.Size = new System.Drawing.Size(94, 30);
            this.btnchoseitem.TabIndex = 86;
            this.btnchoseitem.Text = "اختر صنف";
            this.btnchoseitem.Visible = false;
            this.btnchoseitem.Click += new System.EventHandler(this.btnchoseitem_Click);
            // 
            // dtpdate
            // 
            this.dtpdate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpdate.Location = new System.Drawing.Point(943, 14);
            this.dtpdate.Name = "dtpdate";
            this.dtpdate.Size = new System.Drawing.Size(112, 36);
            this.dtpdate.TabIndex = 1;
            // 
            // btndelete
            // 
            this.btndelete.Appearance.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.249999F);
            this.btndelete.Appearance.Options.UseFont = true;
            this.btndelete.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btndelete.ImageOptions.Image")));
            this.btndelete.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
            this.btndelete.Location = new System.Drawing.Point(1143, 59);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(39, 30);
            this.btndelete.TabIndex = 90;
            this.btndelete.Click += new System.EventHandler(this.btndelete_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label5.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.Teal;
            this.label5.Location = new System.Drawing.Point(1177, 634);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(141, 34);
            this.label5.TabIndex = 91;
            this.label5.Text = "اسم المستخدم";
            this.label5.Visible = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.Teal;
            this.label6.Location = new System.Drawing.Point(1249, 602);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(43, 32);
            this.label6.TabIndex = 92;
            this.label6.Text = "....";
            this.label6.Visible = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.Red;
            this.label7.Location = new System.Drawing.Point(1132, 564);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(43, 32);
            this.label7.TabIndex = 94;
            this.label7.Text = "....";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label8.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.Teal;
            this.label8.Location = new System.Drawing.Point(1008, 564);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(118, 34);
            this.label8.TabIndex = 93;
            this.label8.Text = "عدد الاصناف";
            // 
            // txttotal
            // 
            this.txttotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txttotal.Location = new System.Drawing.Point(1358, 562);
            this.txttotal.Name = "txttotal";
            this.txttotal.Size = new System.Drawing.Size(105, 36);
            this.txttotal.TabIndex = 95;
            this.txttotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label9.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.Teal;
            this.label9.Location = new System.Drawing.Point(1213, 564);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(145, 34);
            this.label9.TabIndex = 96;
            this.label9.Text = "اجمالي الفاتورة";
            // 
            // dtpangel
            // 
            this.dtpangel.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpangel.Location = new System.Drawing.Point(1358, 66);
            this.dtpangel.Name = "dtpangel";
            this.dtpangel.Size = new System.Drawing.Size(105, 36);
            this.dtpangel.TabIndex = 20;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label10.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.Teal;
            this.label10.Location = new System.Drawing.Point(1197, 66);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(148, 34);
            this.label10.TabIndex = 98;
            this.label10.Text = "تاريخ الاستحقاق";
            // 
            // rdbcash
            // 
            this.rdbcash.AutoSize = true;
            this.rdbcash.ForeColor = System.Drawing.Color.Red;
            this.rdbcash.Location = new System.Drawing.Point(501, 60);
            this.rdbcash.Name = "rdbcash";
            this.rdbcash.Size = new System.Drawing.Size(118, 32);
            this.rdbcash.TabIndex = 100;
            this.rdbcash.Text = "فاتورة نقدية";
            this.rdbcash.UseVisualStyleBackColor = true;
            this.rdbcash.CheckedChanged += new System.EventHandler(this.rdbcash_CheckedChanged);
            // 
            // rdbagel
            // 
            this.rdbagel.AutoSize = true;
            this.rdbagel.Checked = true;
            this.rdbagel.ForeColor = System.Drawing.Color.Red;
            this.rdbagel.Location = new System.Drawing.Point(625, 60);
            this.rdbagel.Name = "rdbagel";
            this.rdbagel.Size = new System.Drawing.Size(107, 32);
            this.rdbagel.TabIndex = 101;
            this.rdbagel.TabStop = true;
            this.rdbagel.Text = "فاتورة ذمم";
            this.rdbagel.UseVisualStyleBackColor = true;
            // 
            // cbxmoard
            // 
            this.cbxmoard.FormattingEnabled = true;
            this.cbxmoard.Location = new System.Drawing.Point(411, 10);
            this.cbxmoard.Name = "cbxmoard";
            this.cbxmoard.Size = new System.Drawing.Size(389, 36);
            this.cbxmoard.TabIndex = 3;
            this.cbxmoard.SelectedIndexChanged += new System.EventHandler(this.cbxmoard_SelectedIndexChanged);
            this.cbxmoard.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cbxmoard_KeyDown);
            // 
            // cbxitem
            // 
            this.cbxitem.FormattingEnabled = true;
            this.cbxitem.Location = new System.Drawing.Point(533, 610);
            this.cbxitem.Name = "cbxitem";
            this.cbxitem.Size = new System.Drawing.Size(201, 36);
            this.cbxitem.TabIndex = 103;
            this.cbxitem.Visible = false;
            this.cbxitem.SelectedIndexChanged += new System.EventHandler(this.cbxitem_SelectedIndexChanged);
            // 
            // dgvBuy
            // 
            this.dgvBuy.AllowUserToAddRows = false;
            this.dgvBuy.AllowUserToDeleteRows = false;
            this.dgvBuy.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBuy.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvBuy.BackgroundColor = System.Drawing.Color.White;
            this.dgvBuy.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBuy.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column7,
            this.Column8,
            this.Column9,
            this.Column5});
            this.dgvBuy.Location = new System.Drawing.Point(116, 115);
            this.dgvBuy.Name = "dgvBuy";
            this.dgvBuy.ReadOnly = true;
            this.dgvBuy.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Blue;
            this.dgvBuy.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgvBuy.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Blue;
            this.dgvBuy.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBuy.Size = new System.Drawing.Size(1347, 440);
            this.dgvBuy.TabIndex = 104;
            this.dgvBuy.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgvBuy_CellBeginEdit);
            this.dgvBuy.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBuy_CellClick);
            this.dgvBuy.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBuy_CellValueChanged);
            this.dgvBuy.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dgvBuy_DataBindingComplete);
            this.dgvBuy.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dgvBuy_RowsAdded);
            this.dgvBuy.SelectionChanged += new System.EventHandler(this.dgvBuy_SelectionChanged_1);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "رقم المادة";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "اسم المادة";
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "الوحدة";
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "الكمية";
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            // 
            // Column7
            // 
            this.Column7.HeaderText = "السعر بعد الضريبة";
            this.Column7.Name = "Column7";
            this.Column7.ReadOnly = true;
            // 
            // Column8
            // 
            this.Column8.HeaderText = "الخصم";
            this.Column8.Name = "Column8";
            this.Column8.ReadOnly = true;
            // 
            // Column9
            // 
            this.Column9.HeaderText = "المجموع";
            this.Column9.Name = "Column9";
            this.Column9.ReadOnly = true;
            // 
            // Column5
            // 
            this.Column5.HeaderText = "نسبة الضريبة";
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            // 
            // cbxcustomer
            // 
            this.cbxcustomer.FormattingEnabled = true;
            this.cbxcustomer.Location = new System.Drawing.Point(116, 555);
            this.cbxcustomer.Name = "cbxcustomer";
            this.cbxcustomer.Size = new System.Drawing.Size(289, 36);
            this.cbxcustomer.TabIndex = 106;
            this.cbxcustomer.Visible = false;
            // 
            // simpleButton1
            // 
            this.simpleButton1.Appearance.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.249999F);
            this.simpleButton1.Appearance.Options.UseFont = true;
            this.simpleButton1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.simpleButton1.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
            this.simpleButton1.Location = new System.Drawing.Point(411, 555);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(90, 30);
            this.simpleButton1.TabIndex = 105;
            this.simpleButton1.Text = "اضف مورد";
            this.simpleButton1.Visible = false;
            // 
            // txtdeorder
            // 
            this.txtdeorder.Location = new System.Drawing.Point(556, 558);
            this.txtdeorder.Name = "txtdeorder";
            this.txtdeorder.Size = new System.Drawing.Size(78, 36);
            this.txtdeorder.TabIndex = 107;
            this.txtdeorder.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtdeorder.Visible = false;
            // 
            // txtbarcod
            // 
            this.txtbarcod.Location = new System.Drawing.Point(272, 56);
            this.txtbarcod.Name = "txtbarcod";
            this.txtbarcod.Size = new System.Drawing.Size(193, 36);
            this.txtbarcod.TabIndex = 4;
            this.txtbarcod.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtbarcod.TextChanged += new System.EventHandler(this.txtbarcod_TextChanged);
            this.txtbarcod.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtbarcod_KeyDown);
            // 
            // simpleButton2
            // 
            this.simpleButton2.Appearance.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.249999F);
            this.simpleButton2.Appearance.Options.UseFont = true;
            this.simpleButton2.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton2.ImageOptions.Image")));
            this.simpleButton2.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
            this.simpleButton2.Location = new System.Drawing.Point(640, 555);
            this.simpleButton2.Name = "simpleButton2";
            this.simpleButton2.Size = new System.Drawing.Size(94, 30);
            this.simpleButton2.TabIndex = 109;
            this.simpleButton2.Text = "اختر مخزن";
            this.simpleButton2.Visible = false;
            // 
            // cbxstore
            // 
            this.cbxstore.FormattingEnabled = true;
            this.cbxstore.Location = new System.Drawing.Point(740, 555);
            this.cbxstore.Name = "cbxstore";
            this.cbxstore.Size = new System.Drawing.Size(171, 36);
            this.cbxstore.TabIndex = 110;
            this.cbxstore.Visible = false;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label11.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.150944F, System.Drawing.FontStyle.Bold);
            this.label11.ForeColor = System.Drawing.Color.Red;
            this.label11.Location = new System.Drawing.Point(1074, 14);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(112, 29);
            this.label11.TabIndex = 111;
            this.label11.Text = "سنة-يوم-شهر";
            // 
            // txtkad
            // 
            this.txtkad.Location = new System.Drawing.Point(32, 342);
            this.txtkad.Name = "txtkad";
            this.txtkad.Size = new System.Drawing.Size(78, 36);
            this.txtkad.TabIndex = 112;
            this.txtkad.Text = "0";
            this.txtkad.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtdiscount
            // 
            this.txtdiscount.Location = new System.Drawing.Point(32, 381);
            this.txtdiscount.Name = "txtdiscount";
            this.txtdiscount.Size = new System.Drawing.Size(78, 36);
            this.txtdiscount.TabIndex = 113;
            this.txtdiscount.Text = "0";
            this.txtdiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtbefortax
            // 
            this.txtbefortax.Location = new System.Drawing.Point(245, 594);
            this.txtbefortax.Name = "txtbefortax";
            this.txtbefortax.Size = new System.Drawing.Size(78, 36);
            this.txtbefortax.TabIndex = 114;
            this.txtbefortax.Text = "0";
            this.txtbefortax.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtbefortax.Visible = false;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label12.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label12.ForeColor = System.Drawing.Color.Teal;
            this.label12.Location = new System.Drawing.Point(118, 596);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(137, 34);
            this.label12.TabIndex = 117;
            this.label12.Text = "مجموع قبل 16";
            this.label12.Visible = false;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label17.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label17.ForeColor = System.Drawing.Color.Teal;
            this.label17.Location = new System.Drawing.Point(330, 598);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(92, 34);
            this.label17.TabIndex = 123;
            this.label17.Text = "ضريبة 16";
            this.label17.Visible = false;
            // 
            // txt16
            // 
            this.txt16.Location = new System.Drawing.Point(418, 598);
            this.txt16.Name = "txt16";
            this.txt16.Size = new System.Drawing.Size(78, 36);
            this.txt16.TabIndex = 120;
            this.txt16.Text = "0";
            this.txt16.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt16.Visible = false;
            // 
            // btnSendOldInvoicesToDepartment
            // 
            this.btnSendOldInvoicesToDepartment.Location = new System.Drawing.Point(741, 610);
            this.btnSendOldInvoicesToDepartment.Name = "btnSendOldInvoicesToDepartment";
            this.btnSendOldInvoicesToDepartment.Size = new System.Drawing.Size(134, 38);
            this.btnSendOldInvoicesToDepartment.TabIndex = 124;
            this.btnSendOldInvoicesToDepartment.UseVisualStyleBackColor = true;
            this.btnSendOldInvoicesToDepartment.Visible = false;
            this.btnSendOldInvoicesToDepartment.Click += new System.EventHandler(this.btnSendOldInvoicesToDepartment_Click);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label13.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label13.ForeColor = System.Drawing.Color.Teal;
            this.label13.Location = new System.Drawing.Point(1029, 59);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(108, 34);
            this.label13.TabIndex = 125;
            this.label13.Text = "لحذف سطر";
            // 
            // frm_Buy
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1542, 680);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.btnSendOldInvoicesToDepartment);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.txt16);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.txtbefortax);
            this.Controls.Add(this.txtdiscount);
            this.Controls.Add(this.txtkad);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.cbxstore);
            this.Controls.Add(this.simpleButton2);
            this.Controls.Add(this.txtbarcod);
            this.Controls.Add(this.txtdeorder);
            this.Controls.Add(this.cbxcustomer);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.dgvBuy);
            this.Controls.Add(this.cbxitem);
            this.Controls.Add(this.cbxmoard);
            this.Controls.Add(this.rdbagel);
            this.Controls.Add(this.rdbcash);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.dtpangel);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txttotal);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btndelete);
            this.Controls.Add(this.dtpdate);
            this.Controls.Add(this.btnadditem);
            this.Controls.Add(this.btnchoseitem);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnaddmoard);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtId);
            this.Font = new System.Drawing.Font("Noto Kufi Arabic", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_Buy";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "فاتورة المشتريات";
            this.Load += new System.EventHandler(this.frm_Buy_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frm_Buy_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBuy)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private DevExpress.XtraEditors.SimpleButton btnaddmoard;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private DevExpress.XtraEditors.SimpleButton btnadditem;
        private DevExpress.XtraEditors.SimpleButton btnchoseitem;
        private System.Windows.Forms.DateTimePicker dtpdate;
        private DevExpress.XtraEditors.SimpleButton btndelete;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DateTimePicker dtpangel;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.RadioButton rdbcash;
        private System.Windows.Forms.RadioButton rdbagel;
        private System.Windows.Forms.ComboBox cbxmoard;
        private System.Windows.Forms.ComboBox cbxitem;
        public System.Windows.Forms.DataGridView dgvBuy;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column8;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column9;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.ComboBox cbxcustomer;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private System.Windows.Forms.TextBox txtdeorder;
        private System.Windows.Forms.TextBox txtbarcod;
        private DevExpress.XtraEditors.SimpleButton simpleButton2;
        private System.Windows.Forms.ComboBox cbxstore;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtkad;
        private System.Windows.Forms.TextBox txtdiscount;
        public System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.TextBox txtbefortax;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txt16;
        private System.Windows.Forms.Button btnSendOldInvoicesToDepartment;
        private System.Windows.Forms.Label label13;
        public System.Windows.Forms.TextBox txttotal;
    }
}