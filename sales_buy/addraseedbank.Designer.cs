namespace sales_buy
{
    partial class frm_addraseedbank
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
            this.btnAdd = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.txtname = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.dtpdate = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.nudcheck = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpestehkak = new System.Windows.Forms.DateTimePicker();
            this.label8 = new System.Windows.Forms.Label();
            this.txtno = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtbankname = new System.Windows.Forms.TextBox();
            this.txtkad = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.nudcheck)).BeginInit();
            this.SuspendLayout();
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(24, 352);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(323, 33);
            this.btnAdd.TabIndex = 181;
            this.btnAdd.Text = "اضافة";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.Teal;
            this.label5.Location = new System.Drawing.Point(16, 296);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(96, 28);
            this.label5.TabIndex = 178;
            this.label5.Text = "اسم المودع";
            // 
            // txtname
            // 
            this.txtname.Location = new System.Drawing.Point(172, 295);
            this.txtname.Name = "txtname";
            this.txtname.Size = new System.Drawing.Size(175, 33);
            this.txtname.TabIndex = 177;
            this.txtname.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.Teal;
            this.label6.Location = new System.Drawing.Point(40, 135);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(59, 28);
            this.label6.TabIndex = 176;
            this.label6.Text = "التاريخ";
            // 
            // dtpdate
            // 
            this.dtpdate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpdate.Location = new System.Drawing.Point(172, 130);
            this.dtpdate.Name = "dtpdate";
            this.dtpdate.Size = new System.Drawing.Size(175, 33);
            this.dtpdate.TabIndex = 175;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Red;
            this.label4.Location = new System.Drawing.Point(222, 6);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(90, 28);
            this.label4.TabIndex = 174;
            this.label4.Text = ".............";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Teal;
            this.label3.Location = new System.Drawing.Point(7, 6);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(144, 28);
            this.label3.TabIndex = 173;
            this.label3.Text = "رصيد البنك الحالي";
            // 
            // nudcheck
            // 
            this.nudcheck.Location = new System.Drawing.Point(172, 82);
            this.nudcheck.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudcheck.Name = "nudcheck";
            this.nudcheck.Size = new System.Drawing.Size(175, 33);
            this.nudcheck.TabIndex = 171;
            this.nudcheck.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Teal;
            this.label1.Location = new System.Drawing.Point(11, 86);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(147, 28);
            this.label1.TabIndex = 172;
            this.label1.Text = "قيمة الشيك الوارد";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Teal;
            this.label2.Location = new System.Drawing.Point(19, 174);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(132, 28);
            this.label2.TabIndex = 183;
            this.label2.Text = "تاريخ الاستحقاق";
            // 
            // dtpestehkak
            // 
            this.dtpestehkak.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpestehkak.Location = new System.Drawing.Point(172, 169);
            this.dtpestehkak.Name = "dtpestehkak";
            this.dtpestehkak.Size = new System.Drawing.Size(175, 33);
            this.dtpestehkak.TabIndex = 182;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.Teal;
            this.label8.Location = new System.Drawing.Point(19, 208);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(91, 28);
            this.label8.TabIndex = 185;
            this.label8.Text = "رقم الشيك";
            // 
            // txtno
            // 
            this.txtno.Location = new System.Drawing.Point(172, 208);
            this.txtno.Name = "txtno";
            this.txtno.Size = new System.Drawing.Size(175, 33);
            this.txtno.TabIndex = 184;
            this.txtno.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.Teal;
            this.label10.Location = new System.Drawing.Point(16, 248);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(84, 28);
            this.label10.TabIndex = 189;
            this.label10.Text = "اسم البنك";
            // 
            // txtbankname
            // 
            this.txtbankname.Location = new System.Drawing.Point(172, 247);
            this.txtbankname.Name = "txtbankname";
            this.txtbankname.Size = new System.Drawing.Size(175, 33);
            this.txtbankname.TabIndex = 188;
            this.txtbankname.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtkad
            // 
            this.txtkad.Location = new System.Drawing.Point(353, 352);
            this.txtkad.Name = "txtkad";
            this.txtkad.Size = new System.Drawing.Size(74, 33);
            this.txtkad.TabIndex = 190;
            this.txtkad.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // frm_addraseedbank
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(431, 424);
            this.Controls.Add(this.txtkad);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txtbankname);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtno);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dtpestehkak);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtname);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.dtpdate);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.nudcheck);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Noto Kufi Arabic", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.Name = "frm_addraseedbank";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "اضافة رصيد بنك";
            this.Load += new System.EventHandler(this.frm_addraseedbank_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudcheck)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtname;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DateTimePicker dtpdate;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudcheck;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpestehkak;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtno;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtbankname;
        private System.Windows.Forms.TextBox txtkad;
    }
}