using System;

namespace sales_buy
{
    partial class frm_Sale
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_Sale));
            this.cbxstore = new System.Windows.Forms.ComboBox();
            this.simpleButton2 = new DevExpress.XtraEditors.SimpleButton();
            this.txtbarcod = new System.Windows.Forms.TextBox();
            this.txtdeorder = new System.Windows.Forms.TextBox();
            this.cbxcustomer = new System.Windows.Forms.ComboBox();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.dgvSale = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cbxitem = new System.Windows.Forms.ComboBox();
            this.cbxmoard = new System.Windows.Forms.ComboBox();
            this.rdbagel = new System.Windows.Forms.RadioButton();
            this.rdbcash = new System.Windows.Forms.RadioButton();
            this.label10 = new System.Windows.Forms.Label();
            this.dtpangel = new System.Windows.Forms.DateTimePicker();
            this.label9 = new System.Windows.Forms.Label();
            this.txttotal = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btndelete = new DevExpress.XtraEditors.SimpleButton();
            this.dtpdate = new System.Windows.Forms.DateTimePicker();
            this.btnadditem = new DevExpress.XtraEditors.SimpleButton();
            this.btnchoseitem = new DevExpress.XtraEditors.SimpleButton();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnaddmoard = new DevExpress.XtraEditors.SimpleButton();
            this.label3 = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.txttaxx = new System.Windows.Forms.TextBox();
            this.txtsumtax = new System.Windows.Forms.TextBox();
            this.txttotalbefore = new System.Windows.Forms.TextBox();
            this.rbtnzero = new System.Windows.Forms.RadioButton();
            this.txtkad = new System.Windows.Forms.TextBox();
            this.txtJsonOutput = new System.Windows.Forms.TextBox();
            this.txtBuyerTaxNumber = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.txttype = new System.Windows.Forms.TextBox();
            this.btnSendToERT = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.txtInvoiceRef = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.button3 = new System.Windows.Forms.Button();
            this.btnPostReturn = new System.Windows.Forms.Button();
            this.btnReturnSaleInv = new System.Windows.Forms.Button();
            this.picQR = new System.Windows.Forms.PictureBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.txtdiscount = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.txtdisc = new System.Windows.Forms.TextBox();
            this.rtbConditions = new System.Windows.Forms.RichTextBox();
            this.lblConditions = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSale)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picQR)).BeginInit();
            this.SuspendLayout();
            // 
            // cbxstore
            // 
            this.cbxstore.FormattingEnabled = true;
            this.cbxstore.Location = new System.Drawing.Point(655, 556);
            this.cbxstore.Name = "cbxstore";
            this.cbxstore.Size = new System.Drawing.Size(171, 45);
            this.cbxstore.TabIndex = 139;
            this.cbxstore.Visible = false;
            // 
            // simpleButton2
            // 
            this.simpleButton2.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.249999F);
            this.simpleButton2.Appearance.Options.UseFont = true;
            this.simpleButton2.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton2.ImageOptions.Image")));
            this.simpleButton2.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
            this.simpleButton2.Location = new System.Drawing.Point(555, 556);
            this.simpleButton2.Name = "simpleButton2";
            this.simpleButton2.Size = new System.Drawing.Size(94, 30);
            this.simpleButton2.TabIndex = 138;
            this.simpleButton2.Text = "اختر مخزن";
            this.simpleButton2.Visible = false;
            // 
            // txtbarcod
            // 
            this.txtbarcod.Location = new System.Drawing.Point(269, 51);
            this.txtbarcod.Name = "txtbarcod";
            this.txtbarcod.Size = new System.Drawing.Size(346, 40);
            this.txtbarcod.TabIndex = 3;
            this.txtbarcod.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtbarcod.TextChanged += new System.EventHandler(this.txtbarcod_TextChanged);
            this.txtbarcod.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtbarcod_KeyDown);
            // 
            // txtdeorder
            // 
            this.txtdeorder.Location = new System.Drawing.Point(459, 556);
            this.txtdeorder.Name = "txtdeorder";
            this.txtdeorder.Size = new System.Drawing.Size(78, 40);
            this.txtdeorder.TabIndex = 136;
            this.txtdeorder.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtdeorder.Visible = false;
            // 
            // cbxcustomer
            // 
            this.cbxcustomer.FormattingEnabled = true;
            this.cbxcustomer.Location = new System.Drawing.Point(31, 556);
            this.cbxcustomer.Name = "cbxcustomer";
            this.cbxcustomer.Size = new System.Drawing.Size(289, 45);
            this.cbxcustomer.TabIndex = 135;
            this.cbxcustomer.Visible = false;
            // 
            // simpleButton1
            // 
            this.simpleButton1.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.249999F);
            this.simpleButton1.Appearance.Options.UseFont = true;
            this.simpleButton1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.simpleButton1.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
            this.simpleButton1.Location = new System.Drawing.Point(326, 556);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(90, 30);
            this.simpleButton1.TabIndex = 134;
            this.simpleButton1.Text = "اضف مورد";
            this.simpleButton1.Visible = false;
            // 
            // dgvSale
            // 
            this.dgvSale.AllowUserToAddRows = false;
            this.dgvSale.AllowUserToDeleteRows = false;
            this.dgvSale.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSale.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvSale.BackgroundColor = System.Drawing.Color.White;
            this.dgvSale.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSale.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column7,
            this.Column8,
            this.Column9,
            this.Column5,
            this.Column6});
            this.dgvSale.Location = new System.Drawing.Point(31, 199);
            this.dgvSale.Name = "dgvSale";
            this.dgvSale.ReadOnly = true;
            this.dgvSale.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Blue;
            this.dgvSale.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgvSale.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Blue;
            this.dgvSale.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSale.Size = new System.Drawing.Size(1296, 299);
            this.dgvSale.TabIndex = 133;
            this.dgvSale.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSale_CellClick);
            this.dgvSale.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSale_CellContentClick);
            this.dgvSale.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSale_CellValueChanged);
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "Pro_ID";
            this.Column1.HeaderText = "رقم المادة";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // Column2
            // 
            this.Column2.DataPropertyName = "Pro_Name";
            this.Column2.HeaderText = "اسم المادة";
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            // 
            // Column3
            // 
            this.Column3.DataPropertyName = "Unit";
            this.Column3.HeaderText = "الوحدة";
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            // 
            // Column4
            // 
            this.Column4.DataPropertyName = "Qty";
            this.Column4.HeaderText = "الكمية";
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            // 
            // Column7
            // 
            this.Column7.DataPropertyName = "Price_Tax";
            this.Column7.HeaderText = "السعر قبل الضريبة";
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
            this.Column9.DataPropertyName = "total";
            this.Column9.HeaderText = "المجموع";
            this.Column9.Name = "Column9";
            this.Column9.ReadOnly = true;
            // 
            // Column5
            // 
            this.Column5.DataPropertyName = "TaxNo";
            this.Column5.HeaderText = "نسبة الضريبة";
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            // 
            // Column6
            // 
            this.Column6.HeaderText = "مجموع بعد الضريبة";
            this.Column6.Name = "Column6";
            this.Column6.ReadOnly = true;
            // 
            // cbxitem
            // 
            this.cbxitem.FormattingEnabled = true;
            this.cbxitem.Location = new System.Drawing.Point(854, 513);
            this.cbxitem.Name = "cbxitem";
            this.cbxitem.Size = new System.Drawing.Size(260, 45);
            this.cbxitem.TabIndex = 132;
            this.cbxitem.Visible = false;
            // 
            // cbxmoard
            // 
            this.cbxmoard.FormattingEnabled = true;
            this.cbxmoard.Location = new System.Drawing.Point(269, 5);
            this.cbxmoard.Name = "cbxmoard";
            this.cbxmoard.Size = new System.Drawing.Size(346, 45);
            this.cbxmoard.TabIndex = 2;
            this.cbxmoard.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cbxmoard_KeyDown);
            // 
            // rdbagel
            // 
            this.rdbagel.AutoSize = true;
            this.rdbagel.Checked = true;
            this.rdbagel.ForeColor = System.Drawing.Color.Red;
            this.rdbagel.Location = new System.Drawing.Point(31, 79);
            this.rdbagel.Name = "rdbagel";
            this.rdbagel.Size = new System.Drawing.Size(121, 41);
            this.rdbagel.TabIndex = 130;
            this.rdbagel.TabStop = true;
            this.rdbagel.Text = "فاتورة ذمم";
            this.rdbagel.UseVisualStyleBackColor = true;
            // 
            // rdbcash
            // 
            this.rdbcash.AutoSize = true;
            this.rdbcash.ForeColor = System.Drawing.Color.Red;
            this.rdbcash.Location = new System.Drawing.Point(31, 115);
            this.rdbcash.Name = "rdbcash";
            this.rdbcash.Size = new System.Drawing.Size(131, 41);
            this.rdbcash.TabIndex = 129;
            this.rdbcash.Text = "فاتورة نقدية";
            this.rdbcash.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label10.Font = new System.Drawing.Font("Noto Kufi Arabic", 7.8F);
            this.label10.ForeColor = System.Drawing.Color.Teal;
            this.label10.Location = new System.Drawing.Point(888, 52);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(110, 32);
            this.label10.TabIndex = 128;
            this.label10.Text = "تاريخ الاستحقاق";
            // 
            // dtpangel
            // 
            this.dtpangel.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpangel.Location = new System.Drawing.Point(728, 49);
            this.dtpangel.Name = "dtpangel";
            this.dtpangel.Size = new System.Drawing.Size(154, 40);
            this.dtpangel.TabIndex = 5;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label9.Font = new System.Drawing.Font("Noto Kufi Arabic", 7.8F);
            this.label9.ForeColor = System.Drawing.Color.Teal;
            this.label9.Location = new System.Drawing.Point(1220, 643);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(108, 32);
            this.label9.TabIndex = 126;
            this.label9.Text = "اجمالي الفاتورة";
            // 
            // txttotal
            // 
            this.txttotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txttotal.Location = new System.Drawing.Point(1339, 637);
            this.txttotal.Name = "txttotal";
            this.txttotal.Size = new System.Drawing.Size(92, 40);
            this.txttotal.TabIndex = 125;
            this.txttotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.Red;
            this.label7.Location = new System.Drawing.Point(193, 603);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(29, 20);
            this.label7.TabIndex = 124;
            this.label7.Text = "....";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label8.Font = new System.Drawing.Font("Noto Kufi Arabic", 10.2F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.Teal;
            this.label8.Location = new System.Drawing.Point(858, 636);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(120, 39);
            this.label8.TabIndex = 123;
            this.label8.Text = "عدد الاصناف";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.Teal;
            this.label6.Location = new System.Drawing.Point(424, 608);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(29, 20);
            this.label6.TabIndex = 122;
            this.label6.Text = "....";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label5.Font = new System.Drawing.Font("Noto Kufi Arabic", 10.2F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.Teal;
            this.label5.Location = new System.Drawing.Point(709, 636);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(143, 39);
            this.label5.TabIndex = 121;
            this.label5.Text = "اسم المستخدم";
            // 
            // btndelete
            // 
            this.btndelete.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.249999F);
            this.btndelete.Appearance.Options.UseFont = true;
            this.btndelete.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btndelete.ImageOptions.Image")));
            this.btndelete.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
            this.btndelete.Location = new System.Drawing.Point(535, 99);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(80, 53);
            this.btndelete.TabIndex = 120;
            this.btndelete.Click += new System.EventHandler(this.btndelete_Click);
            // 
            // dtpdate
            // 
            this.dtpdate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpdate.Location = new System.Drawing.Point(733, -2);
            this.dtpdate.Name = "dtpdate";
            this.dtpdate.Size = new System.Drawing.Size(149, 40);
            this.dtpdate.TabIndex = 1;
            // 
            // btnadditem
            // 
            this.btnadditem.Appearance.Font = new System.Drawing.Font("Noto Kufi Arabic", 7.8F);
            this.btnadditem.Appearance.Options.UseFont = true;
            this.btnadditem.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnadditem.ImageOptions.Image")));
            this.btnadditem.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
            this.btnadditem.Location = new System.Drawing.Point(1006, 10);
            this.btnadditem.Name = "btnadditem";
            this.btnadditem.Size = new System.Drawing.Size(154, 30);
            this.btnadditem.TabIndex = 118;
            this.btnadditem.Text = "اضف صنف";
            // 
            // btnchoseitem
            // 
            this.btnchoseitem.Appearance.Font = new System.Drawing.Font("Noto Kufi Arabic", 7.8F);
            this.btnchoseitem.Appearance.Options.UseFont = true;
            this.btnchoseitem.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnchoseitem.ImageOptions.Image")));
            this.btnchoseitem.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
            this.btnchoseitem.Location = new System.Drawing.Point(750, 598);
            this.btnchoseitem.Name = "btnchoseitem";
            this.btnchoseitem.Size = new System.Drawing.Size(105, 30);
            this.btnchoseitem.TabIndex = 117;
            this.btnchoseitem.Text = "اختر صنف";
            this.btnchoseitem.Visible = false;
            this.btnchoseitem.Click += new System.EventHandler(this.btnchoseitem_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Noto Kufi Arabic", 7.8F);
            this.label4.ForeColor = System.Drawing.Color.Teal;
            this.label4.Location = new System.Drawing.Point(39, 53);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(86, 30);
            this.label4.TabIndex = 116;
            this.label4.Text = "ادخل الصنف";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Noto Kufi Arabic", 7.8F);
            this.label2.ForeColor = System.Drawing.Color.Teal;
            this.label2.Location = new System.Drawing.Point(903, 583);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(235, 30);
            this.label2.TabIndex = 115;
            this.label2.Text = "لتعديل الكمية او الخصم استخدم F11";
            this.label2.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Noto Kufi Arabic", 7.8F);
            this.label1.ForeColor = System.Drawing.Color.Teal;
            this.label1.Location = new System.Drawing.Point(903, 556);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(266, 30);
            this.label1.TabIndex = 114;
            this.label1.Text = "لدفع و حفظ وطباعة الفاتورة استخدم F12";
            this.label1.Visible = false;
            // 
            // btnaddmoard
            // 
            this.btnaddmoard.Appearance.Font = new System.Drawing.Font("Noto Kufi Arabic", 7.8F);
            this.btnaddmoard.Appearance.Options.UseFont = true;
            this.btnaddmoard.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnaddmoard.ImageOptions.Image")));
            this.btnaddmoard.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
            this.btnaddmoard.Location = new System.Drawing.Point(1006, 50);
            this.btnaddmoard.Name = "btnaddmoard";
            this.btnaddmoard.Size = new System.Drawing.Size(154, 30);
            this.btnaddmoard.TabIndex = 113;
            this.btnaddmoard.Text = "اضف عميل";
            this.btnaddmoard.Click += new System.EventHandler(this.btnaddmoard_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Noto Kufi Arabic", 10.18868F);
            this.label3.ForeColor = System.Drawing.Color.Teal;
            this.label3.Location = new System.Drawing.Point(38, 6);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(107, 37);
            this.label3.TabIndex = 112;
            this.label3.Text = "رقم الفاتورة";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(149, 5);
            this.txtId.Name = "txtId";
            this.txtId.ReadOnly = true;
            this.txtId.Size = new System.Drawing.Size(114, 40);
            this.txtId.TabIndex = 111;
            this.txtId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txttaxx
            // 
            this.txttaxx.Location = new System.Drawing.Point(1340, 466);
            this.txttaxx.Name = "txttaxx";
            this.txttaxx.Size = new System.Drawing.Size(92, 40);
            this.txttaxx.TabIndex = 141;
            this.txttaxx.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtsumtax
            // 
            this.txtsumtax.Location = new System.Drawing.Point(1339, 598);
            this.txtsumtax.Name = "txtsumtax";
            this.txtsumtax.Size = new System.Drawing.Size(92, 40);
            this.txtsumtax.TabIndex = 142;
            this.txtsumtax.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txttotalbefore
            // 
            this.txttotalbefore.Location = new System.Drawing.Point(1339, 507);
            this.txttotalbefore.Name = "txttotalbefore";
            this.txttotalbefore.Size = new System.Drawing.Size(92, 40);
            this.txttotalbefore.TabIndex = 143;
            this.txttotalbefore.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // rbtnzero
            // 
            this.rbtnzero.AutoSize = true;
            this.rbtnzero.ForeColor = System.Drawing.Color.Blue;
            this.rbtnzero.Location = new System.Drawing.Point(31, 157);
            this.rbtnzero.Name = "rbtnzero";
            this.rbtnzero.Size = new System.Drawing.Size(221, 41);
            this.rbtnzero.TabIndex = 144;
            this.rbtnzero.Text = "فاتورة معفاة من الضريبة";
            this.rbtnzero.UseVisualStyleBackColor = true;
            this.rbtnzero.CheckedChanged += new System.EventHandler(this.rbtnzero_CheckedChanged);
            // 
            // txtkad
            // 
            this.txtkad.Location = new System.Drawing.Point(1340, 324);
            this.txtkad.Name = "txtkad";
            this.txtkad.Size = new System.Drawing.Size(92, 40);
            this.txtkad.TabIndex = 140;
            this.txtkad.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtJsonOutput
            // 
            this.txtJsonOutput.Location = new System.Drawing.Point(1340, 354);
            this.txtJsonOutput.Name = "txtJsonOutput";
            this.txtJsonOutput.Size = new System.Drawing.Size(92, 40);
            this.txtJsonOutput.TabIndex = 146;
            // 
            // txtBuyerTaxNumber
            // 
            this.txtBuyerTaxNumber.Location = new System.Drawing.Point(1340, 382);
            this.txtBuyerTaxNumber.Name = "txtBuyerTaxNumber";
            this.txtBuyerTaxNumber.Size = new System.Drawing.Size(92, 40);
            this.txtBuyerTaxNumber.TabIndex = 147;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(1340, 410);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(92, 21);
            this.btnSave.TabIndex = 148;
            this.btnSave.Text = "button1";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txttype
            // 
            this.txttype.Location = new System.Drawing.Point(1340, 438);
            this.txttype.Name = "txttype";
            this.txttype.Size = new System.Drawing.Size(92, 40);
            this.txttype.TabIndex = 149;
            this.txttype.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnSendToERT
            // 
            this.btnSendToERT.Location = new System.Drawing.Point(491, 513);
            this.btnSendToERT.Name = "btnSendToERT";
            this.btnSendToERT.Size = new System.Drawing.Size(214, 37);
            this.btnSendToERT.TabIndex = 150;
            this.btnSendToERT.Text = "إرسال الفاتورة إلى نظام الفوترة";
            this.btnSendToERT.UseVisualStyleBackColor = true;
            this.btnSendToERT.Click += new System.EventHandler(this.btnSendToERT_ClickAsync);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(9, 20);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(33, 23);
            this.button1.TabIndex = 0;
            this.button1.Visible = false;
            // 
            // txtInvoiceRef
            // 
            this.txtInvoiceRef.Location = new System.Drawing.Point(709, 513);
            this.txtInvoiceRef.Name = "txtInvoiceRef";
            this.txtInvoiceRef.Size = new System.Drawing.Size(105, 40);
            this.txtInvoiceRef.TabIndex = 151;
            this.txtInvoiceRef.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label11.Font = new System.Drawing.Font("Noto Kufi Arabic", 7.8F);
            this.label11.ForeColor = System.Drawing.Color.Teal;
            this.label11.Location = new System.Drawing.Point(1264, 510);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(62, 32);
            this.label11.TabIndex = 153;
            this.label11.Text = "المجموع";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label12.Font = new System.Drawing.Font("Noto Kufi Arabic", 7.8F);
            this.label12.ForeColor = System.Drawing.Color.Teal;
            this.label12.Location = new System.Drawing.Point(1226, 601);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(102, 32);
            this.label12.TabIndex = 155;
            this.label12.Text = "محموع الضريبة";
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.SkyBlue;
            this.button3.Location = new System.Drawing.Point(1333, 219);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(120, 37);
            this.button3.TabIndex = 165;
            this.button3.Text = "قائمة مرتجع المبيعات";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Visible = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnPostReturn
            // 
            this.btnPostReturn.BackColor = System.Drawing.Color.Honeydew;
            this.btnPostReturn.Location = new System.Drawing.Point(1333, 166);
            this.btnPostReturn.Name = "btnPostReturn";
            this.btnPostReturn.Size = new System.Drawing.Size(120, 37);
            this.btnPostReturn.TabIndex = 164;
            this.btnPostReturn.Text = "ترحيل فاتورة المرتجع";
            this.btnPostReturn.UseVisualStyleBackColor = false;
            this.btnPostReturn.Visible = false;
            this.btnPostReturn.Click += new System.EventHandler(this.btnPostReturn_Click);
            // 
            // btnReturnSaleInv
            // 
            this.btnReturnSaleInv.BackColor = System.Drawing.Color.MistyRose;
            this.btnReturnSaleInv.Location = new System.Drawing.Point(1333, 115);
            this.btnReturnSaleInv.Name = "btnReturnSaleInv";
            this.btnReturnSaleInv.Size = new System.Drawing.Size(120, 37);
            this.btnReturnSaleInv.TabIndex = 161;
            this.btnReturnSaleInv.Text = "انشاء فاتورة مرتجع";
            this.btnReturnSaleInv.UseVisualStyleBackColor = false;
            this.btnReturnSaleInv.Visible = false;
            this.btnReturnSaleInv.Click += new System.EventHandler(this.btnReturnSaleInv_Click);
            // 
            // picQR
            // 
            this.picQR.Location = new System.Drawing.Point(1245, 5);
            this.picQR.Name = "picQR";
            this.picQR.Size = new System.Drawing.Size(197, 171);
            this.picQR.TabIndex = 166;
            this.picQR.TabStop = false;
            this.picQR.Visible = false;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label13.Font = new System.Drawing.Font("Noto Kufi Arabic", 7.8F);
            this.label13.ForeColor = System.Drawing.Color.Teal;
            this.label13.Location = new System.Drawing.Point(446, 105);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(80, 32);
            this.label13.TabIndex = 167;
            this.label13.Text = "حذف صنف";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label14.Font = new System.Drawing.Font("Noto Kufi Arabic", 7.8F);
            this.label14.ForeColor = System.Drawing.Color.Teal;
            this.label14.Location = new System.Drawing.Point(888, 9);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(104, 32);
            this.label14.TabIndex = 168;
            this.label14.Text = "تاريخ   الفاتورة";
            // 
            // txtdiscount
            // 
            this.txtdiscount.Location = new System.Drawing.Point(555, 592);
            this.txtdiscount.Name = "txtdiscount";
            this.txtdiscount.Size = new System.Drawing.Size(78, 40);
            this.txtdiscount.TabIndex = 169;
            this.txtdiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtdiscount.Visible = false;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label15.Font = new System.Drawing.Font("Noto Kufi Arabic", 7.8F);
            this.label15.ForeColor = System.Drawing.Color.Teal;
            this.label15.Location = new System.Drawing.Point(1227, 559);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(97, 32);
            this.label15.TabIndex = 171;
            this.label15.Text = "محموع الخصم";
            // 
            // txtdisc
            // 
            this.txtdisc.Location = new System.Drawing.Point(1340, 556);
            this.txtdisc.Name = "txtdisc";
            this.txtdisc.Size = new System.Drawing.Size(92, 40);
            this.txtdisc.TabIndex = 170;
            this.txtdisc.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // rtbConditions
            // 
            this.rtbConditions.Location = new System.Drawing.Point(31, 538);
            this.rtbConditions.Name = "rtbConditions";
            this.rtbConditions.Size = new System.Drawing.Size(365, 137);
            this.rtbConditions.TabIndex = 172;
            this.rtbConditions.Text = "";
            this.rtbConditions.Leave += new System.EventHandler(this.rtbConditions_Leave);
            // 
            // lblConditions
            // 
            this.lblConditions.AutoSize = true;
            this.lblConditions.Location = new System.Drawing.Point(157, 501);
            this.lblConditions.Name = "lblConditions";
            this.lblConditions.Size = new System.Drawing.Size(0, 37);
            this.lblConditions.TabIndex = 173;
            // 
            // frm_Sale
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1543, 697);
            this.Controls.Add(this.lblConditions);
            this.Controls.Add(this.rtbConditions);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.txtdisc);
            this.Controls.Add(this.txtdiscount);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.btnPostReturn);
            this.Controls.Add(this.btnReturnSaleInv);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.txtInvoiceRef);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnSendToERT);
            this.Controls.Add(this.txttype);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtBuyerTaxNumber);
            this.Controls.Add(this.txtJsonOutput);
            this.Controls.Add(this.rbtnzero);
            this.Controls.Add(this.txttotalbefore);
            this.Controls.Add(this.txtsumtax);
            this.Controls.Add(this.txttaxx);
            this.Controls.Add(this.txtkad);
            this.Controls.Add(this.cbxstore);
            this.Controls.Add(this.simpleButton2);
            this.Controls.Add(this.txtbarcod);
            this.Controls.Add(this.txtdeorder);
            this.Controls.Add(this.cbxcustomer);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.dgvSale);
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
            this.Controls.Add(this.picQR);
            this.Font = new System.Drawing.Font("Noto Kufi Arabic", 10.18868F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_Sale";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "فاتورة مبيعات";
            this.Load += new System.EventHandler(this.frm_Sale_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frm_Sale_KeyDownAsync);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSale)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picQR)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

      

        #endregion

        private System.Windows.Forms.ComboBox cbxstore;
        private DevExpress.XtraEditors.SimpleButton simpleButton2;
        private System.Windows.Forms.TextBox txtbarcod;
        private System.Windows.Forms.TextBox txtdeorder;
        private System.Windows.Forms.ComboBox cbxcustomer;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        public System.Windows.Forms.DataGridView dgvSale;
        private System.Windows.Forms.ComboBox cbxitem;
        private System.Windows.Forms.ComboBox cbxmoard;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DateTimePicker dtpangel;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txttotal;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private DevExpress.XtraEditors.SimpleButton btndelete;
        private System.Windows.Forms.DateTimePicker dtpdate;
        private DevExpress.XtraEditors.SimpleButton btnadditem;
        private DevExpress.XtraEditors.SimpleButton btnchoseitem;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private DevExpress.XtraEditors.SimpleButton btnaddmoard;
        private System.Windows.Forms.Label label3;
        public System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.TextBox txttaxx;
        private System.Windows.Forms.TextBox txtsumtax;
        private System.Windows.Forms.TextBox txttotalbefore;
        public System.Windows.Forms.RadioButton rdbagel;
        public System.Windows.Forms.RadioButton rdbcash;
        public System.Windows.Forms.RadioButton rbtnzero;
        private System.Windows.Forms.TextBox txtkad;
        private System.Windows.Forms.TextBox txtJsonOutput;
        private System.Windows.Forms.TextBox txtBuyerTaxNumber;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.TextBox txttype;
        private System.Windows.Forms.Button btnSendToERT;
        private System.Windows.Forms.Button button1;
        public System.Windows.Forms.TextBox txtInvoiceRef;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column8;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column9;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button btnPostReturn;
        private System.Windows.Forms.Button btnReturnSaleInv;
        private System.Windows.Forms.PictureBox picQR;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtdiscount;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtdisc;
        private System.Windows.Forms.RichTextBox rtbConditions;
        private System.Windows.Forms.Label lblConditions;
    }
}