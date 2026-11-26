using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Friend_File
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void writeNameButton_Click(object sender, EventArgs e)
        {
            try
            {
 // 取得使用者輸入的名字。
                string friendName = nameTextBox.Text;
                // 將名字寫入檔案。
                using (StreamWriter writer = new StreamWriter("friends.txt", true))
                {
                    writer.WriteLine(friendName);
                }
                // 清空文字方塊。
                nameTextBox.Clear();
                // 顯示成功訊息。
                MessageBox.Show("名字已成功寫入檔案。", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // 顯示錯誤訊息。
                MessageBox.Show($"發生錯誤: {ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }   

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉表單。
            this.Close();
        }
    }
}
