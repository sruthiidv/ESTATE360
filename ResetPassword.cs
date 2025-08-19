using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System.Security.Cryptography;


namespace DBS_Project
{
    public partial class ResetPassword : Form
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
        public ResetPassword()
        {
            InitializeComponent();
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.Manual;
            this.Location = new Point(550, 300);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!radioButton1.Checked && !radioButton2.Checked)
            {
                MessageBox.Show("Please select Buyer or Seller.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Email cannot be empty!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string email = textBox1.Text.Trim();
            string newPassword = textBox2.Text.Trim();
            string confirmPassword = textBox3.Text.Trim();

            if (string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show("Password fields cannot be empty!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("Passwords do not match! Please try again.", "Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                connectdb();
                string tableName = radioButton1.Checked ? "Buyer8" : "Seller8";

                string hashedPassword = HashPassword(newPassword);

                string query = $"UPDATE {tableName} SET password = :password WHERE email = :email";

                using (OracleCommand cmd = new OracleCommand(query, conn))
                {
                    cmd.Parameters.Add("password", OracleDbType.Varchar2).Value = hashedPassword;
                    cmd.Parameters.Add("email", OracleDbType.Varchar2).Value = email;

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Password updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Hide();
                        
                    }
                    else
                    {
                        MessageBox.Show("Email not found in selected user type.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn != null && conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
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
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        

        private void ResetPassword_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.LightGray;
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is System.Windows.Forms.Label lbl)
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
    }
}
