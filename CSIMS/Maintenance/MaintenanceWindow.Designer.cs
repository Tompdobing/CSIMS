namespace CSIMS.Maintenance
{
    partial class MaintenanceWindow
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MaintenanceWindow));
            this.mainDesctxt = new Krypton.Toolkit.KryptonTextBox();
            this.imageBoxExtended1 = new Krypton.Toolkit.Suite.Extended.Drawing.Utilities.ImageBoxExtended();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.mainstartlbl = new Krypton.Toolkit.KryptonLabel();
            this.mainendtxt = new Krypton.Toolkit.KryptonLabel();
            this.SuspendLayout();
            // 
            // mainDesctxt
            // 
            this.mainDesctxt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.mainDesctxt.Location = new System.Drawing.Point(0, 356);
            this.mainDesctxt.Multiline = true;
            this.mainDesctxt.Name = "mainDesctxt";
            this.mainDesctxt.ReadOnly = true;
            this.mainDesctxt.Size = new System.Drawing.Size(799, 192);
            this.mainDesctxt.StateCommon.Content.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mainDesctxt.TabIndex = 0;
            this.mainDesctxt.Text = "### Reason for Maintenance:";
            this.mainDesctxt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // imageBoxExtended1
            // 
            this.imageBoxExtended1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.imageBoxExtended1.Image = global::CSIMS.Properties.Resources.cogwheel;
            this.imageBoxExtended1.Location = new System.Drawing.Point(306, 257);
            this.imageBoxExtended1.Name = "imageBoxExtended1";
            this.imageBoxExtended1.Size = new System.Drawing.Size(110, 93);
            this.imageBoxExtended1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(174, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(408, 24);
            this.label1.TabIndex = 2;
            this.label1.Text = "*** MAINTENANCE MODE ACTIVATED ***";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 51);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(776, 181);
            this.label2.TabIndex = 3;
            this.label2.Text = resources.GetString("label2.Text");
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 274);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(218, 20);
            this.label3.TabIndex = 4;
            this.label3.Text = "Email: support@csimshq.com";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 305);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(186, 20);
            this.label4.TabIndex = 5;
            this.label4.Text = "Phone: +1-800-123-4567";
            // 
            // mainstartlbl
            // 
            this.mainstartlbl.Location = new System.Drawing.Point(437, 271);
            this.mainstartlbl.Name = "mainstartlbl";
            this.mainstartlbl.Size = new System.Drawing.Size(155, 23);
            this.mainstartlbl.StateCommon.ShortText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mainstartlbl.TabIndex = 8;
            this.mainstartlbl.Values.Text = "Maintenance Start::";
            // 
            // mainendtxt
            // 
            this.mainendtxt.Location = new System.Drawing.Point(437, 305);
            this.mainendtxt.Name = "mainendtxt";
            this.mainendtxt.Size = new System.Drawing.Size(145, 23);
            this.mainendtxt.StateCommon.ShortText.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mainendtxt.TabIndex = 9;
            this.mainendtxt.Values.Text = "Maintenance End:";
            // 
            // MaintenanceWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(799, 548);
            this.Controls.Add(this.mainendtxt);
            this.Controls.Add(this.mainstartlbl);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.imageBoxExtended1);
            this.Controls.Add(this.mainDesctxt);
            this.Name = "MaintenanceWindow";
            this.Text = "MaintenanceWindowcs";
            this.Load += new System.EventHandler(this.MaintenanceWindowcs_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Krypton.Toolkit.KryptonTextBox mainDesctxt;
        private Krypton.Toolkit.Suite.Extended.Drawing.Utilities.ImageBoxExtended imageBoxExtended1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private Krypton.Toolkit.KryptonLabel mainstartlbl;
        private Krypton.Toolkit.KryptonLabel mainendtxt;
    }
}