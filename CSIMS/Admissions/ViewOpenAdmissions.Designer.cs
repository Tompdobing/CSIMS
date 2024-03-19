namespace CSIMS.Admissions
{
    partial class ViewOpenAdmissions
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
            this.admisOpendgv = new Krypton.Toolkit.Suite.Extended.AdvancedDataGridView.KryptonAdvancedDataGridView();
            this.kryptonToolStrip1 = new Krypton.Toolkit.KryptonToolStrip();
            this.rowcountlbl = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.admisyearlbl = new System.Windows.Forms.ToolStripLabel();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.kryptonToolStrip2 = new Krypton.Toolkit.Suite.Extended.Tool.Strip.Items.KryptonToolStrip();
            this.admisneedsreviewlbl = new System.Windows.Forms.ToolStripLabel();
            ((System.ComponentModel.ISupportInitialize)(this.admisOpendgv)).BeginInit();
            this.kryptonToolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // admisOpendgv
            // 
            this.admisOpendgv.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.admisOpendgv.FilterAndSortEnabled = true;
            this.admisOpendgv.FilterStringChangedInvokeBeforeDatasourceUpdate = true;
            this.admisOpendgv.Location = new System.Drawing.Point(0, 28);
            this.admisOpendgv.Name = "admisOpendgv";
            this.admisOpendgv.Size = new System.Drawing.Size(1239, 506);
            this.admisOpendgv.SortStringChangedInvokeBeforeDatasourceUpdate = true;
            this.admisOpendgv.TabIndex = 1;
            // 
            // kryptonToolStrip1
            // 
            this.kryptonToolStrip1.AutoSize = false;
            this.kryptonToolStrip1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.kryptonToolStrip1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.kryptonToolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.rowcountlbl,
            this.toolStripSeparator1,
            this.admisyearlbl,
            this.toolStripSeparator2,
            this.toolStripSeparator3,
            this.admisneedsreviewlbl});
            this.kryptonToolStrip1.Location = new System.Drawing.Point(0, 534);
            this.kryptonToolStrip1.Name = "kryptonToolStrip1";
            this.kryptonToolStrip1.Size = new System.Drawing.Size(1239, 38);
            this.kryptonToolStrip1.TabIndex = 2;
            this.kryptonToolStrip1.Text = "kryptonToolStrip1";
            // 
            // rowcountlbl
            // 
            this.rowcountlbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.rowcountlbl.Name = "rowcountlbl";
            this.rowcountlbl.Size = new System.Drawing.Size(86, 35);
            this.rowcountlbl.Text = "Record Count:";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 38);
            // 
            // admisyearlbl
            // 
            this.admisyearlbl.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.admisyearlbl.Name = "admisyearlbl";
            this.admisyearlbl.Size = new System.Drawing.Size(91, 35);
            this.admisyearlbl.Text = "Academic Year:";
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 38);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 38);
            // 
            // kryptonToolStrip2
            // 
            this.kryptonToolStrip2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.kryptonToolStrip2.Location = new System.Drawing.Point(0, 0);
            this.kryptonToolStrip2.Name = "kryptonToolStrip2";
            this.kryptonToolStrip2.Size = new System.Drawing.Size(1239, 25);
            this.kryptonToolStrip2.TabIndex = 3;
            this.kryptonToolStrip2.Text = "kryptonToolStrip2";
            // 
            // admisneedsreviewlbl
            // 
            this.admisneedsreviewlbl.Name = "admisneedsreviewlbl";
            this.admisneedsreviewlbl.Size = new System.Drawing.Size(86, 35);
            this.admisneedsreviewlbl.Text = "toolStripLabel1";
            // 
            // ViewOpenAdmissions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1239, 572);
            this.Controls.Add(this.kryptonToolStrip2);
            this.Controls.Add(this.kryptonToolStrip1);
            this.Controls.Add(this.admisOpendgv);
            this.Name = "ViewOpenAdmissions";
            this.Text = "AdmissionUpdate";
            this.Load += new System.EventHandler(this.AdmissionUpdate_Load);
            ((System.ComponentModel.ISupportInitialize)(this.admisOpendgv)).EndInit();
            this.kryptonToolStrip1.ResumeLayout(false);
            this.kryptonToolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Krypton.Toolkit.Suite.Extended.AdvancedDataGridView.KryptonAdvancedDataGridView admisOpendgv;
        private Krypton.Toolkit.KryptonToolStrip kryptonToolStrip1;
        private System.Windows.Forms.ToolStripLabel rowcountlbl;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripLabel admisyearlbl;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private Krypton.Toolkit.Suite.Extended.Tool.Strip.Items.KryptonToolStrip kryptonToolStrip2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripLabel admisneedsreviewlbl;
    }
}