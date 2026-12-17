using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cards
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void showCardButton_Click(object sender, EventArgs e)
        {
           if ( cardListBox.SelectedIndex != -1)
            {
                ShowCard(cardListBox.SelectedIndex.ToString());
            }
           else
            {
                MessageBox.Show("請選擇一張牌。", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void ShowCard(string cardName)
        {
            switch (cardName)
            {
                case "黑桃A":
                    // Show the Ace of Spades picture.
                    ShowAceSpade

            }
        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }
    }
}
