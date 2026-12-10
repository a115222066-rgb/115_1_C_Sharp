using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Coin_Toss
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void tossButton_Click(object sender, EventArgs e)
        {
            int sideUp 1 = 0;
            int sideUp 2 = 0;

            Random rand = new Random;

            sideUp 1 = rand.Next(2); // Generates a random number, either 0 or 1
            sideUp 2 = rand.Next(2); // Generates a random number, either 0 or 1

            if (sideUp 1 == 0)
            {
                this.sideUp.Visible = true;
                tailsPictureBox.Visible = false;
            }
            else
            {
                this.sideUp.Visible = false;
                tailsPictureBox.Visible = true;
            }
            if (sideUp 2 == 0)
            {
                this.sideUp.Visible = true;
                tailsPictureBox.Visible = false;
            }
            else
            {
                this.sideUp.Visible = false;
                tailsPictureBox.Visible = true;
            }


        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }

        private void headsPictureBox_Click(object sender, EventArgs e)
        {

        }
    }
}
