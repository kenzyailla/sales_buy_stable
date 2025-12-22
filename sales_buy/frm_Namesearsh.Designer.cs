namespace sales_buy
{
    partial class frm_Namesearsh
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
            this.label3 = new System.Windows.Forms.Label();
            this.txt_searsh = new System.Windows.Forms.TextBox();
            this.dgvsearsh = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvsearsh)).BeginInit();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Teal;
            this.label3.Location = new System.Drawing.Point(42, 29);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(49, 25);
            this.label3.TabIndex = 24;
            this.label3.Text = "الاسم";
            // 
            // txt_searsh
            // 
            this.txt_searsh.Location = new System.Drawing.Point(110, 26);
            this.txt_searsh.Name = "txt_searsh";
            this.txt_searsh.Size = new System.Drawing.Size(294, 32);
            this.txt_searsh.TabIndex = 23;
            this.txt_searsh.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_searsh.TextChanged += new System.EventHandler(this.txt_searsh_TextChanged);
            this.txt_searsh.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvsearsh_KeyDown);
            // 
            // dgvsearsh
            // 
            this.dgvsearsh.AllowUserToAddRows = false;
            this.dgvsearsh.AllowUserToOrderColumns = true;
            this.dgvsearsh.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvsearsh.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvsearsh.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvsearsh.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvsearsh.Location = new System.Drawing.Point(12, 64);
            this.dgvsearsh.Name = "dgvsearsh";
            this.dgvsearsh.Size = new System.Drawing.Size(392, 299);
            this.dgvsearsh.TabIndex = 25;
            this.dgvsearsh.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvsearsh_CellClick);
            this.dgvsearsh.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvsearsh_KeyDown);
            // 
            // frm_Namesearsh
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(442, 397);
            this.Controls.Add(this.dgvsearsh);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txt_searsh);
            this.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_Namesearsh";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "نموذج بحث الاسماء";
            this.Load += new System.EventHandler(this.frm_Namesearsh_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvsearsh)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label3;
        public System.Windows.Forms.TextBox txt_searsh;
        public System.Windows.Forms.DataGridView dgvsearsh;
    }
}