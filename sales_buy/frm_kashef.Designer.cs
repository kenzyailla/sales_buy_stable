namespace sales_buy
{
    partial class frm_kashef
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_kashef));
            this.dtpdate = new System.Windows.Forms.DateTimePicker();
            this.txtraseed = new System.Windows.Forms.TextBox();
            this.cbxmoard = new System.Windows.Forms.ComboBox();
            this.dtpto = new System.Windows.Forms.DateTimePicker();
            this.dgvBuy = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtdadn = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtmadeen = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.simpleButton1 = new DevExpress.XtraEditors.SimpleButton();
            this.btnPrint = new DevExpress.XtraEditors.SimpleButton();
            this.dtpbefore = new System.Windows.Forms.DateTimePicker();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBuy)).BeginInit();
            this.SuspendLayout();
            // 
            // dtpdate
            // 
            this.dtpdate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpdate.Location = new System.Drawing.Point(136, 56);
            this.dtpdate.Name = "dtpdate";
            this.dtpdate.Size = new System.Drawing.Size(120, 38);
            this.dtpdate.TabIndex = 89;
            this.dtpdate.ValueChanged += new System.EventHandler(this.dtpdate_ValueChanged);
            // 
            // txtraseed
            // 
            this.txtraseed.Location = new System.Drawing.Point(857, 654);
            this.txtraseed.Name = "txtraseed";
            this.txtraseed.Size = new System.Drawing.Size(112, 38);
            this.txtraseed.TabIndex = 90;
            this.txtraseed.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // cbxmoard
            // 
            this.cbxmoard.FormattingEnabled = true;
            this.cbxmoard.Location = new System.Drawing.Point(498, 56);
            this.cbxmoard.Name = "cbxmoard";
            this.cbxmoard.Size = new System.Drawing.Size(319, 42);
            this.cbxmoard.TabIndex = 103;
            this.cbxmoard.SelectedIndexChanged += new System.EventHandler(this.cbxmoard_SelectedIndexChanged);
            this.cbxmoard.SelectionChangeCommitted += new System.EventHandler(this.cbxmoard_SelectionChangeCommitted);
            this.cbxmoard.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cbxmoard_KeyDown);
            // 
            // dtpto
            // 
            this.dtpto.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpto.Location = new System.Drawing.Point(363, 56);
            this.dtpto.Name = "dtpto";
            this.dtpto.Size = new System.Drawing.Size(129, 38);
            this.dtpto.TabIndex = 105;
            // 
            // dgvBuy
            // 
            this.dgvBuy.AllowUserToAddRows = false;
            this.dgvBuy.AllowUserToDeleteRows = false;
            this.dgvBuy.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBuy.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvBuy.BackgroundColor = System.Drawing.Color.White;
            this.dgvBuy.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBuy.Location = new System.Drawing.Point(32, 95);
            this.dgvBuy.Name = "dgvBuy";
            this.dgvBuy.ReadOnly = true;
            this.dgvBuy.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Blue;
            this.dgvBuy.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgvBuy.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Blue;
            this.dgvBuy.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBuy.Size = new System.Drawing.Size(935, 539);
            this.dgvBuy.TabIndex = 106;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Noto Kufi Arabic", 9F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Teal;
            this.label3.Location = new System.Drawing.Point(262, 60);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(105, 33);
            this.label3.TabIndex = 109;
            this.label3.Text = "نهاية الفترة";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Noto Kufi Arabic", 9F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Teal;
            this.label1.Location = new System.Drawing.Point(34, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 33);
            this.label1.TabIndex = 110;
            this.label1.Text = "بداية الفترة";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Teal;
            this.label2.Location = new System.Drawing.Point(787, 654);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 37);
            this.label2.TabIndex = 111;
            this.label2.Text = "الرصيد";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Teal;
            this.label4.Location = new System.Drawing.Point(504, 657);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(113, 37);
            this.label4.TabIndex = 113;
            this.label4.Text = "مجموع دائن";
            // 
            // txtdadn
            // 
            this.txtdadn.Location = new System.Drawing.Point(617, 654);
            this.txtdadn.Name = "txtdadn";
            this.txtdadn.Size = new System.Drawing.Size(112, 38);
            this.txtdadn.TabIndex = 112;
            this.txtdadn.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.Teal;
            this.label5.Location = new System.Drawing.Point(251, 654);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(119, 37);
            this.label5.TabIndex = 115;
            this.label5.Text = "مجموع مدين";
            // 
            // txtmadeen
            // 
            this.txtmadeen.Location = new System.Drawing.Point(376, 654);
            this.txtmadeen.Name = "txtmadeen";
            this.txtmadeen.Size = new System.Drawing.Size(112, 38);
            this.txtmadeen.TabIndex = 114;
            this.txtmadeen.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Noto Kufi Arabic", 10.18868F);
            this.label6.ForeColor = System.Drawing.Color.Blue;
            this.label6.Location = new System.Drawing.Point(320, -7);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(237, 37);
            this.label6.TabIndex = 116;
            this.label6.Text = "كشف حساب في فترة محددة";
            // 
            // simpleButton1
            // 
            this.simpleButton1.Appearance.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.249999F);
            this.simpleButton1.Appearance.ForeColor = System.Drawing.Color.Red;
            this.simpleButton1.Appearance.Options.UseFont = true;
            this.simpleButton1.Appearance.Options.UseForeColor = true;
            this.simpleButton1.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.simpleButton1.Location = new System.Drawing.Point(823, 59);
            this.simpleButton1.Name = "simpleButton1";
            this.simpleButton1.Size = new System.Drawing.Size(144, 30);
            this.simpleButton1.TabIndex = 142;
            this.simpleButton1.Text = "ادخل جزء من اسم";
            // 
            // btnPrint
            // 
            this.btnPrint.Appearance.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.249999F);
            this.btnPrint.Appearance.Options.UseFont = true;
            this.btnPrint.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnPrint.ImageOptions.Image")));
            this.btnPrint.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
            this.btnPrint.Location = new System.Drawing.Point(32, 654);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(142, 30);
            this.btnPrint.TabIndex = 143;
            this.btnPrint.Text = "طباعة التقرير";
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // dtpbefore
            // 
            this.dtpbefore.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpbefore.Location = new System.Drawing.Point(542, 12);
            this.dtpbefore.Name = "dtpbefore";
            this.dtpbefore.Size = new System.Drawing.Size(100, 38);
            this.dtpbefore.TabIndex = 144;
            this.dtpbefore.Visible = false;
            this.dtpbefore.ValueChanged += new System.EventHandler(this.dtpbefore_ValueChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Noto Kufi Arabic", 9F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.Red;
            this.label7.Location = new System.Drawing.Point(883, 20);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(63, 33);
            this.label7.TabIndex = 146;
            this.label7.Text = "............";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Noto Kufi Arabic", 9F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.Red;
            this.label8.Location = new System.Drawing.Point(793, 20);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(98, 33);
            this.label8.TabIndex = 147;
            this.label8.Text = "رصيد سابق";
            // 
            // frm_kashef
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1077, 720);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.dtpbefore);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.simpleButton1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtmadeen);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtdadn);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvBuy);
            this.Controls.Add(this.dtpto);
            this.Controls.Add(this.cbxmoard);
            this.Controls.Add(this.txtraseed);
            this.Controls.Add(this.dtpdate);
            this.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_kashef";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "كشف حساب";
            this.Load += new System.EventHandler(this.frm_kashef_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBuy)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtpdate;
        private System.Windows.Forms.TextBox txtraseed;
        private System.Windows.Forms.ComboBox cbxmoard;
        private System.Windows.Forms.DateTimePicker dtpto;
        public System.Windows.Forms.DataGridView dgvBuy;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtdadn;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtmadeen;
        private System.Windows.Forms.Label label6;
        private DevExpress.XtraEditors.SimpleButton simpleButton1;
        private DevExpress.XtraEditors.SimpleButton btnPrint;
        private System.Windows.Forms.DateTimePicker dtpbefore;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
    }
}