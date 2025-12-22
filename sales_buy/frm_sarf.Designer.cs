namespace sales_buy
{
    partial class frm_sarf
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_sarf));
            this.label3 = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cbxname = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtno = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.cbx_sup = new System.Windows.Forms.ComboBox();
            this.dtpdate = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtnote = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btndeleteall = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btndelete = new System.Windows.Forms.Button();
            this.btnupdate = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.dgvstore = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label4 = new System.Windows.Forms.Label();
            this.dtpestehkak = new System.Windows.Forms.DateTimePicker();
            this.simpleButton2 = new DevExpress.XtraEditors.SimpleButton();
            this.nud_cash = new System.Windows.Forms.NumericUpDown();
            this.nudcheck = new System.Windows.Forms.NumericUpDown();
            this.txttotal = new System.Windows.Forms.TextBox();
            this.txtrabt = new System.Windows.Forms.TextBox();
            this.cbxcust = new System.Windows.Forms.ComboBox();
            this.nudsader = new System.Windows.Forms.NumericUpDown();
            this.txtnew = new System.Windows.Forms.TextBox();
            this.txtkad = new System.Windows.Forms.TextBox();
            this.btnCollectChecks = new System.Windows.Forms.Button();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvstore)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_cash)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudcheck)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudsader)).BeginInit();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Teal;
            this.label3.Location = new System.Drawing.Point(32, 13);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 32);
            this.label3.TabIndex = 26;
            this.label3.Text = "رقم السند";
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(131, 12);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(232, 36);
            this.txtId.TabIndex = 3;
            this.txtId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtId.TextChanged += new System.EventHandler(this.txtId_TextChanged);
            this.txtId.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtId_KeyPress);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.Teal;
            this.label10.Location = new System.Drawing.Point(20, 53);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(111, 32);
            this.label10.TabIndex = 76;
            this.label10.Text = "دفعة نقدية";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Teal;
            this.label1.Location = new System.Drawing.Point(27, 85);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(104, 32);
            this.label1.TabIndex = 78;
            this.label1.Text = "دفعة شيك";
            // 
            // cbxname
            // 
            this.cbxname.FormattingEnabled = true;
            this.cbxname.Location = new System.Drawing.Point(131, 120);
            this.cbxname.Name = "cbxname";
            this.cbxname.Size = new System.Drawing.Size(232, 36);
            this.cbxname.TabIndex = 81;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Teal;
            this.label2.Location = new System.Drawing.Point(33, 125);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(98, 32);
            this.label2.TabIndex = 80;
            this.label2.Text = "اسم البنك";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.Teal;
            this.label5.Location = new System.Drawing.Point(27, 157);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(105, 32);
            this.label5.TabIndex = 85;
            this.label5.Text = "رقم الشيك";
            // 
            // txtno
            // 
            this.txtno.Location = new System.Drawing.Point(131, 157);
            this.txtno.Name = "txtno";
            this.txtno.Size = new System.Drawing.Size(232, 36);
            this.txtno.TabIndex = 7;
            this.txtno.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtno.TextChanged += new System.EventHandler(this.txtno_TextChanged);
            this.txtno.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtno_KeyPress);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label15.ForeColor = System.Drawing.Color.Teal;
            this.label15.Location = new System.Drawing.Point(400, 52);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(107, 32);
            this.label15.TabIndex = 87;
            this.label15.Text = "اسم المورد";
            this.label15.Click += new System.EventHandler(this.label15_Click);
            // 
            // cbx_sup
            // 
            this.cbx_sup.FormattingEnabled = true;
            this.cbx_sup.ItemHeight = 28;
            this.cbx_sup.Location = new System.Drawing.Point(513, 47);
            this.cbx_sup.Name = "cbx_sup";
            this.cbx_sup.Size = new System.Drawing.Size(233, 36);
            this.cbx_sup.TabIndex = 2;
            this.cbx_sup.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cbx_sup_KeyDown);
            // 
            // dtpdate
            // 
            this.dtpdate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpdate.Location = new System.Drawing.Point(821, 8);
            this.dtpdate.Name = "dtpdate";
            this.dtpdate.Size = new System.Drawing.Size(99, 36);
            this.dtpdate.TabIndex = 1;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.Teal;
            this.label6.Location = new System.Drawing.Point(714, 12);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(66, 32);
            this.label6.TabIndex = 90;
            this.label6.Text = "التاريخ";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.Teal;
            this.label8.Location = new System.Drawing.Point(393, 86);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(117, 32);
            this.label8.TabIndex = 94;
            this.label8.Text = "رقم الفاتورة";
            // 
            // txtnote
            // 
            this.txtnote.Location = new System.Drawing.Point(517, 83);
            this.txtnote.Multiline = true;
            this.txtnote.Name = "txtnote";
            this.txtnote.Size = new System.Drawing.Size(403, 65);
            this.txtnote.TabIndex = 93;
            this.txtnote.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnCollectChecks);
            this.groupBox3.Controls.Add(this.btndeleteall);
            this.groupBox3.Controls.Add(this.btnAdd);
            this.groupBox3.Controls.Add(this.btndelete);
            this.groupBox3.Controls.Add(this.btnupdate);
            this.groupBox3.Controls.Add(this.btnNew);
            this.groupBox3.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.249999F, System.Drawing.FontStyle.Bold);
            this.groupBox3.ForeColor = System.Drawing.Color.Blue;
            this.groupBox3.Location = new System.Drawing.Point(91, 193);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(829, 89);
            this.groupBox3.TabIndex = 95;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "تنفيذ العمليات";
            // 
            // btndeleteall
            // 
            this.btndeleteall.Location = new System.Drawing.Point(219, 27);
            this.btndeleteall.Name = "btndeleteall";
            this.btndeleteall.Size = new System.Drawing.Size(114, 33);
            this.btndeleteall.TabIndex = 5;
            this.btndeleteall.Text = "حذف الكل";
            this.btndeleteall.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(699, 27);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(114, 33);
            this.btnAdd.TabIndex = 5;
            this.btnAdd.Text = "اضافة";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btndelete
            // 
            this.btndelete.Location = new System.Drawing.Point(339, 27);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(114, 33);
            this.btndelete.TabIndex = 5;
            this.btndelete.Text = "حذف";
            this.btndelete.UseVisualStyleBackColor = true;
            // 
            // btnupdate
            // 
            this.btnupdate.Location = new System.Drawing.Point(459, 27);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(114, 33);
            this.btnupdate.TabIndex = 5;
            this.btnupdate.Text = "تعديل";
            this.btnupdate.UseVisualStyleBackColor = true;
            this.btnupdate.Click += new System.EventHandler(this.btnupdate_Click);
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(579, 27);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(114, 33);
            this.btnNew.TabIndex = 5;
            this.btnNew.Text = "جديد";
            this.btnNew.UseVisualStyleBackColor = true;
            // 
            // dgvstore
            // 
            this.dgvstore.AllowDrop = true;
            this.dgvstore.AllowUserToAddRows = false;
            this.dgvstore.AllowUserToOrderColumns = true;
            this.dgvstore.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Yellow;
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Blue;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvstore.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvstore.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvstore.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvstore.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
            this.dgvstore.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvstore.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5,
            this.Column8,
            this.Column6,
            this.Column9});
            this.dgvstore.GridColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvstore.Location = new System.Drawing.Point(79, 288);
            this.dgvstore.Name = "dgvstore";
            this.dgvstore.Size = new System.Drawing.Size(857, 239);
            this.dgvstore.TabIndex = 96;
            this.dgvstore.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvstore_CellDoubleClick);
            this.dgvstore.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvstore_CellEndEdit);
            this.dgvstore.DoubleClick += new System.EventHandler(this.dgvstore_DoubleClick);
            // 
            // Column1
            // 
            this.Column1.FillWeight = 140F;
            this.Column1.HeaderText = "اسم العميل";
            this.Column1.Name = "Column1";
            // 
            // Column2
            // 
            this.Column2.FillWeight = 60F;
            this.Column2.HeaderText = "التاريخ";
            this.Column2.Name = "Column2";
            // 
            // Column3
            // 
            this.Column3.FillWeight = 130F;
            this.Column3.HeaderText = "استحقاق الشيك";
            this.Column3.Name = "Column3";
            // 
            // Column4
            // 
            this.Column4.HeaderText = "رقم الشيك";
            this.Column4.Name = "Column4";
            // 
            // Column5
            // 
            this.Column5.HeaderText = "اسم البنك";
            this.Column5.Name = "Column5";
            // 
            // Column8
            // 
            this.Column8.HeaderText = "وارد";
            this.Column8.Name = "Column8";
            // 
            // Column6
            // 
            this.Column6.HeaderText = "صادر";
            this.Column6.Name = "Column6";
            // 
            // Column9
            // 
            this.Column9.HeaderText = "رقم السند";
            this.Column9.Name = "Column9";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Teal;
            this.label4.Location = new System.Drawing.Point(369, 158);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(148, 32);
            this.label4.TabIndex = 98;
            this.label4.Text = "استحقاق الشيك";
            // 
            // dtpestehkak
            // 
            this.dtpestehkak.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpestehkak.Location = new System.Drawing.Point(609, 158);
            this.dtpestehkak.Name = "dtpestehkak";
            this.dtpestehkak.Size = new System.Drawing.Size(311, 36);
            this.dtpestehkak.TabIndex = 6;
            // 
            // simpleButton2
            // 
            this.simpleButton2.Appearance.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.249999F);
            this.simpleButton2.Appearance.ForeColor = System.Drawing.Color.Red;
            this.simpleButton2.Appearance.Options.UseFont = true;
            this.simpleButton2.Appearance.Options.UseForeColor = true;
            this.simpleButton2.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton2.ImageOptions.Image")));
            this.simpleButton2.Location = new System.Drawing.Point(752, 47);
            this.simpleButton2.Name = "simpleButton2";
            this.simpleButton2.Size = new System.Drawing.Size(168, 30);
            this.simpleButton2.TabIndex = 143;
            this.simpleButton2.Text = "ادخل جزء من اسم";
            // 
            // nud_cash
            // 
            this.nud_cash.Location = new System.Drawing.Point(131, 47);
            this.nud_cash.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nud_cash.Name = "nud_cash";
            this.nud_cash.Size = new System.Drawing.Size(232, 36);
            this.nud_cash.TabIndex = 4;
            this.nud_cash.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // nudcheck
            // 
            this.nudcheck.Location = new System.Drawing.Point(131, 81);
            this.nudcheck.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudcheck.Name = "nudcheck";
            this.nudcheck.Size = new System.Drawing.Size(232, 36);
            this.nudcheck.TabIndex = 5;
            this.nudcheck.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txttotal
            // 
            this.txttotal.Location = new System.Drawing.Point(695, 533);
            this.txttotal.Name = "txttotal";
            this.txttotal.Size = new System.Drawing.Size(108, 36);
            this.txttotal.TabIndex = 26;
            this.txttotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtrabt
            // 
            this.txtrabt.Location = new System.Drawing.Point(261, 533);
            this.txtrabt.Name = "txtrabt";
            this.txtrabt.Size = new System.Drawing.Size(77, 36);
            this.txtrabt.TabIndex = 147;
            this.txtrabt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // cbxcust
            // 
            this.cbxcust.FormattingEnabled = true;
            this.cbxcust.Location = new System.Drawing.Point(374, 533);
            this.cbxcust.Name = "cbxcust";
            this.cbxcust.Size = new System.Drawing.Size(173, 36);
            this.cbxcust.TabIndex = 148;
            // 
            // nudsader
            // 
            this.nudsader.Location = new System.Drawing.Point(79, 534);
            this.nudsader.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudsader.Name = "nudsader";
            this.nudsader.Size = new System.Drawing.Size(37, 36);
            this.nudsader.TabIndex = 149;
            this.nudsader.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtnew
            // 
            this.txtnew.Location = new System.Drawing.Point(557, 533);
            this.txtnew.Name = "txtnew";
            this.txtnew.Size = new System.Drawing.Size(108, 36);
            this.txtnew.TabIndex = 150;
            this.txtnew.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtkad
            // 
            this.txtkad.Location = new System.Drawing.Point(168, 533);
            this.txtkad.Name = "txtkad";
            this.txtkad.Size = new System.Drawing.Size(77, 36);
            this.txtkad.TabIndex = 176;
            this.txtkad.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnCollectChecks
            // 
            this.btnCollectChecks.Location = new System.Drawing.Point(6, 27);
            this.btnCollectChecks.Name = "btnCollectChecks";
            this.btnCollectChecks.Size = new System.Drawing.Size(207, 33);
            this.btnCollectChecks.TabIndex = 177;
            this.btnCollectChecks.Text = "تحصيل الشيكات الاجلة";
            this.btnCollectChecks.UseVisualStyleBackColor = true;
            this.btnCollectChecks.Click += new System.EventHandler(this.btnCollectChecks_Click);
            // 
            // frm_sarf
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1106, 567);
            this.Controls.Add(this.txtkad);
            this.Controls.Add(this.txtnew);
            this.Controls.Add(this.nudsader);
            this.Controls.Add(this.cbxcust);
            this.Controls.Add(this.txtrabt);
            this.Controls.Add(this.txttotal);
            this.Controls.Add(this.nudcheck);
            this.Controls.Add(this.nud_cash);
            this.Controls.Add(this.simpleButton2);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dtpestehkak);
            this.Controls.Add(this.dgvstore);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtnote);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.dtpdate);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.cbx_sup);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtno);
            this.Controls.Add(this.cbxname);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtId);
            this.Font = new System.Drawing.Font("Noto Kufi Arabic", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_sarf";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "سند صرف";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frm_sarf_FormClosing);
            this.Load += new System.EventHandler(this.frm_sarf_Load);
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvstore)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_cash)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudcheck)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudsader)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbxname;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtno;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.ComboBox cbx_sup;
        private System.Windows.Forms.DateTimePicker dtpdate;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtnote;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btndeleteall;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btndelete;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.DataGridView dgvstore;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpestehkak;
        private DevExpress.XtraEditors.SimpleButton simpleButton2;
        private System.Windows.Forms.NumericUpDown nud_cash;
        private System.Windows.Forms.NumericUpDown nudcheck;
        private System.Windows.Forms.TextBox txttotal;
        private System.Windows.Forms.TextBox txtrabt;
        private System.Windows.Forms.ComboBox cbxcust;
        private System.Windows.Forms.NumericUpDown nudsader;
        private System.Windows.Forms.TextBox txtnew;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column8;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column9;
        private System.Windows.Forms.TextBox txtkad;
        private System.Windows.Forms.Button btnCollectChecks;
    }
}