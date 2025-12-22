namespace sales_buy
{
    partial class frm_searshItem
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
            this.dgvsearsh = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.txtfind = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvsearsh)).BeginInit();
            this.SuspendLayout();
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
            this.dgvsearsh.Location = new System.Drawing.Point(25, 68);
            this.dgvsearsh.Name = "dgvsearsh";
            this.dgvsearsh.Size = new System.Drawing.Size(392, 299);
            this.dgvsearsh.TabIndex = 28;
            this.dgvsearsh.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvsearsh_CellClick);
            this.dgvsearsh.Enter += new System.EventHandler(this.dgvsearsh_Enter);
            this.dgvsearsh.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvsearsh_KeyDown);
            this.dgvsearsh.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dgvsearsh_KeyPress);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Teal;
            this.label3.Location = new System.Drawing.Point(32, 33);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(85, 25);
            this.label3.TabIndex = 27;
            this.label3.Text = "اسم المادة";
            // 
            // txtfind
            // 
            this.txtfind.Location = new System.Drawing.Point(123, 30);
            this.txtfind.Name = "txtfind";
            this.txtfind.Size = new System.Drawing.Size(252, 32);
            this.txtfind.TabIndex = 29;
            this.txtfind.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // frm_searshItem
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(442, 397);
            this.Controls.Add(this.txtfind);
            this.Controls.Add(this.dgvsearsh);
            this.Controls.Add(this.label3);
            this.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_searshItem";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "بحث الاصناف";
            this.Load += new System.EventHandler(this.frm_searshItem_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvsearsh)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.DataGridView dgvsearsh;
        private System.Windows.Forms.Label label3;
        public System.Windows.Forms.TextBox txtfind;
    }
}