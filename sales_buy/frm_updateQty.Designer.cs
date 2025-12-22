namespace sales_buy
{
    partial class frm_updateQtyBuy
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_updateQtyBuy));
            this.label4 = new System.Windows.Forms.Label();
            this.txtdiscount = new System.Windows.Forms.TextBox();
            this.cbxunit = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtqty = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtpricetax = new System.Windows.Forms.TextBox();
            this.btnaddmoard = new DevExpress.XtraEditors.SimpleButton();
            this.txtprice = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Teal;
            this.label4.Location = new System.Drawing.Point(42, 24);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(66, 32);
            this.label4.TabIndex = 87;
            this.label4.Text = "الخصم";
            // 
            // txtdiscount
            // 
            this.txtdiscount.Location = new System.Drawing.Point(146, 24);
            this.txtdiscount.Name = "txtdiscount";
            this.txtdiscount.Size = new System.Drawing.Size(193, 38);
            this.txtdiscount.TabIndex = 86;
            this.txtdiscount.Text = "0";
            this.txtdiscount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtdiscount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtdiscount_KeyPress);
            // 
            // cbxunit
            // 
            this.cbxunit.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cbxunit.FormattingEnabled = true;
            this.cbxunit.Location = new System.Drawing.Point(146, 62);
            this.cbxunit.Name = "cbxunit";
            this.cbxunit.Size = new System.Drawing.Size(193, 39);
            this.cbxunit.TabIndex = 104;
            this.cbxunit.SelectionChangeCommitted += new System.EventHandler(this.cbxunit_SelectionChangeCommitted);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Teal;
            this.label1.Location = new System.Drawing.Point(38, 62);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 32);
            this.label1.TabIndex = 105;
            this.label1.Text = "الوحدة";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Teal;
            this.label3.Location = new System.Drawing.Point(42, 179);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 32);
            this.label3.TabIndex = 109;
            this.label3.Text = "الكمية";
            // 
            // txtqty
            // 
            this.txtqty.Location = new System.Drawing.Point(146, 179);
            this.txtqty.Name = "txtqty";
            this.txtqty.Size = new System.Drawing.Size(193, 38);
            this.txtqty.TabIndex = 108;
            this.txtqty.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtqty.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtqty_KeyPress);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.Teal;
            this.label5.Location = new System.Drawing.Point(7, 141);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(163, 32);
            this.label5.TabIndex = 111;
            this.label5.Text = "السعر بعد الضريبة";
            // 
            // txtpricetax
            // 
            this.txtpricetax.Location = new System.Drawing.Point(146, 141);
            this.txtpricetax.Name = "txtpricetax";
            this.txtpricetax.Size = new System.Drawing.Size(193, 38);
            this.txtpricetax.TabIndex = 110;
            this.txtpricetax.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtpricetax.TextChanged += new System.EventHandler(this.txtpricetax_TextChanged);
            this.txtpricetax.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtpricetax_KeyPress);
            // 
            // btnaddmoard
            // 
            this.btnaddmoard.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnaddmoard.Appearance.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.249999F);
            this.btnaddmoard.Appearance.Options.UseBackColor = true;
            this.btnaddmoard.Appearance.Options.UseFont = true;
            this.btnaddmoard.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btnaddmoard.ImageOptions.Image")));
            this.btnaddmoard.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
            this.btnaddmoard.Location = new System.Drawing.Point(146, 217);
            this.btnaddmoard.Name = "btnaddmoard";
            this.btnaddmoard.Size = new System.Drawing.Size(193, 30);
            this.btnaddmoard.TabIndex = 112;
            this.btnaddmoard.Text = "اضغط انتر";
            this.btnaddmoard.Click += new System.EventHandler(this.btnaddmoard_Click);
            // 
            // txtprice
            // 
            this.txtprice.Location = new System.Drawing.Point(146, 101);
            this.txtprice.Name = "txtprice";
            this.txtprice.Size = new System.Drawing.Size(193, 38);
            this.txtprice.TabIndex = 106;
            this.txtprice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtprice.TextChanged += new System.EventHandler(this.txtprice_TextChanged);
            this.txtprice.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtprice_KeyPress);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Teal;
            this.label2.Location = new System.Drawing.Point(5, 101);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(166, 32);
            this.label2.TabIndex = 107;
            this.label2.Text = "السعر قبل الضريبة";
            // 
            // frm_updateQtyBuy
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(348, 266);
            this.Controls.Add(this.btnaddmoard);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtpricetax);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtqty);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtprice);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbxunit);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtdiscount);
            this.Font = new System.Drawing.Font("Noto Kufi Arabic", 9.749999F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_updateQtyBuy";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "شاشة تعديل الكمية";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frm_updateQty_FormClosing);
            this.Load += new System.EventHandler(this.frm_updateQtyBuy_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frm_updateQty_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtdiscount;
        private System.Windows.Forms.ComboBox cbxunit;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtqty;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtpricetax;
        private DevExpress.XtraEditors.SimpleButton btnaddmoard;
        private System.Windows.Forms.TextBox txtprice;
        private System.Windows.Forms.Label label2;
    }
}