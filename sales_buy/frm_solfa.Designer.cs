namespace sales_buy
{
    partial class frm_solfa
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
            this.cbxname = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.nudcheck = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpestehkak = new System.Windows.Forms.DateTimePicker();
            this.txt_id = new System.Windows.Forms.TextBox();
            this.txt_debit = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.dtpsolaf = new System.Windows.Forms.DateTimePicker();
            this.label8 = new System.Windows.Forms.Label();
            this.txtperson = new System.Windows.Forms.TextBox();
            this.rbtperson = new System.Windows.Forms.RadioButton();
            this.rbtemployee = new System.Windows.Forms.RadioButton();
            this.txtnots = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtkad = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.nudcheck)).BeginInit();
            this.SuspendLayout();
            // 
            // cbxname
            // 
            this.cbxname.FormattingEnabled = true;
            this.cbxname.Location = new System.Drawing.Point(123, 213);
            this.cbxname.Name = "cbxname";
            this.cbxname.Size = new System.Drawing.Size(232, 33);
            this.cbxname.TabIndex = 201;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label5.ForeColor = System.Drawing.Color.Blue;
            this.label5.Location = new System.Drawing.Point(458, 155);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(47, 27);
            this.label5.TabIndex = 200;
            this.label5.Text = "المبلغ";
            // 
            // btnAdd
            // 
            this.btnAdd.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnAdd.Location = new System.Drawing.Point(224, 346);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(323, 33);
            this.btnAdd.TabIndex = 199;
            this.btnAdd.Text = "اضافة";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // nudcheck
            // 
            this.nudcheck.Location = new System.Drawing.Point(540, 153);
            this.nudcheck.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudcheck.Name = "nudcheck";
            this.nudcheck.Size = new System.Drawing.Size(178, 32);
            this.nudcheck.TabIndex = 197;
            this.nudcheck.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label1.ForeColor = System.Drawing.Color.Blue;
            this.label1.Location = new System.Drawing.Point(458, 194);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 27);
            this.label1.TabIndex = 198;
            this.label1.Text = "ملاحظات";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label2.ForeColor = System.Drawing.Color.Blue;
            this.label2.Location = new System.Drawing.Point(417, 120);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(106, 27);
            this.label2.TabIndex = 196;
            this.label2.Text = "تاريخ الاستحقاق";
            // 
            // dtpestehkak
            // 
            this.dtpestehkak.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpestehkak.Location = new System.Drawing.Point(540, 115);
            this.dtpestehkak.Name = "dtpestehkak";
            this.dtpestehkak.Size = new System.Drawing.Size(178, 32);
            this.dtpestehkak.TabIndex = 195;
            // 
            // txt_id
            // 
            this.txt_id.Location = new System.Drawing.Point(123, 81);
            this.txt_id.Name = "txt_id";
            this.txt_id.ReadOnly = true;
            this.txt_id.Size = new System.Drawing.Size(138, 32);
            this.txt_id.TabIndex = 193;
            this.txt_id.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_debit
            // 
            this.txt_debit.Location = new System.Drawing.Point(123, 251);
            this.txt_debit.Name = "txt_debit";
            this.txt_debit.Size = new System.Drawing.Size(232, 32);
            this.txt_debit.TabIndex = 194;
            this.txt_debit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label6.ForeColor = System.Drawing.Color.Blue;
            this.label6.Location = new System.Drawing.Point(17, 254);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(78, 27);
            this.label6.TabIndex = 205;
            this.label6.Text = "اسم الدائن";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label3.ForeColor = System.Drawing.Color.Blue;
            this.label3.Location = new System.Drawing.Point(16, 84);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(82, 27);
            this.label3.TabIndex = 203;
            this.label3.Text = "رقم العملية";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label4.ForeColor = System.Drawing.Color.Blue;
            this.label4.Location = new System.Drawing.Point(17, 216);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 27);
            this.label4.TabIndex = 204;
            this.label4.Text = "اختر موظف";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label7.ForeColor = System.Drawing.Color.Blue;
            this.label7.Location = new System.Drawing.Point(438, 81);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(85, 27);
            this.label7.TabIndex = 207;
            this.label7.Text = "تاريخ السلف";
            // 
            // dtpsolaf
            // 
            this.dtpsolaf.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpsolaf.Location = new System.Drawing.Point(540, 77);
            this.dtpsolaf.Name = "dtpsolaf";
            this.dtpsolaf.Size = new System.Drawing.Size(178, 32);
            this.dtpsolaf.TabIndex = 206;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label8.ForeColor = System.Drawing.Color.Blue;
            this.label8.Location = new System.Drawing.Point(16, 174);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(89, 27);
            this.label8.TabIndex = 209;
            this.label8.Text = "اسم الشخص";
            // 
            // txtperson
            // 
            this.txtperson.Location = new System.Drawing.Point(123, 171);
            this.txtperson.Name = "txtperson";
            this.txtperson.Size = new System.Drawing.Size(178, 32);
            this.txtperson.TabIndex = 208;
            this.txtperson.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // rbtperson
            // 
            this.rbtperson.AutoSize = true;
            this.rbtperson.Checked = true;
            this.rbtperson.ForeColor = System.Drawing.Color.Blue;
            this.rbtperson.Location = new System.Drawing.Point(63, 120);
            this.rbtperson.Name = "rbtperson";
            this.rbtperson.Size = new System.Drawing.Size(102, 31);
            this.rbtperson.TabIndex = 210;
            this.rbtperson.TabStop = true;
            this.rbtperson.Text = "شخص عادي";
            this.rbtperson.UseVisualStyleBackColor = true;
            this.rbtperson.CheckedChanged += new System.EventHandler(this.rbtperson_CheckedChanged);
            // 
            // rbtemployee
            // 
            this.rbtemployee.AutoSize = true;
            this.rbtemployee.ForeColor = System.Drawing.Color.Blue;
            this.rbtemployee.Location = new System.Drawing.Point(190, 120);
            this.rbtemployee.Name = "rbtemployee";
            this.rbtemployee.Size = new System.Drawing.Size(71, 31);
            this.rbtemployee.TabIndex = 211;
            this.rbtemployee.Text = "موظف";
            this.rbtemployee.UseVisualStyleBackColor = true;
            this.rbtemployee.CheckedChanged += new System.EventHandler(this.rbtemployee_CheckedChanged);
            // 
            // txtnots
            // 
            this.txtnots.Location = new System.Drawing.Point(540, 191);
            this.txtnots.Multiline = true;
            this.txtnots.Name = "txtnots";
            this.txtnots.Size = new System.Drawing.Size(178, 131);
            this.txtnots.TabIndex = 212;
            this.txtnots.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Noto Kufi Arabic", 10.86792F);
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label9.Location = new System.Drawing.Point(312, 9);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(77, 31);
            this.label9.TabIndex = 213;
            this.label9.Text = "السلفيات";
            // 
            // txtkad
            // 
            this.txtkad.Location = new System.Drawing.Point(30, 346);
            this.txtkad.Name = "txtkad";
            this.txtkad.ReadOnly = true;
            this.txtkad.Size = new System.Drawing.Size(65, 32);
            this.txtkad.TabIndex = 214;
            this.txtkad.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // frm_solfa
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(738, 402);
            this.Controls.Add(this.txtkad);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtnots);
            this.Controls.Add(this.rbtemployee);
            this.Controls.Add(this.rbtperson);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtperson);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.dtpsolaf);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cbxname);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.nudcheck);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dtpestehkak);
            this.Controls.Add(this.txt_id);
            this.Controls.Add(this.txt_debit);
            this.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_solfa";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "السفيات";
            this.Load += new System.EventHandler(this.frm_solfa_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudcheck)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ComboBox cbxname;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.NumericUpDown nudcheck;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpestehkak;
        private System.Windows.Forms.TextBox txt_id;
        private System.Windows.Forms.TextBox txt_debit;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DateTimePicker dtpsolaf;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtperson;
        private System.Windows.Forms.RadioButton rbtperson;
        private System.Windows.Forms.RadioButton rbtemployee;
        private System.Windows.Forms.TextBox txtnots;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtkad;
    }
}