namespace DVLD_PresentationLayer.Licenses
{
    partial class frmReplacementForDamagedOrLostLicenses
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.gbIssuereason = new System.Windows.Forms.GroupBox();
            this.rbLost = new System.Windows.Forms.RadioButton();
            this.rbDamaged = new System.Windows.Forms.RadioButton();
            this.llShowNewLicenseInfo = new System.Windows.Forms.LinkLabel();
            this.llShowLicenseHistory = new System.Windows.Forms.LinkLabel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnIssuereplacement = new System.Windows.Forms.Button();
            this.ctrlApplicationInfoForLicenseReplacement1 = new DVLD_PresentationLayer.Licenses.ctrlApplicationInfoForLicenseReplacement();
            this.ctrlDriverLicenseInfoWithFilter1 = new DVLD_PresentationLayer.Licenses.ctrlDriverLicenseInfoWithFilter();
            this.gbIssuereason.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.Red;
            this.lblTitle.Location = new System.Drawing.Point(6, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1018, 59);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "Replacement For Damaged License";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gbIssuereason
            // 
            this.gbIssuereason.Controls.Add(this.rbLost);
            this.gbIssuereason.Controls.Add(this.rbDamaged);
            this.gbIssuereason.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbIssuereason.Location = new System.Drawing.Point(580, 82);
            this.gbIssuereason.Name = "gbIssuereason";
            this.gbIssuereason.Size = new System.Drawing.Size(450, 89);
            this.gbIssuereason.TabIndex = 3;
            this.gbIssuereason.TabStop = false;
            this.gbIssuereason.Text = "Replacement For";
            // 
            // rbLost
            // 
            this.rbLost.AutoSize = true;
            this.rbLost.Location = new System.Drawing.Point(39, 59);
            this.rbLost.Name = "rbLost";
            this.rbLost.Size = new System.Drawing.Size(127, 24);
            this.rbLost.TabIndex = 1;
            this.rbLost.Text = "Lost License";
            this.rbLost.UseVisualStyleBackColor = true;
            this.rbLost.CheckedChanged += new System.EventHandler(this.rbDamaged_CheckedChanged);
            // 
            // rbDamaged
            // 
            this.rbDamaged.AutoSize = true;
            this.rbDamaged.Checked = true;
            this.rbDamaged.Location = new System.Drawing.Point(39, 29);
            this.rbDamaged.Name = "rbDamaged";
            this.rbDamaged.Size = new System.Drawing.Size(166, 24);
            this.rbDamaged.TabIndex = 0;
            this.rbDamaged.TabStop = true;
            this.rbDamaged.Text = "Damaged License";
            this.rbDamaged.UseVisualStyleBackColor = true;
            this.rbDamaged.CheckedChanged += new System.EventHandler(this.rbDamaged_CheckedChanged);
            // 
            // llShowNewLicenseInfo
            // 
            this.llShowNewLicenseInfo.AutoSize = true;
            this.llShowNewLicenseInfo.Enabled = false;
            this.llShowNewLicenseInfo.Location = new System.Drawing.Point(212, 699);
            this.llShowNewLicenseInfo.Name = "llShowNewLicenseInfo";
            this.llShowNewLicenseInfo.Size = new System.Drawing.Size(144, 16);
            this.llShowNewLicenseInfo.TabIndex = 11;
            this.llShowNewLicenseInfo.TabStop = true;
            this.llShowNewLicenseInfo.Text = "Show New License Info";
            this.llShowNewLicenseInfo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llShowNewLicenseInfo_LinkClicked);
            // 
            // llShowLicenseHistory
            // 
            this.llShowLicenseHistory.AutoSize = true;
            this.llShowLicenseHistory.Enabled = false;
            this.llShowLicenseHistory.Location = new System.Drawing.Point(36, 699);
            this.llShowLicenseHistory.Name = "llShowLicenseHistory";
            this.llShowLicenseHistory.Size = new System.Drawing.Size(142, 16);
            this.llShowLicenseHistory.TabIndex = 10;
            this.llShowLicenseHistory.TabStop = true;
            this.llShowLicenseHistory.Text = "Show Licenses History";
            this.llShowLicenseHistory.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llShowLicenseHistory_LinkClicked);
            // 
            // btnClose
            // 
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = global::DVLD_PresentationLayer.Properties.Resources.Close_32;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(805, 671);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(224, 44);
            this.btnClose.TabIndex = 13;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnIssuereplacement
            // 
            this.btnIssuereplacement.Enabled = false;
            this.btnIssuereplacement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIssuereplacement.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIssuereplacement.Image = global::DVLD_PresentationLayer.Properties.Resources.Renew_Driving_License_32;
            this.btnIssuereplacement.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnIssuereplacement.Location = new System.Drawing.Point(590, 671);
            this.btnIssuereplacement.Name = "btnIssuereplacement";
            this.btnIssuereplacement.Size = new System.Drawing.Size(209, 44);
            this.btnIssuereplacement.TabIndex = 12;
            this.btnIssuereplacement.Text = "Issue Replacement";
            this.btnIssuereplacement.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnIssuereplacement.UseVisualStyleBackColor = true;
            this.btnIssuereplacement.Click += new System.EventHandler(this.btnIssuereplacement_Click);
            // 
            // ctrlApplicationInfoForLicenseReplacement1
            // 
            this.ctrlApplicationInfoForLicenseReplacement1.Location = new System.Drawing.Point(12, 529);
            this.ctrlApplicationInfoForLicenseReplacement1.Name = "ctrlApplicationInfoForLicenseReplacement1";
            this.ctrlApplicationInfoForLicenseReplacement1.Size = new System.Drawing.Size(1018, 126);
            this.ctrlApplicationInfoForLicenseReplacement1.TabIndex = 14;
            // 
            // ctrlDriverLicenseInfoWithFilter1
            // 
            this.ctrlDriverLicenseInfoWithFilter1.FilterEnabled = true;
            this.ctrlDriverLicenseInfoWithFilter1.Location = new System.Drawing.Point(12, 72);
            this.ctrlDriverLicenseInfoWithFilter1.Name = "ctrlDriverLicenseInfoWithFilter1";
            this.ctrlDriverLicenseInfoWithFilter1.Size = new System.Drawing.Size(1018, 451);
            this.ctrlDriverLicenseInfoWithFilter1.TabIndex = 1;
            this.ctrlDriverLicenseInfoWithFilter1.OnSelectedLicense += new System.Action<int>(this.ctrlDriverLicenseInfoWithFilter1_OnSelectedLicense);
            // 
            // frmReplacementForDamagedOrLostLicenses
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(1042, 729);
            this.Controls.Add(this.ctrlApplicationInfoForLicenseReplacement1);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnIssuereplacement);
            this.Controls.Add(this.llShowNewLicenseInfo);
            this.Controls.Add(this.llShowLicenseHistory);
            this.Controls.Add(this.gbIssuereason);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.ctrlDriverLicenseInfoWithFilter1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmReplacementForDamagedOrLostLicenses";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Replacement for Damaged or Lost Licenses";
            this.Load += new System.EventHandler(this.frmReplacementForDamagedOrLostLicenses_Load);
            this.gbIssuereason.ResumeLayout(false);
            this.gbIssuereason.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ctrlDriverLicenseInfoWithFilter ctrlDriverLicenseInfoWithFilter1;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox gbIssuereason;
        private System.Windows.Forms.RadioButton rbLost;
        private System.Windows.Forms.RadioButton rbDamaged;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnIssuereplacement;
        private System.Windows.Forms.LinkLabel llShowNewLicenseInfo;
        private System.Windows.Forms.LinkLabel llShowLicenseHistory;
        private ctrlApplicationInfoForLicenseReplacement ctrlApplicationInfoForLicenseReplacement1;
    }
}