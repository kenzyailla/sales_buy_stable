namespace sales_buy
{
    partial class frm_mashobatmothufreport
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
            this.txtbarcod = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpto = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dtpangel = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvBuy = new System.Windows.Forms.DataGridView();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.rbton = new System.Windows.Forms.RadioButton();
            this.rbtall = new System.Windows.Forms.RadioButton();
            this.txtsal = new System.Windows.Forms.TextBox();
            this.dgvsalaryy = new System.Windows.Forms.DataGridView();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtkol = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBuy)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvsalaryy)).BeginInit();
            this.SuspendLayout();
            // 
            // txtbarcod
            // 
            this.txtbarcod.Location = new System.Drawing.Point(909, 513);
            this.txtbarcod.Name = "txtbarcod";
            this.txtbarcod.Size = new System.Drawing.Size(131, 35);
            this.txtbarcod.TabIndex = 223;
            this.txtbarcod.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label5.ForeColor = System.Drawing.Color.Blue;
            this.label5.Location = new System.Drawing.Point(731, 516);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(168, 28);
            this.label5.TabIndex = 222;
            this.label5.Text = "اجمالي مسحوبات المواد";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label3.ForeColor = System.Drawing.Color.Blue;
            this.label3.Location = new System.Drawing.Point(33, 625);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 28);
            this.label3.TabIndex = 221;
            this.label3.Text = "مسح";
            this.label3.Visible = false;
            // 
            // dtpto
            // 
            this.dtpto.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpto.Location = new System.Drawing.Point(123, 59);
            this.dtpto.Name = "dtpto";
            this.dtpto.Size = new System.Drawing.Size(155, 35);
            this.dtpto.TabIndex = 218;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label1.ForeColor = System.Drawing.Color.Blue;
            this.label1.Location = new System.Drawing.Point(33, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 28);
            this.label1.TabIndex = 220;
            this.label1.Text = "الى تاريخ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label4.ForeColor = System.Drawing.Color.Blue;
            this.label4.Location = new System.Drawing.Point(33, 21);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(67, 28);
            this.label4.TabIndex = 219;
            this.label4.Text = "من تاريخ";
            // 
            // dtpangel
            // 
            this.dtpangel.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpangel.Location = new System.Drawing.Point(123, 21);
            this.dtpangel.Name = "dtpangel";
            this.dtpangel.Size = new System.Drawing.Size(155, 35);
            this.dtpangel.TabIndex = 217;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Noto Kufi Arabic", 10.2F);
            this.label2.ForeColor = System.Drawing.Color.Blue;
            this.label2.Location = new System.Drawing.Point(465, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(200, 32);
            this.label2.TabIndex = 216;
            this.label2.Text = "تقرير مسحوبات الموظفين";
            // 
            // dgvBuy
            // 
            this.dgvBuy.AllowUserToAddRows = false;
            this.dgvBuy.AllowUserToDeleteRows = false;
            this.dgvBuy.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBuy.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvBuy.BackgroundColor = System.Drawing.Color.White;
            this.dgvBuy.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBuy.Location = new System.Drawing.Point(33, 100);
            this.dgvBuy.Name = "dgvBuy";
            this.dgvBuy.ReadOnly = true;
            this.dgvBuy.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Blue;
            this.dgvBuy.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgvBuy.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Blue;
            this.dgvBuy.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBuy.Size = new System.Drawing.Size(1007, 318);
            this.dgvBuy.TabIndex = 215;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(327, 58);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(549, 36);
            this.comboBox1.TabIndex = 213;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            this.comboBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.comboBox1_KeyDown);
            // 
            // rbton
            // 
            this.rbton.AutoSize = true;
            this.rbton.ForeColor = System.Drawing.Color.Blue;
            this.rbton.Location = new System.Drawing.Point(312, 623);
            this.rbton.Name = "rbton";
            this.rbton.Size = new System.Drawing.Size(117, 32);
            this.rbton.TabIndex = 212;
            this.rbton.Text = "موظف محدد";
            this.rbton.UseVisualStyleBackColor = true;
            this.rbton.Visible = false;
            // 
            // rbtall
            // 
            this.rbtall.AutoSize = true;
            this.rbtall.Checked = true;
            this.rbtall.ForeColor = System.Drawing.Color.Blue;
            this.rbtall.Location = new System.Drawing.Point(186, 629);
            this.rbtall.Name = "rbtall";
            this.rbtall.Size = new System.Drawing.Size(120, 32);
            this.rbtall.TabIndex = 211;
            this.rbtall.TabStop = true;
            this.rbtall.Text = "كل الموظفين";
            this.rbtall.UseVisualStyleBackColor = true;
            this.rbtall.Visible = false;
            // 
            // txtsal
            // 
            this.txtsal.Location = new System.Drawing.Point(909, 554);
            this.txtsal.Name = "txtsal";
            this.txtsal.Size = new System.Drawing.Size(131, 35);
            this.txtsal.TabIndex = 224;
            this.txtsal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // dgvsalaryy
            // 
            this.dgvsalaryy.AllowUserToAddRows = false;
            this.dgvsalaryy.AllowUserToDeleteRows = false;
            this.dgvsalaryy.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvsalaryy.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvsalaryy.BackgroundColor = System.Drawing.Color.White;
            this.dgvsalaryy.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvsalaryy.Location = new System.Drawing.Point(33, 476);
            this.dgvsalaryy.Name = "dgvsalaryy";
            this.dgvsalaryy.ReadOnly = true;
            this.dgvsalaryy.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Blue;
            this.dgvsalaryy.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgvsalaryy.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Blue;
            this.dgvsalaryy.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvsalaryy.Size = new System.Drawing.Size(483, 254);
            this.dgvsalaryy.TabIndex = 225;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label6.ForeColor = System.Drawing.Color.Blue;
            this.label6.Location = new System.Drawing.Point(793, 561);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(106, 28);
            this.label6.TabIndex = 226;
            this.label6.Text = "اجمالي السلف";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Noto Kufi Arabic", 12F);
            this.label7.ForeColor = System.Drawing.Color.Blue;
            this.label7.Location = new System.Drawing.Point(210, 434);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(75, 38);
            this.label7.TabIndex = 227;
            this.label7.Text = "السلف";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label8.ForeColor = System.Drawing.Color.Blue;
            this.label8.Location = new System.Drawing.Point(793, 603);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(104, 28);
            this.label8.TabIndex = 228;
            this.label8.Text = "اجمالي ما اخذ";
            // 
            // txtkol
            // 
            this.txtkol.Location = new System.Drawing.Point(909, 600);
            this.txtkol.Name = "txtkol";
            this.txtkol.Size = new System.Drawing.Size(131, 35);
            this.txtkol.TabIndex = 229;
            this.txtkol.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // frm_mashobatmothufreport
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1145, 758);
            this.Controls.Add(this.txtkol);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.dgvsalaryy);
            this.Controls.Add(this.txtsal);
            this.Controls.Add(this.txtbarcod);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dtpto);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dtpangel);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgvBuy);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.rbton);
            this.Controls.Add(this.rbtall);
            this.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_mashobatmothufreport";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "تقرير مسحوبات الموظفين";
            this.Load += new System.EventHandler(this.frm_mashobatmothufreport_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBuy)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvsalaryy)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtbarcod;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpto;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpangel;
        private System.Windows.Forms.Label label2;
        public System.Windows.Forms.DataGridView dgvBuy;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.RadioButton rbton;
        private System.Windows.Forms.RadioButton rbtall;
        private System.Windows.Forms.TextBox txtsal;
        public System.Windows.Forms.DataGridView dgvsalaryy;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtkol;
    }
}