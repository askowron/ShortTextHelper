
namespace ShortTextHelper
{
    partial class WndOptions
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
			this.lblLanguage = new System.Windows.Forms.Label();
			this.cbLanguage = new System.Windows.Forms.ComboBox();
			this.lblTheme = new System.Windows.Forms.Label();
			this.cbTheme = new System.Windows.Forms.ComboBox();
			this.chkAutostart = new System.Windows.Forms.CheckBox();
			this.chkStartMaximized = new System.Windows.Forms.CheckBox();
			this.lblStartMaximizedHint = new System.Windows.Forms.Label();
			this.btnOK = new ShortTextHelper.Classes.FlatButton();
			this.btnCancel = new ShortTextHelper.Classes.FlatButton();
			this.SuspendLayout();
			//
			// lblLanguage
			//
			this.lblLanguage.AutoSize = true;
			this.lblLanguage.Location = new System.Drawing.Point(16, 14);
			this.lblLanguage.Name = "lblLanguage";
			this.lblLanguage.Size = new System.Drawing.Size(66, 17);
			this.lblLanguage.TabIndex = 0;
			this.lblLanguage.Text = "Language";
			//
			// cbLanguage
			//
			this.cbLanguage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
			this.cbLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbLanguage.Location = new System.Drawing.Point(16, 36);
			this.cbLanguage.Name = "cbLanguage";
			this.cbLanguage.Size = new System.Drawing.Size(388, 25);
			this.cbLanguage.TabIndex = 1;
			//
			// lblTheme
			//
			this.lblTheme.AutoSize = true;
			this.lblTheme.Location = new System.Drawing.Point(16, 76);
			this.lblTheme.Name = "lblTheme";
			this.lblTheme.Size = new System.Drawing.Size(49, 17);
			this.lblTheme.TabIndex = 2;
			this.lblTheme.Text = "Theme";
			//
			// cbTheme
			//
			this.cbTheme.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
			this.cbTheme.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbTheme.Location = new System.Drawing.Point(16, 98);
			this.cbTheme.Name = "cbTheme";
			this.cbTheme.Size = new System.Drawing.Size(388, 25);
			this.cbTheme.TabIndex = 3;
			//
			// chkAutostart
			//
			this.chkAutostart.AutoSize = true;
			this.chkAutostart.Location = new System.Drawing.Point(16, 144);
			this.chkAutostart.Name = "chkAutostart";
			this.chkAutostart.Size = new System.Drawing.Size(144, 21);
			this.chkAutostart.TabIndex = 4;
			this.chkAutostart.Text = "Start with Windows";
			//
			// chkStartMaximized
			//
			this.chkStartMaximized.AutoSize = true;
			this.chkStartMaximized.Location = new System.Drawing.Point(16, 174);
			this.chkStartMaximized.Name = "chkStartMaximized";
			this.chkStartMaximized.Size = new System.Drawing.Size(125, 21);
			this.chkStartMaximized.TabIndex = 5;
			this.chkStartMaximized.Text = "Start maximized";
			//
			// lblStartMaximizedHint
			//
			this.lblStartMaximizedHint.AutoSize = true;
			this.lblStartMaximizedHint.Location = new System.Drawing.Point(33, 197);
			this.lblStartMaximizedHint.MaximumSize = new System.Drawing.Size(371, 0);
			this.lblStartMaximizedHint.Name = "lblStartMaximizedHint";
			this.lblStartMaximizedHint.Size = new System.Drawing.Size(300, 17);
			this.lblStartMaximizedHint.TabIndex = 6;
			this.lblStartMaximizedHint.Text = "Otherwise the app starts hidden in the system tray.";
			//
			// btnOK
			//
			this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
			this.btnOK.Location = new System.Drawing.Point(218, 236);
			this.btnOK.Name = "btnOK";
			this.btnOK.Primary = true;
			this.btnOK.Size = new System.Drawing.Size(90, 32);
			this.btnOK.TabIndex = 7;
			this.btnOK.Text = "OK";
			//
			// btnCancel
			//
			this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
			this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			this.btnCancel.Location = new System.Drawing.Point(314, 236);
			this.btnCancel.Name = "btnCancel";
			this.btnCancel.Size = new System.Drawing.Size(90, 32);
			this.btnCancel.TabIndex = 8;
			this.btnCancel.Text = "Cancel";
			//
			// WndOptions
			//
			this.AcceptButton = this.btnOK;
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.CancelButton = this.btnCancel;
			this.ClientSize = new System.Drawing.Size(420, 282);
			this.Controls.Add(this.btnCancel);
			this.Controls.Add(this.btnOK);
			this.Controls.Add(this.lblStartMaximizedHint);
			this.Controls.Add(this.chkStartMaximized);
			this.Controls.Add(this.chkAutostart);
			this.Controls.Add(this.cbTheme);
			this.Controls.Add(this.lblTheme);
			this.Controls.Add(this.cbLanguage);
			this.Controls.Add(this.lblLanguage);
			this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "WndOptions";
			this.ShowIcon = false;
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Options";
			this.TopMost = true;
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblLanguage;
        private System.Windows.Forms.ComboBox cbLanguage;
        private System.Windows.Forms.Label lblTheme;
        private System.Windows.Forms.ComboBox cbTheme;
        private System.Windows.Forms.CheckBox chkAutostart;
        private System.Windows.Forms.CheckBox chkStartMaximized;
        private System.Windows.Forms.Label lblStartMaximizedHint;
        private ShortTextHelper.Classes.FlatButton btnOK;
        private ShortTextHelper.Classes.FlatButton btnCancel;
    }
}
