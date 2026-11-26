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

namespace Total_Sales
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void calculateButton_Click(object sender, EventArgs e)
        {
            // 計算按鈕點擊事件處理
            try
            {
                StreamReader inputFile; // 宣告 StreamReader 物件   

                inputFile = File.OpenText("Sales.txt"); // 開啟 Sales.txt 檔案

                decimal total = 0m; // 儲存總銷售額的變數

                while (!inputFile.EndOfStream) // 讀取檔案直到結尾
                {
                    if (decimal.TryParse(inputFile.ReadLine(), out decimal sales)) // 嘗試將讀取的行轉換為 decimal
                    {
                        total += sales; // 累加銷售額
                    }
                    else
                    {
                        MessageBox.Show("檔案中包含無效的數值。", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        inputFile.Close();
                        return;
                    }

                }
                inputFile.Close();
                MessageBox.Show("總銷售額: " + total.ToString("C"), "結果", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("發生錯誤: " + ex.Message, "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉表單
            this.Close();
        }
    }
}
