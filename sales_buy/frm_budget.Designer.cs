namespace sales_buy
{
    partial class frm_budget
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_budget));
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dtpto = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dtpangel = new System.Windows.Forms.DateTimePicker();
            this.dgvBudget = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dtpToo = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.cmbRevenue = new System.Windows.Forms.ComboBox();
            this.cmbExpense = new System.Windows.Forms.ComboBox();
            this.nudAmount = new System.Windows.Forms.NumericUpDown();
            this.btnShowReport = new DevExpress.XtraEditors.SimpleButton();
            this.btnAddIncome = new System.Windows.Forms.Button();
            this.btnAddSpending = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.lblTotalRevenue = new System.Windows.Forms.TextBox();
            this.lblTotalExpenses = new System.Windows.Forms.TextBox();
            this.lblNetIncome = new System.Windows.Forms.TextBox();
            this.btnTestData = new System.Windows.Forms.Button();
            this.btnFinancialAnalysis = new System.Windows.Forms.Button();
            this.lblGrossProfit = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblLiabilities = new System.Windows.Forms.Label();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBudget)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAmount)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label2.ForeColor = System.Drawing.Color.Red;
            this.label2.Location = new System.Drawing.Point(65, -9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(105, 28);
            this.label2.TabIndex = 166;
            this.label2.Text = "ميزان المراجعة";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dtpto);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.dtpangel);
            this.groupBox2.ForeColor = System.Drawing.Color.Red;
            this.groupBox2.Location = new System.Drawing.Point(24, -37);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox2.Size = new System.Drawing.Size(770, 10);
            this.groupBox2.TabIndex = 159;
            this.groupBox2.TabStop = false;
            // 
            // dtpto
            // 
            this.dtpto.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpto.Location = new System.Drawing.Point(325, 20);
            this.dtpto.Name = "dtpto";
            this.dtpto.Size = new System.Drawing.Size(132, 36);
            this.dtpto.TabIndex = 129;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(471, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 28);
            this.label1.TabIndex = 131;
            this.label1.Text = "الى تاريخ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label4.Location = new System.Drawing.Point(661, 20);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 28);
            this.label4.TabIndex = 130;
            this.label4.Text = "من تاريخ";
            // 
            // dtpangel
            // 
            this.dtpangel.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpangel.Location = new System.Drawing.Point(548, 20);
            this.dtpangel.Name = "dtpangel";
            this.dtpangel.Size = new System.Drawing.Size(108, 36);
            this.dtpangel.TabIndex = 128;
            // 
            // dgvBudget
            // 
            this.dgvBudget.AllowUserToAddRows = false;
            this.dgvBudget.AllowUserToDeleteRows = false;
            this.dgvBudget.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBudget.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvBudget.BackgroundColor = System.Drawing.Color.White;
            this.dgvBudget.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBudget.Location = new System.Drawing.Point(70, 161);
            this.dgvBudget.Name = "dgvBudget";
            this.dgvBudget.ReadOnly = true;
            this.dgvBudget.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Blue;
            this.dgvBudget.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgvBudget.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Blue;
            this.dgvBudget.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBudget.Size = new System.Drawing.Size(1139, 417);
            this.dgvBudget.TabIndex = 158;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dtpToo);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.dtpFrom);
            this.groupBox1.ForeColor = System.Drawing.Color.Red;
            this.groupBox1.Location = new System.Drawing.Point(71, 26);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox1.Size = new System.Drawing.Size(461, 71);
            this.groupBox1.TabIndex = 167;
            this.groupBox1.TabStop = false;
            // 
            // dtpToo
            // 
            this.dtpToo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpToo.Location = new System.Drawing.Point(26, 20);
            this.dtpToo.Name = "dtpToo";
            this.dtpToo.Size = new System.Drawing.Size(132, 36);
            this.dtpToo.TabIndex = 129;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label3.Location = new System.Drawing.Point(172, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(71, 28);
            this.label3.TabIndex = 131;
            this.label3.Text = "الى تاريخ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.label7.Location = new System.Drawing.Point(362, 20);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(67, 28);
            this.label7.TabIndex = 130;
            this.label7.Text = "من تاريخ";
            // 
            // dtpFrom
            // 
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(249, 20);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(108, 36);
            this.dtpFrom.TabIndex = 128;
            // 
            // cmbRevenue
            // 
            this.cmbRevenue.FormattingEnabled = true;
            this.cmbRevenue.Location = new System.Drawing.Point(578, 46);
            this.cmbRevenue.Name = "cmbRevenue";
            this.cmbRevenue.Size = new System.Drawing.Size(208, 36);
            this.cmbRevenue.TabIndex = 168;
            // 
            // cmbExpense
            // 
            this.cmbExpense.FormattingEnabled = true;
            this.cmbExpense.Location = new System.Drawing.Point(792, 46);
            this.cmbExpense.Name = "cmbExpense";
            this.cmbExpense.Size = new System.Drawing.Size(218, 36);
            this.cmbExpense.TabIndex = 169;
            // 
            // nudAmount
            // 
            this.nudAmount.Location = new System.Drawing.Point(1016, 46);
            this.nudAmount.Name = "nudAmount";
            this.nudAmount.Size = new System.Drawing.Size(194, 36);
            this.nudAmount.TabIndex = 170;
            // 
            // btnShowReport
            // 
            this.btnShowReport.Appearance.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.249999F);
            this.btnShowReport.Appearance.ForeColor = System.Drawing.Color.Red;
            this.btnShowReport.Appearance.Options.UseFont = true;
            this.btnShowReport.Appearance.Options.UseForeColor = true;
            this.btnShowReport.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnShowReport.ImageOptions.Image")));
            this.btnShowReport.Location = new System.Drawing.Point(71, 103);
            this.btnShowReport.Name = "btnShowReport";
            this.btnShowReport.Size = new System.Drawing.Size(184, 37);
            this.btnShowReport.TabIndex = 171;
            this.btnShowReport.Text = "عرض التقرير";
            this.btnShowReport.Click += new System.EventHandler(this.btnShowReport_Click);
            // 
            // btnAddIncome
            // 
            this.btnAddIncome.BackColor = System.Drawing.Color.White;
            this.btnAddIncome.Location = new System.Drawing.Point(257, 103);
            this.btnAddIncome.Name = "btnAddIncome";
            this.btnAddIncome.Size = new System.Drawing.Size(144, 37);
            this.btnAddIncome.TabIndex = 172;
            this.btnAddIncome.Text = "إيرادات";
            this.btnAddIncome.UseVisualStyleBackColor = false;
            this.btnAddIncome.Click += new System.EventHandler(this.btnAddIncome_Click);
            // 
            // btnAddSpending
            // 
            this.btnAddSpending.BackColor = System.Drawing.Color.White;
            this.btnAddSpending.Location = new System.Drawing.Point(407, 103);
            this.btnAddSpending.Name = "btnAddSpending";
            this.btnAddSpending.Size = new System.Drawing.Size(144, 37);
            this.btnAddSpending.TabIndex = 173;
            this.btnAddSpending.Text = "مصروفات";
            this.btnAddSpending.UseVisualStyleBackColor = false;
            this.btnAddSpending.Click += new System.EventHandler(this.btnAddSpending_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(860, 103);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(144, 37);
            this.btnClose.TabIndex = 174;
            this.btnClose.Text = "اغلاق";
            this.btnClose.UseVisualStyleBackColor = false;
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.White;
            this.btnPrint.Location = new System.Drawing.Point(560, 103);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(144, 37);
            this.btnPrint.TabIndex = 175;
            this.btnPrint.Text = "طباعة";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnExport
            // 
            this.btnExport.BackColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(710, 103);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(144, 37);
            this.btnExport.TabIndex = 176;
            this.btnExport.Text = "تصدير";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // lblTotalRevenue
            // 
            this.lblTotalRevenue.Location = new System.Drawing.Point(169, 628);
            this.lblTotalRevenue.Name = "lblTotalRevenue";
            this.lblTotalRevenue.Size = new System.Drawing.Size(272, 36);
            this.lblTotalRevenue.TabIndex = 177;
            // 
            // lblTotalExpenses
            // 
            this.lblTotalExpenses.Location = new System.Drawing.Point(479, 628);
            this.lblTotalExpenses.Name = "lblTotalExpenses";
            this.lblTotalExpenses.Size = new System.Drawing.Size(279, 36);
            this.lblTotalExpenses.TabIndex = 178;
            // 
            // lblNetIncome
            // 
            this.lblNetIncome.Location = new System.Drawing.Point(843, 628);
            this.lblNetIncome.Name = "lblNetIncome";
            this.lblNetIncome.Size = new System.Drawing.Size(282, 36);
            this.lblNetIncome.TabIndex = 179;
            // 
            // btnTestData
            // 
            this.btnTestData.BackColor = System.Drawing.Color.White;
            this.btnTestData.Location = new System.Drawing.Point(1112, 103);
            this.btnTestData.Name = "btnTestData";
            this.btnTestData.Size = new System.Drawing.Size(42, 37);
            this.btnTestData.TabIndex = 180;
            this.btnTestData.UseVisualStyleBackColor = false;
            this.btnTestData.Click += new System.EventHandler(this.btnTestData_Click_1);
            // 
            // btnFinancialAnalysis
            // 
            this.btnFinancialAnalysis.BackColor = System.Drawing.Color.White;
            this.btnFinancialAnalysis.Location = new System.Drawing.Point(1160, 103);
            this.btnFinancialAnalysis.Name = "btnFinancialAnalysis";
            this.btnFinancialAnalysis.Size = new System.Drawing.Size(49, 37);
            this.btnFinancialAnalysis.TabIndex = 181;
            this.btnFinancialAnalysis.UseVisualStyleBackColor = false;
            this.btnFinancialAnalysis.Click += new System.EventHandler(this.btnFinancialAnalysis_Click_1);
            // 
            // lblGrossProfit
            // 
            this.lblGrossProfit.AutoSize = true;
            this.lblGrossProfit.Location = new System.Drawing.Point(176, 585);
            this.lblGrossProfit.Name = "lblGrossProfit";
            this.lblGrossProfit.Size = new System.Drawing.Size(0, 28);
            this.lblGrossProfit.TabIndex = 182;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(334, 595);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(0, 28);
            this.label5.TabIndex = 183;
            // 
            // lblLiabilities
            // 
            this.lblLiabilities.AutoSize = true;
            this.lblLiabilities.Location = new System.Drawing.Point(579, 595);
            this.lblLiabilities.Name = "lblLiabilities";
            this.lblLiabilities.Size = new System.Drawing.Size(0, 28);
            this.lblLiabilities.TabIndex = 184;
            // 
            // frm_budget
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1443, 727);
            this.Controls.Add(this.lblLiabilities);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblGrossProfit);
            this.Controls.Add(this.btnFinancialAnalysis);
            this.Controls.Add(this.btnTestData);
            this.Controls.Add(this.lblNetIncome);
            this.Controls.Add(this.lblTotalExpenses);
            this.Controls.Add(this.lblTotalRevenue);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnAddSpending);
            this.Controls.Add(this.btnAddIncome);
            this.Controls.Add(this.btnShowReport);
            this.Controls.Add(this.nudAmount);
            this.Controls.Add(this.cmbExpense);
            this.Controls.Add(this.cmbRevenue);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.dgvBudget);
            this.Font = new System.Drawing.Font("Noto Kufi Arabic", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_budget";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "الميزانية";
            this.Load += new System.EventHandler(this.frm_budget_Load);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBudget)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAmount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DateTimePicker dtpto;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpangel;
        public System.Windows.Forms.DataGridView dgvBudget;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DateTimePicker dtpToo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.ComboBox cmbRevenue;
        private System.Windows.Forms.ComboBox cmbExpense;
        private System.Windows.Forms.NumericUpDown nudAmount;
        private DevExpress.XtraEditors.SimpleButton btnShowReport;
        private System.Windows.Forms.Button btnAddIncome;
        private System.Windows.Forms.Button btnAddSpending;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.TextBox lblTotalRevenue;
        private System.Windows.Forms.TextBox lblTotalExpenses;
        private System.Windows.Forms.TextBox lblNetIncome;
        private System.Windows.Forms.Button btnTestData;
        private System.Windows.Forms.Button btnFinancialAnalysis;
        private System.Windows.Forms.Label lblGrossProfit;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblLiabilities;
    }
}