using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            int inputValue;
            if (int.TryParse(textBoxOriginalValue.Text, out inputValue))
            {
                int modifiedValue = inputValue * 2; // Example modification: multiply by 2
                labelModifiedValue.Text = modifiedValue.ToString();
            }
            else
            {
                MessageBox.Show("請輸入有效的整數值。", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void modifyValue(int originalValue)
        {
            int inputValue = originalValue;
            inputValue *= 10;
            labelModifiedValue.Text = inputValue.ToString();
        }
    }
}
