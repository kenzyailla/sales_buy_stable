namespace sales_buy
{
    partial class frm_SaleUpdate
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_SaleUpdate));
            this.cbxstore = new System.Windows.Forms.ComboBox();
            this.simpleButton2 = new DevExpress.XtraEditors.SimpleButton();
            this.txtbarcod = new System.Windows.Forms.TextBox();
            this.txtdeorder = new System.Windows.Forms.TextBox();
            this.cbxcustomer = new System.Windows.Forms.ComboBox();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.dgvSaleUpdate = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
            this.txtkad = new System.Windows.Forms.TextBox();
            this.txttotalbefore = new System.Windows.Forms.TextBox();
            this.txtdiscount = new System.Windows.Forms.TextBox();
            this.txttaxx = new System.Windows.Forms.TextBox();
            this.btnReturnSalesList = new System.Windows.Forms.Button();
            this.btnPostReturn = new System.Windows.Forms.Button();
            this.btnReturnSaleInv = new System.Windows.Forms.Button();
            this.rbtnzero = new System.Windows.Forms.RadioButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSaleUpdate)).BeginInit();
            this.SuspendLayout();
            // 
            // cbxstore
            // 
            this.cbxstore.FormattingEnabled = true;
            this.cbxstore.Location = new System.Drawing.Point(661, 562);
            this.cbxstore.Name = "cbxstore";
            this.cbxstore.Size = new System.Drawing.Size(171, 23);
            this.cbxstore.TabIndex = 168;
            // 
            // simpleButton2
            // 
            this.simpleButton2.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.249999F);
            this.simpleButton2.Appearance.Options.UseFont = true;
            this.simpleButton2.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton2.ImageOptions.Image")));
            this.simpleButton2.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
            this.simpleButton2.Location = new System.Drawing.Point(561, 562);
            this.simpleButton2.Name = "simpleButton2";
            this.simpleButton2.Size = new System.Drawing.Size(94, 30);
            this.simpleButton2.TabIndex = 167;
            this.simpleButton2.Text = "اختر مخزن";
            // 
            // txtbarcod
            // 
            this.txtbarcod.Location = new System.Drawing.Point(136, 49);
            this.txtbarcod.Name = "txtbarcod";
            this.txtbarcod.Size = new System.Drawing.Size(193, 21);
            this.txtbarcod.TabIndex = 166;
            this.txtbarcod.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtbarcod.TextChanged += new System.EventHandler(this.txtbarcod_TextChanged);
            this.txtbarcod.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtbarcod_KeyDown);
            // 
            // txtdeorder
            // 
            this.txtdeorder.Location = new System.Drawing.Point(477, 565);
            this.txtdeorder.Name = "txtdeorder";
            this.txtdeorder.Size = new System.Drawing.Size(78, 21);
            this.txtdeorder.TabIndex = 165;
            this.txtdeorder.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // cbxcustomer
            // 
            this.cbxcustomer.FormattingEnabled = true;
            this.cbxcustomer.Location = new System.Drawing.Point(37, 562);
            this.cbxcustomer.Name = "cbxcustomer";
            this.cbxcustomer.Size = new System.Drawing.Size(289, 23);
            this.cbxcustomer.TabIndex = 164;
            // 
            // simpleButton1
            // 
            this.simpleButton1.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.249999F);
            this.simpleButton1.Appearance.Options.UseFont = true;
            this.simpleButton1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.simpleButton1.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
            this.simpleButton1.Location = new System.Drawing.Point(332, 562);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(90, 30);
            this.simpleButton1.TabIndex = 163;
            this.simpleButton1.Text = "اضف مورد";
            // 
            // dgvSaleUpdate
            // 
            this.dgvSaleUpdate.AllowUserToAddRows = false;
            this.dgvSaleUpdate.AllowUserToDeleteRows = false;
            this.dgvSaleUpdate.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSaleUpdate.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvSaleUpdate.BackgroundColor = System.Drawing.Color.White;
            this.dgvSaleUpdate.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSaleUpdate.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column7,
            this.Column8,
            this.Column9,
            this.Column5});
            this.dgvSaleUpdate.Location = new System.Drawing.Point(37, 116);
            this.dgvSaleUpdate.Name = "dgvSaleUpdate";
            this.dgvSaleUpdate.ReadOnly = true;
            this.dgvSaleUpdate.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Blue;
            this.dgvSaleUpdate.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgvSaleUpdate.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Blue;
            this.dgvSaleUpdate.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSaleUpdate.Size = new System.Drawing.Size(1049, 440);
            this.dgvSaleUpdate.TabIndex = 162;
            this.dgvSaleUpdate.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSaleUpdate_CellClick);
            this.dgvSaleUpdate.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSaleUpdate_CellValueChanged);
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
            // cbxitem
            // 
            this.cbxitem.FormattingEnabled = true;
            this.cbxitem.Location = new System.Drawing.Point(335, 49);
            this.cbxitem.Name = "cbxitem";
            this.cbxitem.Size = new System.Drawing.Size(201, 23);
            this.cbxitem.TabIndex = 161;
            // 
            // cbxmoard
            // 
            this.cbxmoard.FormattingEnabled = true;
            this.cbxmoard.Location = new System.Drawing.Point(247, 11);
            this.cbxmoard.Name = "cbxmoard";
            this.cbxmoard.Size = new System.Drawing.Size(289, 23);
            this.cbxmoard.TabIndex = 160;
            this.cbxmoard.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cbxmoard_KeyDown);
            // 
            // rdbagel
            // 
            this.rdbagel.AutoSize = true;
            this.rdbagel.ForeColor = System.Drawing.Color.Red;
            this.rdbagel.Location = new System.Drawing.Point(236, 85);
            this.rdbagel.Name = "rdbagel";
            this.rdbagel.Size = new System.Drawing.Size(78, 20);
            this.rdbagel.TabIndex = 159;
            this.rdbagel.TabStop = true;
            this.rdbagel.Text = "فاتورة ذمم";
            this.rdbagel.UseVisualStyleBackColor = true;
            // 
            // rdbcash
            // 
            this.rdbcash.AutoSize = true;
            this.rdbcash.ForeColor = System.Drawing.Color.Red;
            this.rdbcash.Location = new System.Drawing.Point(136, 85);
            this.rdbcash.Name = "rdbcash";
            this.rdbcash.Size = new System.Drawing.Size(85, 20);
            this.rdbcash.TabIndex = 158;
            this.rdbcash.TabStop = true;
            this.rdbcash.Text = "فاتورة نقدية";
            this.rdbcash.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.Teal;
            this.label10.Location = new System.Drawing.Point(763, 80);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(105, 20);
            this.label10.TabIndex = 157;
            this.label10.Text = "تاريخ الاستحقاق";
            // 
            // dtpangel
            // 
            this.dtpangel.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpangel.Location = new System.Drawing.Point(886, 80);
            this.dtpangel.Name = "dtpangel";
            this.dtpangel.Size = new System.Drawing.Size(85, 21);
            this.dtpangel.TabIndex = 156;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.Teal;
            this.label9.Location = new System.Drawing.Point(857, 565);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(100, 20);
            this.label9.TabIndex = 155;
            this.label9.Text = "اجمالي الفاتورة";
            // 
            // txttotal
            // 
            this.txttotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txttotal.Location = new System.Drawing.Point(981, 562);
            this.txttotal.Name = "txttotal";
            this.txttotal.Size = new System.Drawing.Size(105, 21);
            this.txttotal.TabIndex = 154;
            this.txttotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.Red;
            this.label7.Location = new System.Drawing.Point(675, 80);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(28, 18);
            this.label7.TabIndex = 153;
            this.label7.Text = "....";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.Teal;
            this.label8.Location = new System.Drawing.Point(576, 80);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(87, 20);
            this.label8.TabIndex = 152;
            this.label8.Text = "عدد الاصناف";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.Teal;
            this.label6.Location = new System.Drawing.Point(538, 82);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(28, 18);
            this.label6.TabIndex = 151;
            this.label6.Text = "....";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.Teal;
            this.label5.Location = new System.Drawing.Point(425, 82);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(88, 20);
            this.label5.TabIndex = 150;
            this.label5.Text = "اسم المستخدم";
            // 
            // btndelete
            // 
            this.btndelete.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.249999F);
            this.btndelete.Appearance.Options.UseFont = true;
            this.btndelete.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btndelete.ImageOptions.Image")));
            this.btndelete.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
            this.btndelete.Location = new System.Drawing.Point(932, 49);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(39, 30);
            this.btndelete.TabIndex = 149;
            this.btndelete.Click += new System.EventHandler(this.btndelete_Click);
            // 
            // dtpdate
            // 
            this.dtpdate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpdate.Location = new System.Drawing.Point(646, 12);
            this.dtpdate.Name = "dtpdate";
            this.dtpdate.Size = new System.Drawing.Size(85, 21);
            this.dtpdate.TabIndex = 148;
            // 
            // btnadditem
            // 
            this.btnadditem.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.249999F);
            this.btnadditem.Appearance.Options.UseFont = true;
            this.btnadditem.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnadditem.ImageOptions.Image")));
            this.btnadditem.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
            this.btnadditem.Location = new System.Drawing.Point(642, 49);
            this.btnadditem.Name = "btnadditem";
            this.btnadditem.Size = new System.Drawing.Size(90, 30);
            this.btnadditem.TabIndex = 147;
            this.btnadditem.Text = "اضف صنف";
            // 
            // btnchoseitem
            // 
            this.btnchoseitem.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.249999F);
            this.btnchoseitem.Appearance.Options.UseFont = true;
            this.btnchoseitem.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnchoseitem.ImageOptions.Image")));
            this.btnchoseitem.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
            this.btnchoseitem.Location = new System.Drawing.Point(543, 49);
            this.btnchoseitem.Name = "btnchoseitem";
            this.btnchoseitem.Size = new System.Drawing.Size(94, 30);
            this.btnchoseitem.TabIndex = 146;
            this.btnchoseitem.Text = "اختر صنف";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Teal;
            this.label4.Location = new System.Drawing.Point(37, 49);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(83, 18);
            this.label4.TabIndex = 145;
            this.label4.Text = "ادخل الصنف";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.249999F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Teal;
            this.label2.Location = new System.Drawing.Point(732, 32);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(208, 16);
            this.label2.TabIndex = 144;
            this.label2.Text = "لتعديل الكمية او الخصم استخدم F11";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.249999F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Teal;
            this.label1.Location = new System.Drawing.Point(737, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(239, 16);
            this.label1.TabIndex = 143;
            this.label1.Text = "لدفع و حفظ وطباعة الفاتورة استخدم F12";
            // 
            // btnaddmoard
            // 
            this.btnaddmoard.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.249999F);
            this.btnaddmoard.Appearance.Options.UseFont = true;
            this.btnaddmoard.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnaddmoard.ImageOptions.Image")));
            this.btnaddmoard.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
            this.btnaddmoard.Location = new System.Drawing.Point(549, 11);
            this.btnaddmoard.Name = "btnaddmoard";
            this.btnaddmoard.Size = new System.Drawing.Size(90, 30);
            this.btnaddmoard.TabIndex = 142;
            this.btnaddmoard.Text = "اضف عميل";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Teal;
            this.label3.Location = new System.Drawing.Point(37, 12);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 18);
            this.label3.TabIndex = 141;
            this.label3.Text = "رقم الفاتورة";
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(136, 11);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(105, 21);
            this.txtId.TabIndex = 140;
            this.txtId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtId.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtId_KeyPress);
            // 
            // txtkad
            // 
            this.txtkad.Location = new System.Drawing.Point(1008, 68);
            this.txtkad.Name = "txtkad";
            this.txtkad.Size = new System.Drawing.Size(78, 21);
            this.txtkad.TabIndex = 169;
            this.txtkad.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txttotalbefore
            // 
            this.txttotalbefore.Location = new System.Drawing.Point(425, 612);
            this.txttotalbefore.Name = "txttotalbefore";
            this.txttotalbefore.Size = new System.Drawing.Size(78, 21);
            this.txttotalbefore.TabIndex = 172;
            this.txttotalbefore.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtdiscount
            // 
            this.txtdiscount.Location = new System.Drawing.Point(341, 612);
            this.txtdiscount.Name = "txtdiscount";
            this.txtdiscount.Size = new System.Drawing.Size(78, 21);
            this.txtdiscount.TabIndex = 171;
            this.txtdiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txttaxx
            // 
            this.txttaxx.Location = new System.Drawing.Point(509, 612);
            this.txttaxx.Name = "txttaxx";
            this.txttaxx.Size = new System.Drawing.Size(78, 21);
            this.txttaxx.TabIndex = 170;
            this.txttaxx.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnReturnSalesList
            // 
            this.btnReturnSalesList.BackColor = System.Drawing.Color.SkyBlue;
            this.btnReturnSalesList.Location = new System.Drawing.Point(1092, 219);
            this.btnReturnSalesList.Name = "btnReturnSalesList";
            this.btnReturnSalesList.Size = new System.Drawing.Size(120, 37);
            this.btnReturnSalesList.TabIndex = 177;
            this.btnReturnSalesList.Text = "قائمة مرتجع المبيعات";
            this.btnReturnSalesList.UseVisualStyleBackColor = false;
            this.btnReturnSalesList.Click += new System.EventHandler(this.btnReturnSalesList_Click);
            // 
            // btnPostReturn
            // 
            this.btnPostReturn.BackColor = System.Drawing.Color.Honeydew;
            this.btnPostReturn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.btnPostReturn.Location = new System.Drawing.Point(1092, 166);
            this.btnPostReturn.Name = "btnPostReturn";
            this.btnPostReturn.Size = new System.Drawing.Size(120, 37);
            this.btnPostReturn.TabIndex = 176;
            this.btnPostReturn.Text = "ترحيل فاتورة المرتجع";
            this.btnPostReturn.UseVisualStyleBackColor = false;
            this.btnPostReturn.Click += new System.EventHandler(this.btnPostReturn_Click);
            // 
            // btnReturnSaleInv
            // 
            this.btnReturnSaleInv.BackColor = System.Drawing.Color.MistyRose;
            this.btnReturnSaleInv.Location = new System.Drawing.Point(1092, 115);
            this.btnReturnSaleInv.Name = "btnReturnSaleInv";
            this.btnReturnSaleInv.Size = new System.Drawing.Size(120, 37);
            this.btnReturnSaleInv.TabIndex = 173;
            this.btnReturnSaleInv.Text = "انشاء فاتورة مرتجع";
            this.btnReturnSaleInv.UseVisualStyleBackColor = false;
            this.btnReturnSaleInv.Click += new System.EventHandler(this.btnReturnSaleInv_Click);
            // 
            // rbtnzero
            // 
            this.rbtnzero.AutoSize = true;
            this.rbtnzero.ForeColor = System.Drawing.Color.Blue;
            this.rbtnzero.Location = new System.Drawing.Point(316, 84);
            this.rbtnzero.Name = "rbtnzero";
            this.rbtnzero.Size = new System.Drawing.Size(144, 20);
            this.rbtnzero.TabIndex = 178;
            this.rbtnzero.Text = "فاتورة معفاة من الضريبة";
            this.rbtnzero.UseVisualStyleBackColor = true;
            // 
            // frm_SaleUpdate
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1217, 673);
            this.Controls.Add(this.rbtnzero);
            this.Controls.Add(this.btnReturnSalesList);
            this.Controls.Add(this.btnPostReturn);
            this.Controls.Add(this.btnReturnSaleInv);
            this.Controls.Add(this.txttotalbefore);
            this.Controls.Add(this.txtdiscount);
            this.Controls.Add(this.txttaxx);
            this.Controls.Add(this.txtkad);
            this.Controls.Add(this.cbxstore);
            this.Controls.Add(this.simpleButton2);
            this.Controls.Add(this.txtbarcod);
            this.Controls.Add(this.txtdeorder);
            this.Controls.Add(this.cbxcustomer);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.dgvSaleUpdate);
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
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.249999F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_SaleUpdate";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "تعديل فاتورة مبيعات";
            this.Load += new System.EventHandler(this.frm_SaleUpdate_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frm_SaleUpdate_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSaleUpdate)).EndInit();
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
        public System.Windows.Forms.DataGridView dgvSaleUpdate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column8;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column9;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.ComboBox cbxitem;
        private System.Windows.Forms.ComboBox cbxmoard;
        private System.Windows.Forms.RadioButton rdbagel;
        private System.Windows.Forms.RadioButton rdbcash;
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
        private System.Windows.Forms.TextBox txtkad;
        private System.Windows.Forms.TextBox txttotalbefore;
        private System.Windows.Forms.TextBox txtdiscount;
        private System.Windows.Forms.TextBox txttaxx;
        private System.Windows.Forms.Button btnReturnSalesList;
        private System.Windows.Forms.Button btnPostReturn;
        private System.Windows.Forms.Button btnReturnSaleInv;
        public System.Windows.Forms.RadioButton rbtnzero;
    }
}