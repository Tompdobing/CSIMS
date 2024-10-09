namespace CSIMS.CSIMSHQ
{
    partial class CSIMSLogin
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
            this.SecLoginConnectionStringCmb = new Krypton.Toolkit.KryptonComboBox();
            this.SecLoginBtn = new Krypton.Toolkit.KryptonButton();
            ((System.ComponentModel.ISupportInitialize)(this.SecLoginConnectionStringCmb)).BeginInit();
            this.SuspendLayout();
            // 
            // SecLoginConnectionStringCmb
            // 
            this.SecLoginConnectionStringCmb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.SecLoginConnectionStringCmb.DropDownWidth = 283;
            this.SecLoginConnectionStringCmb.IntegralHeight = false;
            this.SecLoginConnectionStringCmb.Location = new System.Drawing.Point(71, 44);
            this.SecLoginConnectionStringCmb.Name = "SecLoginConnectionStringCmb";
            this.SecLoginConnectionStringCmb.Size = new System.Drawing.Size(283, 22);
            this.SecLoginConnectionStringCmb.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.SecLoginConnectionStringCmb.TabIndex = 0;
            this.SecLoginConnectionStringCmb.SelectedValueChanged += new System.EventHandler(this.kryptonComboBox1_SelectedValueChanged);
            // 
            // SecLoginBtn
            // 
            this.SecLoginBtn.Location = new System.Drawing.Point(202, 72);
            this.SecLoginBtn.Name = "SecLoginBtn";
            this.SecLoginBtn.Size = new System.Drawing.Size(152, 25);
            this.SecLoginBtn.TabIndex = 1;
            this.SecLoginBtn.Values.Text = "&Login";
            this.SecLoginBtn.Click += new System.EventHandler(this.kryptonButton1_Click);
            // 
            // CSIMSLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(447, 175);
            this.Controls.Add(this.SecLoginBtn);
            this.Controls.Add(this.SecLoginConnectionStringCmb);
            this.Name = "CSIMSLogin";
            this.Text = "CSIMSLogin";
            this.Load += new System.EventHandler(this.CSIMSLogin_Load);
            ((System.ComponentModel.ISupportInitialize)(this.SecLoginConnectionStringCmb)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Krypton.Toolkit.KryptonComboBox SecLoginConnectionStringCmb;
        private Krypton.Toolkit.KryptonButton SecLoginBtn;
    }
}