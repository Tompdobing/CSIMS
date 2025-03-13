namespace CSIMS.Admissions
{
    partial class NewAdmissionNote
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
            this.AdmiDetParAddrDettxt = new Krypton.Toolkit.KryptonTextBox();
            this.kryptonBorderEdge1 = new Krypton.Toolkit.KryptonBorderEdge();
            this.kryptonBorderEdge2 = new Krypton.Toolkit.KryptonBorderEdge();
            this.kryptonLabel53 = new Krypton.Toolkit.KryptonLabel();
            this.kryptonButton1 = new Krypton.Toolkit.KryptonButton();
            this.kryptonButton2 = new Krypton.Toolkit.KryptonButton();
            this.SuspendLayout();
            // 
            // AdmiDetParAddrDettxt
            // 
            this.AdmiDetParAddrDettxt.CueHint.CueHintText = "Note Details";
            this.AdmiDetParAddrDettxt.CueHint.TextH = Krypton.Toolkit.PaletteRelativeAlign.Center;
            this.AdmiDetParAddrDettxt.Location = new System.Drawing.Point(177, 41);
            this.AdmiDetParAddrDettxt.Multiline = true;
            this.AdmiDetParAddrDettxt.Name = "AdmiDetParAddrDettxt";
            this.AdmiDetParAddrDettxt.Size = new System.Drawing.Size(418, 155);
            this.AdmiDetParAddrDettxt.StateCommon.Border.Color1 = System.Drawing.Color.Black;
            this.AdmiDetParAddrDettxt.StateCommon.Border.DrawBorders = ((Krypton.Toolkit.PaletteDrawBorders)((((Krypton.Toolkit.PaletteDrawBorders.Top | Krypton.Toolkit.PaletteDrawBorders.Bottom) 
            | Krypton.Toolkit.PaletteDrawBorders.Left) 
            | Krypton.Toolkit.PaletteDrawBorders.Right)));
            this.AdmiDetParAddrDettxt.StateCommon.Border.Rounding = 0F;
            this.AdmiDetParAddrDettxt.StateCommon.Content.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdmiDetParAddrDettxt.StateCommon.Content.Padding = new System.Windows.Forms.Padding(5);
            this.AdmiDetParAddrDettxt.TabIndex = 75;
            this.AdmiDetParAddrDettxt.ToolTipValues.CloseIntervalDelay = 10000;
            this.AdmiDetParAddrDettxt.ToolTipValues.Description = "Note deatils";
            this.AdmiDetParAddrDettxt.ToolTipValues.EnableToolTips = true;
            this.AdmiDetParAddrDettxt.ToolTipValues.Heading = "Non-Mandatory Field";
            // 
            // kryptonBorderEdge1
            // 
            this.kryptonBorderEdge1.AutoSize = false;
            this.kryptonBorderEdge1.Dock = System.Windows.Forms.DockStyle.Left;
            this.kryptonBorderEdge1.Location = new System.Drawing.Point(0, 0);
            this.kryptonBorderEdge1.Name = "kryptonBorderEdge1";
            this.kryptonBorderEdge1.Size = new System.Drawing.Size(36, 242);
            this.kryptonBorderEdge1.Text = "kryptonBorderEdge1";
            // 
            // kryptonBorderEdge2
            // 
            this.kryptonBorderEdge2.AutoSize = false;
            this.kryptonBorderEdge2.Dock = System.Windows.Forms.DockStyle.Top;
            this.kryptonBorderEdge2.Location = new System.Drawing.Point(36, 0);
            this.kryptonBorderEdge2.Name = "kryptonBorderEdge2";
            this.kryptonBorderEdge2.Size = new System.Drawing.Size(605, 35);
            this.kryptonBorderEdge2.Text = "kryptonBorderEdge2";
            // 
            // kryptonLabel53
            // 
            this.kryptonLabel53.Location = new System.Drawing.Point(42, 107);
            this.kryptonLabel53.Name = "kryptonLabel53";
            this.kryptonLabel53.Size = new System.Drawing.Size(102, 23);
            this.kryptonLabel53.StateCommon.ShortText.Color1 = System.Drawing.SystemColors.ActiveCaptionText;
            this.kryptonLabel53.StateCommon.ShortText.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.kryptonLabel53.TabIndex = 79;
            this.kryptonLabel53.Values.Text = "&Note Details";
            // 
            // kryptonButton1
            // 
            this.kryptonButton1.Location = new System.Drawing.Point(42, 205);
            this.kryptonButton1.Name = "kryptonButton1";
            this.kryptonButton1.Size = new System.Drawing.Size(90, 25);
            this.kryptonButton1.TabIndex = 80;
            this.kryptonButton1.Values.Text = "Create Note";
            this.kryptonButton1.Click += new System.EventHandler(this.kryptonButton1_Click);
            // 
            // kryptonButton2
            // 
            this.kryptonButton2.Location = new System.Drawing.Point(138, 205);
            this.kryptonButton2.Name = "kryptonButton2";
            this.kryptonButton2.Size = new System.Drawing.Size(90, 25);
            this.kryptonButton2.TabIndex = 81;
            this.kryptonButton2.Values.Text = "Cancel Close";
            this.kryptonButton2.Click += new System.EventHandler(this.kryptonButton2_Click);
            // 
            // NewAdmissionNote
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(641, 242);
            this.ControlBox = false;
            this.Controls.Add(this.kryptonButton2);
            this.Controls.Add(this.kryptonButton1);
            this.Controls.Add(this.kryptonLabel53);
            this.Controls.Add(this.kryptonBorderEdge2);
            this.Controls.Add(this.kryptonBorderEdge1);
            this.Controls.Add(this.AdmiDetParAddrDettxt);
            this.Name = "NewAdmissionNote";
            this.Text = "NewAdmissionNote";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.NewAdmissionNote_FormClosed);
            this.Load += new System.EventHandler(this.NewAdmissionNote_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Krypton.Toolkit.KryptonTextBox AdmiDetParAddrDettxt;
        private Krypton.Toolkit.KryptonBorderEdge kryptonBorderEdge1;
        private Krypton.Toolkit.KryptonBorderEdge kryptonBorderEdge2;
        private Krypton.Toolkit.KryptonLabel kryptonLabel53;
        private Krypton.Toolkit.KryptonButton kryptonButton1;
        private Krypton.Toolkit.KryptonButton kryptonButton2;
    }
}