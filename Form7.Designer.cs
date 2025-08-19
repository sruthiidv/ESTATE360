namespace DBS_Project
{
    partial class Form7
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewEngineerDetails;
        private System.Windows.Forms.Button btnSelectEngineer;

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form7));
            dataGridViewEngineerDetails = new DataGridView();
            btnSelectEngineer = new Button();
            comboBox1 = new ComboBox();
            button2 = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewEngineerDetails).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewEngineerDetails
            // 
            dataGridViewEngineerDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewEngineerDetails.Location = new Point(211, 128);
            dataGridViewEngineerDetails.Margin = new Padding(4, 5, 4, 5);
            dataGridViewEngineerDetails.Name = "dataGridViewEngineerDetails";
            dataGridViewEngineerDetails.RowHeadersWidth = 51;
            dataGridViewEngineerDetails.Size = new Size(625, 360);
            dataGridViewEngineerDetails.TabIndex = 0;
            dataGridViewEngineerDetails.SelectionChanged += dataGridViewEngineerDetails_SelectionChanged;
            // 
            // btnSelectEngineer
            // 
            btnSelectEngineer.Location = new Point(388, 545);
            btnSelectEngineer.Margin = new Padding(4, 5, 4, 5);
            btnSelectEngineer.Name = "btnSelectEngineer";
            btnSelectEngineer.Size = new Size(267, 62);
            btnSelectEngineer.TabIndex = 1;
            btnSelectEngineer.Text = "Select Engineer";
            btnSelectEngineer.UseVisualStyleBackColor = true;
            btnSelectEngineer.Click += btnSelectEngineer_Click;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(320, 80);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(180, 28);
            comboBox1.TabIndex = 2;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // button2
            // 
            button2.Location = new Point(595, 80);
            button2.Name = "button2";
            button2.Size = new Size(241, 29);
            button2.TabIndex = 4;
            button2.Text = "Sort by experience";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(211, 83);
            label1.Name = "label1";
            label1.Size = new Size(45, 20);
            label1.TabIndex = 5;
            label1.Text = "Filter:";
            // 
            // Form7
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1067, 692);
            Controls.Add(label1);
            Controls.Add(button2);
            Controls.Add(comboBox1);
            Controls.Add(btnSelectEngineer);
            Controls.Add(dataGridViewEngineerDetails);
            Margin = new Padding(4, 5, 4, 5);
            Name = "Form7";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Engineer Selection";
            Load += Form7_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridViewEngineerDetails).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        private ComboBox comboBox1;
        private Button button2;
        private Label label1;
    }
}