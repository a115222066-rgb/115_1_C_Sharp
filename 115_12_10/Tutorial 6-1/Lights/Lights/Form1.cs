using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lights
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void switchButton_Click(object sender, EventArgs e)
        {
            if (lightOnPictureBox.Visible)
            {
                // 關閉燈光。
                lightOnPictureBox.Visible = false;
                lightOffPictureBox.Visible = true;
                lightStateLabel.Text = "燈光已關閉。";
            }
            else
            {
                // 開啟燈光。
                lightOnPictureBox.Visible = true;
                lightOffPictureBox.Visible = false;
                lightStateLabel.Text = "燈光已開啟。";
            }       
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉表單。
            this.Close();
        }
    }
}
