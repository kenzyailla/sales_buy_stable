namespace sales_buy
{
    partial class frm_Qty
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
            this.dgv16 = new System.Windows.Forms.DataGridView();
            this.txtbarcod = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbxsup = new System.Windows.Forms.ComboBox();
            this.dgvDetails = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgv16)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv16
            // 
            this.dgv16.AllowUserToAddRows = false;
            this.dgv16.AllowUserToDeleteRows = false;
            this.dgv16.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv16.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgv16.BackgroundColor = System.Drawing.Color.White;
            this.dgv16.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv16.Location = new System.Drawing.Point(71, 84);
            this.dgv16.Name = "dgv16";
            this.dgv16.ReadOnly = true;
            this.dgv16.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Blue;
            this.dgv16.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgv16.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Blue;
            this.dgv16.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv16.Size = new System.Drawing.Size(1163, 394);
            this.dgv16.TabIndex = 135;
            this.dgv16.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv16_CellClick);
            // 
            // txtbarcod
            // 
            this.txtbarcod.Location = new System.Drawing.Point(475, 23);
            this.txtbarcod.Name = "txtbarcod";
            this.txtbarcod.Size = new System.Drawing.Size(544, 40);
            this.txtbarcod.TabIndex = 140;
            this.txtbarcod.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtbarcod.TextChanged += new System.EventHandler(this.txtbarcod_TextChanged);
            this.txtbarcod.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtbarcod_KeyDown);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Noto Kufi Arabic", 10.2F);
            this.label2.ForeColor = System.Drawing.Color.Blue;
            this.label2.Location = new System.Drawing.Point(372, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 37);
            this.label2.TabIndex = 139;
            this.label2.Text = "اختر مادة";
            // 
            // cbxsup
            // 
            this.cbxsup.FormattingEnabled = true;
            this.cbxsup.Location = new System.Drawing.Point(71, 23);
            this.cbxsup.Name = "cbxsup";
            this.cbxsup.Size = new System.Drawing.Size(241, 45);
            this.cbxsup.TabIndex = 141;
            // 
            // dgvDetails
            // 
            this.dgvDetails.AllowUserToAddRows = false;
            this.dgvDetails.AllowUserToDeleteRows = false;
            this.dgvDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetails.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvDetails.BackgroundColor = System.Drawing.Color.White;
            this.dgvDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetails.Location = new System.Drawing.Point(71, 484);
            this.dgvDetails.Name = "dgvDetails";
            this.dgvDetails.ReadOnly = true;
            this.dgvDetails.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Blue;
            this.dgvDetails.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgvDetails.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Blue;
            this.dgvDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetails.Size = new System.Drawing.Size(1163, 241);
            this.dgvDetails.TabIndex = 142;
            // 
            // frm_Qty
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1255, 757);
            this.Controls.Add(this.dgvDetails);
            this.Controls.Add(this.cbxsup);
            this.Controls.Add(this.txtbarcod);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgv16);
            this.Font = new System.Drawing.Font("Noto Kufi Arabic Medium", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_Qty";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frm_Qty";
            this.Load += new System.EventHandler(this.frm_Qty_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv16)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetails)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.DataGridView dgv16;
        private System.Windows.Forms.TextBox txtbarcod;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbxsup;
        public System.Windows.Forms.DataGridView dgvDetails;
    }
}