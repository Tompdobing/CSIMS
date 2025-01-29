namespace CSIMS.Maintenance
{
    partial class TestBuildForm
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
            this.kryptonTabPage1 = new Krypton.Toolkit.Suite.Extended.Navigator.KryptonTabPage();
            this.kryptonTabPage2 = new Krypton.Toolkit.Suite.Extended.Navigator.KryptonTabPage();
            this.SuspendLayout();
            // 
            // kryptonTabPage1
            // 
            this.kryptonTabPage1.Location = new System.Drawing.Point(0, 0);
            this.kryptonTabPage1.Name = "kryptonTabPage1";
            this.kryptonTabPage1.PaletteMode = Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            this.kryptonTabPage1.Size = new System.Drawing.Size(200, 100);
            this.kryptonTabPage1.TabIndex = 0;
            this.kryptonTabPage1.Text = "kryptonTabPage1";
            // 
            // kryptonTabPage2
            // 
            this.kryptonTabPage2.Location = new System.Drawing.Point(0, 0);
            this.kryptonTabPage2.Name = "kryptonTabPage2";
            this.kryptonTabPage2.PaletteMode = Krypton.Toolkit.PaletteMode.ProfessionalSystem;
            this.kryptonTabPage2.Size = new System.Drawing.Size(200, 100);
            this.kryptonTabPage2.TabIndex = 0;
            this.kryptonTabPage2.Text = "kryptonTabPage2";
            // 
            // TestBuildForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Name = "TestBuildForm";
            this.Text = "TestBuildForm";
            this.Load += new System.EventHandler(this.TestBuildForm_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private Krypton.Toolkit.Suite.Extended.Navigator.KryptonTabPage kryptonTabPage1;
        private Krypton.Toolkit.Suite.Extended.Navigator.KryptonTabPage kryptonTabPage2;
    }
}