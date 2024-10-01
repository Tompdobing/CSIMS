namespace CSIMS.CSIMSHQ
{
    partial class CSIMSAppAssembly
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
            this.kryptonAdvancedDataGridView1 = new Krypton.Toolkit.Suite.Extended.AdvancedDataGridView.KryptonAdvancedDataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonAdvancedDataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // kryptonAdvancedDataGridView1
            // 
            this.kryptonAdvancedDataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.kryptonAdvancedDataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kryptonAdvancedDataGridView1.FilterAndSortEnabled = true;
            this.kryptonAdvancedDataGridView1.FilterStringChangedInvokeBeforeDatasourceUpdate = true;
            this.kryptonAdvancedDataGridView1.Location = new System.Drawing.Point(0, 0);
            this.kryptonAdvancedDataGridView1.Name = "kryptonAdvancedDataGridView1";
            this.kryptonAdvancedDataGridView1.Size = new System.Drawing.Size(681, 372);
            this.kryptonAdvancedDataGridView1.SortStringChangedInvokeBeforeDatasourceUpdate = true;
            this.kryptonAdvancedDataGridView1.TabIndex = 0;
            // 
            // CSIMSAppAssembly
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(681, 372);
            this.Controls.Add(this.kryptonAdvancedDataGridView1);
            this.Name = "CSIMSAppAssembly";
            this.Text = "CSIMSAppData";
            this.Load += new System.EventHandler(this.CSIMSAppData_Load);
            ((System.ComponentModel.ISupportInitialize)(this.kryptonAdvancedDataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Krypton.Toolkit.Suite.Extended.AdvancedDataGridView.KryptonAdvancedDataGridView kryptonAdvancedDataGridView1;
    }
}