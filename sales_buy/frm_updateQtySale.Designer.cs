namespace sales_buy
{
    partial class frm_updateQtySale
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_updateQtySale));
            this.btnaddmoard = new DevExpress.XtraEditors.SimpleButton();
            this.label3 = new System.Windows.Forms.Label();
            this.txtqty = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtprice = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cbxunit = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtdiscount = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btnaddmoard
            // 
            this.btnaddmoard.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnaddmoard.Appearance.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.249999F);
            this.btnaddmoard.Appearance.Options.UseBackColor = true;
            this.btnaddmoard.Appearance.Options.UseFont = true;
            this.btnaddmoard.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnaddmoard.ImageOptions.Image")));
            this.btnaddmoard.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
            this.btnaddmoard.Location = new System.Drawing.Point(12, 179);
            this.btnaddmoard.Name = "btnaddmoard";
            this.btnaddmoard.Size = new System.Drawing.Size(328, 30);
            this.btnaddmoard.TabIndex = 123;
            this.btnaddmoard.Text = "اضغط انتر";
            this.btnaddmoard.Click += new System.EventHandler(this.btnaddmoard_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Teal;
            this.label3.Location = new System.Drawing.Point(43, 127);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(60, 28);
            this.label3.TabIndex = 120;
            this.label3.Text = "الكمية";
            // 
            // txtqty
            // 
            this.txtqty.Location = new System.Drawing.Point(147, 127);
            this.txtqty.Name = "txtqty";
            this.txtqty.Size = new System.Drawing.Size(193, 33);
            this.txtqty.TabIndex = 119;
            this.txtqty.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Teal;
            this.label2.Location = new System.Drawing.Point(6, 77);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(147, 28);
            this.label2.TabIndex = 118;
            this.label2.Text = "السعر قبل الضريبة";
            // 
            // txtprice
            // 
            this.txtprice.Location = new System.Drawing.Point(147, 77);
            this.txtprice.Name = "txtprice";
            this.txtprice.Size = new System.Drawing.Size(193, 33);
            this.txtprice.TabIndex = 117;
            this.txtprice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtprice.TextChanged += new System.EventHandler(this.txtprice_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Teal;
            this.label1.Location = new System.Drawing.Point(39, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 28);
            this.label1.TabIndex = 116;
            this.label1.Text = "الوحدة";
            // 
            // cbxunit
            // 
            this.cbxunit.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cbxunit.FormattingEnabled = true;
            this.cbxunit.Location = new System.Drawing.Point(147, 38);
            this.cbxunit.Name = "cbxunit";
            this.cbxunit.Size = new System.Drawing.Size(193, 33);
            this.cbxunit.TabIndex = 115;
            this.cbxunit.SelectionChangeCommitted += new System.EventHandler(this.cbxunit_SelectionChangeCommitted);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Teal;
            this.label4.Location = new System.Drawing.Point(43, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(58, 28);
            this.label4.TabIndex = 114;
            this.label4.Text = "الخصم";
            // 
            // txtdiscount
            // 
            this.txtdiscount.Location = new System.Drawing.Point(147, 0);
            this.txtdiscount.Name = "txtdiscount";
            this.txtdiscount.Size = new System.Drawing.Size(193, 33);
            this.txtdiscount.TabIndex = 113;
            this.txtdiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // frm_updateQtySale
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(367, 240);
            this.Controls.Add(this.btnaddmoard);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtqty);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtprice);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbxunit);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtdiscount);
            this.Font = new System.Drawing.Font("Noto Kufi Arabic", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_updateQtySale";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "شاشة تعديل الكمية للبيع";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frm_updateQtySale_FormClosing);
            this.Load += new System.EventHandler(this.frm_updateQtySale_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frm_updateQtySale_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton btnaddmoard;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtqty;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbxunit;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtdiscount;
        public System.Windows.Forms.TextBox txtprice;
    }
}