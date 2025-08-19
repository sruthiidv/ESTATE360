using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;


namespace DBS_Project
{
    public partial class Form2 : Form
    {
        OracleConnection conn;
        OracleCommand comm;
        OracleDataAdapter da;
        DataSet ds;
        DataTable dt;
        DataRow dr;
        public void connectdb()
        {
            string constring = "USER ID=SYSTEM;PASSWORD=sruthi;DATA SOURCE=localhost:1521/XE;TNS_ADMIN=C:\\Users\\sruth\\Oracle\\network\\admin";
            conn = new OracleConnection(constring);
            conn.Open();
        }

        public Form2()
        {
            InitializeComponent();
            this.MaximizeBox = false;
            this.Location = new Point(550, 300);
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.LightGray;

        
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Label lbl && lbl.Name != "label1")
                {
                    lbl.Font = new Font("Cinzel", 10, FontStyle.Bold);
                    lbl.BackColor = Color.Transparent;
                }
                else if (ctrl is CheckBox cb)
                {
                    cb.Font = new Font("Cinzel", 9, FontStyle.Bold);
                    cb.BackColor = Color.Silver;
                }
                else if (ctrl is RadioButton rb)
                {
                    rb.Font = new Font("Cinzel", 9, FontStyle.Bold);
                    rb.BackColor = Color.Silver;
                }
                else if (ctrl is Button btn)
                {   
                    btn.Font = new Font("Cinzel", 10, FontStyle.Bold);
                }
            }
        }


        private string HashPassword(string password)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hashBytes = sha256.ComputeHash(bytes);
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2")); 
                }
                return sb.ToString();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(textBox5.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                (!radioButton1.Checked && !radioButton2.Checked))
            {
                MessageBox.Show("Please fill in all fields before creating an account.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (textBox2.Text != textBox3.Text)
            {
                MessageBox.Show("Passwords do not match!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox2.BackColor = Color.Red;
                textBox3.BackColor = Color.Red;
                return;
            }
            else
            {
                textBox2.BackColor = Color.White;
                textBox3.BackColor = Color.White;
            }

            string name = textBox1.Text.Trim();
            string contact = textBox4.Text.Trim();
            string email = textBox5.Text.Trim();
            string password = HashPassword(textBox2.Text.Trim()); 

            string tableName = radioButton1.Checked ? "Buyer8" : "Seller8";
            string idColumn = radioButton1.Checked ? "buyer_id" : "seller_id";

            try
            {
                connectdb();

              
                string getIdQuery = $"SELECT NVL(MAX({idColumn}), 0) + 1 FROM {tableName}";
                int newId;

                using (OracleCommand getIdCmd = new OracleCommand(getIdQuery, conn))
                {
                    newId = Convert.ToInt32(getIdCmd.ExecuteScalar());
                }

                string insertQuery = $"INSERT INTO {tableName}({idColumn}, name, contact_no, email, password) " +
                                     $"VALUES (:id, :name, :contact, :email, :password)";

                using (OracleCommand insertCmd = new OracleCommand(insertQuery, conn))
                {
                    insertCmd.Parameters.Add(":id", newId);
                    insertCmd.Parameters.Add(":name", name);
                    insertCmd.Parameters.Add(":contact", contact);
                    insertCmd.Parameters.Add(":email", email);
                    insertCmd.Parameters.Add(":password", password);

                    int rows = insertCmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Account created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Account creation failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database Error: {ex.Message}", "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            if (!System.Text.RegularExpressions.Regex.IsMatch(textBox4.Text, "^[0-9]*$"))
            {
                MessageBox.Show("Only numeric values are allowed.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox4.Text = string.Empty;
            }
            else if (textBox4.Text.Length > 10)
            {
                MessageBox.Show("Phone number must be exactly 10 digits.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox4.Text = textBox4.Text.Substring(0, 10);
                textBox4.SelectionStart = textBox4.Text.Length;
            }


            if (textBox4.Text.Length == 10)
            {
                textBox4.BackColor = Color.White;
            }
            else
            {
                textBox4.BackColor = Color.LightCoral;
            }
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            if (!Regex.IsMatch(textBox5.Text, pattern))
            {
                textBox5.BackColor = Color.LightCoral;
            }
            else
            {
                textBox5.BackColor = Color.White;
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = !checkBox1.Checked;
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            textBox3.UseSystemPasswordChar = !checkBox2.Checked;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}