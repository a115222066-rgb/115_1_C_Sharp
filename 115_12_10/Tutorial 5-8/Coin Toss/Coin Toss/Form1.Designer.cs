namespace Coin_Toss
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tailsPictureBox = new System.Windows.Forms.PictureBox();
            this.sideUp = new System.Windows.Forms.PictureBox();
            this.tossButton = new System.Windows.Forms.Button();
            this.exitButton = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.sideDown = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.tailsPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sideUp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sideDown)).BeginInit();
            this.SuspendLayout();
            // 
            // tailsPictureBox
            // 
            this.tailsPictureBox.Image = global::Coin_Toss.Properties.Resources.Tails1;
            this.tailsPictureBox.Location = new System.Drawing.Point(50, 17);
            this.tailsPictureBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tailsPictureBox.Name = "tailsPictureBox";
            this.tailsPictureBox.Size = new System.Drawing.Size(255, 235);
            this.tailsPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.tailsPictureBox.TabIndex = 1;
            this.tailsPictureBox.TabStop = false;
            this.tailsPictureBox.Visible = false;
            // 
            // sideUp
            // 
            this.sideUp.Image = global::Coin_Toss.Properties.Resources.Heads1;
            this.sideUp.Location = new System.Drawing.Point(50, 17);
            this.sideUp.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.sideUp.Name = "sideUp";
            this.sideUp.Size = new System.Drawing.Size(255, 235);
            this.sideUp.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.sideUp.TabIndex = 0;
            this.sideUp.TabStop = false;
            this.sideUp.Click += new System.EventHandler(this.headsPictureBox_Click);
            // 
            // tossButton
            // 
            this.tossButton.Location = new System.Drawing.Point(126, 269);
            this.tossButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tossButton.Name = "tossButton";
            this.tossButton.Size = new System.Drawing.Size(112, 32);
            this.tossButton.TabIndex = 2;
            this.tossButton.Text = "擲硬幣";
            this.tossButton.UseVisualStyleBackColor = true;
            this.tossButton.Click += new System.EventHandler(this.tossButton_Click);
            // 
            // exitButton
            // 
            this.exitButton.Location = new System.Drawing.Point(551, 269);
            this.exitButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.exitButton.Name = "exitButton";
            this.exitButton.Size = new System.Drawing.Size(112, 32);
            this.exitButton.TabIndex = 3;
            this.exitButton.Text = "退出";
            this.exitButton.UseVisualStyleBackColor = true;
            this.exitButton.Click += new System.EventHandler(this.exitButton_Click);
            // 
            // sideDown
            // 
            this.sideDown.Image = global::Coin_Toss.Properties.Resources.Tails1;
            this.sideDown.Location = new System.Drawing.Point(466, 17);
            this.sideDown.Margin = new System.Windows.Forms.Padding(4);
            this.sideDown.Name = "sideDown";
            this.sideDown.Size = new System.Drawing.Size(255, 235);
            this.sideDown.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.sideDown.TabIndex = 4;
            this.sideDown.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(792, 317);
            this.Controls.Add(this.sideDown);
            this.Controls.Add(this.exitButton);
            this.Controls.Add(this.tossButton);
            this.Controls.Add(this.sideUp);
            this.Controls.Add(this.tailsPictureBox);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.Text = "擲硬幣";
            ((System.ComponentModel.ISupportInitialize)(this.tailsPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sideUp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sideDown)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox sideUp;
        private System.Windows.Forms.PictureBox tailsPictureBox;
        private System.Windows.Forms.Button tossButton;
        private System.Windows.Forms.Button exitButton;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.PictureBox sideDown;
    }
}





