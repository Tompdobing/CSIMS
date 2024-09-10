namespace CSIMS.Admissions
{
    partial class AdmissionsOverview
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
            this.AdmiViewresettxt = new Krypton.Toolkit.KryptonButton();
            this.AdmiViewSearbnt = new Krypton.Toolkit.KryptonButton();
            this.label4 = new System.Windows.Forms.Label();
            this.AdmisOvvrAdmiTypecmb = new Krypton.Toolkit.KryptonComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.AdmisOvvrStatuscmb = new Krypton.Toolkit.KryptonComboBox();
            this.AdmisOvwForenametxt = new Krypton.Toolkit.KryptonTextBox();
            this.AdmisOvwSurnametxt = new Krypton.Toolkit.KryptonTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.kryptonDataGridView1 = new Krypton.Toolkit.KryptonDataGridView();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.AdmisOvvrAdmiTypecmb)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AdmisOvvrStatuscmb)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonDataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.AdmiViewresettxt);
            this.groupBox1.Controls.Add(this.AdmiViewSearbnt);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.AdmisOvvrAdmiTypecmb);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.AdmisOvvrStatuscmb);
            this.groupBox1.Controls.Add(this.AdmisOvwForenametxt);
            this.groupBox1.Controls.Add(this.AdmisOvwSurnametxt);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1114, 118);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Find Admission";
            // 
            // AdmiViewresettxt
            // 
            this.AdmiViewresettxt.Location = new System.Drawing.Point(924, 64);
            this.AdmiViewresettxt.Name = "AdmiViewresettxt";
            this.AdmiViewresettxt.Size = new System.Drawing.Size(122, 25);
            this.AdmiViewresettxt.TabIndex = 9;
            this.AdmiViewresettxt.Values.Text = "Reset Search";
            this.AdmiViewresettxt.Click += new System.EventHandler(this.AdmiViewresettxt_Click);
            // 
            // AdmiViewSearbnt
            // 
            this.AdmiViewSearbnt.Location = new System.Drawing.Point(924, 28);
            this.AdmiViewSearbnt.Name = "AdmiViewSearbnt";
            this.AdmiViewSearbnt.Size = new System.Drawing.Size(122, 25);
            this.AdmiViewSearbnt.TabIndex = 8;
            this.AdmiViewSearbnt.Values.Text = "Search";
            this.AdmiViewSearbnt.Click += new System.EventHandler(this.AdmiViewSearbnt_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(488, 66);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(108, 17);
            this.label4.TabIndex = 7;
            this.label4.Text = "Admission Type";
            // 
            // AdmisOvvrAdmiTypecmb
            // 
            this.AdmisOvvrAdmiTypecmb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.AdmisOvvrAdmiTypecmb.DropDownWidth = 222;
            this.AdmisOvvrAdmiTypecmb.IntegralHeight = false;
            this.AdmisOvvrAdmiTypecmb.Location = new System.Drawing.Point(610, 68);
            this.AdmisOvvrAdmiTypecmb.Name = "AdmisOvvrAdmiTypecmb";
            this.AdmisOvvrAdmiTypecmb.Size = new System.Drawing.Size(222, 21);
            this.AdmisOvvrAdmiTypecmb.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.AdmisOvvrAdmiTypecmb.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(6, 68);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(87, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Admission Status";
            // 
            // AdmisOvvrStatuscmb
            // 
            this.AdmisOvvrStatuscmb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.AdmisOvvrStatuscmb.DropDownWidth = 222;
            this.AdmisOvvrStatuscmb.IntegralHeight = false;
            this.AdmisOvvrStatuscmb.Location = new System.Drawing.Point(126, 68);
            this.AdmisOvvrStatuscmb.Name = "AdmisOvvrStatuscmb";
            this.AdmisOvvrStatuscmb.Size = new System.Drawing.Size(222, 21);
            this.AdmisOvvrStatuscmb.StateCommon.ComboBox.Content.TextH = Krypton.Toolkit.PaletteRelativeAlign.Near;
            this.AdmisOvvrStatuscmb.TabIndex = 4;
            // 
            // AdmisOvwForenametxt
            // 
            this.AdmisOvwForenametxt.Location = new System.Drawing.Point(610, 30);
            this.AdmisOvwForenametxt.Name = "AdmisOvwForenametxt";
            this.AdmisOvwForenametxt.Size = new System.Drawing.Size(222, 23);
            this.AdmisOvwForenametxt.TabIndex = 3;
            // 
            // AdmisOvwSurnametxt
            // 
            this.AdmisOvwSurnametxt.Location = new System.Drawing.Point(126, 30);
            this.AdmisOvwSurnametxt.Name = "AdmisOvwSurnametxt";
            this.AdmisOvwSurnametxt.Size = new System.Drawing.Size(222, 23);
            this.AdmisOvwSurnametxt.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(488, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Forename";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(6, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Surname";
            // 
            // kryptonDataGridView1
            // 
            this.kryptonDataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.kryptonDataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kryptonDataGridView1.Location = new System.Drawing.Point(0, 118);
            this.kryptonDataGridView1.Name = "kryptonDataGridView1";
            this.kryptonDataGridView1.Size = new System.Drawing.Size(1114, 502);
            this.kryptonDataGridView1.TabIndex = 1;
            // 
            // AdmissionsOverview
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1114, 620);
            this.Controls.Add(this.kryptonDataGridView1);
            this.Controls.Add(this.groupBox1);
            this.Name = "AdmissionsOverview";
            this.Text = "AdmissionsOverview";
            this.Load += new System.EventHandler(this.AdmissionsOverview_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.AdmisOvvrAdmiTypecmb)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AdmisOvvrStatuscmb)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonDataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private Krypton.Toolkit.KryptonTextBox AdmisOvwForenametxt;
        private Krypton.Toolkit.KryptonTextBox AdmisOvwSurnametxt;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private Krypton.Toolkit.KryptonComboBox AdmisOvvrStatuscmb;
        private System.Windows.Forms.Label label4;
        private Krypton.Toolkit.KryptonComboBox AdmisOvvrAdmiTypecmb;
        private Krypton.Toolkit.KryptonButton AdmiViewresettxt;
        private Krypton.Toolkit.KryptonButton AdmiViewSearbnt;
        private Krypton.Toolkit.KryptonDataGridView kryptonDataGridView1;
    }
}