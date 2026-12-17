using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pay_and_Bonus
{
    public partial class Form1 : Form
    {
        // Constant field for the contribution rate
        private const decimal CONTRIB_RATE = 0.05m;

        public Form1()
        {
            InitializeComponent();
        }

        // The InputIsValid method converts the user input and stores
        // it in the arguments (passed by reference). If the conversion
        // is successful, the method returns true. Otherwise it returns
        // false.
        

        private void calculateButton_Click(object sender, EventArgs e)
        {
            decimal grossPay; // To hold the gross pay
            if  (inputIsVaild(ref grossPay, ref bonus))
            {
                // Calculate the contribution.
                decimal contribution = (grossPay + bonus) * CONTRIB_RATE;
                // Display the contribution.
                contributionLabel.Text = contribution.ToString("c");
            }
            else
            {
                // Display an error message.
                MessageBox.Show("請輸入有效的數字。", "輸入錯誤");
            }
         
        }
        private bool inputIsVaild(ref decimal grossPay, ref decimal bonus)
        {
            // Try to convert the user input to decimal values.
            if (decimal.TryParse(grossPayTextBox.Text, out grossPay) &&
                decimal.TryParse(bonusTextBox.Text, out bonus))
            {
                return true; // Conversion successful
            }
            else
            {
                return false; // Conversion failed
            }
        }
        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }
    }
}
