namespace WindowsFormsApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label labelOriginalTitle;
        private System.Windows.Forms.TextBox textBoxOriginalValue;
        private System.Windows.Forms.Label labelModifiedTitle;
        private System.Windows.Forms.Label labelModifiedValue;
        private System.Windows.Forms.Button buttonStart;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.labelOriginalTitle = new System.Windows.Forms.Label();
            this.textBoxOriginalValue = new System.Windows.Forms.TextBox();
            this.labelModifiedTitle = new System.Windows.Forms.Label();
            this.labelModifiedValue = new System.Windows.Forms.Label();
            this.buttonStart = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelOriginalTitle
            // 
            this.labelOriginalTitle.Font = new System.Drawing.Font("微軟正黑體", 18F);
            this.labelOriginalTitle.Location = new System.Drawing.Point(40, 35);
            this.labelOriginalTitle.Name = "labelOriginalTitle";
            this.labelOriginalTitle.Size = new System.Drawing.Size(190, 42);
            this.labelOriginalTitle.TabIndex = 0;
            this.labelOriginalTitle.Text = "原本的值：";
            this.labelOriginalTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBoxOriginalValue
            // 
            this.textBoxOriginalValue.Font = new System.Drawing.Font("微軟正黑體", 18F);
            this.textBoxOriginalValue.Location = new System.Drawing.Point(250, 35);
            this.textBoxOriginalValue.Name = "textBoxOriginalValue";
            this.textBoxOriginalValue.Size = new System.Drawing.Size(500, 55);
            this.textBoxOriginalValue.TabIndex = 1;
            // 
            // labelModifiedTitle
            // 
            this.labelModifiedTitle.Font = new System.Drawing.Font("微軟正黑體", 18F);
            this.labelModifiedTitle.Location = new System.Drawing.Point(40, 110);
            this.labelModifiedTitle.Name = "labelModifiedTitle";
            this.labelModifiedTitle.Size = new System.Drawing.Size(190, 42);
            this.labelModifiedTitle.TabIndex = 2;
            this.labelModifiedTitle.Text = "修改後的值：";
            this.labelModifiedTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelModifiedValue
            // 
            this.labelModifiedValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelModifiedValue.Font = new System.Drawing.Font("微軟正黑體", 18F);
            this.labelModifiedValue.Location = new System.Drawing.Point(250, 110);
            this.labelModifiedValue.Name = "labelModifiedValue";
            this.labelModifiedValue.Size = new System.Drawing.Size(500, 47);
            this.labelModifiedValue.TabIndex = 3;
            this.labelModifiedValue.Text = " ";
            this.labelModifiedValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // buttonStart
            // 
            this.buttonStart.Font = new System.Drawing.Font("微軟正黑體", 18F);
            this.buttonStart.Location = new System.Drawing.Point(250, 185);
            this.buttonStart.Name = "buttonStart";
            this.buttonStart.Size = new System.Drawing.Size(160, 50);
            this.buttonStart.TabIndex = 4;
            this.buttonStart.Text = "開始";
            this.buttonStart.UseVisualStyleBackColor = true;
            this.buttonStart.Click += new System.EventHandler(this.buttonStart_Click);
            // 
            // Form1
            // 
            this.AcceptButton = this.buttonStart;
            this.AutoScaleDimensions = new System.Drawing.SizeF(21F, 45F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 275);
            this.Controls.Add(this.buttonStart);
            this.Controls.Add(this.labelModifiedValue);
            this.Controls.Add(this.labelModifiedTitle);
            this.Controls.Add(this.textBoxOriginalValue);
            this.Controls.Add(this.labelOriginalTitle);
            this.Font = new System.Drawing.Font("微軟正黑體", 18F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "值修改工具";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}

