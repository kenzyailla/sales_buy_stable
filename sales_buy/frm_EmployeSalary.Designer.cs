namespace sales_buy
{
    partial class frm_EmployeSalary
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.cbxname = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.dtpreminder = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpestehkak = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.txt_CustAdrrese = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_ID = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txt_CustName = new System.Windows.Forms.TextBox();
            this.txtSalaryAmount = new System.Windows.Forms.TextBox();
            this.txt_Notes = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.txtkad = new System.Windows.Forms.TextBox();
            this.dgvMashobat = new System.Windows.Forms.DataGridView();
            this.lblTotal = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMashobat)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dtpTo);
            this.groupBox1.Controls.Add(this.dtpFrom);
            this.groupBox1.Controls.Add(this.cbxname);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.dtpreminder);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.dtpestehkak);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txt_CustAdrrese);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txt_ID);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txt_CustName);
            this.groupBox1.Controls.Add(this.txtSalaryAmount);
            this.groupBox1.Controls.Add(this.txt_Notes);
            this.groupBox1.ForeColor = System.Drawing.Color.Red;
            this.groupBox1.Location = new System.Drawing.Point(12, 88);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox1.Size = new System.Drawing.Size(765, 268);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "بيانات رواتب الموظفين";
            // 
            // dtpTo
            // 
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(111, 217);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(178, 35);
            this.dtpTo.TabIndex = 203;
            // 
            // dtpFrom
            // 
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(312, 217);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(178, 35);
            this.dtpFrom.TabIndex = 193;
            // 
            // cbxname
            // 
            this.cbxname.FormattingEnabled = true;
            this.cbxname.Location = new System.Drawing.Point(25, 27);
            this.cbxname.Name = "cbxname";
            this.cbxname.Size = new System.Drawing.Size(178, 36);
            this.cbxname.TabIndex = 192;
            this.cbxname.SelectionChangeCommitted += new System.EventHandler(this.cbxname_SelectionChangeCommitted);
            this.cbxname.SelectedValueChanged += new System.EventHandler(this.cbxname_SelectedValueChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label8.ForeColor = System.Drawing.Color.Blue;
            this.label8.Location = new System.Drawing.Point(223, 30);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(94, 28);
            this.label8.TabIndex = 191;
            this.label8.Text = "اختر الموظف";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label7.ForeColor = System.Drawing.Color.Blue;
            this.label7.Location = new System.Drawing.Point(223, 106);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(117, 28);
            this.label7.TabIndex = 189;
            this.label7.Text = "تاريخ الاستحقاق";
            // 
            // dtpreminder
            // 
            this.dtpreminder.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpreminder.Location = new System.Drawing.Point(25, 104);
            this.dtpreminder.Name = "dtpreminder";
            this.dtpreminder.Size = new System.Drawing.Size(178, 35);
            this.dtpreminder.TabIndex = 188;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.label2.ForeColor = System.Drawing.Color.Blue;
            this.label2.Location = new System.Drawing.Point(223, 68);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(117, 28);
            this.label2.TabIndex = 187;
            this.label2.Text = "تاريخ اذن الصرف";
            // 
            // dtpestehkak
            // 
            this.dtpestehkak.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpestehkak.Location = new System.Drawing.Point(25, 66);
            this.dtpestehkak.Name = "dtpestehkak";
            this.dtpestehkak.Size = new System.Drawing.Size(178, 35);
            this.dtpestehkak.TabIndex = 186;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.Blue;
            this.label6.Location = new System.Drawing.Point(631, 66);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(88, 28);
            this.label6.TabIndex = 2;
            this.label6.Text = "المرتب كامل";
            // 
            // txt_CustAdrrese
            // 
            this.txt_CustAdrrese.Location = new System.Drawing.Point(384, 104);
            this.txt_CustAdrrese.Name = "txt_CustAdrrese";
            this.txt_CustAdrrese.ReadOnly = true;
            this.txt_CustAdrrese.Size = new System.Drawing.Size(241, 35);
            this.txt_CustAdrrese.TabIndex = 0;
            this.txt_CustAdrrese.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.Blue;
            this.label3.Location = new System.Drawing.Point(631, 104);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(144, 28);
            this.label3.TabIndex = 1;
            this.label3.Text = "المسحوبات و السلف";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.Blue;
            this.label4.Location = new System.Drawing.Point(633, 143);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(98, 28);
            this.label4.TabIndex = 1;
            this.label4.Text = "صافي المرتب";
            // 
            // txt_ID
            // 
            this.txt_ID.Location = new System.Drawing.Point(384, 30);
            this.txt_ID.Name = "txt_ID";
            this.txt_ID.ReadOnly = true;
            this.txt_ID.Size = new System.Drawing.Size(241, 35);
            this.txt_ID.TabIndex = 0;
            this.txt_ID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.Blue;
            this.label5.Location = new System.Drawing.Point(223, 146);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(71, 28);
            this.label5.TabIndex = 1;
            this.label5.Text = "ملاحظات";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Blue;
            this.label1.Location = new System.Drawing.Point(631, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 28);
            this.label1.TabIndex = 1;
            this.label1.Text = "رقم العملية";
            // 
            // txt_CustName
            // 
            this.txt_CustName.Location = new System.Drawing.Point(384, 66);
            this.txt_CustName.Name = "txt_CustName";
            this.txt_CustName.ReadOnly = true;
            this.txt_CustName.Size = new System.Drawing.Size(241, 35);
            this.txt_CustName.TabIndex = 0;
            this.txt_CustName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtSalaryAmount
            // 
            this.txtSalaryAmount.Location = new System.Drawing.Point(384, 140);
            this.txtSalaryAmount.Name = "txtSalaryAmount";
            this.txtSalaryAmount.ReadOnly = true;
            this.txtSalaryAmount.Size = new System.Drawing.Size(241, 35);
            this.txtSalaryAmount.TabIndex = 0;
            this.txtSalaryAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Notes
            // 
            this.txt_Notes.Location = new System.Drawing.Point(25, 143);
            this.txt_Notes.Multiline = true;
            this.txt_Notes.Name = "txt_Notes";
            this.txt_Notes.Size = new System.Drawing.Size(178, 40);
            this.txt_Notes.TabIndex = 0;
            this.txt_Notes.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnAdd
            // 
            this.btnAdd.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnAdd.Location = new System.Drawing.Point(261, 710);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(323, 33);
            this.btnAdd.TabIndex = 200;
            this.btnAdd.Text = "اتمام العملية";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // txtkad
            // 
            this.txtkad.Location = new System.Drawing.Point(12, 708);
            this.txtkad.Name = "txtkad";
            this.txtkad.ReadOnly = true;
            this.txtkad.Size = new System.Drawing.Size(65, 35);
            this.txtkad.TabIndex = 193;
            this.txtkad.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // dgvMashobat
            // 
            this.dgvMashobat.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMashobat.Location = new System.Drawing.Point(12, 362);
            this.dgvMashobat.Name = "dgvMashobat";
            this.dgvMashobat.RowTemplate.Height = 24;
            this.dgvMashobat.Size = new System.Drawing.Size(765, 340);
            this.dgvMashobat.TabIndex = 201;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(705, 710);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(0, 28);
            this.lblTotal.TabIndex = 202;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(590, 710);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(187, 35);
            this.textBox1.TabIndex = 203;
            // 
            // frm_EmployeSalary
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(809, 755);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.dgvMashobat);
            this.Controls.Add(this.txtkad);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.830189F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_EmployeSalary";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "صرف رواتب الموظفين";
            this.Load += new System.EventHandler(this.frm_EmployeSalary_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMashobat)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txt_CustAdrrese;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txt_ID;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txt_CustName;
        private System.Windows.Forms.TextBox txtSalaryAmount;
        private System.Windows.Forms.TextBox txt_Notes;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DateTimePicker dtpreminder;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpestehkak;
        private System.Windows.Forms.ComboBox cbxname;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.TextBox txtkad;
        private System.Windows.Forms.DataGridView dgvMashobat;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.TextBox textBox1;
    }
}