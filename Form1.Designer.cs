namespace DBS_Project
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            textBox2 = new TextBox();
            txtPassword = new TextBox();
            button1 = new Button();
            label4 = new Label();
            label5 = new Label();
            button4 = new Button();
            button5 = new Button();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            checkBox2 = new CheckBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // textBox2
            // 
            textBox2.Location = new Point(1041, 275);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(168, 27);
            textBox2.TabIndex = 4;
            textBox2.TextChanged += textBox2_TextChanged_1;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(1041, 342);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(180, 27);
            txtPassword.TabIndex = 5;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // button1
            // 
            button1.Location = new Point(727, 414);
            button1.Name = "button1";
            button1.Size = new Size(367, 42);
            button1.TabIndex = 6;
            button1.Text = "Forgot password";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click_1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(223, 312);
            label4.Name = "label4";
            label4.Size = new Size(0, 20);
            label4.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Cinzel", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(720, 194);
            label5.Name = "label5";
            label5.Size = new Size(186, 20);
            label5.TabIndex = 10;
            label5.Text = "New to  Estate360?";
            label5.Click += label5_Click;
            // 
            // button4
            // 
            button4.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button4.Location = new Point(1041, 186);
            button4.Name = "button4";
            button4.Size = new Size(168, 39);
            button4.TabIndex = 11;
            button4.Text = "Sign-up";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click_1;
            // 
            // button5
            // 
            button5.Location = new Point(914, 678);
            button5.Name = "button5";
            button5.Size = new Size(145, 46);
            button5.TabIndex = 13;
            button5.Text = "Login";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(839, 563);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(67, 24);
            radioButton1.TabIndex = 14;
            radioButton1.TabStop = true;
            radioButton1.Text = "Buyer";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(1027, 563);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(67, 24);
            radioButton2.TabIndex = 15;
            radioButton2.TabStop = true;
            radioButton2.Text = "Seller";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.BackColor = Color.Silver;
            checkBox2.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            checkBox2.ForeColor = Color.Black;
            checkBox2.Location = new Point(1245, 342);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(72, 22);
            checkBox2.TabIndex = 16;
            checkBox2.Text = "Show";
            checkBox2.UseVisualStyleBackColor = false;
            checkBox2.CheckedChanged += checkBox2_CheckedChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Cinzel", 28.1999989F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(822, 30);
            label1.Name = "label1";
            label1.Size = new Size(272, 56);
            label1.TabIndex = 17;
            label1.Text = "Estate360";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Cinzel", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(720, 277);
            label2.Name = "label2";
            label2.Size = new Size(90, 20);
            label2.TabIndex = 18;
            label2.Text = "Email ID:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Cinzel", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(720, 344);
            label3.Name = "label3";
            label3.Size = new Size(104, 20);
            label3.TabIndex = 19;
            label3.Text = "Password:";
            // 
            // Form1
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1902, 1033);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(checkBox2);
            Controls.Add(radioButton2);
            Controls.Add(radioButton1);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(button1);
            Controls.Add(txtPassword);
            Controls.Add(textBox2);
            DoubleBuffered = true;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ESTATE360";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox textBox2;
        private TextBox txtPassword;
        private Button button1;
        private Label label4;
        private Label label5;
        private Button button4;
        private Button button5;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private CheckBox checkBox2;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
