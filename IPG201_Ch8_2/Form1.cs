using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IPG201_Ch8_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbShape.SelectedIndex = 0;      
            cmbColor.SelectedIndex = 0;      
            cmbLocation.SelectedIndex = 0;   
            cmbStartAngle.SelectedIndex = 0; 
            cmbSweepAngle.SelectedIndex = 1; 
            cmbThickness.SelectedIndex = 1;  
        }

        private void Combo_Changed(object sender, EventArgs e)
        {
            // FillPie يعتمد على الفرشاة (Brush) فالسماكة غير مطلوبة معه
            bool isOutline = (cmbShape.SelectedIndex != 2);
            cmbThickness.Enabled = isOutline;

            drawPanel.Invalidate();
        }

        private void drawPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            Color selectedColor = Color.Red;
            switch (cmbColor.SelectedIndex)
            {
                case 0:
                    selectedColor = Color.Red;
                    break;
                case 1:
                    selectedColor = Color.Blue;
                    break;
                case 2:
                    selectedColor = Color.Green;
                    break;
                case 3:
                    selectedColor = Color.Orange;
                    break;
                case 4:
                    selectedColor = Color.Purple;
                    break;
            }

            int x = 30, y = 30;
            switch (cmbLocation.SelectedIndex)
            {
                case 0:
                    x = 30; y = 30;     // أعلى اليسار
                    break;
                case 1:
                    x = 220; y = 30;    // أعلى اليمين
                    break;
                case 2:
                    x = 125; y = 100;   // المنتصف
                    break;
                case 3:
                    x = 125; y = 170;   // الأسفل
                    break;
            }


            int startAngle = 0;
            if (cmbStartAngle.SelectedItem != null)
            {
                startAngle = int.Parse(cmbStartAngle.SelectedItem.ToString());
            }

            int sweepAngle = 90;
            if (cmbSweepAngle.SelectedItem != null)
            {
                sweepAngle = int.Parse(cmbSweepAngle.SelectedItem.ToString());
            }


            float thickness = 2;
            if (cmbThickness.SelectedItem != null)
            {
                thickness = float.Parse(cmbThickness.SelectedItem.ToString());
            }

            Pen pen = new Pen(selectedColor, thickness);
            SolidBrush brush = new SolidBrush(selectedColor);


            // 5. رسم الأقواس والقطاعات حسب الاختيار
            switch (cmbShape.SelectedIndex)
            {
                case 0: // قوس مفرغ
                    g.DrawArc(pen, x, y, 140, 140, startAngle, sweepAngle);
                    break;

                case 1: // قطاع دائري مفرغ
                    g.DrawPie(pen, x, y, 140, 140, startAngle, sweepAngle);
                    break;

                case 2: // قطاع دائري مصمت
                    g.FillPie(brush, x, y, 140, 140, startAngle, sweepAngle);
                    break;
            }
        }
    }
}
