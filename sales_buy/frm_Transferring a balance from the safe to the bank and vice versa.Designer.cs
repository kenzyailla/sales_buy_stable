namespace sales_buy
{
    partial class frm_Transferring_a_balance_from_the_safe_to_the_bank_and_vice_versa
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
            this.label3 = new System.Windows.Forms.Label();
            this.cbxgroup = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.rbtnstock = new System.Windows.Forms.RadioButton();
            this.rbtnbank = new System.Windows.Forms.RadioButton();
            this.label8 = new System.Windows.Forms.Label();
            this.dtpdate = new System.Windows.Forms.DateTimePicker();
            this.label7 = new System.Windows.Forms.Label();
            this.nudprice = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.txtbarcode = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtkad = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.nudprice)).BeginInit();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label3.Location = new System.Drawing.Point(20, 28);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(78, 28);
            this.label3.TabIndex = 79;
            this.label3.Text = "اختر خزنة";
            // 
            // cbxgroup
            // 
            this.cbxgroup.FormattingEnabled = true;
            this.cbxgroup.Location = new System.Drawing.Point(120, 26);
            this.cbxgroup.Name = "cbxgroup";
            this.cbxgroup.Size = new System.Drawing.Size(276, 33);
            this.cbxgroup.TabIndex = 78;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label1.Location = new System.Drawing.Point(20, 70);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(151, 28);
            this.label1.TabIndex = 81;
            this.label1.Text = "رصيد الخزنة الحالي";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label2.Location = new System.Drawing.Point(20, 109);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(144, 28);
            this.label2.TabIndex = 83;
            this.label2.Text = "رصيد البنك الحالي";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Location = new System.Drawing.Point(196, 70);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(42, 28);
            this.label4.TabIndex = 84;
            this.label4.Text = ".....";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.Red;
            this.label5.Location = new System.Drawing.Point(196, 109);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(42, 28);
            this.label5.TabIndex = 85;
            this.label5.Text = ".....";
            // 
            // rbtnstock
            // 
            this.rbtnstock.AutoSize = true;
            this.rbtnstock.Checked = true;
            this.rbtnstock.Location = new System.Drawing.Point(25, 161);
            this.rbtnstock.Name = "rbtnstock";
            this.rbtnstock.Size = new System.Drawing.Size(163, 31);
            this.rbtnstock.TabIndex = 86;
            this.rbtnstock.TabStop = true;
            this.rbtnstock.Text = "تحويل من الخزنة للبنك";
            this.rbtnstock.UseVisualStyleBackColor = true;
            // 
            // rbtnbank
            // 
            this.rbtnbank.AutoSize = true;
            this.rbtnbank.Location = new System.Drawing.Point(233, 161);
            this.rbtnbank.Name = "rbtnbank";
            this.rbtnbank.Size = new System.Drawing.Size(163, 31);
            this.rbtnbank.TabIndex = 87;
            this.rbtnbank.Text = "تحويل من البنك للخزنة";
            this.rbtnbank.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label8.Location = new System.Drawing.Point(20, 241);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(109, 28);
            this.label8.TabIndex = 201;
            this.label8.Text = "تاريخ التحويل";
            // 
            // dtpdate
            // 
            this.dtpdate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpdate.Location = new System.Drawing.Point(216, 236);
            this.dtpdate.Name = "dtpdate";
            this.dtpdate.Size = new System.Drawing.Size(180, 32);
            this.dtpdate.TabIndex = 200;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label7.Location = new System.Drawing.Point(20, 195);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(157, 28);
            this.label7.TabIndex = 199;
            this.label7.Text = "المبلغ المراد تحويله";
            // 
            // nudprice
            // 
            this.nudprice.DecimalPlaces = 2;
            this.nudprice.Location = new System.Drawing.Point(216, 191);
            this.nudprice.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudprice.Name = "nudprice";
            this.nudprice.Size = new System.Drawing.Size(180, 32);
            this.nudprice.TabIndex = 198;
            this.nudprice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label9.Location = new System.Drawing.Point(20, 281);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(225, 28);
            this.label9.TabIndex = 203;
            this.label9.Text = "الشخص المسؤول عن التحويل";
            // 
            // txtbarcode
            // 
            this.txtbarcode.Location = new System.Drawing.Point(251, 279);
            this.txtbarcode.Name = "txtbarcode";
            this.txtbarcode.Size = new System.Drawing.Size(145, 32);
            this.txtbarcode.TabIndex = 202;
            this.txtbarcode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(193, 336);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(203, 33);
            this.btnAdd.TabIndex = 204;
            this.btnAdd.Text = "اتمام عملية التحويل";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // txtkad
            // 
            this.txtkad.Location = new System.Drawing.Point(31, 336);
            this.txtkad.Name = "txtkad";
            this.txtkad.Size = new System.Drawing.Size(67, 32);
            this.txtkad.TabIndex = 205;
            this.txtkad.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // frm_Transferring_a_balance_from_the_safe_to_the_bank_and_vice_versa
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(430, 398);
            this.Controls.Add(this.txtkad);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtbarcode);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.dtpdate);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.nudprice);
            this.Controls.Add(this.rbtnbank);
            this.Controls.Add(this.rbtnstock);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cbxgroup);
            this.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_Transferring_a_balance_from_the_safe_to_the_bank_and_vice_versa";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frm_Transferring_a_balance_from_the_safe_to_the_bank_and_vice_versa";
            this.Load += new System.EventHandler(this.frm_Transferring_a_balance_from_the_safe_to_the_bank_and_vice_versa_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudprice)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cbxgroup;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.RadioButton rbtnstock;
        private System.Windows.Forms.RadioButton rbtnbank;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DateTimePicker dtpdate;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown nudprice;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtbarcode;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.TextBox txtkad;
    }
}