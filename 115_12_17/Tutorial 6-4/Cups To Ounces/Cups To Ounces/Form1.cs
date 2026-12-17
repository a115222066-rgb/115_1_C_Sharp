using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cups_To_Ounces
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // The CupsToOunces method accepts a number
        // of cups as an argument and returns the
        // equivalent number of fluid ounces.
     

        private void convertButton_Click(object sender, EventArgs e)
        {
           double cups;      // To hold the number of cups.

           if (double.TryParse(cupsTextBox.Text, out cups))
           {
               // Call the CupsToOunces method to convert
               // cups to ounces.
               double ounces = Cups_To_Ounces(cups);
               // Display the ounces in the ouncesLabel.
               ouncesLabel.Text = ounces.ToString("n2");
           }
           else
           {
               // Display an error message.
               MessageBox.Show("Please enter a valid number for cups.");
            }
        }

        private double Cups_To_Ounces(double cups)
        {
            // There are 8 fluid ounces in a cup.
            return cups * 8;
        }
        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }
    }
}
