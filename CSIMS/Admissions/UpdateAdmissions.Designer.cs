namespace CSIMS.Admissions
{
    partial class UpdateAdmissions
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
            this.AdmisEditStatuscmb = new Krypton.Toolkit.KryptonComboBox();
            this.kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            ((System.ComponentModel.ISupportInitialize)(this.AdmisEditStatuscmb)).BeginInit();
            this.SuspendLayout();
            // 
            // AdmisEditStatuscmb
            // 
            this.AdmisEditStatuscmb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.AdmisEditStatuscmb.DropDownWidth = 121;
            this.AdmisEditStatuscmb.IntegralHeight = false;
            this.AdmisEditStatuscmb.Location = new System.Drawing.Point(193, 80);
            this.AdmisEditStatuscmb.Name = "AdmisEditStatuscmb";
            this.AdmisEditStatuscmb.Size = new System.Drawing.Size(337, 22);
            this.AdmisEditStatuscmb.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.AdmisEditStatuscmb.TabIndex = 0;
            // 
            // kryptonLabel1
            // 
            this.kryptonLabel1.Location = new System.Drawing.Point(28, 80);
            this.kryptonLabel1.Name = "kryptonLabel1";
            this.kryptonLabel1.Size = new System.Drawing.Size(121, 23);
            this.kryptonLabel1.StateCommon.ShortText.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonLabel1.TabIndex = 1;
            this.kryptonLabel1.Values.Text = "Update Status:";
            // 
            // UpdateAdmissions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.kryptonLabel1);
            this.Controls.Add(this.AdmisEditStatuscmb);
            this.Name = "UpdateAdmissions";
            this.Text = "UpdateAdmissions";
            this.Load += new System.EventHandler(this.UpdateAdmissions_Load);
            ((System.ComponentModel.ISupportInitialize)(this.AdmisEditStatuscmb)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Krypton.Toolkit.KryptonComboBox AdmisEditStatuscmb;
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
    }
}