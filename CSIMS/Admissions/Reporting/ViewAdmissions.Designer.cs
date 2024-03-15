namespace CSIMS.Admissions
{
    partial class ViewAdmissions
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
            this.kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            this.admisViewWelcomelbl = new System.Windows.Forms.Label();
            this.admisalladmisdgv = new Krypton.Toolkit.Suite.Extended.AdvancedDataGridView.KryptonAdvancedDataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.admisalladmisdgv)).BeginInit();
            this.SuspendLayout();
            // 
            // kryptonLabel1
            // 
            this.kryptonLabel1.Location = new System.Drawing.Point(346, 12);
            this.kryptonLabel1.Name = "kryptonLabel1";
            this.kryptonLabel1.Size = new System.Drawing.Size(212, 19);
            this.kryptonLabel1.StateCommon.ShortText.Font = new System.Drawing.Font("Trebuchet MS", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonLabel1.TabIndex = 0;
            this.kryptonLabel1.Values.Text = "CSIMS Students View Admissions";
            // 
            // admisViewWelcomelbl
            // 
            this.admisViewWelcomelbl.Font = new System.Drawing.Font("Trebuchet MS", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.admisViewWelcomelbl.Location = new System.Drawing.Point(238, 34);
            this.admisViewWelcomelbl.Name = "admisViewWelcomelbl";
            this.admisViewWelcomelbl.Size = new System.Drawing.Size(435, 57);
            this.admisViewWelcomelbl.TabIndex = 1;
            this.admisViewWelcomelbl.Text = "label1";
            this.admisViewWelcomelbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // admisalladmisdgv
            // 
            this.admisalladmisdgv.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.admisalladmisdgv.FilterAndSortEnabled = true;
            this.admisalladmisdgv.FilterStringChangedInvokeBeforeDatasourceUpdate = true;
            this.admisalladmisdgv.Location = new System.Drawing.Point(12, 94);
            this.admisalladmisdgv.Name = "admisalladmisdgv";
            this.admisalladmisdgv.Size = new System.Drawing.Size(962, 442);
            this.admisalladmisdgv.SortStringChangedInvokeBeforeDatasourceUpdate = true;
            this.admisalladmisdgv.TabIndex = 2;
            this.admisalladmisdgv.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.admisalladmisdgv_CellFormatting);
            this.admisalladmisdgv.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.admisalladmisdgv_RowPostPaint);
            // 
            // ViewAdmissions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(986, 548);
            this.Controls.Add(this.admisalladmisdgv);
            this.Controls.Add(this.admisViewWelcomelbl);
            this.Controls.Add(this.kryptonLabel1);
            this.Name = "ViewAdmissions";
            this.Text = "ViewAdmissions";
            this.Load += new System.EventHandler(this.ViewAdmissions_Load);
            ((System.ComponentModel.ISupportInitialize)(this.admisalladmisdgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
        private System.Windows.Forms.Label admisViewWelcomelbl;
        private Krypton.Toolkit.Suite.Extended.AdvancedDataGridView.KryptonAdvancedDataGridView admisalladmisdgv;
    }
}