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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CSIMSLogin));
            this.SecLoginConnectionStringCmb = new Krypton.Toolkit.KryptonComboBox();
            this.SecLoginBtn = new Krypton.Toolkit.KryptonButton();
            this.SecLoginEnvLbl = new Krypton.Toolkit.KryptonLabel();
            this.SecLoginPassLbl = new Krypton.Toolkit.KryptonLabel();
            this.SecLoginUsernameLbl = new Krypton.Toolkit.KryptonLabel();
            this.SecCancelBtn = new Krypton.Toolkit.KryptonButton();
            this.SecLoginUsernameTxt = new Krypton.Toolkit.KryptonTextBox();
            this.SecLoginPasswordTxt = new Krypton.Toolkit.KryptonTextBox();
            ((System.ComponentModel.ISupportInitialize)(this.SecLoginConnectionStringCmb)).BeginInit();
            this.SuspendLayout();
            // 
            // SecLoginConnectionStringCmb
            // 
            this.SecLoginConnectionStringCmb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.SecLoginConnectionStringCmb.DropDownWidth = 283;
            this.SecLoginConnectionStringCmb.IntegralHeight = false;
            this.SecLoginConnectionStringCmb.Location = new System.Drawing.Point(90, 75);
            this.SecLoginConnectionStringCmb.Name = "SecLoginConnectionStringCmb";
            this.SecLoginConnectionStringCmb.Size = new System.Drawing.Size(226, 22);
            this.SecLoginConnectionStringCmb.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.SecLoginConnectionStringCmb.TabIndex = 0;
            this.SecLoginConnectionStringCmb.SelectedValueChanged += new System.EventHandler(this.kryptonComboBox1_SelectedValueChanged);
            // 
            // SecLoginBtn
            // 
            this.SecLoginBtn.Location = new System.Drawing.Point(67, 113);
            this.SecLoginBtn.Name = "SecLoginBtn";
            this.SecLoginBtn.Size = new System.Drawing.Size(110, 25);
            this.SecLoginBtn.TabIndex = 1;
            //this.SecLoginBtn.UseAsUACElevationButton = true;
            this.SecLoginBtn.Values.Image = ((System.Drawing.Image)(resources.GetObject("SecLoginBtn.Values.Image")));
            this.SecLoginBtn.Values.Text = "&Login";
            this.SecLoginBtn.Click += new System.EventHandler(this.SecLoginBtn_Click_1);
            // 
            // SecLoginEnvLbl
            // 
            this.SecLoginEnvLbl.Location = new System.Drawing.Point(2, 75);
            this.SecLoginEnvLbl.Name = "SecLoginEnvLbl";
            this.SecLoginEnvLbl.Size = new System.Drawing.Size(82, 20);
            this.SecLoginEnvLbl.TabIndex = 2;
            this.SecLoginEnvLbl.Values.Text = "Environment:";
            // 
            // SecLoginPassLbl
            // 
            this.SecLoginPassLbl.Location = new System.Drawing.Point(19, 44);
            this.SecLoginPassLbl.Name = "SecLoginPassLbl";
            this.SecLoginPassLbl.Size = new System.Drawing.Size(65, 20);
            this.SecLoginPassLbl.TabIndex = 3;
            this.SecLoginPassLbl.Values.Text = "Password:";
            // 
            // SecLoginUsernameLbl
            // 
            this.SecLoginUsernameLbl.Location = new System.Drawing.Point(16, 13);
            this.SecLoginUsernameLbl.Name = "SecLoginUsernameLbl";
            this.SecLoginUsernameLbl.Size = new System.Drawing.Size(68, 20);
            this.SecLoginUsernameLbl.TabIndex = 4;
            this.SecLoginUsernameLbl.Values.Text = "Username:";
            // 
            // SecCancelBtn
            // 
            this.SecCancelBtn.Location = new System.Drawing.Point(206, 113);
            this.SecCancelBtn.Name = "SecCancelBtn";
            this.SecCancelBtn.Size = new System.Drawing.Size(110, 25);
            this.SecCancelBtn.TabIndex = 5;
            this.SecCancelBtn.Values.Text = "&Cancel";
            this.SecCancelBtn.Click += new System.EventHandler(this.SecCancelBtn_Click);
            // 
            // SecLoginUsernameTxt
            // 
            this.SecLoginUsernameTxt.Location = new System.Drawing.Point(90, 13);
            this.SecLoginUsernameTxt.Name = "SecLoginUsernameTxt";
            this.SecLoginUsernameTxt.Size = new System.Drawing.Size(226, 23);
            this.SecLoginUsernameTxt.TabIndex = 6;
            // 
            // SecLoginPasswordTxt
            // 
            this.SecLoginPasswordTxt.Location = new System.Drawing.Point(90, 44);
            this.SecLoginPasswordTxt.Name = "SecLoginPasswordTxt";
            this.SecLoginPasswordTxt.Size = new System.Drawing.Size(226, 23);
            this.SecLoginPasswordTxt.TabIndex = 7;
            // 
            // CSIMSLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(341, 152);
            this.Controls.Add(this.SecLoginPasswordTxt);
            this.Controls.Add(this.SecLoginUsernameTxt);
            this.Controls.Add(this.SecCancelBtn);
            this.Controls.Add(this.SecLoginUsernameLbl);
            this.Controls.Add(this.SecLoginPassLbl);
            this.Controls.Add(this.SecLoginEnvLbl);
            this.Controls.Add(this.SecLoginBtn);
            this.Controls.Add(this.SecLoginConnectionStringCmb);
            this.Name = "CSIMSLogin";
            this.Text = "CSIMSLogin";
            this.Load += new System.EventHandler(this.CSIMSLogin_Load);
            ((System.ComponentModel.ISupportInitialize)(this.SecLoginConnectionStringCmb)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Krypton.Toolkit.KryptonComboBox SecLoginConnectionStringCmb;
        private Krypton.Toolkit.KryptonButton SecLoginBtn;
        private Krypton.Toolkit.KryptonLabel SecLoginEnvLbl;
        private Krypton.Toolkit.KryptonLabel SecLoginPassLbl;
        private Krypton.Toolkit.KryptonLabel SecLoginUsernameLbl;
        private Krypton.Toolkit.KryptonButton SecCancelBtn;
        private Krypton.Toolkit.KryptonTextBox SecLoginUsernameTxt;
        private Krypton.Toolkit.KryptonTextBox SecLoginPasswordTxt;
    }
}