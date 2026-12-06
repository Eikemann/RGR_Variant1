namespace Stroka.App
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtInput = new TextBox();
            txtChar = new TextBox();
            numBorder = new NumericUpDown();
            btnCount = new Button();
            btnReverse = new Button();
            btnVowels = new Button();
            lblResult = new Label();
            ((System.ComponentModel.ISupportInitialize)numBorder).BeginInit();
            SuspendLayout();
            // 
            // txtInput
            // 
            txtInput.Location = new Point(58, 87);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(100, 23);
            txtInput.TabIndex = 0;
            txtInput.Text = "Input";
            // 
            // txtChar
            // 
            txtChar.Location = new Point(182, 87);
            txtChar.Name = "txtChar";
            txtChar.Size = new Size(100, 23);
            txtChar.TabIndex = 1;
            txtChar.Text = "Char";
            // 
            // numBorder
            // 
            numBorder.Location = new Point(321, 87);
            numBorder.Name = "numBorder";
            numBorder.Size = new Size(120, 23);
            numBorder.TabIndex = 2;
            // 
            // btnCount
            // 
            btnCount.Location = new Point(58, 153);
            btnCount.Name = "btnCount";
            btnCount.Size = new Size(75, 23);
            btnCount.TabIndex = 3;
            btnCount.Text = "Count";
            btnCount.UseVisualStyleBackColor = true;
            btnCount.Click += btnCount_Click;
            // 
            // btnReverse
            // 
            btnReverse.Location = new Point(161, 153);
            btnReverse.Name = "btnReverse";
            btnReverse.Size = new Size(75, 23);
            btnReverse.TabIndex = 4;
            btnReverse.Text = "Reverse";
            btnReverse.UseVisualStyleBackColor = true;
            btnReverse.Click += this.btnReverse_Click;
            // 
            // btnVowels
            // 
            btnVowels.Location = new Point(270, 153);
            btnVowels.Name = "btnVowels";
            btnVowels.Size = new Size(75, 23);
            btnVowels.TabIndex = 5;
            btnVowels.Text = "Vowels";
            btnVowels.UseVisualStyleBackColor = true;
            btnVowels.Click += this.btnVowels_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(573, 89);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(39, 15);
            lblResult.TabIndex = 6;
            lblResult.Text = "Result";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(801, 452);
            Controls.Add(lblResult);
            Controls.Add(btnVowels);
            Controls.Add(btnReverse);
            Controls.Add(btnCount);
            Controls.Add(numBorder);
            Controls.Add(txtChar);
            Controls.Add(txtInput);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)numBorder).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtInput;
        private TextBox txtChar;
        private NumericUpDown numBorder;
        private Button btnCount;
        private Button btnReverse;
        private Button btnVowels;
        private Label lblResult;
    }
}
