namespace IPG201_Ch8_2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.drawPanel = new System.Windows.Forms.Panel();
            this.lblShape = new System.Windows.Forms.Label();
            this.cmbShape = new System.Windows.Forms.ComboBox();
            this.lblColor = new System.Windows.Forms.Label();
            this.cmbColor = new System.Windows.Forms.ComboBox();
            this.lblLocation = new System.Windows.Forms.Label();
            this.cmbLocation = new System.Windows.Forms.ComboBox();
            this.lblStartAngle = new System.Windows.Forms.Label();
            this.cmbStartAngle = new System.Windows.Forms.ComboBox();
            this.lblSweepAngle = new System.Windows.Forms.Label();
            this.cmbSweepAngle = new System.Windows.Forms.ComboBox();
            this.lblThickness = new System.Windows.Forms.Label();
            this.cmbThickness = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // drawPanel
            // 
            this.drawPanel.BackColor = System.Drawing.Color.White;
            this.drawPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.drawPanel.Location = new System.Drawing.Point(12, 12);
            this.drawPanel.Name = "drawPanel";
            this.drawPanel.Size = new System.Drawing.Size(420, 320);
            this.drawPanel.TabIndex = 0;
            this.drawPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.drawPanel_Paint);
            // 
            // lblShape
            // 
            this.lblShape.AutoSize = true;
            this.lblShape.Location = new System.Drawing.Point(450, 15);
            this.lblShape.Name = "lblShape";
            this.lblShape.Size = new System.Drawing.Size(37, 13);
            this.lblShape.Text = "الشكل:";
            // 
            // cmbShape
            // 
            this.cmbShape.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbShape.Items.AddRange(new object[] {
            "DrawArc",
            "DrawPie",
            "FillPie"});
            this.cmbShape.Location = new System.Drawing.Point(450, 35);
            this.cmbShape.Name = "cmbShape";
            this.cmbShape.Size = new System.Drawing.Size(130, 21);
            this.cmbShape.TabIndex = 1;
            this.cmbShape.SelectedIndexChanged += new System.EventHandler(this.Combo_Changed);
            // 
            // lblColor
            // 
            this.lblColor.AutoSize = true;
            this.lblColor.Location = new System.Drawing.Point(450, 68);
            this.lblColor.Name = "lblColor";
            this.lblColor.Size = new System.Drawing.Size(33, 13);
            this.lblColor.Text = "اللون:";
            // 
            // cmbColor
            // 
            this.cmbColor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbColor.Items.AddRange(new object[] {
            "Red",
            "Blue",
            "Green",
            "Orange",
            "Purple"});
            this.cmbColor.Location = new System.Drawing.Point(450, 88);
            this.cmbColor.Name = "cmbColor";
            this.cmbColor.Size = new System.Drawing.Size(130, 21);
            this.cmbColor.TabIndex = 2;
            this.cmbColor.SelectedIndexChanged += new System.EventHandler(this.Combo_Changed);
            // 
            // lblLocation
            // 
            this.lblLocation.AutoSize = true;
            this.lblLocation.Location = new System.Drawing.Point(450, 121);
            this.lblLocation.Name = "lblLocation";
            this.lblLocation.Size = new System.Drawing.Size(41, 13);
            this.lblLocation.Text = "المكان:";
            // 
            // cmbLocation
            // 
            this.cmbLocation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLocation.Items.AddRange(new object[] {
            "Top-Left",
            "Top-Right",
            "Center",
            "Bottom"});
            this.cmbLocation.Location = new System.Drawing.Point(450, 141);
            this.cmbLocation.Name = "cmbLocation";
            this.cmbLocation.Size = new System.Drawing.Size(130, 21);
            this.cmbLocation.TabIndex = 3;
            this.cmbLocation.SelectedIndexChanged += new System.EventHandler(this.Combo_Changed);
            // 
            // lblStartAngle
            // 
            this.lblStartAngle.AutoSize = true;
            this.lblStartAngle.Location = new System.Drawing.Point(450, 174);
            this.lblStartAngle.Name = "lblStartAngle";
            this.lblStartAngle.Size = new System.Drawing.Size(61, 13);
            this.lblStartAngle.Text = "زاوية البدء:";
            // 
            // cmbStartAngle
            // 
            this.cmbStartAngle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStartAngle.Items.AddRange(new object[] {
            "0",
            "90",
            "180",
            "270"});
            this.cmbStartAngle.Location = new System.Drawing.Point(450, 194);
            this.cmbStartAngle.Name = "cmbStartAngle";
            this.cmbStartAngle.Size = new System.Drawing.Size(130, 21);
            this.cmbStartAngle.TabIndex = 4;
            this.cmbStartAngle.SelectedIndexChanged += new System.EventHandler(this.Combo_Changed);
            // 
            // lblSweepAngle
            // 
            this.lblSweepAngle.AutoSize = true;
            this.lblSweepAngle.Location = new System.Drawing.Point(450, 227);
            this.lblSweepAngle.Name = "lblSweepAngle";
            this.lblSweepAngle.Size = new System.Drawing.Size(62, 13);
            this.lblSweepAngle.Text = "زاوية المسح:";
            // 
            // cmbSweepAngle
            // 
            this.cmbSweepAngle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSweepAngle.Items.AddRange(new object[] {
            "45",
            "110",
            "270",
            "360",
            "-90",
            "-270"});
            this.cmbSweepAngle.Location = new System.Drawing.Point(450, 247);
            this.cmbSweepAngle.Name = "cmbSweepAngle";
            this.cmbSweepAngle.Size = new System.Drawing.Size(130, 21);
            this.cmbSweepAngle.TabIndex = 5;
            this.cmbSweepAngle.SelectedIndexChanged += new System.EventHandler(this.Combo_Changed);
            // 
            // lblThickness
            // 
            this.lblThickness.AutoSize = true;
            this.lblThickness.Location = new System.Drawing.Point(450, 280);
            this.lblThickness.Name = "lblThickness";
            this.lblThickness.Size = new System.Drawing.Size(64, 13);
            this.lblThickness.Text = "سماكة الخط:";
            // 
            // cmbThickness
            // 
            this.cmbThickness.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbThickness.Items.AddRange(new object[] {
            "1",
            "3",
            "5",
            "8"});
            this.cmbThickness.Location = new System.Drawing.Point(450, 300);
            this.cmbThickness.Name = "cmbThickness";
            this.cmbThickness.Size = new System.Drawing.Size(130, 21);
            this.cmbThickness.TabIndex = 6;
            this.cmbThickness.SelectedIndexChanged += new System.EventHandler(this.Combo_Changed);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 345);
            this.Controls.Add(this.cmbThickness);
            this.Controls.Add(this.lblThickness);
            this.Controls.Add(this.cmbSweepAngle);
            this.Controls.Add(this.lblSweepAngle);
            this.Controls.Add(this.cmbStartAngle);
            this.Controls.Add(this.lblStartAngle);
            this.Controls.Add(this.cmbLocation);
            this.Controls.Add(this.lblLocation);
            this.Controls.Add(this.cmbColor);
            this.Controls.Add(this.lblColor);
            this.Controls.Add(this.cmbShape);
            this.Controls.Add(this.lblShape);
            this.Controls.Add(this.drawPanel);
            this.Name = "Form1";
            this.Text = "Arcs & Pies Drawing";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel drawPanel;
        private System.Windows.Forms.Label lblShape;
        private System.Windows.Forms.ComboBox cmbShape;
        private System.Windows.Forms.Label lblColor;
        private System.Windows.Forms.ComboBox cmbColor;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.ComboBox cmbLocation;
        private System.Windows.Forms.Label lblStartAngle;
        private System.Windows.Forms.ComboBox cmbStartAngle;
        private System.Windows.Forms.Label lblSweepAngle;
        private System.Windows.Forms.ComboBox cmbSweepAngle;
        private System.Windows.Forms.Label lblThickness;
        private System.Windows.Forms.ComboBox cmbThickness;
    }
}

