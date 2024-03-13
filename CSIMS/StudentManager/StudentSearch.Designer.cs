namespace CSIMS.StudentManager
{
    partial class StudentSearch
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.kryptonButton1 = new Krypton.Toolkit.KryptonButton();
            this.label1 = new System.Windows.Forms.Label();
            this.searchFormcmb = new Krypton.Toolkit.KryptonComboBox();
            this.surnamelbl = new System.Windows.Forms.Label();
            this.searchsurnametxt = new Krypton.Toolkit.KryptonTextBox();
            this.forenamlbl = new System.Windows.Forms.Label();
            this.studentfirst = new Krypton.Toolkit.KryptonTextBox();
            this.kryptonToolStrip1 = new Krypton.Toolkit.Suite.Extended.Tool.Strip.Items.KryptonToolStrip();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButton2 = new System.Windows.Forms.ToolStripButton();
            this.kryptonAdvancedDataGridView1 = new Krypton.Toolkit.Suite.Extended.AdvancedDataGridView.KryptonAdvancedDataGridView();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.searchFormcmb)).BeginInit();
            this.kryptonToolStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonAdvancedDataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.kryptonButton1);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.searchFormcmb);
            this.groupBox1.Controls.Add(this.surnamelbl);
            this.groupBox1.Controls.Add(this.searchsurnametxt);
            this.groupBox1.Controls.Add(this.forenamlbl);
            this.groupBox1.Controls.Add(this.studentfirst);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(12, 31);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(776, 137);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Search Parameters";
            // 
            // kryptonButton1
            // 
            this.kryptonButton1.Location = new System.Drawing.Point(461, 94);
            this.kryptonButton1.Name = "kryptonButton1";
            this.kryptonButton1.Size = new System.Drawing.Size(90, 25);
            this.kryptonButton1.StateCommon.Content.ShortText.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonButton1.TabIndex = 5;
            this.kryptonButton1.Values.Text = "&Search";
            this.kryptonButton1.Click += new System.EventHandler(this.kryptonButton1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(400, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 20);
            this.label1.TabIndex = 4;
            this.label1.Text = "Form";
            // 
            // searchFormcmb
            // 
            this.searchFormcmb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.searchFormcmb.DropDownWidth = 204;
            this.searchFormcmb.IntegralHeight = false;
            this.searchFormcmb.Location = new System.Drawing.Point(510, 34);
            this.searchFormcmb.Name = "searchFormcmb";
            this.searchFormcmb.Size = new System.Drawing.Size(208, 25);
            this.searchFormcmb.StateCommon.ComboBox.Back.Color1 = System.Drawing.Color.LightGray;
            this.searchFormcmb.StateCommon.ComboBox.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.searchFormcmb.StateCommon.ComboBox.Border.Width = 3;
            this.searchFormcmb.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.searchFormcmb.TabIndex = 2;
            // 
            // surnamelbl
            // 
            this.surnamelbl.AutoSize = true;
            this.surnamelbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.surnamelbl.Location = new System.Drawing.Point(9, 34);
            this.surnamelbl.Name = "surnamelbl";
            this.surnamelbl.Size = new System.Drawing.Size(86, 20);
            this.surnamelbl.TabIndex = 3;
            this.surnamelbl.Text = "Surname:";
            // 
            // searchsurnametxt
            // 
            this.searchsurnametxt.Location = new System.Drawing.Point(115, 34);
            this.searchsurnametxt.Margin = new System.Windows.Forms.Padding(2);
            this.searchsurnametxt.Name = "searchsurnametxt";
            this.searchsurnametxt.Size = new System.Drawing.Size(259, 27);
            this.searchsurnametxt.StateCommon.Back.Color1 = System.Drawing.Color.LightGray;
            this.searchsurnametxt.StateCommon.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.searchsurnametxt.StateCommon.Border.Width = 3;
            this.searchsurnametxt.TabIndex = 2;
            // 
            // forenamlbl
            // 
            this.forenamlbl.AutoSize = true;
            this.forenamlbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.forenamlbl.Location = new System.Drawing.Point(9, 92);
            this.forenamlbl.Name = "forenamlbl";
            this.forenamlbl.Size = new System.Drawing.Size(101, 20);
            this.forenamlbl.TabIndex = 1;
            this.forenamlbl.Text = "First Name:";
            // 
            // studentfirst
            // 
            this.studentfirst.Location = new System.Drawing.Point(115, 92);
            this.studentfirst.Margin = new System.Windows.Forms.Padding(2);
            this.studentfirst.Name = "studentfirst";
            this.studentfirst.Size = new System.Drawing.Size(259, 27);
            this.studentfirst.StateCommon.Back.Color1 = System.Drawing.Color.LightGray;
            this.studentfirst.StateCommon.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.studentfirst.StateCommon.Border.Width = 3;
            this.studentfirst.TabIndex = 0;
            // 
            // kryptonToolStrip1
            // 
            this.kryptonToolStrip1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.kryptonToolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButton1,
            this.toolStripSeparator1,
            this.toolStripButton2});
            this.kryptonToolStrip1.Location = new System.Drawing.Point(0, 0);
            this.kryptonToolStrip1.Name = "kryptonToolStrip1";
            this.kryptonToolStrip1.Size = new System.Drawing.Size(800, 25);
            this.kryptonToolStrip1.TabIndex = 1;
            this.kryptonToolStrip1.Text = "kryptonToolStrip1";
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.Image = global::CSIMS.Properties.Resources.search;
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(89, 22);
            this.toolStripButton1.Text = "New Search";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // toolStripButton2
            // 
            this.toolStripButton2.Image = global::CSIMS.Properties.Resources.StartSearch;
            this.toolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton2.Name = "toolStripButton2";
            this.toolStripButton2.Size = new System.Drawing.Size(62, 22);
            this.toolStripButton2.Text = "Search";
            // 
            // kryptonAdvancedDataGridView1
            // 
            this.kryptonAdvancedDataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.kryptonAdvancedDataGridView1.FilterAndSortEnabled = true;
            this.kryptonAdvancedDataGridView1.FilterStringChangedInvokeBeforeDatasourceUpdate = true;
            this.kryptonAdvancedDataGridView1.Location = new System.Drawing.Point(12, 180);
            this.kryptonAdvancedDataGridView1.Name = "kryptonAdvancedDataGridView1";
            this.kryptonAdvancedDataGridView1.Size = new System.Drawing.Size(776, 258);
            this.kryptonAdvancedDataGridView1.SortStringChangedInvokeBeforeDatasourceUpdate = true;
            this.kryptonAdvancedDataGridView1.TabIndex = 2;
            // 
            // StudentSearch
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(800, 446);
            this.Controls.Add(this.kryptonAdvancedDataGridView1);
            this.Controls.Add(this.kryptonToolStrip1);
            this.Controls.Add(this.groupBox1);
            this.FormTitleAlign = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.Name = "StudentSearch";
            this.Text = "StudentSearch";
            this.TitleStyle = Krypton.Toolkit.KryptonFormTitleStyle.Modern;
            this.Load += new System.EventHandler(this.StudentSearch_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.searchFormcmb)).EndInit();
            this.kryptonToolStrip1.ResumeLayout(false);
            this.kryptonToolStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonAdvancedDataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private Krypton.Toolkit.Suite.Extended.Tool.Strip.Items.KryptonToolStrip kryptonToolStrip1;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton toolStripButton2;
        private Krypton.Toolkit.KryptonTextBox studentfirst;
        private System.Windows.Forms.Label surnamelbl;
        private Krypton.Toolkit.KryptonTextBox searchsurnametxt;
        private System.Windows.Forms.Label forenamlbl;
        private Krypton.Toolkit.KryptonComboBox searchFormcmb;
        private System.Windows.Forms.Label label1;
        private Krypton.Toolkit.KryptonButton kryptonButton1;
        private Krypton.Toolkit.Suite.Extended.AdvancedDataGridView.KryptonAdvancedDataGridView kryptonAdvancedDataGridView1;
    }
}