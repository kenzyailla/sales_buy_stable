namespace sales_buy
{
    partial class frm_PayBuy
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_PayBuy));
            this.label4 = new System.Windows.Forms.Label();
            this.txtmatlob = new System.Windows.Forms.TextBox();
            this.btnsave = new DevExpress.XtraEditors.SimpleButton();
            this.btnregoh = new DevExpress.XtraEditors.SimpleButton();
            this.label7 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Teal;
            this.label4.Location = new System.Drawing.Point(52, 37);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(110, 25);
            this.label4.TabIndex = 89;
            this.label4.Text = "المبلغ المطلوب";
            // 
            // txtmatlob
            // 
            this.txtmatlob.Location = new System.Drawing.Point(168, 37);
            this.txtmatlob.Name = "txtmatlob";
            this.txtmatlob.Size = new System.Drawing.Size(259, 32);
            this.txtmatlob.TabIndex = 88;
            this.txtmatlob.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnsave
            // 
            this.btnsave.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnsave.Appearance.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.249999F);
            this.btnsave.Appearance.Options.UseBackColor = true;
            this.btnsave.Appearance.Options.UseFont = true;
            this.btnsave.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnaddmoard.ImageOptions.Image")));
            this.btnsave.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
            this.btnsave.Location = new System.Drawing.Point(57, 86);
            this.btnsave.Name = "btnsave";
            this.btnsave.Size = new System.Drawing.Size(259, 30);
            this.btnsave.TabIndex = 113;
            this.btnsave.Text = "للحفظ وطباعة الفاتورة";
            this.btnsave.Click += new System.EventHandler(this.btnsave_Click);
            // 
            // btnregoh
            // 
            this.btnregoh.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnregoh.Appearance.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.249999F);
            this.btnregoh.Appearance.Options.UseBackColor = true;
            this.btnregoh.Appearance.Options.UseFont = true;
            this.btnregoh.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.btnregoh.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
            this.btnregoh.Location = new System.Drawing.Point(334, 86);
            this.btnregoh.Name = "btnregoh";
            this.btnregoh.Size = new System.Drawing.Size(92, 30);
            this.btnregoh.TabIndex = 114;
            this.btnregoh.Text = "رجوع";
            this.btnregoh.Click += new System.EventHandler(this.btnregoh_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.Red;
            this.label7.Location = new System.Drawing.Point(363, 129);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(39, 25);
            this.label7.TabIndex = 115;
            this.label7.Text = "F12";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(142, 129);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 25);
            this.label1.TabIndex = 116;
            this.label1.Text = "enter";
            // 
            // frm_PayBuy
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(438, 163);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.btnregoh);
            this.Controls.Add(this.btnsave);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtmatlob);
            this.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_PayBuy";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frm_PayBuy";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frm_PayBuy_FormClosing);
            this.Load += new System.EventHandler(this.frm_PayBuy_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frm_PayBuy_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtmatlob;
        private DevExpress.XtraEditors.SimpleButton btnsave;
        private DevExpress.XtraEditors.SimpleButton btnregoh;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label1;
    }
}