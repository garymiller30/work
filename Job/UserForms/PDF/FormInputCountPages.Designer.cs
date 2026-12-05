namespace JobSpace.Dlg
{
    partial class FormInputCountPages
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
            numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            button1 = new System.Windows.Forms.Button();
            kryptonRadioButton1 = new Krypton.Toolkit.KryptonRadioButton();
            kryptonRadioButton2 = new Krypton.Toolkit.KryptonRadioButton();
            kryptonLabel1 = new Krypton.Toolkit.KryptonLabel();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new System.Drawing.Point(127, 9);
            numericUpDown1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            numericUpDown1.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            numericUpDown1.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new System.Drawing.Size(127, 23);
            numericUpDown1.TabIndex = 0;
            numericUpDown1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            numericUpDown1.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // button1
            // 
            button1.Location = new System.Drawing.Point(98, 141);
            button1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            button1.Name = "button1";
            button1.Size = new System.Drawing.Size(127, 47);
            button1.TabIndex = 1;
            button1.Text = "OK";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // kryptonRadioButton1
            // 
            kryptonRadioButton1.Checked = true;
            kryptonRadioButton1.Location = new System.Drawing.Point(12, 12);
            kryptonRadioButton1.Name = "kryptonRadioButton1";
            kryptonRadioButton1.Size = new System.Drawing.Size(108, 20);
            kryptonRadioButton1.TabIndex = 2;
            kryptonRadioButton1.Values.Text = "повторити раз:";
            kryptonRadioButton1.CheckedChanged += kryptonRadioButton1_CheckedChanged;
            // 
            // kryptonRadioButton2
            // 
            kryptonRadioButton2.Location = new System.Drawing.Point(12, 50);
            kryptonRadioButton2.Name = "kryptonRadioButton2";
            kryptonRadioButton2.Size = new System.Drawing.Size(134, 20);
            kryptonRadioButton2.TabIndex = 3;
            kryptonRadioButton2.Values.Text = "брати з імені файлу";
            kryptonRadioButton2.CheckedChanged += kryptonRadioButton2_CheckedChanged;
            // 
            // kryptonLabel1
            // 
            kryptonLabel1.AutoSize = false;
            kryptonLabel1.Location = new System.Drawing.Point(44, 76);
            kryptonLabel1.Name = "kryptonLabel1";
            kryptonLabel1.Size = new System.Drawing.Size(181, 43);
            kryptonLabel1.TabIndex = 4;
            kryptonLabel1.Values.Text = "шаблон: FILENAME#CNT\r\nнаприклад: filename#10.pdf";
            // 
            // FormInputCountPages
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(320, 204);
            Controls.Add(kryptonLabel1);
            Controls.Add(kryptonRadioButton2);
            Controls.Add(kryptonRadioButton1);
            Controls.Add(button1);
            Controls.Add(numericUpDown1);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormInputCountPages";
            ShowIcon = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Скільки раз продублювати?";
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Button button1;
        private Krypton.Toolkit.KryptonRadioButton kryptonRadioButton1;
        private Krypton.Toolkit.KryptonRadioButton kryptonRadioButton2;
        private Krypton.Toolkit.KryptonLabel kryptonLabel1;
    }
}