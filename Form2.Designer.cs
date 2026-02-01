namespace MeSh_
{
    partial class Form2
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
            dateTimePicker1 = new DateTimePicker();
            dateTimePicker2 = new DateTimePicker();
            dateTimePicker3 = new DateTimePicker();
            dateTimePicker4 = new DateTimePicker();
            dateTimePicker5 = new DateTimePicker();
            dateTimePicker6 = new DateTimePicker();
            textBox1 = new TextBox();
            button1 = new Button();
            SuspendLayout();
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(1, 56);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(196, 23);
            dateTimePicker1.TabIndex = 0;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(203, 56);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(199, 23);
            dateTimePicker2.TabIndex = 1;
            // 
            // dateTimePicker3
            // 
            dateTimePicker3.Location = new Point(203, 116);
            dateTimePicker3.Name = "dateTimePicker3";
            dateTimePicker3.Size = new Size(199, 23);
            dateTimePicker3.TabIndex = 3;
            // 
            // dateTimePicker4
            // 
            dateTimePicker4.Location = new Point(1, 116);
            dateTimePicker4.Name = "dateTimePicker4";
            dateTimePicker4.Size = new Size(196, 23);
            dateTimePicker4.TabIndex = 2;
            // 
            // dateTimePicker5
            // 
            dateTimePicker5.Location = new Point(203, 179);
            dateTimePicker5.Name = "dateTimePicker5";
            dateTimePicker5.Size = new Size(199, 23);
            dateTimePicker5.TabIndex = 5;
            // 
            // dateTimePicker6
            // 
            dateTimePicker6.Location = new Point(1, 179);
            dateTimePicker6.Name = "dateTimePicker6";
            dateTimePicker6.Size = new Size(196, 23);
            dateTimePicker6.TabIndex = 4;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 12);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(378, 23);
            textBox1.TabIndex = 6;
            // 
            // button1
            // 
            button1.Location = new Point(149, 231);
            button1.Name = "button1";
            button1.Size = new Size(99, 23);
            button1.TabIndex = 7;
            button1.Text = "Add";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.AppWorkspace;
            ClientSize = new Size(402, 278);
            Controls.Add(button1);
            Controls.Add(textBox1);
            Controls.Add(dateTimePicker5);
            Controls.Add(dateTimePicker6);
            Controls.Add(dateTimePicker3);
            Controls.Add(dateTimePicker4);
            Controls.Add(dateTimePicker2);
            Controls.Add(dateTimePicker1);
            Name = "Form2";
            Text = "Form2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dateTimePicker1;
        private DateTimePicker dateTimePicker2;
        private DateTimePicker dateTimePicker3;
        private DateTimePicker dateTimePicker4;
        private DateTimePicker dateTimePicker5;
        private DateTimePicker dateTimePicker6;
        private TextBox textBox1;
        private Button button1;
    }
}