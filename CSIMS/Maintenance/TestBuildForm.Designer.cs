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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TestBuildForm));
            this.kryptonSplitButton1 = new Krypton.Toolkit.Suite.Extended.Dialogs.KryptonSplitButton();
            this.kryptonAboutBoxManager1 = new Krypton.Toolkit.Suite.Extended.Dialogs.KryptonAboutBoxManager();
            this.kryptonTextBox1 = new Krypton.Toolkit.KryptonTextBox();
            this.kryptonCustomPaletteBase1 = new Krypton.Toolkit.KryptonCustomPaletteBase(this.components);
            this.kryptonTextBox2 = new Krypton.Toolkit.KryptonTextBox();
            this.SuspendLayout();
            // 
            // kryptonSplitButton1
            // 
            this.kryptonSplitButton1.AutoSize = true;
            this.kryptonSplitButton1.Location = new System.Drawing.Point(603, 376);
            this.kryptonSplitButton1.Name = "kryptonSplitButton1";
            this.kryptonSplitButton1.Size = new System.Drawing.Size(179, 22);
            this.kryptonSplitButton1.TabIndex = 0;
            this.kryptonSplitButton1.Values.Text = "kryptonSplitButton1";
            // 
            // kryptonAboutBoxManager1
            // 
            this.kryptonAboutBoxManager1.AboutText = "About";
            this.kryptonAboutBoxManager1.Application = null;
            this.kryptonAboutBoxManager1.ApplicationDescription = "Krypton.Toolkit.Suite.Extended.Dialogs";
            this.kryptonAboutBoxManager1.ApplicationIcon = ((System.Drawing.Image)(resources.GetObject("kryptonAboutBoxManager1.ApplicationIcon")));
            this.kryptonAboutBoxManager1.ApplicationText = "Application";
            this.kryptonAboutBoxManager1.Assembly = ((System.Reflection.Assembly)(resources.GetObject("kryptonAboutBoxManager1.Assembly")));
            this.kryptonAboutBoxManager1.CopyrightText = "Copyright (c)";
            this.kryptonAboutBoxManager1.FrameworkVersionText = "Framework Version";
            this.kryptonAboutBoxManager1.ShowDescription = true;
            this.kryptonAboutBoxManager1.ShowFrameworkVersion = true;
            this.kryptonAboutBoxManager1.ShowSystemInformation = false;
            this.kryptonAboutBoxManager1.ShowSystemInformationText = "&Show System Information";
            this.kryptonAboutBoxManager1.VersionText = "Version";
            // 
            // kryptonTextBox1
            // 
            this.kryptonTextBox1.Location = new System.Drawing.Point(603, 145);
            this.kryptonTextBox1.Name = "kryptonTextBox1";
            this.kryptonTextBox1.Size = new System.Drawing.Size(289, 23);
            this.kryptonTextBox1.TabIndex = 1;
            this.kryptonTextBox1.Text = "kryptonTextBox1";
            // 
            // kryptonCustomPaletteBase1
            // 
            this.kryptonCustomPaletteBase1.BaseFont = new System.Drawing.Font("Segoe UI", 9F);
            this.kryptonCustomPaletteBase1.BaseFontSize = 9F;
            this.kryptonCustomPaletteBase1.BasePaletteType = Krypton.Toolkit.BasePaletteType.Custom;
            this.kryptonCustomPaletteBase1.InputControlStyles.InputControlCommon.StateCommon.Back.Color1 = System.Drawing.Color.Red;
            this.kryptonCustomPaletteBase1.InputControlStyles.InputControlCommon.StateNormal.Back.Color1 = System.Drawing.Color.Red;
            this.kryptonCustomPaletteBase1.ThemeName = "";
            this.kryptonCustomPaletteBase1.UseKryptonFileDialogs = true;
            // 
            // kryptonTextBox2
            // 
            this.kryptonTextBox2.Location = new System.Drawing.Point(647, 252);
            this.kryptonTextBox2.Name = "kryptonTextBox2";
            this.kryptonTextBox2.Size = new System.Drawing.Size(256, 23);
            this.kryptonTextBox2.TabIndex = 2;
            // 
            // TestBuildForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1267, 562);
            this.Controls.Add(this.kryptonTextBox2);
            this.Controls.Add(this.kryptonTextBox1);
            this.Controls.Add(this.kryptonSplitButton1);
            this.Name = "TestBuildForm";
            this.Text = "TestBuildForm";
            this.Load += new System.EventHandler(this.TestBuildForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Krypton.Toolkit.Suite.Extended.Dialogs.KryptonSplitButton kryptonSplitButton1;
        private Krypton.Toolkit.Suite.Extended.Dialogs.KryptonAboutBoxManager kryptonAboutBoxManager1;
        private Krypton.Toolkit.KryptonTextBox kryptonTextBox1;
        private Krypton.Toolkit.KryptonCustomPaletteBase kryptonCustomPaletteBase1;
        private Krypton.Toolkit.KryptonTextBox kryptonTextBox2;
    }
}