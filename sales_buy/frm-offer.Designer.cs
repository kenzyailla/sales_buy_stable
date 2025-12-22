namespace sales_buy
{
    partial class frm_offer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frm_offer));
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.txtProductName = new System.Windows.Forms.TextBox();
            this.dgvOffer = new System.Windows.Forms.DataGridView();
            this.cbxitem = new System.Windows.Forms.ComboBox();
            this.btndelete = new DevExpress.XtraEditors.SimpleButton();
            this.txttotal = new System.Windows.Forms.TextBox();
            this.dtpdate = new System.Windows.Forms.DateTimePicker();
            this.cmbSavedOffers = new System.Windows.Forms.ComboBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.txtOrigin = new System.Windows.Forms.TextBox();
            this.btnAddItem = new System.Windows.Forms.Button();
            this.btnGenerateHTML = new System.Windows.Forms.Button();
            this.btnShareWhatsApp = new System.Windows.Forms.Button();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnSaveOffer = new System.Windows.Forms.Button();
            this.btnLoadOffer = new System.Windows.Forms.Button();
            this.btnDeleteItem = new System.Windows.Forms.Button();
            this.btnClearAll = new System.Windows.Forms.Button();
            this.cbxmoard = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOffer)).BeginInit();
            this.SuspendLayout();
            // 
            // txtQuantity
            // 
            this.txtQuantity.Location = new System.Drawing.Point(306, 60);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(193, 23);
            this.txtQuantity.TabIndex = 87;
            this.txtQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtProductName
            // 
            this.txtProductName.Location = new System.Drawing.Point(29, 61);
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Size = new System.Drawing.Size(271, 23);
            this.txtProductName.TabIndex = 86;
            this.txtProductName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // dgvOffer
            // 
            this.dgvOffer.AllowUserToAddRows = false;
            this.dgvOffer.AllowUserToDeleteRows = false;
            this.dgvOffer.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOffer.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvOffer.BackgroundColor = System.Drawing.Color.White;
            this.dgvOffer.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOffer.Location = new System.Drawing.Point(12, 128);
            this.dgvOffer.Name = "dgvOffer";
            this.dgvOffer.ReadOnly = true;
            this.dgvOffer.RowTemplate.DefaultCellStyle.ForeColor = System.Drawing.Color.Blue;
            this.dgvOffer.RowTemplate.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.Yellow;
            this.dgvOffer.RowTemplate.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Blue;
            this.dgvOffer.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOffer.Size = new System.Drawing.Size(1047, 440);
            this.dgvOffer.TabIndex = 105;
            // 
            // cbxitem
            // 
            this.cbxitem.FormattingEnabled = true;
            this.cbxitem.Location = new System.Drawing.Point(12, 589);
            this.cbxitem.Name = "cbxitem";
            this.cbxitem.Size = new System.Drawing.Size(201, 24);
            this.cbxitem.TabIndex = 106;
            // 
            // btndelete
            // 
            this.btndelete.Appearance.Font = new System.Drawing.Font("Noto Kufi Arabic", 8.249999F);
            this.btndelete.Appearance.Options.UseFont = true;
            this.btndelete.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("btndelete.ImageOptions.Image")));
            this.btndelete.ImageOptions.ImageToTextAlignment = DevExpress.XtraEditors.ImageAlignToText.RightCenter;
            this.btndelete.Location = new System.Drawing.Point(1009, 34);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(39, 30);
            this.btndelete.TabIndex = 126;
            // 
            // txttotal
            // 
            this.txttotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txttotal.Location = new System.Drawing.Point(954, 574);
            this.txttotal.Name = "txttotal";
            this.txttotal.Size = new System.Drawing.Size(105, 23);
            this.txttotal.TabIndex = 129;
            this.txttotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // dtpdate
            // 
            this.dtpdate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpdate.Location = new System.Drawing.Point(858, 0);
            this.dtpdate.Name = "dtpdate";
            this.dtpdate.Size = new System.Drawing.Size(112, 23);
            this.dtpdate.TabIndex = 130;
            // 
            // cmbSavedOffers
            // 
            this.cmbSavedOffers.FormattingEnabled = true;
            this.cmbSavedOffers.Location = new System.Drawing.Point(491, 579);
            this.cmbSavedOffers.Name = "cmbSavedOffers";
            this.cmbSavedOffers.Size = new System.Drawing.Size(389, 24);
            this.cmbSavedOffers.TabIndex = 131;
            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(505, 60);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(193, 23);
            this.txtPrice.TabIndex = 132;
            this.txtPrice.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtOrigin
            // 
            this.txtOrigin.Location = new System.Drawing.Point(704, 60);
            this.txtOrigin.Name = "txtOrigin";
            this.txtOrigin.Size = new System.Drawing.Size(193, 23);
            this.txtOrigin.TabIndex = 133;
            this.txtOrigin.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnAddItem
            // 
            this.btnAddItem.Location = new System.Drawing.Point(29, 90);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Size = new System.Drawing.Size(132, 23);
            this.btnAddItem.TabIndex = 134;
            this.btnAddItem.Text = "ادخال المادة";
            this.btnAddItem.UseVisualStyleBackColor = true;
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
            // 
            // btnGenerateHTML
            // 
            this.btnGenerateHTML.Location = new System.Drawing.Point(168, 90);
            this.btnGenerateHTML.Name = "btnGenerateHTML";
            this.btnGenerateHTML.Size = new System.Drawing.Size(132, 23);
            this.btnGenerateHTML.TabIndex = 135;
            this.btnGenerateHTML.Text = "انشاء HTML";
            this.btnGenerateHTML.UseVisualStyleBackColor = true;
            this.btnGenerateHTML.Click += new System.EventHandler(this.btnGenerateHTML_Click);
            // 
            // btnShareWhatsApp
            // 
            this.btnShareWhatsApp.Location = new System.Drawing.Point(306, 89);
            this.btnShareWhatsApp.Name = "btnShareWhatsApp";
            this.btnShareWhatsApp.Size = new System.Drawing.Size(132, 23);
            this.btnShareWhatsApp.TabIndex = 136;
            this.btnShareWhatsApp.Text = "مشاركة واتس اب";
            this.btnShareWhatsApp.UseVisualStyleBackColor = true;
            this.btnShareWhatsApp.Click += new System.EventHandler(this.btnShareWhatsApp_Click);
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(443, 579);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(42, 17);
            this.lblTotal.TabIndex = 137;
            this.lblTotal.Text = "label1";
            // 
            // btnSaveOffer
            // 
            this.btnSaveOffer.Location = new System.Drawing.Point(505, 90);
            this.btnSaveOffer.Name = "btnSaveOffer";
            this.btnSaveOffer.Size = new System.Drawing.Size(132, 23);
            this.btnSaveOffer.TabIndex = 138;
            this.btnSaveOffer.Text = "حفظ العرض";
            this.btnSaveOffer.UseVisualStyleBackColor = true;
            this.btnSaveOffer.Click += new System.EventHandler(this.btnSaveOffer_Click);
            // 
            // btnLoadOffer
            // 
            this.btnLoadOffer.Location = new System.Drawing.Point(643, 89);
            this.btnLoadOffer.Name = "btnLoadOffer";
            this.btnLoadOffer.Size = new System.Drawing.Size(132, 23);
            this.btnLoadOffer.TabIndex = 139;
            this.btnLoadOffer.Text = "تحميل العرض";
            this.btnLoadOffer.UseVisualStyleBackColor = true;
            this.btnLoadOffer.Click += new System.EventHandler(this.btnLoadOffer_Click);
            // 
            // btnDeleteItem
            // 
            this.btnDeleteItem.Location = new System.Drawing.Point(781, 89);
            this.btnDeleteItem.Name = "btnDeleteItem";
            this.btnDeleteItem.Size = new System.Drawing.Size(132, 23);
            this.btnDeleteItem.TabIndex = 140;
            this.btnDeleteItem.Text = "حذف عنصر";
            this.btnDeleteItem.UseVisualStyleBackColor = true;
            this.btnDeleteItem.Click += new System.EventHandler(this.btnDeleteItem_Click);
            // 
            // btnClearAll
            // 
            this.btnClearAll.Location = new System.Drawing.Point(919, 89);
            this.btnClearAll.Name = "btnClearAll";
            this.btnClearAll.Size = new System.Drawing.Size(132, 23);
            this.btnClearAll.TabIndex = 141;
            this.btnClearAll.Text = "مسح الكل";
            this.btnClearAll.UseVisualStyleBackColor = true;
            this.btnClearAll.Click += new System.EventHandler(this.btnClearAll_Click);
            // 
            // cbxmoard
            // 
            this.cbxmoard.Font = new System.Drawing.Font("Noto Kufi Arabic", 10.8F);
            this.cbxmoard.FormattingEnabled = true;
            this.cbxmoard.Location = new System.Drawing.Point(29, 12);
            this.cbxmoard.Name = "cbxmoard";
            this.cbxmoard.Size = new System.Drawing.Size(308, 42);
            this.cbxmoard.TabIndex = 142;
            this.cbxmoard.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cbxmoard_KeyDown);
            // 
            // frm_offer
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1066, 670);
            this.Controls.Add(this.cbxmoard);
            this.Controls.Add(this.btnClearAll);
            this.Controls.Add(this.btnDeleteItem);
            this.Controls.Add(this.btnLoadOffer);
            this.Controls.Add(this.btnSaveOffer);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.btnShareWhatsApp);
            this.Controls.Add(this.btnGenerateHTML);
            this.Controls.Add(this.btnAddItem);
            this.Controls.Add(this.txtOrigin);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.cmbSavedOffers);
            this.Controls.Add(this.dtpdate);
            this.Controls.Add(this.txttotal);
            this.Controls.Add(this.btndelete);
            this.Controls.Add(this.cbxitem);
            this.Controls.Add(this.dgvOffer);
            this.Controls.Add(this.txtQuantity);
            this.Controls.Add(this.txtProductName);
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_offer";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frm_offer";
            this.Load += new System.EventHandler(this.frm_offer_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOffer)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtQuantity;
        public System.Windows.Forms.TextBox txtProductName;
        public System.Windows.Forms.DataGridView dgvOffer;
        private System.Windows.Forms.ComboBox cbxitem;
        private DevExpress.XtraEditors.SimpleButton btndelete;
        private System.Windows.Forms.TextBox txttotal;
        private System.Windows.Forms.DateTimePicker dtpdate;
        private System.Windows.Forms.ComboBox cmbSavedOffers;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.TextBox txtOrigin;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.Button btnGenerateHTML;
        private System.Windows.Forms.Button btnShareWhatsApp;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnSaveOffer;
        private System.Windows.Forms.Button btnLoadOffer;
        private System.Windows.Forms.Button btnDeleteItem;
        private System.Windows.Forms.Button btnClearAll;
        public System.Windows.Forms.ComboBox cbxmoard;
    }
}