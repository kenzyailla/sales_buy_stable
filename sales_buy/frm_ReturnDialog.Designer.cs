namespace sales_buy
{
    partial class frm_ReturnDialog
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            this.gridInvoice = new System.Windows.Forms.DataGridView();
            this.seq = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Order_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InvoiceReference = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InvDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.OrginalOrderID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Kol_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SubTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TaxAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Total = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnClose = new System.Windows.Forms.Button();
            this.txtFiter = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridInvoice)).BeginInit();
            this.SuspendLayout();
            // 
            // gridInvoice
            // 
            this.gridInvoice.AllowUserToAddRows = false;
            this.gridInvoice.AllowUserToDeleteRows = false;
            this.gridInvoice.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.gridInvoice.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridInvoice.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.gridInvoice.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridInvoice.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(146)))), ((int)(((byte)(169)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Cairo SemiBold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(146)))), ((int)(((byte)(169)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(146)))), ((int)(((byte)(169)))));
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridInvoice.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gridInvoice.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridInvoice.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.seq,
            this.Order_ID,
            this.InvoiceReference,
            this.InvDate,
            this.OrginalOrderID,
            this.Kol_Name,
            this.SubTotal,
            this.TaxAmount,
            this.Total});
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Tahoma", 8F);
            dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.Color.LightBlue;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridInvoice.DefaultCellStyle = dataGridViewCellStyle11;
            this.gridInvoice.EnableHeadersVisualStyles = false;
            this.gridInvoice.Location = new System.Drawing.Point(16, 43);
            this.gridInvoice.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gridInvoice.Name = "gridInvoice";
            this.gridInvoice.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Tahoma", 14F);
            dataGridViewCellStyle12.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridInvoice.RowHeadersDefaultCellStyle = dataGridViewCellStyle12;
            this.gridInvoice.RowHeadersVisible = false;
            this.gridInvoice.RowHeadersWidth = 40;
            this.gridInvoice.RowTemplate.Height = 30;
            this.gridInvoice.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridInvoice.Size = new System.Drawing.Size(1239, 518);
            this.gridInvoice.TabIndex = 3;
            // 
            // seq
            // 
            this.seq.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.seq.DataPropertyName = "seq";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 10F);
            this.seq.DefaultCellStyle = dataGridViewCellStyle2;
            this.seq.Frozen = true;
            this.seq.HeaderText = "#";
            this.seq.MinimumWidth = 30;
            this.seq.Name = "seq";
            this.seq.ReadOnly = true;
            this.seq.Width = 30;
            // 
            // Order_ID
            // 
            this.Order_ID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Order_ID.DataPropertyName = "Order_ID";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 10F);
            this.Order_ID.DefaultCellStyle = dataGridViewCellStyle3;
            this.Order_ID.HeaderText = "رقم المرتجع";
            this.Order_ID.MinimumWidth = 100;
            this.Order_ID.Name = "Order_ID";
            this.Order_ID.ReadOnly = true;
            // 
            // InvoiceReference
            // 
            this.InvoiceReference.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.InvoiceReference.DataPropertyName = "InvoiceReference";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Tahoma", 10F);
            this.InvoiceReference.DefaultCellStyle = dataGridViewCellStyle4;
            this.InvoiceReference.HeaderText = "الرقم المرجعي";
            this.InvoiceReference.MinimumWidth = 100;
            this.InvoiceReference.Name = "InvoiceReference";
            this.InvoiceReference.ReadOnly = true;
            this.InvoiceReference.Width = 120;
            // 
            // InvDate
            // 
            this.InvDate.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.InvDate.DataPropertyName = "InvDate";
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Tahoma", 10F);
            this.InvDate.DefaultCellStyle = dataGridViewCellStyle5;
            this.InvDate.HeaderText = "التاريخ";
            this.InvDate.Name = "InvDate";
            this.InvDate.Width = 90;
            // 
            // OrginalOrderID
            // 
            this.OrginalOrderID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.OrginalOrderID.DataPropertyName = "OrginalOrderID";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Tahoma", 10F);
            this.OrginalOrderID.DefaultCellStyle = dataGridViewCellStyle6;
            this.OrginalOrderID.HeaderText = "فاتورة المبيعات";
            this.OrginalOrderID.MinimumWidth = 100;
            this.OrginalOrderID.Name = "OrginalOrderID";
            this.OrginalOrderID.Width = 120;
            // 
            // Kol_Name
            // 
            this.Kol_Name.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Kol_Name.DataPropertyName = "Kol_Name";
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Tahoma", 10F);
            this.Kol_Name.DefaultCellStyle = dataGridViewCellStyle7;
            this.Kol_Name.HeaderText = "العميل";
            this.Kol_Name.MinimumWidth = 90;
            this.Kol_Name.Name = "Kol_Name";
            this.Kol_Name.ReadOnly = true;
            // 
            // SubTotal
            // 
            this.SubTotal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.SubTotal.DataPropertyName = "SubTotal";
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Tahoma", 10F);
            dataGridViewCellStyle8.Format = "N3";
            dataGridViewCellStyle8.NullValue = "NULL";
            this.SubTotal.DefaultCellStyle = dataGridViewCellStyle8;
            this.SubTotal.HeaderText = "قبل الضريبة";
            this.SubTotal.MinimumWidth = 80;
            this.SubTotal.Name = "SubTotal";
            this.SubTotal.Width = 110;
            // 
            // TaxAmount
            // 
            this.TaxAmount.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.TaxAmount.DataPropertyName = "TaxAmount";
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Tahoma", 10F);
            dataGridViewCellStyle9.Format = "N3";
            dataGridViewCellStyle9.NullValue = "NULL";
            this.TaxAmount.DefaultCellStyle = dataGridViewCellStyle9;
            this.TaxAmount.HeaderText = "قيمة الضريبة";
            this.TaxAmount.MinimumWidth = 80;
            this.TaxAmount.Name = "TaxAmount";
            this.TaxAmount.Width = 110;
            // 
            // Total
            // 
            this.Total.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Total.DataPropertyName = "Total";
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Tahoma", 10F);
            dataGridViewCellStyle10.Format = "N3";
            dataGridViewCellStyle10.NullValue = "NULL";
            this.Total.DefaultCellStyle = dataGridViewCellStyle10;
            this.Total.HeaderText = "المجموع";
            this.Total.MinimumWidth = 80;
            this.Total.Name = "Total";
            this.Total.ReadOnly = true;
            this.Total.Width = 90;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.LightSalmon;
            this.btnClose.Font = new System.Drawing.Font("Tahoma", 12F);
            this.btnClose.Location = new System.Drawing.Point(479, 566);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(231, 50);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "اغلاق";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // txtFiter
            // 
            this.txtFiter.BackColor = System.Drawing.Color.OldLace;
            this.txtFiter.Font = new System.Drawing.Font("Tahoma", 11F);
            this.txtFiter.Location = new System.Drawing.Point(745, 5);
            this.txtFiter.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtFiter.Name = "txtFiter";
            this.txtFiter.Size = new System.Drawing.Size(451, 30);
            this.txtFiter.TabIndex = 8;
            this.txtFiter.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtFiter.TextChanged += new System.EventHandler(this.txtFiter_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 12F);
            this.label1.Location = new System.Drawing.Point(1200, 9);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 24);
            this.label1.TabIndex = 9;
            this.label1.Text = "بحث";
            // 
            // frm_ReturnDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1271, 622);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtFiter);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.gridInvoice);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_ReturnDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "قائمة مرتجع المبيعات";
            this.Load += new System.EventHandler(this.frm_ReturnDialog_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gridInvoice)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView gridInvoice;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.DataGridViewTextBoxColumn seq;
        private System.Windows.Forms.DataGridViewTextBoxColumn Order_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn InvoiceReference;
        private System.Windows.Forms.DataGridViewTextBoxColumn InvDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn OrginalOrderID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Kol_Name;
        private System.Windows.Forms.DataGridViewTextBoxColumn SubTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn TaxAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn Total;
        private System.Windows.Forms.TextBox txtFiter;
        private System.Windows.Forms.Label label1;
    }
}