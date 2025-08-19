namespace DBS_Project
{
    partial class Form4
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form4));
            label1 = new Label();
            comboBox1 = new ComboBox();
            label2 = new Label();
            investmentYesButton = new RadioButton();
            investmentNoButton = new RadioButton();
            button1 = new Button();
            label5 = new Label();
            cmbAgent = new ComboBox();
            label6 = new Label();
            label7 = new Label();
            cmbInvestor = new ComboBox();
            agentYesButton = new RadioButton();
            agentNoButton = new RadioButton();
            grpAgent = new GroupBox();
            grpInvestment = new GroupBox();
            openFileDialog1 = new OpenFileDialog();
            textBox1 = new TextBox();
            groupBox1 = new GroupBox();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            grpAgent.SuspendLayout();
            grpInvestment.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(60, 66);
            label1.Name = "label1";
            label1.Size = new Size(290, 20);
            label1.TabIndex = 0;
            label1.Text = "What type of property do you wish to sell?";
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Land", "Plot", "Commercial", "Apartment", "Villa", "Duplex" });
            comboBox1.Location = new Point(692, 63);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(243, 28);
            comboBox1.TabIndex = 1;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(60, 183);
            label2.Name = "label2";
            label2.Size = new Size(87, 20);
            label2.TabIndex = 2;
            label2.Text = "Enter price :";
            // 
            // investmentYesButton
            // 
            investmentYesButton.AutoSize = true;
            investmentYesButton.Location = new Point(47, 57);
            investmentYesButton.Name = "investmentYesButton";
            investmentYesButton.Size = new Size(51, 24);
            investmentYesButton.TabIndex = 8;
            investmentYesButton.TabStop = true;
            investmentYesButton.Text = "Yes";
            investmentYesButton.UseVisualStyleBackColor = true;
            investmentYesButton.CheckedChanged += investmentYesButton_CheckedChanged_1;
            // 
            // investmentNoButton
            // 
            investmentNoButton.AutoSize = true;
            investmentNoButton.Location = new Point(47, 96);
            investmentNoButton.Name = "investmentNoButton";
            investmentNoButton.Size = new Size(50, 24);
            investmentNoButton.TabIndex = 9;
            investmentNoButton.TabStop = true;
            investmentNoButton.Text = "No";
            investmentNoButton.UseVisualStyleBackColor = true;
            investmentNoButton.CheckedChanged += investmentNoButton_CheckedChanged_1;
            // 
            // button1
            // 
            button1.Location = new Point(908, 899);
            button1.Name = "button1";
            button1.Size = new Size(149, 52);
            button1.TabIndex = 10;
            button1.Text = "CONFIRM";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(533, 145);
            label5.Name = "label5";
            label5.Size = new Size(0, 20);
            label5.TabIndex = 11;
            // 
            // cmbAgent
            // 
            cmbAgent.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAgent.FormattingEnabled = true;
            cmbAgent.Location = new Point(692, 324);
            cmbAgent.Name = "cmbAgent";
            cmbAgent.Size = new Size(243, 28);
            cmbAgent.TabIndex = 12;
            cmbAgent.Visible = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(692, 276);
            label6.Name = "label6";
            label6.Size = new Size(119, 20);
            label6.TabIndex = 13;
            label6.Text = "Select the agent:";
            label6.Visible = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(692, 516);
            label7.Name = "label7";
            label7.Size = new Size(133, 20);
            label7.TabIndex = 14;
            label7.Text = "Select the investor:";
            label7.Visible = false;
            // 
            // cmbInvestor
            // 
            cmbInvestor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbInvestor.FormattingEnabled = true;
            cmbInvestor.Location = new Point(692, 554);
            cmbInvestor.Name = "cmbInvestor";
            cmbInvestor.Size = new Size(244, 28);
            cmbInvestor.TabIndex = 15;
            cmbInvestor.Visible = false;
            // 
            // agentYesButton
            // 
            agentYesButton.AutoSize = true;
            agentYesButton.Location = new Point(46, 68);
            agentYesButton.Name = "agentYesButton";
            agentYesButton.Size = new Size(51, 24);
            agentYesButton.TabIndex = 19;
            agentYesButton.TabStop = true;
            agentYesButton.Text = "Yes";
            agentYesButton.UseVisualStyleBackColor = true;
            agentYesButton.CheckedChanged += agentYesButton_CheckedChanged_1;
            // 
            // agentNoButton
            // 
            agentNoButton.AutoSize = true;
            agentNoButton.Location = new Point(47, 108);
            agentNoButton.Name = "agentNoButton";
            agentNoButton.Size = new Size(50, 24);
            agentNoButton.TabIndex = 20;
            agentNoButton.TabStop = true;
            agentNoButton.Text = "No";
            agentNoButton.UseVisualStyleBackColor = true;
            agentNoButton.CheckedChanged += agentNoButton_CheckedChanged_1;
            // 
            // grpAgent
            // 
            grpAgent.Controls.Add(agentYesButton);
            grpAgent.Controls.Add(agentNoButton);
            grpAgent.Location = new Point(60, 256);
            grpAgent.Name = "grpAgent";
            grpAgent.Size = new Size(334, 181);
            grpAgent.TabIndex = 21;
            grpAgent.TabStop = false;
            grpAgent.Text = "Do you need the help of an Agent?";
            // 
            // grpInvestment
            // 
            grpInvestment.Controls.Add(investmentYesButton);
            grpInvestment.Controls.Add(investmentNoButton);
            grpInvestment.Location = new Point(60, 497);
            grpInvestment.Name = "grpInvestment";
            grpInvestment.Size = new Size(334, 156);
            grpInvestment.TabIndex = 22;
            grpInvestment.TabStop = false;
            grpInvestment.Text = "Do you need Investments?";
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(692, 176);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(243, 27);
            textBox1.TabIndex = 23;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radioButton1);
            groupBox1.Controls.Add(radioButton2);
            groupBox1.Location = new Point(63, 717);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(331, 160);
            groupBox1.TabIndex = 24;
            groupBox1.TabStop = false;
            groupBox1.Text = "Do you require an Engineer?";
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(47, 56);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(51, 24);
            radioButton1.TabIndex = 8;
            radioButton1.TabStop = true;
            radioButton1.Text = "Yes";
            radioButton1.UseVisualStyleBackColor = true;
            radioButton1.CheckedChanged += radioButton1_CheckedChanged_1;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(47, 99);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(50, 24);
            radioButton2.TabIndex = 9;
            radioButton2.TabStop = true;
            radioButton2.Text = "No";
            radioButton2.UseVisualStyleBackColor = true;
            radioButton2.CheckedChanged += radioButton2_CheckedChanged_1;
            // 
            // Form4
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1902, 1033);
            Controls.Add(groupBox1);
            Controls.Add(textBox1);
            Controls.Add(grpInvestment);
            Controls.Add(grpAgent);
            Controls.Add(cmbInvestor);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(cmbAgent);
            Controls.Add(label5);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(comboBox1);
            Controls.Add(label1);
            DoubleBuffered = true;
            Name = "Form4";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Seller";
            Load += Form4_Load;
            grpAgent.ResumeLayout(false);
            grpAgent.PerformLayout();
            grpInvestment.ResumeLayout(false);
            grpInvestment.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox comboBox1;
        private Label label2;
        private RadioButton investmentYesButton;
        private RadioButton investmentNoButton;
        private Button button1;
        private Label label5;
        private ComboBox cmbAgent;
        private Label label6;
        private Label label7;
        private ComboBox cmbInvestor;
        private RadioButton agentYesButton;
        private RadioButton agentNoButton;
        private GroupBox grpAgent;
        private GroupBox grpInvestment;
        private OpenFileDialog openFileDialog1;
        private TextBox textBox1;
        private GroupBox groupBox1;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
    }
}