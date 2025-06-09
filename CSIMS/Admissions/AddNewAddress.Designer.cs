namespace CSIMS.Admissions
{
    partial class AddNewAddress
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddNewAddress));
            this.AdmiDetFAddr1txt = new Krypton.Toolkit.KryptonTextBox();
            this.AdmiDetFAddr2txt = new Krypton.Toolkit.KryptonTextBox();
            this.AdmiDetCitytxt = new Krypton.Toolkit.KryptonTextBox();
            this.AdmiDetCountyCmb = new Krypton.Toolkit.KryptonComboBox();
            this.AdmiDetPostalCodetxt = new Krypton.Toolkit.KryptonTextBox();
            this.AdmiDetCountryCmb = new Krypton.Toolkit.KryptonComboBox();
            this.kryptonLabel10 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel11 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel13 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel12 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel15 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonLabel14 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonToolStrip1 = new Krypton.Toolkit.KryptonToolStrip();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton2 = new System.Windows.Forms.ToolStripButton();
            this.AdmiAddAddrDTP = new Krypton.Toolkit.KryptonDateTimePicker();
            this.kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonDateTimePicker2 = new Krypton.Toolkit.KryptonDateTimePicker();
            this.kryptonLabel2 = new Krypton.Toolkit.KryptonLabel();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.kryptonLabel3 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonTextBox1 = new Krypton.Toolkit.KryptonTextBox();
            this.kryptonLabel4 = new Krypton.Toolkit.KryptonLabel();
            ((System.ComponentModel.ISupportInitialize)(this.AdmiDetCountyCmb)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AdmiDetCountryCmb)).BeginInit();
            this.kryptonToolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // AdmiDetFAddr1txt
            // 
            this.AdmiDetFAddr1txt.CueHint.CueHintText = "Address Line 1";
            this.AdmiDetFAddr1txt.CueHint.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.AdmiDetFAddr1txt.Location = new System.Drawing.Point(51, 78);
            this.AdmiDetFAddr1txt.Margin = new System.Windows.Forms.Padding(3, 10, 3, 10);
            this.AdmiDetFAddr1txt.Name = "AdmiDetFAddr1txt";
            this.AdmiDetFAddr1txt.Size = new System.Drawing.Size(425, 26);
            this.AdmiDetFAddr1txt.TabIndex = 62;
            this.AdmiDetFAddr1txt.ToolTipValues.CloseIntervalDelay = 10000;
            this.AdmiDetFAddr1txt.ToolTipValues.Description = "This field is mandatory";
            this.AdmiDetFAddr1txt.ToolTipValues.EnableToolTips = true;
            this.AdmiDetFAddr1txt.ToolTipValues.Heading = "Mandatory Field";
            // 
            // AdmiDetFAddr2txt
            // 
            this.AdmiDetFAddr2txt.CueHint.CueHintText = "Address Line 2";
            this.AdmiDetFAddr2txt.CueHint.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.AdmiDetFAddr2txt.Location = new System.Drawing.Point(51, 145);
            this.AdmiDetFAddr2txt.Name = "AdmiDetFAddr2txt";
            this.AdmiDetFAddr2txt.Size = new System.Drawing.Size(425, 26);
            this.AdmiDetFAddr2txt.TabIndex = 63;
            this.AdmiDetFAddr2txt.ToolTipValues.CloseIntervalDelay = 10000;
            this.AdmiDetFAddr2txt.ToolTipValues.Description = "This field is mandatory";
            this.AdmiDetFAddr2txt.ToolTipValues.EnableToolTips = true;
            this.AdmiDetFAddr2txt.ToolTipValues.Heading = "Mandatory Field";
            // 
            // AdmiDetCitytxt
            // 
            this.AdmiDetCitytxt.CueHint.CueHintText = "City";
            this.AdmiDetCitytxt.CueHint.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.AdmiDetCitytxt.Location = new System.Drawing.Point(51, 212);
            this.AdmiDetCitytxt.Name = "AdmiDetCitytxt";
            this.AdmiDetCitytxt.Size = new System.Drawing.Size(248, 26);
            this.AdmiDetCitytxt.TabIndex = 64;
            this.AdmiDetCitytxt.ToolTipValues.CloseIntervalDelay = 10000;
            this.AdmiDetCitytxt.ToolTipValues.Description = "This field is mandatory";
            this.AdmiDetCitytxt.ToolTipValues.EnableToolTips = true;
            this.AdmiDetCitytxt.ToolTipValues.Heading = "City which the applicant resides";
            this.AdmiDetCitytxt.TextChanged += new System.EventHandler(this.AdmiDetCitytxt_TextChanged);
            // 
            // AdmiDetCountyCmb
            // 
            this.AdmiDetCountyCmb.CueHint.CueHintText = "Applicant\'s County";
            this.AdmiDetCountyCmb.CueHint.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdmiDetCountyCmb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.AdmiDetCountyCmb.DropDownWidth = 190;
            this.AdmiDetCountyCmb.IntegralHeight = false;
            this.AdmiDetCountyCmb.Items.AddRange(new object[] {
            "asda",
            "sd",
            "as",
            "d",
            "asd",
            "as",
            "d",
            "asd",
            "asd"});
            this.AdmiDetCountyCmb.Location = new System.Drawing.Point(51, 279);
            this.AdmiDetCountyCmb.Name = "AdmiDetCountyCmb";
            this.AdmiDetCountyCmb.Size = new System.Drawing.Size(248, 24);
            this.AdmiDetCountyCmb.TabIndex = 65;
            this.AdmiDetCountyCmb.ToolTipValues.CloseIntervalDelay = 10000;
            this.AdmiDetCountyCmb.ToolTipValues.Description = "Country in which the applicant resides";
            this.AdmiDetCountyCmb.ToolTipValues.EnableToolTips = true;
            this.AdmiDetCountyCmb.ToolTipValues.Heading = "Mandatory Field";
            // 
            // AdmiDetPostalCodetxt
            // 
            this.AdmiDetPostalCodetxt.CueHint.CueHintText = "Postal Code ";
            this.AdmiDetPostalCodetxt.CueHint.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.AdmiDetPostalCodetxt.Location = new System.Drawing.Point(51, 344);
            this.AdmiDetPostalCodetxt.Name = "AdmiDetPostalCodetxt";
            this.AdmiDetPostalCodetxt.Size = new System.Drawing.Size(186, 26);
            this.AdmiDetPostalCodetxt.TabIndex = 66;
            this.AdmiDetPostalCodetxt.ToolTipValues.CloseIntervalDelay = 10000;
            this.AdmiDetPostalCodetxt.ToolTipValues.Description = "The postalcode of the applicant.";
            this.AdmiDetPostalCodetxt.ToolTipValues.EnableToolTips = true;
            this.AdmiDetPostalCodetxt.ToolTipValues.Heading = "Mandatory Field";
            // 
            // AdmiDetCountryCmb
            // 
            this.AdmiDetCountryCmb.CueHint.CueHintText = "Applicant\'s Country";
            this.AdmiDetCountryCmb.CueHint.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdmiDetCountryCmb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.AdmiDetCountryCmb.DropDownWidth = 190;
            this.AdmiDetCountryCmb.IntegralHeight = false;
            this.AdmiDetCountryCmb.Location = new System.Drawing.Point(51, 411);
            this.AdmiDetCountryCmb.Name = "AdmiDetCountryCmb";
            this.AdmiDetCountryCmb.Size = new System.Drawing.Size(248, 24);
            this.AdmiDetCountryCmb.TabIndex = 68;
            this.AdmiDetCountryCmb.ToolTipValues.CloseIntervalDelay = 10000;
            this.AdmiDetCountryCmb.ToolTipValues.Description = "Country in which the applicant resides";
            this.AdmiDetCountryCmb.ToolTipValues.EnableToolTips = true;
            this.AdmiDetCountryCmb.ToolTipValues.Heading = "Mandatory Field";
            // 
            // kryptonLabel10
            // 
            this.kryptonLabel10.Location = new System.Drawing.Point(51, 48);
            this.kryptonLabel10.Name = "kryptonLabel10";
            this.kryptonLabel10.Size = new System.Drawing.Size(124, 23);
            this.kryptonLabel10.StateCommon.ShortText.Color1 = System.Drawing.SystemColors.ActiveCaptionText;
            this.kryptonLabel10.StateCommon.ShortText.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonLabel10.TabIndex = 69;
            this.kryptonLabel10.Values.Text = "&Address Line 1:";
            // 
            // kryptonLabel11
            // 
            this.kryptonLabel11.Location = new System.Drawing.Point(51, 115);
            this.kryptonLabel11.Name = "kryptonLabel11";
            this.kryptonLabel11.Size = new System.Drawing.Size(124, 23);
            this.kryptonLabel11.StateCommon.ShortText.Color1 = System.Drawing.SystemColors.ActiveCaptionText;
            this.kryptonLabel11.StateCommon.ShortText.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonLabel11.TabIndex = 70;
            this.kryptonLabel11.Values.Text = "&Address Line 2:";
            // 
            // kryptonLabel13
            // 
            this.kryptonLabel13.Location = new System.Drawing.Point(51, 182);
            this.kryptonLabel13.Name = "kryptonLabel13";
            this.kryptonLabel13.Size = new System.Drawing.Size(47, 23);
            this.kryptonLabel13.StateCommon.ShortText.Color1 = System.Drawing.SystemColors.ActiveCaptionText;
            this.kryptonLabel13.StateCommon.ShortText.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonLabel13.TabIndex = 71;
            this.kryptonLabel13.Values.Text = "&City:";
            // 
            // kryptonLabel12
            // 
            this.kryptonLabel12.Location = new System.Drawing.Point(51, 249);
            this.kryptonLabel12.Name = "kryptonLabel12";
            this.kryptonLabel12.Size = new System.Drawing.Size(69, 23);
            this.kryptonLabel12.StateCommon.ShortText.Color1 = System.Drawing.SystemColors.ActiveCaptionText;
            this.kryptonLabel12.StateCommon.ShortText.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonLabel12.TabIndex = 72;
            this.kryptonLabel12.Values.Text = "&County:";
            // 
            // kryptonLabel15
            // 
            this.kryptonLabel15.Location = new System.Drawing.Point(51, 314);
            this.kryptonLabel15.Name = "kryptonLabel15";
            this.kryptonLabel15.Size = new System.Drawing.Size(104, 23);
            this.kryptonLabel15.StateCommon.ShortText.Color1 = System.Drawing.SystemColors.ActiveCaptionText;
            this.kryptonLabel15.StateCommon.ShortText.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonLabel15.TabIndex = 73;
            this.kryptonLabel15.Values.Text = "&Postal Code:";
            // 
            // kryptonLabel14
            // 
            this.kryptonLabel14.Location = new System.Drawing.Point(51, 381);
            this.kryptonLabel14.Name = "kryptonLabel14";
            this.kryptonLabel14.Size = new System.Drawing.Size(76, 23);
            this.kryptonLabel14.StateCommon.ShortText.Color1 = System.Drawing.SystemColors.ActiveCaptionText;
            this.kryptonLabel14.StateCommon.ShortText.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonLabel14.TabIndex = 74;
            this.kryptonLabel14.Values.Text = "&Country:";
            // 
            // kryptonToolStrip1
            // 
            this.kryptonToolStrip1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.kryptonToolStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.kryptonToolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButton1,
            this.toolStripButton2});
            this.kryptonToolStrip1.Location = new System.Drawing.Point(0, 0);
            this.kryptonToolStrip1.Name = "kryptonToolStrip1";
            this.kryptonToolStrip1.Padding = new System.Windows.Forms.Padding(0, 0, 2, 0);
            this.kryptonToolStrip1.Size = new System.Drawing.Size(744, 31);
            this.kryptonToolStrip1.TabIndex = 75;
            this.kryptonToolStrip1.Text = "kryptonToolStrip1";
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(73, 28);
            this.toolStripButton1.Text = "Submit";
            this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // toolStripButton2
            // 
            this.toolStripButton2.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton2.Image")));
            this.toolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton2.Name = "toolStripButton2";
            this.toolStripButton2.Size = new System.Drawing.Size(63, 28);
            this.toolStripButton2.Text = "Reset";
            this.toolStripButton2.Click += new System.EventHandler(this.toolStripButton2_Click);
            // 
            // AdmiAddAddrDTP
            // 
            this.AdmiAddAddrDTP.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.AdmiAddAddrDTP.Location = new System.Drawing.Point(51, 476);
            this.AdmiAddAddrDTP.Name = "AdmiAddAddrDTP";
            this.AdmiAddAddrDTP.Size = new System.Drawing.Size(248, 23);
            this.AdmiAddAddrDTP.TabIndex = 76;
            this.AdmiAddAddrDTP.UpDownButtonStyle = Krypton.Toolkit.ButtonStyle.CalendarDay;
            // 
            // kryptonLabel1
            // 
            this.kryptonLabel1.Location = new System.Drawing.Point(51, 446);
            this.kryptonLabel1.Name = "kryptonLabel1";
            this.kryptonLabel1.Size = new System.Drawing.Size(93, 23);
            this.kryptonLabel1.StateCommon.ShortText.Color1 = System.Drawing.SystemColors.ActiveCaptionText;
            this.kryptonLabel1.StateCommon.ShortText.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonLabel1.TabIndex = 77;
            this.kryptonLabel1.Values.Text = "Start Date:";
            // 
            // kryptonDateTimePicker2
            // 
            this.kryptonDateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.kryptonDateTimePicker2.Location = new System.Drawing.Point(51, 540);
            this.kryptonDateTimePicker2.Name = "kryptonDateTimePicker2";
            this.kryptonDateTimePicker2.Size = new System.Drawing.Size(248, 23);
            this.kryptonDateTimePicker2.TabIndex = 78;
            // 
            // kryptonLabel2
            // 
            this.kryptonLabel2.Location = new System.Drawing.Point(51, 510);
            this.kryptonLabel2.Name = "kryptonLabel2";
            this.kryptonLabel2.Size = new System.Drawing.Size(84, 23);
            this.kryptonLabel2.StateCommon.ShortText.Color1 = System.Drawing.SystemColors.ActiveCaptionText;
            this.kryptonLabel2.StateCommon.ShortText.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonLabel2.TabIndex = 79;
            this.kryptonLabel2.Values.Text = "End Date:";
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(51, 604);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(15, 14);
            this.checkBox1.TabIndex = 80;
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // kryptonLabel3
            // 
            this.kryptonLabel3.Location = new System.Drawing.Point(51, 574);
            this.kryptonLabel3.Name = "kryptonLabel3";
            this.kryptonLabel3.Size = new System.Drawing.Size(136, 23);
            this.kryptonLabel3.StateCommon.ShortText.Color1 = System.Drawing.SystemColors.ActiveCaptionText;
            this.kryptonLabel3.StateCommon.ShortText.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonLabel3.TabIndex = 81;
            this.kryptonLabel3.Values.Text = "Correspondance:";
            // 
            // kryptonTextBox1
            // 
            this.kryptonTextBox1.Location = new System.Drawing.Point(331, 212);
            this.kryptonTextBox1.Multiline = true;
            this.kryptonTextBox1.Name = "kryptonTextBox1";
            this.kryptonTextBox1.Size = new System.Drawing.Size(391, 146);
            this.kryptonTextBox1.TabIndex = 82;
            // 
            // kryptonLabel4
            // 
            this.kryptonLabel4.Location = new System.Drawing.Point(331, 182);
            this.kryptonLabel4.Name = "kryptonLabel4";
            this.kryptonLabel4.Size = new System.Drawing.Size(59, 23);
            this.kryptonLabel4.StateCommon.ShortText.Color1 = System.Drawing.SystemColors.ActiveCaptionText;
            this.kryptonLabel4.StateCommon.ShortText.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonLabel4.TabIndex = 83;
            this.kryptonLabel4.Values.Text = "Notes:";
            // 
            // AddNewAddress
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(744, 632);
            this.Controls.Add(this.kryptonLabel4);
            this.Controls.Add(this.kryptonTextBox1);
            this.Controls.Add(this.kryptonLabel3);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.kryptonLabel2);
            this.Controls.Add(this.kryptonDateTimePicker2);
            this.Controls.Add(this.kryptonLabel1);
            this.Controls.Add(this.AdmiAddAddrDTP);
            this.Controls.Add(this.kryptonToolStrip1);
            this.Controls.Add(this.kryptonLabel14);
            this.Controls.Add(this.kryptonLabel15);
            this.Controls.Add(this.kryptonLabel12);
            this.Controls.Add(this.kryptonLabel13);
            this.Controls.Add(this.kryptonLabel11);
            this.Controls.Add(this.kryptonLabel10);
            this.Controls.Add(this.AdmiDetCountryCmb);
            this.Controls.Add(this.AdmiDetPostalCodetxt);
            this.Controls.Add(this.AdmiDetCountyCmb);
            this.Controls.Add(this.AdmiDetCitytxt);
            this.Controls.Add(this.AdmiDetFAddr2txt);
            this.Controls.Add(this.AdmiDetFAddr1txt);
            this.Name = "AddNewAddress";
            this.Text = "AddNewAddress";
            this.Load += new System.EventHandler(this.AddNewAddress_Load);
            ((System.ComponentModel.ISupportInitialize)(this.AdmiDetCountyCmb)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AdmiDetCountryCmb)).EndInit();
            this.kryptonToolStrip1.ResumeLayout(false);
            this.kryptonToolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Krypton.Toolkit.KryptonTextBox AdmiDetFAddr1txt;
        private Krypton.Toolkit.KryptonTextBox AdmiDetFAddr2txt;
        private Krypton.Toolkit.KryptonTextBox AdmiDetCitytxt;
        private Krypton.Toolkit.KryptonComboBox AdmiDetCountyCmb;
        private Krypton.Toolkit.KryptonTextBox AdmiDetPostalCodetxt;
        private Krypton.Toolkit.KryptonComboBox AdmiDetCountryCmb;
        private Krypton.Toolkit.KryptonLabel kryptonLabel10;
        private Krypton.Toolkit.KryptonLabel kryptonLabel11;
        private Krypton.Toolkit.KryptonLabel kryptonLabel13;
        private Krypton.Toolkit.KryptonLabel kryptonLabel12;
        private Krypton.Toolkit.KryptonLabel kryptonLabel15;
        private Krypton.Toolkit.KryptonLabel kryptonLabel14;
        private Krypton.Toolkit.KryptonToolStrip kryptonToolStrip1;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.ToolStripButton toolStripButton2;
        private Krypton.Toolkit.KryptonDateTimePicker AdmiAddAddrDTP;
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
        private Krypton.Toolkit.KryptonDateTimePicker kryptonDateTimePicker2;
        private Krypton.Toolkit.KryptonLabel kryptonLabel2;
        private System.Windows.Forms.CheckBox checkBox1;
        private Krypton.Toolkit.KryptonLabel kryptonLabel3;
        private Krypton.Toolkit.KryptonTextBox kryptonTextBox1;
        private Krypton.Toolkit.KryptonLabel kryptonLabel4;
    }
}