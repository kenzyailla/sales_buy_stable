namespace sales_buy
{
    partial class frm_Update_Buy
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_Update_Buy));
            this.rbtnzero = new System.Windows.Forms.RadioButton();
            this.txtbarcod = new System.Windows.Forms.TextBox();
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
            this.txtId = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSaleUpdate)).BeginInit();
            this.SuspendLayout();
            // 
            // rbtnzero
            // 
            this.rbtnzero.AutoSize = true;
            this.rbtnzero.ForeColor = System.Drawing.Color.Blue;
            this.rbtnzero.Location = new System.Drawing.Point(556, 116);
            this.rbtnzero.Name = "rbtnzero";
            this.rbtnzero.Size = new System.Drawing.Size(221, 41);
            this.rbtnzero.TabIndex = 214;
            this.rbtnzero.Text = "فاتورة معفاة من الضريبة";
            this.rbtnzero.UseVisualStyleBackColor = true;
            // 
            // txtbarcod
            // 
            this.txtbarcod.Location = new System.Drawing.Point(179, 70);
            this.txtbarcod.Name = "txtbarcod";
            this.txtbarcod.Size = new System.Drawing.Size(193, 40);
            this.txtbarcod.TabIndex = 204;
            this.txtbarcod.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtbarcod.TextChanged += new System.EventHandler(this.txtbarcod_TextChanged);
            this.txtbarcod.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtbarcod_KeyDown);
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
            this.dgvSaleUpdate.Location = new System.Drawing.Point(53, 159);
            this.dgvSaleUpdate.Name = "dgvSaleUpdate";
            this.dgvSaleUpdate.ReadOnly = true;
            this.dgvSaleUpdate.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Blue;
            this.dgvSaleUpdate.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgvSaleUpdate.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Blue;
            this.dgvSaleUpdate.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSaleUpdate.Size = new System.Drawing.Size(1065, 440);
            this.dgvSaleUpdate.TabIndex = 200;
            this.dgvSaleUpdate.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSaleUpdate_CellClick);
            this.dgvSaleUpdate.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSaleUpdate_CellEndEdit);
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
            this.cbxitem.Location = new System.Drawing.Point(378, 70);
            this.cbxitem.Name = "cbxitem";
            this.cbxitem.Size = new System.Drawing.Size(201, 45);
            this.cbxitem.TabIndex = 199;
            // 
            // cbxmoard
            // 
            this.cbxmoard.FormattingEnabled = true;
            this.cbxmoard.Location = new System.Drawing.Point(290, 32);
            this.cbxmoard.Name = "cbxmoard";
            this.cbxmoard.Size = new System.Drawing.Size(289, 45);
            this.cbxmoard.TabIndex = 198;
            this.cbxmoard.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cbxmoard_KeyDown);
            // 
            // rdbagel
            // 
            this.rdbagel.AutoSize = true;
            this.rdbagel.Checked = true;
            this.rdbagel.ForeColor = System.Drawing.Color.Red;
            this.rdbagel.Location = new System.Drawing.Point(378, 117);
            this.rdbagel.Name = "rdbagel";
            this.rdbagel.Size = new System.Drawing.Size(121, 41);
            this.rdbagel.TabIndex = 197;
            this.rdbagel.TabStop = true;
            this.rdbagel.Text = "فاتورة ذمم";
            this.rdbagel.UseVisualStyleBackColor = true;
            // 
            // rdbcash
            // 
            this.rdbcash.AutoSize = true;
            this.rdbcash.ForeColor = System.Drawing.Color.Red;
            this.rdbcash.Location = new System.Drawing.Point(179, 116);
            this.rdbcash.Name = "rdbcash";
            this.rdbcash.Size = new System.Drawing.Size(131, 41);
            this.rdbcash.TabIndex = 196;
            this.rdbcash.Text = "فاتورة نقدية";
            this.rdbcash.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.Teal;
            this.label10.Location = new System.Drawing.Point(876, 99);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(112, 22);
            this.label10.TabIndex = 195;
            this.label10.Text = "تاريخ الاستحقاق";
            // 
            // dtpangel
            // 
            this.dtpangel.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpangel.Location = new System.Drawing.Point(994, 91);
            this.dtpangel.Name = "dtpangel";
            this.dtpangel.Size = new System.Drawing.Size(124, 40);
            this.dtpangel.TabIndex = 194;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.Teal;
            this.label9.Location = new System.Drawing.Point(889, 608);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(109, 22);
            this.label9.TabIndex = 193;
            this.label9.Text = "اجمالي الفاتورة";
            // 
            // txttotal
            // 
            this.txttotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txttotal.Location = new System.Drawing.Point(1013, 605);
            this.txttotal.Name = "txttotal";
            this.txttotal.Size = new System.Drawing.Size(105, 40);
            this.txttotal.TabIndex = 192;
            this.txttotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.Red;
            this.label7.Location = new System.Drawing.Point(231, 623);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(29, 20);
            this.label7.TabIndex = 191;
            this.label7.Text = "....";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.Teal;
            this.label8.Location = new System.Drawing.Point(132, 623);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(95, 22);
            this.label8.TabIndex = 190;
            this.label8.Text = "عدد الاصناف";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.Teal;
            this.label6.Location = new System.Drawing.Point(94, 625);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(29, 20);
            this.label6.TabIndex = 189;
            this.label6.Text = "....";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.Teal;
            this.label5.Location = new System.Drawing.Point(266, 621);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(96, 22);
            this.label5.TabIndex = 188;
            this.label5.Text = "اسم المستخدم";
            // 
            // btndelete
            // 
            this.btndelete.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.249999F);
            this.btndelete.Appearance.Options.UseFont = true;
            this.btndelete.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btndelete.ImageOptions.Image")));
            this.btndelete.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
            this.btndelete.Location = new System.Drawing.Point(809, 34);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(39, 30);
            this.btndelete.TabIndex = 187;
            this.btndelete.Click += new System.EventHandler(this.btndelete_Click);
            // 
            // dtpdate
            // 
            this.dtpdate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpdate.Location = new System.Drawing.Point(689, 33);
            this.dtpdate.Name = "dtpdate";
            this.dtpdate.Size = new System.Drawing.Size(85, 40);
            this.dtpdate.TabIndex = 186;
            // 
            // btnadditem
            // 
            this.btnadditem.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.249999F);
            this.btnadditem.Appearance.Options.UseFont = true;
            this.btnadditem.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnadditem.ImageOptions.Image")));
            this.btnadditem.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
            this.btnadditem.Location = new System.Drawing.Point(685, 70);
            this.btnadditem.Name = "btnadditem";
            this.btnadditem.Size = new System.Drawing.Size(90, 30);
            this.btnadditem.TabIndex = 185;
            this.btnadditem.Text = "اضف صنف";
            // 
            // btnchoseitem
            // 
            this.btnchoseitem.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.249999F);
            this.btnchoseitem.Appearance.Options.UseFont = true;
            this.btnchoseitem.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnchoseitem.ImageOptions.Image")));
            this.btnchoseitem.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
            this.btnchoseitem.Location = new System.Drawing.Point(586, 70);
            this.btnchoseitem.Name = "btnchoseitem";
            this.btnchoseitem.Size = new System.Drawing.Size(94, 30);
            this.btnchoseitem.TabIndex = 184;
            this.btnchoseitem.Text = "اختر صنف";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Teal;
            this.label4.Location = new System.Drawing.Point(82, 79);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(91, 20);
            this.label4.TabIndex = 183;
            this.label4.Text = "ادخل الصنف";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.249999F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Teal;
            this.label2.Location = new System.Drawing.Point(895, 53);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(208, 17);
            this.label2.TabIndex = 182;
            this.label2.Text = "لتعديل الكمية او الخصم استخدم F11";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.249999F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Teal;
            this.label1.Location = new System.Drawing.Point(900, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(235, 17);
            this.label1.TabIndex = 181;
            this.label1.Text = "لدفع و حفظ وطباعة الفاتورة استخدم F12";
            // 
            // btnaddmoard
            // 
            this.btnaddmoard.Appearance.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.249999F);
            this.btnaddmoard.Appearance.Options.UseFont = true;
            this.btnaddmoard.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnaddmoard.ImageOptions.Image")));
            this.btnaddmoard.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
            this.btnaddmoard.Location = new System.Drawing.Point(592, 32);
            this.btnaddmoard.Name = "btnaddmoard";
            this.btnaddmoard.Size = new System.Drawing.Size(90, 30);
            this.btnaddmoard.TabIndex = 180;
            this.btnaddmoard.Text = "اضف عميل";
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(179, 32);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(105, 40);
            this.txtId.TabIndex = 179;
            this.txtId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtId.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtId_KeyPress);
            // 
            // frm_Update_Buy
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1313, 748);
            this.Controls.Add(this.rbtnzero);
            this.Controls.Add(this.txtbarcod);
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
            this.Controls.Add(this.txtId);
            this.Font = new System.Drawing.Font("Noto Kufi Arabic", 10.2F);
            this.KeyPreview = true;
            this.Name = "frm_Update_Buy";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "تعديل فاتورة المشتريات";
            this.Load += new System.EventHandler(this.frm_Update_Buy_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frm_Update_Buy_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSaleUpdate)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.RadioButton rbtnzero;
        private System.Windows.Forms.TextBox txtbarcod;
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
        public System.Windows.Forms.TextBox txtId;
    }
}